<template>
  <div class="admin-rbac-frame">
    <!-- Top Tabs & Primary CTA -->
    <div class="rbac-tabs-bar">
      <div class="rbac-tabs">
        <button
          type="button"
          class="rbac-tab-btn"
          :class="{ active: activeTab === 'users' }"
          @click="activeTab = 'users'"
        >
          <i class="fa-solid fa-users-gear"></i>
          <span>Tài Khoản &amp; Gán Role ({{ totalItems }})</span>
        </button>

        <button
          type="button"
          class="rbac-tab-btn"
          :class="{ active: activeTab === 'roles' }"
          @click="activeTab = 'roles'"
        >
          <i class="fa-solid fa-shield-halved"></i>
          <span>Ma Trận Quyền Theo Role ({{ roles.length }})</span>
        </button>
      </div>

      <button
        v-if="activeTab === 'users'"
        type="button"
        class="btn-primary-rbac"
        @click="openCreateDialog"
      >
        <i class="fa-solid fa-user-plus"></i>
        <span>Tạo Tài Khoản Nhân Viên</span>
      </button>
    </div>

    <!-- TAB 1: USERS & ROLE ASSIGNMENT -->
    <AdminDataTableShell
      v-if="activeTab === 'users'"
      :framed="false"
      v-model:search="filters.search"
      search-placeholder="Tìm họ tên, username, email hoặc số điện thoại..."
      :is-loading="isLoading"
      :is-empty="users.length === 0"
      loading-text="Đang tải danh sách tài khoản..."
      empty-text="Không tìm thấy tài khoản nào phù hợp."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchUsers"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.role" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả vai trò</option>
          <option value="ADMIN">Quản trị viên (ADMIN)</option>
          <option value="STAFF">Nhân viên (STAFF)</option>
          <option value="CUSTOMER">Khách hàng (CUSTOMER)</option>
        </select>

        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="ACTIVE">Đang hoạt động</option>
          <option value="LOCKED">Đang bị khóa</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th class="sortable" @click="toggleSort('fullName')">
              Tài Khoản <i class="fa-solid sort-ico" :class="sortIcon('fullName')"></i>
            </th>
            <th class="sortable" @click="toggleSort('email')">
              Liên Hệ <i class="fa-solid sort-ico" :class="sortIcon('email')"></i>
            </th>
            <th>Vai Trò (Role)</th>
            <th class="sortable text-center" @click="toggleSort('isActive')">
              Trạng Thái <i class="fa-solid sort-ico" :class="sortIcon('isActive')"></i>
            </th>
            <th class="sortable text-center" @click="toggleSort('createdAt')">
              Ngày Tạo <i class="fa-solid sort-ico" :class="sortIcon('createdAt')"></i>
            </th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="u in users" :key="u.userId">
            <td>
              <div class="user-name-row">
                <strong class="bold-txt">{{ u.fullName }}</strong>
                <span v-if="u.isCurrentUser" class="self-tag">Bạn</span>
              </div>
              <div class="sub-txt">@{{ u.username }}</div>
            </td>
            <td>
              <div class="contact-txt">{{ u.email }}</div>
              <div class="sub-txt">{{ u.phone || 'Chưa cập nhật SĐT' }}</div>
            </td>
            <td>
              <div class="roles-wrap">
                <span
                  v-for="rName in u.roleNames"
                  :key="rName"
                  class="role-badge"
                  :class="roleBadgeClass(rName)"
                >
                  {{ formatRoleLabel(rName) }}
                </span>
                <span v-if="u.roleNames.length === 0" class="sub-txt">Chưa gán</span>
              </div>
            </td>
            <td class="text-center">
              <span class="status-pill" :class="u.isActive ? 'active' : 'locked'">
                {{ u.isActive ? 'Hoạt động' : 'Đã khóa' }}
              </span>
            </td>
            <td class="text-center num-col">{{ formatDate(u.createdAt) }}</td>
            <td class="text-center">
              <div class="act-group">
                <button
                  type="button"
                  class="btn-act primary"
                  title="Phân quyền / Đổi vai trò"
                  @click="openRolesDialog(u)"
                >
                  <i class="fa-solid fa-user-shield"></i> Đổi Role
                </button>
                <button
                  type="button"
                  class="btn-act"
                  title="Đặt lại mật khẩu"
                  @click="openResetPwdDialog(u)"
                >
                  <i class="fa-solid fa-key"></i>
                </button>
                <button
                  type="button"
                  class="btn-act"
                  :class="u.isActive ? 'danger' : 'success'"
                  :disabled="u.isCurrentUser"
                  :title="u.isCurrentUser ? 'Không thể tự khóa tài khoản đang đăng nhập' : u.isActive ? 'Khóa tài khoản' : 'Mở khóa tài khoản'"
                  @click="confirmToggleStatus(u)"
                >
                  <i class="fa-solid" :class="u.isActive ? 'fa-lock' : 'fa-lock-open'"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- TAB 2: ROLES & PERMISSIONS MATRIX -->
    <div v-else class="roles-matrix-shell">
      <div v-if="isRolesLoading" class="panel-state">Đang tải danh sách vai trò và quyền hạn...</div>

      <div v-else class="roles-split">
        <!-- Left Role List -->
        <aside class="roles-list-col">
          <div class="col-heading">Danh Sách Vai Trò</div>
          <button
            v-for="role in roles"
            :key="role.roleId"
            type="button"
            class="role-selector-card"
            :class="{ active: selectedRoleId === role.roleId }"
            @click="selectRole(role)"
          >
            <div class="role-card-top">
              <span class="role-badge" :class="roleBadgeClass(role.name)">{{ formatRoleLabel(role.name) }}</span>
              <span class="role-count">{{ role.userCount }} tài khoản</span>
            </div>
            <p class="role-desc">{{ role.description || defaultRoleDesc(role.name) }}</p>
            <div class="role-perm-meta">
              <span v-if="role.name === 'ADMIN'">Toàn quyền hệ thống</span>
              <span v-else-if="role.name === 'CUSTOMER'">Chỉ dùng trang khách hàng</span>
              <span v-else>{{ role.permissionIds.length }} / {{ permissions.length }} quyền được bật</span>
            </div>
          </button>
        </aside>

        <!-- Right Permission Matrix Table -->
        <section v-if="selectedRole" class="perms-matrix-col">
          <div class="matrix-header">
            <div class="matrix-head-text">
              <div class="matrix-title-row">
                <h3 class="matrix-title font-serif">
                  Ma Trận Quyền: {{ formatRoleLabel(selectedRole.name) }}
                </h3>
                <span class="perm-counter-pill">
                  <template v-if="selectedRole.name === 'ADMIN'">{{ permissions.length }} / {{ permissions.length }} quyền</template>
                  <template v-else-if="selectedRole.name === 'CUSTOMER'">0 / {{ permissions.length }} quyền</template>
                  <template v-else>{{ draftPermissionIds.length }} / {{ permissions.length }} quyền</template>
                </span>
              </div>
              <p class="matrix-sub">
                <template v-if="selectedRole.canEditPermissions">
                  Tick bật từng quyền Xem / Thêm / Sửa / Xóa cho vai trò <strong>{{ selectedRole.name }}</strong>, sau đó bấm <strong>Lưu Cấu Hình</strong>.
                </template>
                <template v-else-if="selectedRole.name === 'ADMIN'">
                  Vai trò Quản trị viên (ADMIN) mặc định sở hữu toàn bộ quyền hệ thống và được bảo vệ khỏi việc thu hồi.
                </template>
                <template v-else>
                  Vai trò Khách hàng (CUSTOMER) chỉ truy cập trang người dùng. Để cấp quyền quản trị, hãy đổi Role sang STAFF ở Tab 1.
                </template>
              </p>
            </div>

            <div v-if="selectedRole.canEditPermissions" class="matrix-head-actions">
              <button type="button" class="btn-outline-rbac" @click="toggleAllPermissions">
                <i class="fa-solid" :class="isAllPermissionsSelected ? 'fa-square-minus' : 'fa-check-double'"></i>
                <span>{{ isAllPermissionsSelected ? 'Bỏ chọn tất cả' : 'Chọn tất cả' }}</span>
              </button>
              <button
                type="button"
                class="btn-primary-rbac"
                :disabled="isSavingPerms"
                @click="saveRolePermissions"
              >
                <i class="fa-regular fa-floppy-disk"></i>
                <span>{{ isSavingPerms ? 'Đang lưu...' : 'Lưu Cấu Hình' }}</span>
              </button>
            </div>
          </div>

          <div class="matrix-table-wrap">
            <table class="matrix-table">
              <thead>
                <tr>
                  <th style="min-width: 240px">Phân Hệ / Chức Năng</th>
                  <th class="text-center" style="width: 115px">Xem</th>
                  <th class="text-center" style="width: 115px">Thêm mới</th>
                  <th class="text-center" style="width: 125px">Sửa / Duyệt</th>
                  <th class="text-center" style="width: 115px">Xóa</th>
                  <th class="text-center" style="width: 120px">Cả nhóm</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="row in permissionMatrixRows" :key="row.key">
                  <td>
                    <div class="module-cell">
                      <span class="module-ico-box">
                        <i class="fa-solid" :class="row.icon"></i>
                      </span>
                      <div>
                        <div class="module-name">{{ row.label }}</div>
                        <div class="module-sub">{{ row.subtitle }}</div>
                      </div>
                    </div>
                  </td>

                  <!-- VIEW -->
                  <td class="text-center">
                    <label
                      v-if="row.view"
                      class="matrix-check-wrap"
                      :class="{ readonly: !selectedRole.canEditPermissions }"
                      :title="row.view.description || row.view.name"
                    >
                      <input
                        type="checkbox"
                        class="matrix-cb"
                        :checked="isPermChecked(row.view.permissionId)"
                        :disabled="!selectedRole.canEditPermissions"
                        @change="togglePermission(row.view.permissionId)"
                      />
                      <span class="cb-box"><i class="fa-solid fa-check"></i></span>
                    </label>
                    <span v-else class="na-dash">—</span>
                  </td>

                  <!-- CREATE -->
                  <td class="text-center">
                    <label
                      v-if="row.create"
                      class="matrix-check-wrap"
                      :class="{ readonly: !selectedRole.canEditPermissions }"
                      :title="row.create.description || row.create.name"
                    >
                      <input
                        type="checkbox"
                        class="matrix-cb"
                        :checked="isPermChecked(row.create.permissionId)"
                        :disabled="!selectedRole.canEditPermissions"
                        @change="togglePermission(row.create.permissionId)"
                      />
                      <span class="cb-box"><i class="fa-solid fa-check"></i></span>
                    </label>
                    <span v-else class="na-dash">—</span>
                  </td>

                  <!-- UPDATE / APPROVE -->
                  <td class="text-center">
                    <label
                      v-if="row.update"
                      class="matrix-check-wrap"
                      :class="{ readonly: !selectedRole.canEditPermissions }"
                      :title="row.update.description || row.update.name"
                    >
                      <input
                        type="checkbox"
                        class="matrix-cb"
                        :checked="isPermChecked(row.update.permissionId)"
                        :disabled="!selectedRole.canEditPermissions"
                        @change="togglePermission(row.update.permissionId)"
                      />
                      <span class="cb-box"><i class="fa-solid fa-check"></i></span>
                    </label>
                    <span v-else class="na-dash">—</span>
                  </td>

                  <!-- DELETE -->
                  <td class="text-center">
                    <label
                      v-if="row.remove"
                      class="matrix-check-wrap"
                      :class="{ readonly: !selectedRole.canEditPermissions }"
                      :title="row.remove.description || row.remove.name"
                    >
                      <input
                        type="checkbox"
                        class="matrix-cb"
                        :checked="isPermChecked(row.remove.permissionId)"
                        :disabled="!selectedRole.canEditPermissions"
                        @change="togglePermission(row.remove.permissionId)"
                      />
                      <span class="cb-box"><i class="fa-solid fa-check"></i></span>
                    </label>
                    <span v-else class="na-dash">—</span>
                  </td>

                  <!-- ROW TOGGLE -->
                  <td class="text-center">
                    <button
                      v-if="selectedRole.canEditPermissions"
                      type="button"
                      class="row-toggle-pill"
                      :class="{ active: isGroupAllSelected(row.items) }"
                      @click="toggleGroupPermissions(row.items)"
                    >
                      {{ isGroupAllSelected(row.items) ? 'Bỏ hết' : 'Chọn hết' }}
                    </button>
                    <span v-else class="readonly-badge">
                      {{ selectedRole.name === 'ADMIN' ? 'Mặc định' : 'Khóa' }}
                    </span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </section>
      </div>
    </div>

    <!-- MODAL 1: CREATE STAFF / ADMIN ACCOUNT -->
    <q-dialog v-model="createDialogOpen" persistent>
      <q-card class="rbac-modal-card">
        <div class="modal-head">
          <h3 class="modal-title font-serif">Tạo Tài Khoản Quản Trị / Nhân Viên</h3>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="submitCreateAccount" class="modal-form">
          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Tên đăng nhập <span class="req">*</span></label>
              <input v-model="createForm.username" type="text" required minlength="3" class="rbac-input" placeholder="vd: staff_linh" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Họ và tên</label>
              <input v-model="createForm.fullName" type="text" class="rbac-input" placeholder="Nguyễn Mỹ Linh" />
            </div>
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Email <span class="req">*</span></label>
              <input v-model="createForm.email" type="email" required class="rbac-input" placeholder="linh@weddingstudio.vn" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Số điện thoại</label>
              <input v-model="createForm.phone" type="tel" class="rbac-input" placeholder="0901234567" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Mật khẩu khởi tạo <span class="req">*</span></label>
            <input v-model="createForm.password" type="password" required minlength="6" class="rbac-input" placeholder="Tối thiểu 6 ký tự" />
          </div>

          <div class="field-box">
            <label class="field-lbl">Gán vai trò (Role) <span class="req">*</span></label>
            <div class="role-checks-grid">
              <label v-for="r in roles" :key="r.roleId" class="role-check-box">
                <input v-model="createForm.roleIds" type="checkbox" :value="r.roleId" />
                <div>
                  <strong>{{ formatRoleLabel(r.name) }} ({{ r.name }})</strong>
                  <div class="sub-txt">{{ r.description || defaultRoleDesc(r.name) }}</div>
                </div>
              </label>
            </div>
          </div>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="createDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-rbac" :disabled="isCreating">
              {{ isCreating ? 'Đang tạo...' : 'Tạo Tài Khoản' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- MODAL 2: ASSIGN / EDIT ROLES FOR ACCOUNT -->
    <q-dialog v-model="rolesDialogOpen" persistent>
      <q-card class="rbac-modal-card narrow">
        <div class="modal-head">
          <div>
            <span class="kicker-sm">PHÂN QUYỀN TÀI KHOẢN</span>
            <h3 class="modal-title font-serif">{{ targetUser?.fullName }} (@{{ targetUser?.username }})</h3>
          </div>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="submitUpdateRoles" class="modal-form">
          <div class="role-checks-grid">
            <label v-for="r in roles" :key="r.roleId" class="role-check-box">
              <input
                v-model="editRoleIds"
                type="checkbox"
                :value="r.roleId"
                :disabled="targetUser?.isCurrentUser && r.name === 'ADMIN'"
              />
              <div>
                <strong>{{ formatRoleLabel(r.name) }} ({{ r.name }})</strong>
                <div class="sub-txt">{{ r.description || defaultRoleDesc(r.name) }}</div>
              </div>
            </label>
          </div>

          <div v-if="targetUser?.isCurrentUser" class="safety-note">
            <i class="fa-solid fa-shield-halved"></i>
            <span>Để bảo vệ hệ thống, bạn không thể tự gỡ vai trò ADMIN của chính mình.</span>
          </div>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="rolesDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-rbac" :disabled="isUpdatingRoles">
              {{ isUpdatingRoles ? 'Đang lưu...' : 'Lưu Vai Trò' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- MODAL 3: RESET PASSWORD -->
    <q-dialog v-model="resetPwdDialogOpen" persistent>
      <q-card class="rbac-modal-card narrow">
        <div class="modal-head">
          <div>
            <span class="kicker-sm">BẢO MẬT TÀI KHOẢN</span>
            <h3 class="modal-title font-serif">Đặt Lại Mật Khẩu — @{{ targetUser?.username }}</h3>
          </div>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="submitResetPassword" class="modal-form">
          <div class="field-box">
            <label class="field-lbl">Mật khẩu mới <span class="req">*</span></label>
            <input
              v-model="resetNewPassword"
              type="password"
              required
              minlength="6"
              class="rbac-input"
              placeholder="Nhập mật khẩu mới (tối thiểu 6 ký tự)"
            />
          </div>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="resetPwdDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-rbac" :disabled="isResettingPwd">
              {{ isResettingPwd ? 'Đang cập nhật...' : 'Cập Nhật Mật Khẩu' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import adminRbacService from '@/services/adminRbacService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminAccountRow, AdminPermissionItem, AdminRoleDetail } from '@/types/admin'

const $q = useQuasar()

const activeTab = ref<'users' | 'roles'>('users')

// Tab 1: Users
const isLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalItems = ref(0)
const totalPages = ref(1)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const users = ref<AdminAccountRow[]>([])

const filters = reactive({
  search: '',
  role: 'ALL',
  status: 'ALL'
})

// Tab 2: Roles & Permissions
const isRolesLoading = ref(false)
const isSavingPerms = ref(false)
const roles = ref<AdminRoleDetail[]>([])
const permissions = ref<AdminPermissionItem[]>([])
const selectedRoleId = ref<number | null>(null)
const draftPermissionIds = ref<number[]>([])

// Modals
const createDialogOpen = ref(false)
const isCreating = ref(false)
const createForm = reactive({
  username: '',
  email: '',
  password: '',
  fullName: '',
  phone: '',
  roleIds: [] as number[],
  isActive: true
})

const rolesDialogOpen = ref(false)
const isUpdatingRoles = ref(false)
const targetUser = ref<AdminAccountRow | null>(null)
const editRoleIds = ref<number[]>([])

const resetPwdDialogOpen = ref(false)
const isResettingPwd = ref(false)
const resetNewPassword = ref('')

const selectedRole = computed(() => roles.value.find((r) => r.roleId === selectedRoleId.value) || null)

const moduleOrder: Record<string, { order: number; icon: string; subtitle: string }> = {
  BOOKING: { order: 1, icon: 'fa-calendar-check', subtitle: 'Quản lý lịch đặt & giao dịch đặt cọc' },
  PORTFOLIO: { order: 2, icon: 'fa-images', subtitle: 'Quản lý album, danh mục & tải hình ảnh' },
  BANNER: { order: 3, icon: 'fa-panorama', subtitle: 'Quản lý banner & ảnh bìa trang chủ' },
  SERVICE: { order: 4, icon: 'fa-wand-magic-sparkles', subtitle: 'Quản lý dịch vụ chụp ảnh, trang điểm, váy cưới' },
  PACKAGE: { order: 5, icon: 'fa-box-open', subtitle: 'Quản lý gói cưới trọn gói & báo giá' },
  REVIEW: { order: 6, icon: 'fa-star', subtitle: 'Kiểm duyệt & quản lý đánh giá khách hàng' },
  USER: { order: 7, icon: 'fa-users-gear', subtitle: 'Quản lý tài khoản hệ thống' },
  OTHER: { order: 8, icon: 'fa-sliders', subtitle: 'Các quyền bổ sung khác' }
}

const permissionMatrixRows = computed(() => {
  const map = new Map<string, { key: string; label: string; items: AdminPermissionItem[] }>()
  for (const p of permissions.value) {
    if (!map.has(p.groupKey)) {
      map.set(p.groupKey, { key: p.groupKey, label: p.groupLabel, items: [] })
    }
    map.get(p.groupKey)!.items.push(p)
  }

  return Array.from(map.values())
    .sort((a, b) => (moduleOrder[a.key]?.order ?? 99) - (moduleOrder[b.key]?.order ?? 99))
    .map((group) => {
      const meta = moduleOrder[group.key] || { order: 99, icon: 'fa-sliders', subtitle: 'Quyền chức năng' }
      const findBySuffix = (suffixes: string[]) =>
        group.items.find((i) => suffixes.some((s) => i.name.toUpperCase().endsWith(s))) || null

      return {
        key: group.key,
        label: group.label,
        icon: meta.icon,
        subtitle: meta.subtitle,
        items: group.items,
        view: findBySuffix(['_VIEW', '_READ']),
        create: findBySuffix(['_CREATE', '_ADD']),
        update: findBySuffix(['_UPDATE', '_EDIT', '_APPROVE', '_MANAGE']),
        remove: findBySuffix(['_DELETE', '_REMOVE'])
      }
    })
})

const isAllPermissionsSelected = computed(() =>
  permissions.value.length > 0 &&
  permissions.value.every((p) => draftPermissionIds.value.includes(p.permissionId))
)

function toggleAllPermissions() {
  if (!selectedRole.value?.canEditPermissions) return
  if (isAllPermissionsSelected.value) {
    draftPermissionIds.value = []
  } else {
    draftPermissionIds.value = permissions.value.map((p) => p.permissionId)
  }
}

const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })

function formatRoleLabel(name: string) {
  const upper = name.toUpperCase()
  if (upper === 'ADMIN') return 'Quản trị viên'
  if (upper === 'STAFF') return 'Nhân viên'
  if (upper === 'CUSTOMER') return 'Khách hàng'
  return upper
}

function defaultRoleDesc(name: string) {
  const upper = name.toUpperCase()
  if (upper === 'ADMIN') return 'Toàn quyền hệ thống, xem phân tích và phân quyền tài khoản.'
  if (upper === 'STAFF') return 'Nhân viên vận hành Studio theo quyền được ADMIN cấp.'
  if (upper === 'CUSTOMER') return 'Khách hàng đặt lịch và theo dõi đơn trên trang người dùng.'
  return 'Vai trò tùy chỉnh'
}

function roleBadgeClass(name: string) {
  const upper = name.toUpperCase()
  if (upper === 'ADMIN') return 'role-admin'
  if (upper === 'STAFF') return 'role-staff'
  return 'role-customer'
}

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchUsers()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchUsers() {
  isLoading.value = true
  try {
    const res = await adminRbacService.getUsers({
      search: filters.search.trim() || undefined,
      role: filters.role,
      status: filters.status,
      sortBy: sortBy.value,
      sortDir: sortDir.value,
      page: page.value,
      pageSize: pageSize.value
    })
    if (res.success) {
      users.value = res.items
      totalItems.value = res.totalItems
      totalPages.value = res.totalPages || 1
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Không thể tải danh sách tài khoản.',
      position: 'top'
    })
  } finally {
    isLoading.value = false
  }
}

async function fetchRolesAndPermissions() {
  isRolesLoading.value = true
  try {
    const res = await adminRbacService.getRolesAndPermissions()
    if (res.success) {
      roles.value = res.roles
      permissions.value = res.permissions

      if (!selectedRoleId.value && roles.value.length > 0) {
        const staffRole = roles.value.find((r) => r.name === 'STAFF') || roles.value[0]
        if (staffRole) selectRole(staffRole)
      } else if (selectedRoleId.value) {
        const current = roles.value.find((r) => r.roleId === selectedRoleId.value)
        if (current) selectRole(current)
      }
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách vai trò & quyền.', position: 'top' })
  } finally {
    isRolesLoading.value = false
  }
}

function selectRole(role: AdminRoleDetail) {
  selectedRoleId.value = role.roleId
  draftPermissionIds.value = [...role.permissionIds]
}

function isPermChecked(permId: number) {
  if (selectedRole.value?.name === 'ADMIN') return true
  if (selectedRole.value?.name === 'CUSTOMER') return false
  return draftPermissionIds.value.includes(permId)
}

function togglePermission(permId: number) {
  if (!selectedRole.value?.canEditPermissions) return
  if (draftPermissionIds.value.includes(permId)) {
    draftPermissionIds.value = draftPermissionIds.value.filter((id) => id !== permId)
  } else {
    draftPermissionIds.value = [...draftPermissionIds.value, permId]
  }
}

function isGroupAllSelected(groupItems: AdminPermissionItem[]) {
  return groupItems.every((p) => draftPermissionIds.value.includes(p.permissionId))
}

function toggleGroupPermissions(groupItems: AdminPermissionItem[]) {
  if (!selectedRole.value?.canEditPermissions) return
  const groupIds = groupItems.map((p) => p.permissionId)
  if (isGroupAllSelected(groupItems)) {
    draftPermissionIds.value = draftPermissionIds.value.filter((id) => !groupIds.includes(id))
  } else {
    const merged = new Set([...draftPermissionIds.value, ...groupIds])
    draftPermissionIds.value = Array.from(merged)
  }
}

async function saveRolePermissions() {
  if (!selectedRole.value || !selectedRole.value.canEditPermissions) return
  isSavingPerms.value = true
  try {
    const res = await adminRbacService.updateRolePermissions(selectedRole.value.roleId, {
      description: selectedRole.value.description || undefined,
      permissionIds: draftPermissionIds.value
    })
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      await fetchRolesAndPermissions()
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Lưu quyền thất bại.', position: 'top' })
  } finally {
    isSavingPerms.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchUsers()
}

function changePage(next: number) {
  page.value = next
  void fetchUsers()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchUsers()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_TaiKhoan_PhanQuyen',
    'TaiKhoan',
    users.value.map((u) => ({
      'Họ tên': u.fullName,
      'Tên đăng nhập': u.username,
      'Email': u.email,
      'Số điện thoại': u.phone || '',
      'Vai trò': u.roleNames.join(', '),
      'Trạng thái': u.isActive ? 'Hoạt động' : 'Đã khóa',
      'Ngày tạo': formatDate(u.createdAt)
    }))
  )
}

// ==================== USER ACTIONS ====================
function openCreateDialog() {
  createForm.username = ''
  createForm.email = ''
  createForm.password = ''
  createForm.fullName = ''
  createForm.phone = ''
  const staffRole = roles.value.find((r) => r.name === 'STAFF')
  createForm.roleIds = staffRole ? [staffRole.roleId] : []
  createForm.isActive = true
  createDialogOpen.value = true
}

async function submitCreateAccount() {
  if (createForm.roleIds.length === 0) {
    $q.notify({ type: 'warning', message: 'Vui lòng chọn ít nhất một vai trò.', position: 'top' })
    return
  }

  isCreating.value = true
  try {
    const res = await adminRbacService.createAccount({
      username: createForm.username.trim(),
      email: createForm.email.trim(),
      password: createForm.password,
      fullName: createForm.fullName.trim() || undefined,
      phone: createForm.phone.trim() || undefined,
      roleIds: createForm.roleIds,
      isActive: createForm.isActive
    })
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      createDialogOpen.value = false
      await Promise.all([fetchUsers(), fetchRolesAndPermissions()])
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Tạo tài khoản thất bại.', position: 'top' })
  } finally {
    isCreating.value = false
  }
}

function openRolesDialog(user: AdminAccountRow) {
  targetUser.value = user
  editRoleIds.value = [...user.roleIds]
  rolesDialogOpen.value = true
}

async function submitUpdateRoles() {
  if (!targetUser.value) return
  if (editRoleIds.value.length === 0) {
    $q.notify({ type: 'warning', message: 'Tài khoản phải có ít nhất một vai trò.', position: 'top' })
    return
  }

  isUpdatingRoles.value = true
  try {
    const res = await adminRbacService.updateAccountRoles(targetUser.value.userId, editRoleIds.value)
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      rolesDialogOpen.value = false
      await Promise.all([fetchUsers(), fetchRolesAndPermissions()])
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Cập nhật vai trò thất bại.', position: 'top' })
  } finally {
    isUpdatingRoles.value = false
  }
}

function openResetPwdDialog(user: AdminAccountRow) {
  targetUser.value = user
  resetNewPassword.value = ''
  resetPwdDialogOpen.value = true
}

async function submitResetPassword() {
  if (!targetUser.value || resetNewPassword.value.length < 6) return
  isResettingPwd.value = true
  try {
    const res = await adminRbacService.resetAccountPassword(targetUser.value.userId, resetNewPassword.value)
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      resetPwdDialogOpen.value = false
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Đặt lại mật khẩu thất bại.', position: 'top' })
  } finally {
    isResettingPwd.value = false
  }
}

function confirmToggleStatus(user: AdminAccountRow) {
  const nextActive = !user.isActive
  $q.dialog({
    title: nextActive ? 'Mở Khóa Tài Khoản' : 'Khóa Tài Khoản',
    message: nextActive
      ? `Cho phép tài khoản @${user.username} đăng nhập lại vào hệ thống?`
      : `Khóa tài khoản @${user.username}? Người dùng này sẽ lập tức không thể đăng nhập hoặc thao tác.`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: nextActive ? 'Mở khóa' : 'Khóa tài khoản', color: nextActive ? 'positive' : 'negative' },
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminRbacService.updateAccountStatus(user.userId, nextActive)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          await fetchUsers()
        } else {
          $q.notify({ type: 'negative', message: res.message, position: 'top' })
        }
      } catch (err: unknown) {
        const e = err as { response?: { data?: { message?: string } } }
        $q.notify({ type: 'negative', message: e.response?.data?.message || 'Thao tác thất bại.', position: 'top' })
      }
    })()
  })
}

onMounted(() => {
  void Promise.all([fetchRolesAndPermissions(), fetchUsers()])
})
</script>

<style scoped lang="scss">
.admin-rbac-frame {
  width: 100%;
  height: calc(100vh - 102px);
  min-height: 480px;
  background: #ffffff;
  border: 1px solid #dfd8cd;
  border-radius: 14px;
  padding: 16px 18px 12px;
  box-shadow: 0 4px 20px rgba(24, 35, 34, 0.045);
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.rbac-tabs-bar {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  flex-wrap: wrap;
  padding-bottom: 12px;
  margin-bottom: 12px;
  border-bottom: 1px solid #efeae2;
}

.rbac-tabs {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.rbac-tab-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 8px 16px;
  border: 1px solid #e0e3e8;
  border-radius: 8px;
  background: #ffffff;
  color: #4b5563;
  font-size: 0.84rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;

  &:hover {
    border-color: #9b1d20;
    color: #9b1d20;
  }

  &.active {
    background: #fdf3f3;
    border-color: #9b1d20;
    color: #9b1d20;
    font-weight: 600;
  }
}

.btn-primary-rbac {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 8px 16px;
  background: #9b1d20;
  color: #ffffff;
  border: 1px solid #9b1d20;
  border-radius: 8px;
  font-size: 0.83rem;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.2s ease;

  &:hover:not(:disabled) {
    background: #7a1417;
  }

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
}

// Users Table Helpers
.user-name-row {
  display: flex;
  align-items: center;
  gap: 8px;
}

.bold-txt {
  font-weight: 600;
  color: #1c1b18;
}

.contact-txt {
  font-size: 0.84rem;
  color: #242421;
}

.sub-txt {
  font-size: 0.76rem;
  color: #7c766b;
}

.self-tag {
  padding: 1px 7px;
  border-radius: 99px;
  background: #fdf3e7;
  border: 1px solid #ebd0ac;
  color: #9a5b13;
  font-size: 0.68rem;
  font-weight: 600;
}

.roles-wrap {
  display: flex;
  flex-wrap: wrap;
  gap: 5px;
}

.role-badge {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.73rem;
  font-weight: 600;

  &.role-admin {
    background: #fdf3f3;
    border: 1px solid #e5b4b5;
    color: #9b1d20;
  }

  &.role-staff {
    background: #eaf4ee;
    border: 1px solid #bddac8;
    color: #1d4b46;
  }

  &.role-customer {
    background: #f3f4f6;
    border: 1px solid #e5e7eb;
    color: #4b5563;
  }
}

.status-pill {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.74rem;
  font-weight: 600;

  &.active {
    background: #eaf4ee;
    color: #1d4b46;
  }

  &.locked {
    background: #fdf3f3;
    color: #9b1d20;
  }
}

.act-group {
  display: inline-flex;
  gap: 6px;
}

.btn-act {
  padding: 5px 10px;
  border: 1px solid #d1d5db;
  background: #ffffff;
  color: #374151;
  border-radius: 6px;
  font-size: 0.76rem;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  gap: 5px;

  &:hover:not(:disabled) {
    border-color: #9b1d20;
    color: #9b1d20;
  }

  &:disabled {
    opacity: 0.35;
    cursor: not-allowed;
  }

  &.primary {
    border-color: #9b1d20;
    color: #9b1d20;
    font-weight: 600;

    &:hover:not(:disabled) {
      background: #9b1d20;
      color: #ffffff;
    }
  }

  &.danger:hover:not(:disabled) {
    background: #fdf3f3;
    border-color: #dc2626;
    color: #dc2626;
  }

  &.success:hover:not(:disabled) {
    background: #eaf4ee;
    border-color: #1d4b46;
    color: #1d4b46;
  }
}

// Tab 2: Roles & Permissions Matrix
.roles-matrix-shell {
  flex: 1;
  min-height: 0;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.roles-split {
  flex: 1;
  min-height: 0;
  display: grid;
  grid-template-columns: 300px minmax(0, 1fr);
  gap: 18px;
  overflow: hidden;

  @media (max-width: 900px) {
    grid-template-columns: 1fr;
    overflow-y: auto;
  }
}

.roles-list-col {
  display: flex;
  flex-direction: column;
  gap: 10px;
  overflow-y: auto;
  padding-right: 4px;

  .col-heading {
    font-size: 0.72rem;
    font-weight: 700;
    letter-spacing: 0.12em;
    text-transform: uppercase;
    color: #7c766b;
    padding-bottom: 4px;
  }
}

.role-selector-card {
  width: 100%;
  text-align: left;
  padding: 14px;
  background: #ffffff;
  border: 1px solid #e6dfd4;
  border-radius: 10px;
  cursor: pointer;
  transition: all 0.2s ease;

  &:hover {
    border-color: #c5bdb0;
  }

  &.active {
    border-color: #9b1d20;
    background: #fdf9f9;
    box-shadow: 0 0 0 2px rgba(155, 29, 32, 0.08);
  }

  .role-card-top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-bottom: 8px;

    .role-count {
      font-size: 0.75rem;
      color: #7c766b;
      font-weight: 500;
    }
  }

  .role-desc {
    margin: 0 0 8px;
    font-size: 0.8rem;
    line-height: 1.45;
    color: #4b5563;
  }

  .role-perm-meta {
    font-size: 0.74rem;
    font-weight: 600;
    color: #9b1d20;
  }
}

.perms-matrix-col {
  display: flex;
  flex-direction: column;
  min-height: 0;
  border: 1px solid #e6dfd4;
  border-radius: 12px;
  background: #ffffff;
  overflow: hidden;

  .matrix-header {
    flex-shrink: 0;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 16px;
    flex-wrap: wrap;
    padding: 14px 18px;
    border-bottom: 1px solid #efeae2;
    background: #fcfbfa;

    .matrix-head-text {
      display: flex;
      flex-direction: column;
      gap: 4px;
    }

    .matrix-title-row {
      display: flex;
      align-items: center;
      gap: 10px;
      flex-wrap: wrap;
    }

    .matrix-title {
      margin: 0;
      font-size: 1.32rem;
      font-weight: 600;
      color: #1c1b18;
    }

    .perm-counter-pill {
      padding: 2px 10px;
      border-radius: 99px;
      background: #fdf3f3;
      border: 1px solid #e5b4b5;
      color: #9b1d20;
      font-size: 0.74rem;
      font-weight: 600;
    }

    .matrix-sub {
      margin: 0;
      font-size: 0.81rem;
      color: #6b7280;
    }

    .matrix-head-actions {
      display: flex;
      align-items: center;
      gap: 8px;
      flex-shrink: 0;
    }
  }
}

.btn-outline-rbac {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 8px 14px;
  background: #ffffff;
  color: #45433d;
  border: 1px solid #d8d1c5;
  border-radius: 8px;
  font-size: 0.82rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s ease;

  &:hover {
    border-color: #9b1d20;
    color: #9b1d20;
    background: #fdf3f3;
  }
}

.matrix-table-wrap {
  flex: 1;
  min-height: 0;
  overflow: auto;
  padding: 14px 16px;
}

.matrix-table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  font-size: 0.85rem;

  thead {
    position: sticky;
    top: 0;
    z-index: 2;
  }

  thead th {
    background: #9b1d20;
    color: #ffffff;
    font-size: 0.73rem;
    font-weight: 600;
    text-transform: uppercase;
    letter-spacing: 0.5px;
    padding: 12px 14px;
    text-align: left;
    white-space: nowrap;
    border-top: 1px solid #84171a;
    border-bottom: 1px solid #84171a;
    border-right: 1px solid rgba(255, 255, 255, 0.24);

    &:first-child {
      border-left: 1px solid #84171a;
      border-top-left-radius: 10px;
    }

    &:last-child {
      border-right: 1px solid #84171a;
      border-top-right-radius: 10px;
    }

    &.text-center {
      text-align: center;
    }
  }

  tbody td {
    padding: 11px 14px;
    border-right: 1px solid #e6dfd4;
    border-bottom: 1px solid #e6dfd4;
    background: #ffffff;
    vertical-align: middle;

    &:first-child {
      border-left: 1px solid #e6dfd4;
    }

    &.text-center {
      text-align: center;
    }
  }

  tbody tr {
    transition: background-color 0.15s ease;

    &:hover td {
      background-color: #faf7f2;
    }

    &:last-child td:first-child {
      border-bottom-left-radius: 10px;
    }

    &:last-child td:last-child {
      border-bottom-right-radius: 10px;
    }
  }
}

.module-cell {
  display: flex;
  align-items: center;
  gap: 11px;

  .module-ico-box {
    width: 34px;
    height: 34px;
    border-radius: 8px;
    background: #fdf3f3;
    border: 1px solid #eed6d7;
    color: #9b1d20;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-size: 0.86rem;
    flex-shrink: 0;
  }

  .module-name {
    font-weight: 600;
    color: #1c1b18;
    font-size: 0.86rem;
    line-height: 1.25;
  }

  .module-sub {
    font-size: 0.74rem;
    color: #7c766b;
    margin-top: 2px;
  }
}

.matrix-check-wrap {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;

  &.readonly {
    cursor: default;
    opacity: 0.75;
  }

  .matrix-cb {
    position: absolute;
    opacity: 0;
    width: 0;
    height: 0;
  }

  .cb-box {
    width: 22px;
    height: 22px;
    border-radius: 6px;
    border: 1.5px solid #cfc6b9;
    background: #ffffff;
    color: transparent;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-size: 0.72rem;
    transition: all 0.16s ease;
  }

  &:hover:not(.readonly) .cb-box {
    border-color: #9b1d20;
  }

  .matrix-cb:checked + .cb-box {
    background: #9b1d20;
    border-color: #9b1d20;
    color: #ffffff;
    box-shadow: 0 2px 6px rgba(155, 29, 32, 0.25);
  }
}

.na-dash {
  color: #c5bdb0;
  font-weight: 500;
}

.row-toggle-pill {
  padding: 4px 11px;
  border-radius: 99px;
  border: 1px solid #dfd8cd;
  background: #ffffff;
  color: #565249;
  font-size: 0.74rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.15s ease;

  &:hover {
    border-color: #9b1d20;
    color: #9b1d20;
  }

  &.active {
    background: #fdf3f3;
    border-color: #e5b4b5;
    color: #9b1d20;
  }
}

.readonly-badge {
  font-size: 0.73rem;
  color: #8c8880;
  font-weight: 500;
}

.panel-state {
  padding: 48px 20px;
  text-align: center;
  color: #6b7280;
}

// Modals
.rbac-modal-card {
  width: 620px;
  max-width: 95vw;
  background: #ffffff;
  border-radius: 12px;
  padding: 22px 24px;

  &.narrow {
    width: 480px;
  }

  .modal-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding-bottom: 14px;
    margin-bottom: 18px;
    border-bottom: 1px solid #efeae2;

    .kicker-sm {
      display: block;
      font-size: 0.68rem;
      letter-spacing: 0.14em;
      color: #9b1d20;
      font-weight: 600;
    }

    .modal-title {
      margin: 0;
      font-size: 1.4rem;
      font-weight: 600;
      color: #1c1b18;
    }
  }
}

.modal-form {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.form-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 14px;

  @media (max-width: 560px) {
    grid-template-columns: 1fr;
  }
}

.field-box {
  display: flex;
  flex-direction: column;
  gap: 6px;

  .field-lbl {
    font-size: 0.8rem;
    font-weight: 600;
    color: #374151;

    .req {
      color: #9b1d20;
    }
  }
}

.rbac-input {
  width: 100%;
  padding: 9px 12px;
  border: 1px solid #dfd9cf;
  border-radius: 8px;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  color: #1c1b18;
  background: #ffffff;

  &:focus {
    outline: none;
    border-color: #9b1d20;
    box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.08);
  }
}

.role-checks-grid {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.role-check-box {
  display: flex;
  align-items: flex-start;
  gap: 10px;
  padding: 10px 12px;
  border: 1px solid #e6dfd4;
  border-radius: 8px;
  cursor: pointer;

  input {
    margin-top: 3px;
    accent-color: #9b1d20;
  }

  strong {
    font-size: 0.84rem;
    color: #1c1b18;
  }
}

.safety-note {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 10px 12px;
  border-radius: 8px;
  background: #fdf3e7;
  border: 1px solid #ebd0ac;
  color: #9a5b13;
  font-size: 0.8rem;
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  padding-top: 12px;
  border-top: 1px solid #efeae2;

  .btn-cancel {
    padding: 8px 16px;
    border: 1px solid #d1d5db;
    background: #ffffff;
    border-radius: 8px;
    color: #4b5563;
    font-size: 0.83rem;
    cursor: pointer;
  }
}
</style>
