<template>
  <div class="admin-cms-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm tên gói cưới hoặc slug..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh sách gói cưới..."
      empty-text="Chưa có gói cưới nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchPackages"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #header>
        <div class="cms-top-bar">
          <div>
            <h2 class="cms-heading font-serif">Quản Lý Gói Cưới Trọn Gói</h2>
            <p class="cms-sub">Tạo và chỉnh sửa các gói cưới, ảnh bìa, mức giá ưu đãi và cấu hình danh sách dịch vụ đi kèm.</p>
          </div>
          <button type="button" class="btn-primary-cms" @click="openDialog(null)">
            <i class="fa-solid fa-plus"></i>
            <span>Tạo Gói Cưới</span>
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
            <th style="width: 78px">Ảnh Bìa</th>
            <th class="sortable" @click="toggleSort('name')">
              Tên Gói Cưới <i class="fa-solid sort-ico" :class="sortIcon('name')"></i>
            </th>
            <th class="sortable" @click="toggleSort('price')">
              Giá Trọn Gói <i class="fa-solid sort-ico" :class="sortIcon('price')"></i>
            </th>
            <th>Dịch Vụ Bao Gồm</th>
            <th class="text-center">Trạng Thái</th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="p in items" :key="p.packageId">
            <td>
              <div class="thumb-cell">
                <img v-if="p.imageUrl" :src="p.imageUrl" :alt="p.name" class="row-thumb" />
                <span v-else class="thumb-empty"><i class="fa-regular fa-image"></i></span>
              </div>
            </td>
            <td>
              <div class="bold-txt">{{ p.name }}</div>
              <div class="sub-txt">/{{ p.slug }}</div>
            </td>
            <td class="price-col">{{ formatCurrency(p.price) }}</td>
            <td>
              <div v-if="p.includedServices.length" class="svc-chips">
                <span v-for="sv in p.includedServices" :key="sv.serviceId" class="svc-chip">
                  {{ sv.serviceName }}<strong v-if="sv.quantity > 1"> ×{{ sv.quantity }}</strong>
                </span>
              </div>
              <span v-else class="sub-txt">Chưa gắn dịch vụ</span>
            </td>
            <td class="text-center">
              <span class="status-pill" :class="p.isActive ? 'active' : 'hidden'">
                {{ p.isActive ? 'Hiển thị' : 'Đang ẩn' }}
              </span>
            </td>
            <td class="text-center">
              <div class="act-group">
                <button type="button" class="btn-act" @click="openDialog(p)">
                  <i class="fa-regular fa-pen-to-square"></i> Sửa
                </button>
                <button type="button" class="btn-act danger" @click="confirmDelete(p)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- CREATE / EDIT PACKAGE MODAL -->
    <q-dialog v-model="dialogOpen" persistent>
      <q-card class="cms-modal-card">
        <div class="modal-head">
          <h3 class="modal-title font-serif">{{ editingId ? 'Chỉnh Sửa Gói Cưới' : 'Tạo Gói Cưới Trọn Gói' }}</h3>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="savePackage" class="modal-form">
          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Tên gói cưới <span class="req">*</span></label>
              <input v-model="form.name" type="text" required class="cms-input" placeholder="Ví dụ: Gói Cưới Sài Gòn Vintage VIP" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Giá trọn gói (VNĐ) <span class="req">*</span></label>
              <input v-model.number="form.price" type="number" min="0" step="100000" required class="cms-input" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Slug (tự tạo nếu để trống)</label>
            <input v-model="form.slug" type="text" class="cms-input" placeholder="goi-cuoi-sai-gon-vintage-vip" />
          </div>

          <div class="field-box">
            <label class="field-lbl">Ảnh đại diện gói cưới</label>
            <AdminImageUploader v-model="form.imageUrl" folder="packages" />
          </div>

          <!-- Services Included Selector -->
          <div class="field-box">
            <label class="field-lbl">Dịch vụ bao gồm trong gói</label>
            <div class="svc-picker-box">
              <div class="svc-add-row">
                <select v-model="selectedServiceIdToAdd" class="cms-input">
                  <option :value="0">-- Chọn dịch vụ để thêm vào gói --</option>
                  <option v-for="sv in allServices" :key="sv.serviceId" :value="sv.serviceId">
                    {{ sv.name }} ({{ formatCurrency(sv.price) }})
                  </option>
                </select>
                <button type="button" class="btn-outline-cms" :disabled="!selectedServiceIdToAdd" @click="addServiceLink">
                  <i class="fa-solid fa-plus"></i> Thêm
                </button>
              </div>

              <div v-if="form.services.length > 0" class="selected-svcs-list">
                <div v-for="link in form.services" :key="link.serviceId" class="selected-svc-row">
                  <span class="sv-name">{{ getServiceName(link.serviceId) }}</span>
                  <div class="sv-qty-wrap">
                    <span>SL:</span>
                    <input v-model.number="link.quantity" type="number" min="1" class="qty-in" />
                    <button type="button" class="btn-rm-sv" @click="removeServiceLink(link.serviceId)">
                      <i class="fa-solid fa-xmark"></i>
                    </button>
                  </div>
                </div>
              </div>
              <div v-else class="sub-txt">Chưa chọn dịch vụ đi kèm nào.</div>
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Mô tả gói cưới</label>
            <textarea v-model="form.description" rows="2" class="cms-input" placeholder="Điểm nổi bật, quà tặng đi kèm..."></textarea>
          </div>

          <label class="check-item">
            <input v-model="form.isActive" type="checkbox" />
            <span>Hiển thị gói cưới trên website</span>
          </label>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="dialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSaving">
              {{ isSaving ? 'Đang lưu...' : 'Lưu Gói Cưới' }}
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
import type { AdminPackageRow, ServiceOptionItem } from '@/types/admin'

const $q = useQuasar()

const isLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalItems = ref(0)
const totalPages = ref(1)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminPackageRow[]>([])
const allServices = ref<ServiceOptionItem[]>([])

const filters = reactive({ search: '', status: 'ALL' })

const dialogOpen = ref(false)
const editingId = ref<number | null>(null)
const isSaving = ref(false)
const selectedServiceIdToAdd = ref(0)

const form = reactive({
  name: '',
  slug: '',
  price: 12000000,
  imageUrl: '',
  description: '',
  isActive: true,
  services: [] as Array<{ serviceId: number; quantity: number }>
})

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

function getServiceName(serviceId: number) {
  return allServices.value.find((s) => s.serviceId === serviceId)?.name || `Dịch vụ #${serviceId}`
}

function addServiceLink() {
  if (!selectedServiceIdToAdd.value) return
  const existing = form.services.find((s) => s.serviceId === selectedServiceIdToAdd.value)
  if (existing) {
    existing.quantity += 1
  } else {
    form.services.push({ serviceId: selectedServiceIdToAdd.value, quantity: 1 })
  }
  selectedServiceIdToAdd.value = 0
}

function removeServiceLink(serviceId: number) {
  form.services = form.services.filter((s) => s.serviceId !== serviceId)
}

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchPackages()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchAllServices() {
  try {
    const res = await adminCmsService.getAllServicesForSelect()
    if (res.success) {
      allServices.value = res.items
    }
  } catch {
    // Non-blocking
  }
}

async function fetchPackages() {
  isLoading.value = true
  try {
    const res = await adminCmsService.getPackages({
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
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách gói cưới.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchPackages()
}

function changePage(next: number) {
  page.value = next
  void fetchPackages()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchPackages()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_GoiCuoi',
    'GoiCuoi',
    items.value.map((p) => ({
      'Tên gói': p.name,
      'Slug': p.slug,
      'Giá trọn gói': p.price,
      'Dịch vụ đi kèm': p.includedServices.map((s) => `${s.serviceName} (x${s.quantity})`).join(', '),
      'Trạng thái': p.isActive ? 'Hiển thị' : 'Ẩn'
    }))
  )
}

function openDialog(row: AdminPackageRow | null) {
  selectedServiceIdToAdd.value = 0
  if (row) {
    editingId.value = row.packageId
    form.name = row.name
    form.slug = row.slug
    form.price = row.price
    form.imageUrl = row.imageUrl || ''
    form.description = row.description || ''
    form.isActive = row.isActive
    form.services = row.includedServices.map((s) => ({ serviceId: s.serviceId, quantity: s.quantity }))
  } else {
    editingId.value = null
    form.name = ''
    form.slug = ''
    form.price = 12000000
    form.imageUrl = ''
    form.description = ''
    form.isActive = true
    form.services = []
  }
  dialogOpen.value = true
}

async function savePackage() {
  isSaving.value = true
  try {
    const payload = {
      name: form.name.trim(),
      slug: form.slug.trim() || undefined,
      price: Number(form.price) || 0,
      imageUrl: form.imageUrl.trim() || undefined,
      description: form.description.trim() || undefined,
      isActive: form.isActive,
      services: form.services
    }
    const res = editingId.value
      ? await adminCmsService.updatePackage(editingId.value, payload)
      : await adminCmsService.createPackage(payload)

    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      dialogOpen.value = false
      await fetchPackages()
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Lưu gói cưới thất bại.', position: 'top' })
  } finally {
    isSaving.value = false
  }
}

function confirmDelete(row: AdminPackageRow) {
  $q.dialog({
    title: 'Xóa Gói Cưới',
    message: `Bạn có chắc muốn xóa gói cưới "${row.name}"?`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative' },
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminCmsService.deletePackage(row.packageId)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          await fetchPackages()
        } else {
          $q.notify({ type: 'negative', message: res.message, position: 'top' })
        }
      } catch (err: unknown) {
        const e = err as { response?: { data?: { message?: string } } }
        $q.notify({ type: 'negative', message: e.response?.data?.message || 'Không thể xóa gói cưới.', position: 'top' })
      }
    })()
  })
}

onMounted(() => {
  void Promise.all([fetchAllServices(), fetchPackages()])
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

.btn-outline-cms {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 8px 14px;
  background: #ffffff;
  color: #9b1d20;
  border: 1px solid #9b1d20;
  border-radius: 6px;
  font-size: 0.82rem;
  font-weight: 600;
  cursor: pointer;
  white-space: nowrap;

  &:disabled {
    opacity: 0.5;
    cursor: not-allowed;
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

.svc-chips {
  display: flex;
  flex-wrap: wrap;
  gap: 5px;
  max-width: 320px;

  .svc-chip {
    padding: 2px 8px;
    background: #f8f9fb;
    border: 1px solid #e5e7eb;
    border-radius: 4px;
    font-size: 0.74rem;
    color: #374151;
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
  width: 680px;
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
  border: 1px solid #dfd9cf;
  border-radius: 8px;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  background: #ffffff;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;

  &:focus {
    outline: none;
    border-color: #9b1d20;
    box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.08);
  }
}

select.cms-input {
  appearance: none;
  -webkit-appearance: none;
  padding-right: 32px;
  cursor: pointer;
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 12 12' fill='none'%3E%3Cpath d='M2.5 4.25L6 7.75L9.5 4.25' stroke='%236B655D' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E");
  background-repeat: no-repeat;
  background-position: right 11px center;
  background-size: 12px 12px;
}

.svc-picker-box {
  padding: 12px;
  background: #fafafa;
  border: 1px solid #e6e8ec;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  gap: 10px;

  .svc-add-row {
    display: flex;
    gap: 8px;
  }

  .selected-svcs-list {
    display: flex;
    flex-direction: column;
    gap: 6px;
  }

  .selected-svc-row {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 10px;
    padding: 7px 10px;
    background: #ffffff;
    border: 1px solid #e5e7eb;
    border-radius: 6px;
    font-size: 0.82rem;

    .sv-name {
      font-weight: 500;
      color: #1c1b18;
    }

    .sv-qty-wrap {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      color: #6b7280;

      .qty-in {
        width: 52px;
        padding: 3px 6px;
        border: 1px solid #d1d5db;
        border-radius: 4px;
      }

      .btn-rm-sv {
        border: none;
        background: transparent;
        color: #9b1d20;
        cursor: pointer;
        padding: 2px 5px;
      }
    }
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
