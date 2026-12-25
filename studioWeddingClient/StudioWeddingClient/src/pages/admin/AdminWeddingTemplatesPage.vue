<template>
  <div class="admin-tpl-page">
    <AdminDataTableShell
      v-model:search="search"
      :search-placeholder="activeTab === 'templates' ? 'Tìm tên mẫu, templateKey hoặc danh mục...' : 'Tìm tên cặp đôi, slug hoặc email chủ sở hữu...'"
      :is-loading="isLoading"
      :is-empty="activeTab === 'templates' ? templates.length === 0 : coupleWeddings.length === 0"
      loading-text="Đang tải dữ liệu mẫu thiệp cưới..."
      :empty-text="activeTab === 'templates' ? 'Chưa có mẫu thiệp cưới nào.' : 'Chưa có cặp đôi nào tạo trang cưới.'"
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="loadData"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #header>
        <div class="cms-top-bar">
          <div class="tab-pills">
            <button
              type="button"
              class="cms-tab-btn"
              :class="{ active: activeTab === 'templates' }"
              @click="switchTab('templates')"
            >
              <i class="fa-regular fa-newspaper"></i>
              <span>Kho Mẫu Thiệp ({{ templateCount }})</span>
            </button>
            <button
              type="button"
              class="cms-tab-btn"
              :class="{ active: activeTab === 'weddings' }"
              @click="switchTab('weddings')"
            >
              <i class="fa-regular fa-heart"></i>
              <span>Trang Cưới Cặp Đôi ({{ weddingCount }})</span>
            </button>
          </div>

          <button
            v-if="activeTab === 'templates'"
            type="button"
            class="btn-primary-cms"
            @click="openDialog(null)"
          >
            <i class="fa-solid fa-plus"></i>
            <span>Thêm Mẫu Thiệp</span>
          </button>
        </div>
      </template>

      <template #filters>
        <select v-model="statusFilter" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <template v-if="activeTab === 'templates'">
            <option value="ACTIVE">Đang hiển thị</option>
            <option value="INACTIVE">Đang ẩn</option>
          </template>
          <template v-else>
            <option value="PUBLISHED">Đã xuất bản</option>
            <option value="DRAFT">Bản nháp</option>
            <option value="ARCHIVED">Lưu trữ</option>
          </template>
        </select>
      </template>

      <!-- TAB 1: TEMPLATES CATALOG -->
      <table v-if="activeTab === 'templates'" class="vp-table">
        <thead>
          <tr>
            <th style="width: 78px">Ảnh Mẫu</th>
            <th>Tên Mẫu &amp; Key</th>
            <th>Danh Mục</th>
            <th class="text-right">Giá Lẻ</th>
            <th class="text-center">Đang Dùng</th>
            <th class="text-center">Trạng Thái</th>
            <th class="text-center">Thứ Tự</th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="t in templates" :key="t.templateId">
            <td>
              <div class="thumb-cell">
                <img v-if="t.previewImageUrl" :src="resolveMediaUrl(t.previewImageUrl)" :alt="t.name" class="row-thumb" />
                <span v-else class="thumb-empty"><i class="fa-regular fa-image"></i></span>
              </div>
            </td>
            <td>
              <div class="bold-txt">{{ t.name }}</div>
              <div class="sub-txt">key: {{ t.templateKey }}</div>
            </td>
            <td>{{ t.category }}</td>
            <td class="text-right price-col">
              {{ t.price <= 0 ? 'Miễn phí' : formatCurrency(t.price) }}
              <div v-if="t.isFreeWithVip && t.price > 0" class="sub-txt">Miễn phí gói VIP</div>
            </td>
            <td class="text-center">{{ t.usageCount }} cặp đôi</td>
            <td class="text-center">
              <span class="status-pill" :class="t.isActive ? 'active' : 'hidden'">
                {{ t.isActive ? 'Hiển thị' : 'Đang ẩn' }}
              </span>
            </td>
            <td class="text-center">{{ t.displayOrder }}</td>
            <td class="text-center">
              <div class="act-group">
                <button type="button" class="btn-act" @click="openDialog(t)">
                  <i class="fa-regular fa-pen-to-square"></i> Sửa
                </button>
                <button type="button" class="btn-act danger" @click="confirmDelete(t)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>

      <!-- TAB 2: COUPLE WEDDINGS -->
      <table v-else class="vp-table">
        <thead>
          <tr>
            <th>Cặp Đôi &amp; Đường Dẫn</th>
            <th>Mẫu Giao Diện</th>
            <th>Chủ Sở Hữu</th>
            <th class="text-center">Ngày Cưới</th>
            <th class="text-center">Lượt Xem / RSVP / Chúc</th>
            <th class="text-center">Trạng Thái</th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="w in coupleWeddings" :key="w.weddingId">
            <td>
              <div class="bold-txt">{{ w.groomName }} &amp; {{ w.brideName }}</div>
              <div class="sub-txt">/thiep-cuoi/{{ w.slug }}</div>
            </td>
            <td>
              <div>{{ w.templateName }}</div>
              <div class="sub-txt">{{ w.templateKey }}</div>
            </td>
            <td>
              <div>{{ w.ownerName }}</div>
              <div class="sub-txt">{{ w.ownerEmail }}</div>
            </td>
            <td class="text-center">{{ w.eventDate || 'Chưa chốt' }}</td>
            <td class="text-center">
              {{ w.viewCount }} xem · {{ w.rsvpCount }} RSVP · {{ w.wishCount }} chúc
            </td>
            <td class="text-center">
              <span class="status-pill" :class="w.status === 'PUBLISHED' ? 'active' : 'hidden'">
                {{ w.status === 'PUBLISHED' ? 'Công khai' : w.status === 'DRAFT' ? 'Bản nháp' : 'Lưu trữ' }}
              </span>
            </td>
            <td class="text-center">
              <div class="act-group">
                <a
                  v-if="w.status === 'PUBLISHED'"
                  :href="buildPublicInvitationUrl(w.slug)"
                  target="_blank"
                  rel="noopener noreferrer"
                  class="btn-act"
                  title="Mở trang thiệp công khai"
                >
                  <i class="fa-solid fa-arrow-up-right-from-square"></i>
                </a>
                <button
                  type="button"
                  class="btn-act"
                  @click="toggleCoupleWeddingStatus(w)"
                >
                  {{ w.status === 'PUBLISHED' ? 'Ẩn' : 'Công khai' }}
                </button>
                <button
                  type="button"
                  class="btn-act danger"
                  title="Xóa trang cưới"
                  @click="confirmDeleteCoupleWedding(w)"
                >
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- Create / Edit Template Dialog -->
    <q-dialog v-model="dialogOpen">
      <div class="cms-dialog">
        <div class="dialog-head">
          <h3 class="font-serif">{{ editingId ? 'Chỉnh sửa Mẫu Thiệp Cưới' : 'Thêm Mẫu Thiệp Cưới Mới' }}</h3>
          <button type="button" class="dialog-close" @click="dialogOpen = false">
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>

        <div class="dialog-body">
          <div class="form-grid-2">
            <label class="field-box">
              <span>Tên mẫu thiệp *</span>
              <input v-model="form.name" type="text" placeholder="Sài Gòn Thập Niên 90" />
            </label>
            <label class="field-box">
              <span>Template Key (saigon-90s / hk-cinema / classic-red) *</span>
              <input v-model="form.templateKey" type="text" placeholder="saigon-90s" />
            </label>
          </div>

          <div class="form-grid-3">
            <label class="field-box">
              <span>Danh mục phong cách</span>
              <input v-model="form.category" type="text" placeholder="Vintage Sài Gòn" />
            </label>
            <label class="field-box">
              <span>Giá lẻ (VND)</span>
              <input v-model.number="form.price" type="number" min="0" step="50000" />
            </label>
            <label class="field-box">
              <span>Thứ tự hiển thị</span>
              <input v-model.number="form.displayOrder" type="number" min="0" />
            </label>
          </div>

          <label class="field-box">
            <span>Mô tả ngắn</span>
            <textarea v-model="form.description" rows="2"></textarea>
          </label>

          <div class="field-box">
            <span>Ảnh đại diện mẫu (Preview)</span>
            <AdminImageUploader v-model="form.previewImageUrl" folder="general" />
          </div>

          <div class="check-row">
            <label><input v-model="form.isFreeWithVip" type="checkbox" /> Tặng miễn phí cho gói VIP</label>
            <label><input v-model="form.isFeatured" type="checkbox" /> Nổi bật</label>
            <label><input v-model="form.isActive" type="checkbox" /> Đang hiển thị</label>
          </div>
        </div>

        <div class="dialog-foot">
          <button type="button" class="btn-cancel" @click="dialogOpen = false">Hủy</button>
          <button type="button" class="btn-primary-cms" :disabled="isSaving" @click="handleSave">
            {{ isSaving ? 'Đang lưu...' : 'Lưu mẫu thiệp' }}
          </button>
        </div>
      </div>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useQuasar } from 'quasar'
import * as XLSX from 'xlsx'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import AdminImageUploader from '@/components/admin/AdminImageUploader.vue'
import {
  createAdminWeddingTemplate,
  deleteAdminCoupleWedding,
  deleteAdminWeddingTemplate,
  getAdminCoupleWeddings,
  getAdminWeddingTemplates,
  updateAdminCoupleWeddingStatus,
  updateAdminWeddingTemplate
} from '@/services/weddingTemplateService'
import {
  resolveMediaUrl,
  type AdminCoupleWeddingRow,
  type AdminWeddingTemplateRow
} from '@/types/weddingTemplate'

const router = useRouter()
const $q = useQuasar()

function buildPublicInvitationUrl(slug: string): string {
  if (!slug) return ''
  const resolved = router.resolve(`/thiep-cuoi/${encodeURIComponent(slug)}`).href
  return new URL(resolved, window.location.origin).href
}

const activeTab = ref<'templates' | 'weddings'>('templates')
const search = ref('')
const statusFilter = ref('ALL')
const page = ref(1)
const pageSize = ref(10)
const totalItems = ref(0)
const totalPages = ref(1)
const isLoading = ref(false)

const templates = ref<AdminWeddingTemplateRow[]>([])
const coupleWeddings = ref<AdminCoupleWeddingRow[]>([])
const templateCount = ref(0)
const weddingCount = ref(0)

const dialogOpen = ref(false)
const editingId = ref<number | null>(null)
const isSaving = ref(false)

const form = ref({
  name: '',
  templateKey: 'saigon-90s',
  category: 'Vintage Sài Gòn',
  description: '',
  previewImageUrl: '',
  price: 0,
  isFreeWithVip: true,
  isFeatured: true,
  isActive: true,
  displayOrder: 1,
  defaultConfigJson: '{}'
})

function formatCurrency(val: number): string {
  return `${new Intl.NumberFormat('vi-VN').format(val)} đ`
}

async function loadData() {
  isLoading.value = true
  try {
    if (activeTab.value === 'templates') {
      const res = await getAdminWeddingTemplates({
        search: search.value || undefined,
        status: statusFilter.value,
        page: page.value,
        pageSize: pageSize.value
      })
      templates.value = res.items || []
      totalItems.value = res.totalItems
      totalPages.value = Math.max(1, res.totalPages)
      templateCount.value = res.totalItems
    } else {
      const res = await getAdminCoupleWeddings({
        search: search.value || undefined,
        status: statusFilter.value,
        page: page.value,
        pageSize: pageSize.value
      })
      coupleWeddings.value = res.items || []
      totalItems.value = res.totalItems
      totalPages.value = Math.max(1, res.totalPages)
      weddingCount.value = res.totalItems
    }
  } finally {
    isLoading.value = false
  }
}

function switchTab(tab: 'templates' | 'weddings') {
  activeTab.value = tab
  statusFilter.value = 'ALL'
  search.value = ''
  page.value = 1
  void loadData()
}

function applyFilters() {
  page.value = 1
  void loadData()
}

function changePage(nextPage: number) {
  page.value = nextPage
  void loadData()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void loadData()
}

function openDialog(row: AdminWeddingTemplateRow | null) {
  if (row) {
    editingId.value = row.templateId
    form.value = {
      name: row.name,
      templateKey: row.templateKey,
      category: row.category,
      description: row.description || '',
      previewImageUrl: row.previewImageUrl || '',
      price: row.price,
      isFreeWithVip: row.isFreeWithVip,
      isFeatured: row.isFeatured,
      isActive: row.isActive,
      displayOrder: row.displayOrder,
      defaultConfigJson: row.defaultConfigJson || '{}'
    }
  } else {
    editingId.value = null
    form.value = {
      name: '',
      templateKey: '',
      category: 'Vintage Sài Gòn',
      description: '',
      previewImageUrl: '',
      price: 490000,
      isFreeWithVip: true,
      isFeatured: false,
      isActive: true,
      displayOrder: templates.value.length + 1,
      defaultConfigJson: '{}'
    }
  }
  dialogOpen.value = true
}

async function handleSave() {
  if (!form.value.name.trim() || !form.value.templateKey.trim()) {
    $q.notify({ type: 'warning', message: 'Vui lòng nhập Tên mẫu và Template Key.' })
    return
  }

  isSaving.value = true
  try {
    if (editingId.value) {
      await updateAdminWeddingTemplate(editingId.value, form.value)
      $q.notify({ type: 'positive', message: 'Đã cập nhật mẫu thiệp cưới.' })
    } else {
      await createAdminWeddingTemplate(form.value)
      $q.notify({ type: 'positive', message: 'Đã tạo mẫu thiệp cưới mới.' })
    }
    dialogOpen.value = false
    await loadData()
  } catch (err: unknown) {
    const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
    $q.notify({ type: 'negative', message: msg || 'Không thể lưu mẫu thiệp cưới.' })
  } finally {
    isSaving.value = false
  }
}

function confirmDelete(row: AdminWeddingTemplateRow) {
  $q.dialog({
    title: 'Xóa mẫu thiệp cưới',
    message: `Bạn có chắc muốn xóa mẫu "${row.name}" không?`,
    cancel: true,
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        await deleteAdminWeddingTemplate(row.templateId)
        $q.notify({ type: 'positive', message: 'Đã xóa mẫu thiệp cưới.' })
        await loadData()
      } catch (err: unknown) {
        const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
        $q.notify({ type: 'negative', message: msg || 'Không thể xóa mẫu thiệp cưới.' })
      }
    })()
  })
}

async function toggleCoupleWeddingStatus(row: AdminCoupleWeddingRow) {
  const nextStatus = row.status === 'PUBLISHED' ? 'DRAFT' : 'PUBLISHED'
  try {
    await updateAdminCoupleWeddingStatus(row.weddingId, nextStatus)
    $q.notify({
      type: 'positive',
      message: nextStatus === 'PUBLISHED' ? 'Đã công khai trang cưới.' : 'Đã chuyển trang cưới về bản nháp.'
    })
    await loadData()
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể cập nhật trạng thái trang cưới.' })
  }
}

function confirmDeleteCoupleWedding(row: AdminCoupleWeddingRow) {
  $q.dialog({
    title: 'Xóa trang cưới cặp đôi',
    message: `Bạn có chắc muốn xóa trang cưới "${row.groomName} & ${row.brideName}" (/thiep-cuoi/${row.slug}) không?`,
    cancel: true,
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        await deleteAdminCoupleWedding(row.weddingId)
        $q.notify({ type: 'positive', message: 'Đã xóa trang cưới cặp đôi.' })
        await loadData()
      } catch {
        $q.notify({ type: 'negative', message: 'Không thể xóa trang cưới cặp đôi.' })
      }
    })()
  })
}

function handleExportExcel() {
  const rows =
    activeTab.value === 'templates'
      ? templates.value.map((t) => ({
          ID: t.templateId,
          'Tên mẫu': t.name,
          'Template Key': t.templateKey,
          'Danh mục': t.category,
          'Giá lẻ': t.price,
          'Số cặp đôi dùng': t.usageCount,
          'Trạng thái': t.isActive ? 'Hiển thị' : 'Đang ẩn'
        }))
      : coupleWeddings.value.map((w) => ({
          ID: w.weddingId,
          'Cặp đôi': `${w.groomName} & ${w.brideName}`,
          Slug: w.slug,
          'Mẫu': w.templateName,
          'Chủ sở hữu': w.ownerEmail,
          'Ngày cưới': w.eventDate || '',
          'Lượt xem': w.viewCount,
          RSVP: w.rsvpCount,
          'Lời chúc': w.wishCount,
          'Trạng thái': w.status
        }))

  const ws = XLSX.utils.json_to_sheet(rows)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, activeTab.value === 'templates' ? 'MauThiep' : 'TrangCuoiCapDoi')
  XLSX.writeFile(wb, `hy-su-${activeTab.value}.xlsx`)
}

onMounted(async () => {
  await loadData()
  const weddingsRes = await getAdminCoupleWeddings({ page: 1, pageSize: 1 })
  weddingCount.value = weddingsRes.totalItems
})
</script>

<style lang="scss" scoped>
.admin-tpl-page {
  height: 100%;
}

.cms-top-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  flex-wrap: wrap;
}

.tab-pills {
  display: flex;
  gap: 8px;
}

.cms-tab-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 8px 14px;
  background-color: #FFFFFF;
  color: #4B5563;
  border: 1px solid #E5E7EB;
  border-radius: 6px;
  font-size: 0.84rem;
  font-weight: 500;
  cursor: pointer;

  &.active {
    border-color: #9B1D20;
    color: #9B1D20;
    background-color: #FDF7F7;
  }
}

.btn-primary-cms {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 8px 15px;
  background-color: #9B1D20;
  color: #FFFFFF;
  border: 1px solid #9B1D20;
  border-radius: 6px;
  font-size: 0.84rem;
  font-weight: 500;
  cursor: pointer;

  &:hover:not(:disabled) {
    background-color: #7A1417;
  }
}

.thumb-cell {
  width: 56px;
  height: 40px;
  border-radius: 4px;
  overflow: hidden;
  border: 1px solid #E5E7EB;
  display: flex;
  align-items: center;
  justify-content: center;
}

.row-thumb {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.thumb-empty {
  color: #9CA3AF;
}

.bold-txt {
  font-weight: 600;
  color: #1F2937;
}

.sub-txt {
  font-size: 0.76rem;
  color: #6B7280;
}

.price-col {
  font-weight: 600;
  color: #9B1D20;
}

.status-pill {
  padding: 3px 9px;
  border-radius: 999px;
  font-size: 0.75rem;
  font-weight: 600;

  &.active {
    background-color: #ECFDF5;
    color: #065F46;
  }

  &.hidden {
    background-color: #F3F4F6;
    color: #4B5563;
  }
}

.act-group {
  display: inline-flex;
  gap: 6px;
}

.btn-act {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 5px 10px;
  background-color: #FFFFFF;
  color: #374151;
  border: 1px solid #D1D5DB;
  border-radius: 5px;
  font-size: 0.78rem;
  cursor: pointer;
  text-decoration: none;

  &:hover {
    border-color: #9B1D20;
    color: #9B1D20;
  }

  &.danger:hover {
    background-color: #FEF2F2;
    border-color: #DC2626;
    color: #DC2626;
  }
}

.cms-dialog {
  width: min(640px, 95vw);
  background-color: #FFFFFF;
  border-radius: 8px;
  overflow: hidden;
  border: 1px solid #E5E7EB;
}

.dialog-head {
  padding: 14px 18px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  border-bottom: 1px solid #E5E7EB;

  h3 {
    margin: 0;
    font-size: 1.35rem;
  }
}

.dialog-close {
  background: none;
  border: none;
  font-size: 1rem;
  color: #6B7280;
  cursor: pointer;
}

.dialog-body {
  padding: 18px;
  display: flex;
  flex-direction: column;
  gap: 12px;
  max-height: 70vh;
  overflow-y: auto;
}

.form-grid-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}

.form-grid-3 {
  display: grid;
  grid-template-columns: 1.2fr 1fr 0.8fr;
  gap: 12px;
}

.field-box {
  display: flex;
  flex-direction: column;
  gap: 5px;

  span {
    font-size: 0.79rem;
    font-weight: 500;
    color: #4B5563;
  }

  input,
  textarea {
    padding: 8px 10px;
    border: 1px solid #D1D5DB;
    border-radius: 5px;
    font-size: 0.86rem;
    outline: none;

    &:focus {
      border-color: #9B1D20;
    }
  }
}

.check-row {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;
  font-size: 0.85rem;

  label {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    cursor: pointer;
  }
}

.dialog-foot {
  padding: 12px 18px;
  border-top: 1px solid #E5E7EB;
  display: flex;
  justify-content: flex-end;
  gap: 8px;
}

.btn-cancel {
  padding: 8px 14px;
  background-color: #FFFFFF;
  border: 1px solid #D1D5DB;
  border-radius: 6px;
  font-size: 0.84rem;
  cursor: pointer;
}
</style>
