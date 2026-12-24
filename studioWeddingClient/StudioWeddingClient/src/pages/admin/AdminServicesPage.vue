<template>
  <div class="admin-cms-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm tên dịch vụ hoặc slug..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh sách dịch vụ..."
      empty-text="Chưa có dịch vụ nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchServices"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #header>
        <div class="cms-top-bar">
          <div>
            <h2 class="cms-heading font-serif">Danh Mục Dịch Vụ Cưới</h2>
            <p class="cms-sub">Thêm mới, cập nhật giá, hình ảnh đại diện và trạng thái hiển thị của các dịch vụ lẻ.</p>
          </div>
          <button type="button" class="btn-primary-cms" @click="openDialog(null)">
            <i class="fa-solid fa-plus"></i>
            <span>Thêm Dịch Vụ</span>
          </button>
        </div>
      </template>

      <template #filters>
        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="ACTIVE">Đang hiển thị</option>
          <option value="HIDDEN">Đang ẩn</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th style="width: 78px">Ảnh</th>
            <th class="sortable" @click="toggleSort('name')">
              Tên Dịch Vụ <i class="fa-solid sort-ico" :class="sortIcon('name')"></i>
            </th>
            <th class="sortable" @click="toggleSort('price')">
              Giá Niêm Yết <i class="fa-solid sort-ico" :class="sortIcon('price')"></i>
            </th>
            <th class="sortable text-center" @click="toggleSort('durationMinutes')">
              Thời Lượng <i class="fa-solid sort-ico" :class="sortIcon('durationMinutes')"></i>
            </th>
            <th class="text-center">Trạng Thái</th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="s in items" :key="s.serviceId">
            <td>
              <div class="thumb-cell">
                <img v-if="s.imageUrl" :src="s.imageUrl" :alt="s.name" class="row-thumb" />
                <span v-else class="thumb-empty"><i class="fa-regular fa-image"></i></span>
              </div>
            </td>
            <td>
              <div class="bold-txt">{{ s.name }}</div>
              <div class="sub-txt">/{{ s.slug }}</div>
            </td>
            <td class="price-col">{{ formatCurrency(s.price) }}</td>
            <td class="text-center sub-txt">{{ s.durationMinutes ? `${s.durationMinutes} phút` : '—' }}</td>
            <td class="text-center">
              <span class="status-pill" :class="s.isActive ? 'active' : 'hidden'">
                {{ s.isActive ? 'Hiển thị' : 'Đang ẩn' }}
              </span>
            </td>
            <td class="text-center">
              <div class="act-group">
                <button type="button" class="btn-act" @click="openDialog(s)">
                  <i class="fa-regular fa-pen-to-square"></i> Sửa
                </button>
                <button type="button" class="btn-act danger" @click="confirmDelete(s)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- CREATE / EDIT SERVICE MODAL -->
    <q-dialog v-model="dialogOpen" persistent>
      <q-card class="cms-modal-card">
        <div class="modal-head">
          <h3 class="modal-title font-serif">{{ editingId ? 'Chỉnh Sửa Dịch Vụ' : 'Thêm Dịch Vụ Mới' }}</h3>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="saveService" class="modal-form">
          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Tên dịch vụ <span class="req">*</span></label>
              <input v-model="form.name" type="text" required class="cms-input" placeholder="Ví dụ: Trang điểm cô dâu cổ điển" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Slug (tự tạo nếu để trống)</label>
              <input v-model="form.slug" type="text" class="cms-input" placeholder="trang-diem-co-dau-co-dien" />
            </div>
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Giá niêm yết (VNĐ) <span class="req">*</span></label>
              <input v-model.number="form.price" type="number" min="0" step="50000" required class="cms-input" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Thời lượng dự kiến (phút)</label>
              <input v-model.number="form.durationMinutes" type="number" min="0" class="cms-input" placeholder="180" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Ảnh đại diện dịch vụ</label>
            <AdminImageUploader v-model="form.imageUrl" folder="services" />
          </div>

          <div class="field-box">
            <label class="field-lbl">Mô tả chi tiết</label>
            <textarea v-model="form.description" rows="3" class="cms-input" placeholder="Mô tả quyền lợi, phong cách thực hiện..."></textarea>
          </div>

          <label class="check-item">
            <input v-model="form.isActive" type="checkbox" />
            <span>Hiển thị dịch vụ trên website</span>
          </label>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="dialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSaving">
              {{ isSaving ? 'Đang lưu...' : 'Lưu Dịch Vụ' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import AdminImageUploader from '@/components/admin/AdminImageUploader.vue'
import adminCmsService from '@/services/adminCmsService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminServiceRow } from '@/types/admin'

const $q = useQuasar()

const isLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalItems = ref(0)
const totalPages = ref(1)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminServiceRow[]>([])

const filters = reactive({ search: '', status: 'ALL' })

const dialogOpen = ref(false)
const editingId = ref<number | null>(null)
const isSaving = ref(false)
const form = reactive({
  name: '',
  slug: '',
  price: 0,
  durationMinutes: null as number | null,
  imageUrl: '',
  description: '',
  isActive: true
})

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchServices()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchServices() {
  isLoading.value = true
  try {
    const res = await adminCmsService.getServices({
      search: filters.search.trim() || undefined,
      status: filters.status,
      sortBy: sortBy.value,
      sortDir: sortDir.value,
      page: page.value,
      pageSize: pageSize.value
    })
    if (res.success) {
      items.value = res.items
      totalItems.value = res.totalItems
      totalPages.value = res.totalPages || 1
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách dịch vụ.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchServices()
}

function changePage(next: number) {
  page.value = next
  void fetchServices()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchServices()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_DichVu_Cuoi',
    'DichVu',
    items.value.map((s) => ({
      'Tên dịch vụ': s.name,
      'Slug': s.slug,
      'Giá niêm yết': s.price,
      'Thời lượng (phút)': s.durationMinutes ?? '',
      'Trạng thái': s.isActive ? 'Hiển thị' : 'Ẩn'
    }))
  )
}

function openDialog(row: AdminServiceRow | null) {
  if (row) {
    editingId.value = row.serviceId
    form.name = row.name
    form.slug = row.slug
    form.price = row.price
    form.durationMinutes = row.durationMinutes ?? null
    form.imageUrl = row.imageUrl || ''
    form.description = row.description || ''
    form.isActive = row.isActive
  } else {
    editingId.value = null
    form.name = ''
    form.slug = ''
    form.price = 1500000
    form.durationMinutes = 180
    form.imageUrl = ''
    form.description = ''
    form.isActive = true
  }
  dialogOpen.value = true
}

async function saveService() {
  isSaving.value = true
  try {
    const payload = {
      name: form.name.trim(),
      slug: form.slug.trim() || undefined,
      price: Number(form.price) || 0,
      durationMinutes: form.durationMinutes ? Number(form.durationMinutes) : null,
      imageUrl: form.imageUrl.trim() || undefined,
      description: form.description.trim() || undefined,
      isActive: form.isActive
    }
    const res = editingId.value
      ? await adminCmsService.updateService(editingId.value, payload)
      : await adminCmsService.createService(payload)

    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      dialogOpen.value = false
      await fetchServices()
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Lưu dịch vụ thất bại.', position: 'top' })
  } finally {
    isSaving.value = false
  }
}

function confirmDelete(row: AdminServiceRow) {
  $q.dialog({
    title: 'Xóa Dịch Vụ',
    message: `Bạn có chắc muốn xóa dịch vụ "${row.name}"?`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative' },
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminCmsService.deleteService(row.serviceId)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          await fetchServices()
        } else {
          $q.notify({ type: 'negative', message: res.message, position: 'top' })
        }
      } catch (err: unknown) {
        const e = err as { response?: { data?: { message?: string } } }
        $q.notify({ type: 'negative', message: e.response?.data?.message || 'Không thể xóa dịch vụ.', position: 'top' })
      }
    })()
  })
}

onMounted(() => {
  void fetchServices()
})
</script>

<style scoped lang="scss">
.admin-cms-page {
  width: 100%;
  background: #ffffff;
}

.cms-top-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  flex-wrap: wrap;
  margin-bottom: 0;

  .cms-heading {
    margin: 0;
    font-size: 1.55rem;
    font-weight: 600;
    color: #1c1b18;
  }

  .cms-sub {
    margin: 2px 0 0;
    font-size: 0.82rem;
    color: #6b7280;
  }
}

.btn-primary-cms {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 8px 16px;
  background: #9b1d20;
  color: #ffffff;
  border: 1px solid #9b1d20;
  border-radius: 6px;
  font-size: 0.83rem;
  font-weight: 600;
  cursor: pointer;

  &:hover:not(:disabled) {
    background: #7a1417;
  }
}

.thumb-cell {
  width: 60px;
  height: 44px;
  border-radius: 5px;
  overflow: hidden;
  border: 1px solid #e5e7eb;
  background: #f9fafb;
  display: flex;
  align-items: center;
  justify-content: center;

  .row-thumb {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }

  .thumb-empty {
    color: #9ca3af;
  }
}

.bold-txt {
  font-weight: 600;
  color: #1c1b18;
}

.sub-txt {
  font-size: 0.78rem;
  color: #6b7280;
}

.price-col {
  font-weight: 600;
  color: #9b1d20;
  white-space: nowrap;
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

  &.hidden {
    background: #f3f4f6;
    color: #6b7280;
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
  border-radius: 5px;
  font-size: 0.76rem;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  gap: 5px;

  &:hover {
    border-color: #9b1d20;
    color: #9b1d20;
  }

  &.danger:hover {
    background: #fdf3f3;
    border-color: #dc2626;
    color: #dc2626;
  }
}

.cms-modal-card {
  width: 660px;
  max-width: 95vw;
  background: #ffffff;
  border-radius: 10px;
  padding: 22px 24px;

  .modal-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding-bottom: 14px;
    margin-bottom: 18px;
    border-bottom: 1px solid #eef0f4;

    .modal-title {
      margin: 0;
      font-size: 1.45rem;
      font-weight: 600;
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

.cms-input {
  width: 100%;
  padding: 9px 12px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.86rem;
  background: #ffffff;

  &:focus {
    outline: none;
    border-color: #9b1d20;
  }
}

.check-item {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  font-size: 0.84rem;
  color: #374151;
  cursor: pointer;

  input {
    accent-color: #9b1d20;
  }
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  padding-top: 12px;
  border-top: 1px solid #eef0f4;

  .btn-cancel {
    padding: 8px 16px;
    border: 1px solid #d1d5db;
    background: #ffffff;
    border-radius: 6px;
    color: #4b5563;
    font-size: 0.83rem;
    cursor: pointer;
  }
}
</style>
