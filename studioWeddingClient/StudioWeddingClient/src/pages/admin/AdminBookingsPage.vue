<template>
  <div class="admin-table-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm mã đơn, tên khách hàng, SĐT..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh sách đơn đặt lịch..."
      empty-text="Không có đơn đặt lịch nào khớp điều kiện lọc."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchBookings"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="PENDING">Chờ xác nhận</option>
          <option value="CONFIRMED">Đã xác nhận</option>
          <option value="IN_PROGRESS">Đang thực hiện</option>
          <option value="COMPLETED">Hoàn thành</option>
          <option value="CANCELLED">Đã hủy</option>
        </select>

        <input
          v-model="filters.eventFrom"
          type="date"
          class="pill-filter"
          title="Từ ngày sự kiện"
          @change="applyFilters"
        />
        <input
          v-model="filters.eventTo"
          type="date"
          class="pill-filter"
          title="Đến ngày sự kiện"
          @change="applyFilters"
        />
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th class="sortable" @click="toggleSort('bookingCode')">
              Mã Đơn <i class="fa-solid sort-ico" :class="sortIcon('bookingCode')"></i>
            </th>
            <th class="sortable" @click="toggleSort('bookingDate')">
              Ngày Đặt <i class="fa-solid sort-ico" :class="sortIcon('bookingDate')"></i>
            </th>
            <th class="sortable" @click="toggleSort('eventDate')">
              Ngày Sự Kiện <i class="fa-solid sort-ico" :class="sortIcon('eventDate')"></i>
            </th>
            <th class="sortable" @click="toggleSort('customerName')">
              Khách Hàng <i class="fa-solid sort-ico" :class="sortIcon('customerName')"></i>
            </th>
            <th>Hạng Mục Đã Chọn</th>
            <th class="sortable text-right" @click="toggleSort('totalAmount')">
              Tổng Tiền <i class="fa-solid sort-ico" :class="sortIcon('totalAmount')"></i>
            </th>
            <th class="text-right">Đã Thu / Còn Lại</th>
            <th class="sortable" @click="toggleSort('status')">
              Trạng Thái <i class="fa-solid sort-ico" :class="sortIcon('status')"></i>
            </th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="b in items" :key="b.bookingId">
            <td>
              <button type="button" class="code-link" @click="openDetail(b)">
                {{ b.bookingCode }}
              </button>
            </td>
            <td class="num-col">{{ formatDateTime(b.bookingDate) }}</td>
            <td class="num-col">{{ formatDateOnly(b.eventDate) }}</td>
            <td>
              <div class="bold-txt">{{ b.customerName }}</div>
              <div class="sub-txt">{{ b.customerPhone }}</div>
            </td>
            <td>
              <div v-for="it in b.items" :key="it.bookingItemId" class="item-mini">
                • {{ it.itemName }} (×{{ it.quantity }})
              </div>
            </td>
            <td class="text-right num-col">
              <strong class="money-red">{{ formatCurrency(b.totalAmount) }}</strong>
              <div v-if="b.discountAmount > 0" class="sub-txt">Giảm -{{ formatCurrency(b.discountAmount) }}</div>
            </td>
            <td class="text-right num-col">
              <div class="paid-txt">{{ formatCurrency(b.paidAmount) }}</div>
              <div class="sub-txt">Còn: {{ formatCurrency(b.remainingAmount) }}</div>
            </td>
            <td>
              <select
                :value="b.status"
                class="status-select"
                :class="`st-${b.status.toLowerCase()}`"
                @change="onStatusChange(b, ($event.target as HTMLSelectElement).value)"
              >
                <option value="PENDING">Chờ xác nhận</option>
                <option value="CONFIRMED">Đã xác nhận</option>
                <option value="IN_PROGRESS">Đang thực hiện</option>
                <option value="COMPLETED">Hoàn thành</option>
                <option value="CANCELLED">Đã hủy</option>
              </select>
            </td>
            <td class="text-center">
              <button type="button" class="mini-action-btn" @click="openDetail(b)">
                <i class="fa-regular fa-pen-to-square"></i> Sửa
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- Detail & Adjustment Dialog -->
    <q-dialog v-model="isDetailOpen">
      <q-card v-if="selectedBooking" class="detail-modal">
        <div class="modal-head">
          <div>
            <h3 class="font-serif modal-title">Đơn {{ selectedBooking.bookingCode }}</h3>
            <span class="sub-txt">{{ selectedBooking.customerName }} · {{ selectedBooking.customerPhone }}</span>
          </div>
          <q-btn flat round dense icon="fa-solid fa-xmark" v-close-popup />
        </div>

        <div class="modal-body">
          <div class="summary-strip">
            <div><span>Tạm tính:</span><strong>{{ formatCurrency(selectedBooking.subtotal) }}</strong></div>
            <div><span>Tổng cộng:</span><strong>{{ formatCurrency(selectedBooking.totalAmount) }}</strong></div>
            <div><span>Đã thu:</span><strong class="paid-txt">{{ formatCurrency(selectedBooking.paidAmount) }}</strong></div>
            <div><span>Còn lại:</span><strong class="money-red">{{ formatCurrency(selectedBooking.remainingAmount) }}</strong></div>
          </div>

          <h4 class="sub-heading">Điều chỉnh chiết khấu / ngày sự kiện / ghi chú</h4>
          <div class="adj-grid">
            <div class="f-group">
              <label>Giảm giá (VNĐ)</label>
              <input v-model.number="adjForm.discountAmount" type="number" min="0" :max="selectedBooking.subtotal" class="adm-input" />
            </div>
            <div class="f-group">
              <label>Tiền cọc yêu cầu (VNĐ)</label>
              <input v-model.number="adjForm.depositAmount" type="number" min="0" class="adm-input" />
            </div>
            <div class="f-group">
              <label>Ngày sự kiện</label>
              <input v-model="adjForm.eventDate" type="date" class="adm-input" />
            </div>
          </div>
          <div class="f-group">
            <label>Ghi chú đơn hàng</label>
            <textarea v-model="adjForm.note" rows="3" class="adm-textarea"></textarea>
          </div>
        </div>

        <div class="modal-foot">
          <button type="button" class="btn-vintage-outline foot-btn" v-close-popup>Đóng</button>
          <button type="button" class="btn-vintage foot-btn" :disabled="isSavingAdj" @click="saveAdjustment">
            {{ isSavingAdj ? 'Đang lưu...' : 'Lưu Điều Chỉnh' }}
          </button>
        </div>
      </q-card>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { useQuasar } from 'quasar'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import adminService from '@/services/adminService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminBookingRow } from '@/types/admin'

const emit = defineEmits<{ (e: 'refresh-badges'): void }>()
const route = useRoute()
const $q = useQuasar()

const isLoading = ref(false)
const isSavingAdj = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalPages = ref(1)
const totalItems = ref(0)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminBookingRow[]>([])

const filters = reactive({
  search: '',
  status: 'ALL',
  eventFrom: '',
  eventTo: ''
})

const isDetailOpen = ref(false)
const selectedBooking = ref<AdminBookingRow | null>(null)
const adjForm = reactive({
  discountAmount: 0,
  depositAmount: 0,
  eventDate: '',
  note: ''
})

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })

const formatDateOnly = (d?: string | null) => {
  if (!d) return '—'
  const p = d.split('-')
  return p.length === 3 ? `${p[2]}/${p[1]}/${p[0]}` : d
}

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchBookings()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchBookings() {
  isLoading.value = true
  try {
    const res = await adminService.getBookings({
      search: filters.search.trim() || undefined,
      status: filters.status,
      eventFrom: filters.eventFrom || undefined,
      eventTo: filters.eventTo || undefined,
      sortBy: sortBy.value,
      sortDir: sortDir.value,
      page: page.value,
      pageSize: pageSize.value
    })
    if (res.success) {
      items.value = res.items
      totalPages.value = res.totalPages || 1
      totalItems.value = res.totalItems
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách đơn đặt lịch.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchBookings()
}

function changePage(next: number) {
  page.value = next
  void fetchBookings()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchBookings()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_DanhSach_DonDatLich',
    'Don_Dat_Lich',
    items.value.map((b) => ({
      'Mã đơn': b.bookingCode,
      'Ngày đặt': formatDateTime(b.bookingDate),
      'Ngày sự kiện': formatDateOnly(b.eventDate),
      'Khách hàng': b.customerName,
      'Số điện thoại': b.customerPhone,
      'Hạng mục': b.items.map((i) => `${i.itemName} (x${i.quantity})`).join('; '),
      'Tổng tiền (VNĐ)': b.totalAmount,
      'Đã thu (VNĐ)': b.paidAmount,
      'Còn lại (VNĐ)': b.remainingAmount,
      'Trạng thái': b.status
    }))
  )
}

async function onStatusChange(booking: AdminBookingRow, nextStatus: string) {
  try {
    const res = await adminService.updateBookingStatus(booking.bookingId, nextStatus)
    if (res.success && res.booking) {
      const idx = items.value.findIndex((x) => x.bookingId === booking.bookingId)
      if (idx !== -1) items.value[idx] = res.booking
      emit('refresh-badges')
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Cập nhật trạng thái thất bại.', position: 'top' })
    void fetchBookings()
  }
}

function openDetail(booking: AdminBookingRow) {
  selectedBooking.value = booking
  adjForm.discountAmount = booking.discountAmount
  adjForm.depositAmount = booking.depositAmount
  adjForm.eventDate = booking.eventDate || ''
  adjForm.note = booking.note || ''
  isDetailOpen.value = true
}

async function saveAdjustment() {
  if (!selectedBooking.value) return
  isSavingAdj.value = true
  try {
    const res = await adminService.adjustBooking(selectedBooking.value.bookingId, {
      discountAmount: adjForm.discountAmount,
      depositAmount: adjForm.depositAmount,
      eventDate: adjForm.eventDate || null,
      note: adjForm.note
    })
    if (res.success && res.booking) {
      const idx = items.value.findIndex((x) => x.bookingId === res.booking?.bookingId)
      if (idx !== -1) items.value[idx] = res.booking
      isDetailOpen.value = false
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Không thể lưu điều chỉnh.', position: 'top' })
  } finally {
    isSavingAdj.value = false
  }
}

onMounted(() => {
  if (typeof route.query.status === 'string') {
    filters.status = route.query.status.toUpperCase()
  }
  void fetchBookings()
})
</script>

<style scoped lang="scss">
.pill-filter {
  height: 38px;
  padding: 0 12px;
  border: 1px solid #dfd9cf;
  border-radius: 10px;
  background: #ffffff;
  color: #242421;
  font-size: 0.85rem;
  outline: none;
  cursor: pointer;

  &:focus {
    border-color: var(--color-burgundy);
  }
}

.code-link {
  border: none;
  background: none;
  padding: 0;
  color: #1f2421;
  font-weight: 700;
  text-decoration: underline;
  text-underline-offset: 3px;
  cursor: pointer;

  &:hover {
    color: var(--color-burgundy);
  }
}

.bold-txt { font-weight: 600; color: #1f2421; }
.sub-txt { font-size: 0.76rem; color: #8c8880; }
.money-red { color: #c42b2b; font-weight: 700; }
.paid-txt { color: #1f6d3b; font-weight: 600; }
.item-mini { font-size: 0.81rem; color: #45433d; }

.status-select {
  padding: 5px 10px;
  border-radius: 99px;
  border: 1px solid transparent;
  font-size: 0.78rem;
  font-weight: 600;
  cursor: pointer;

  &.st-pending { background: #fef5e7; color: #a35d0c; }
  &.st-confirmed { background: #eaf1fd; color: #2456a6; }
  &.st-in_progress { background: #f3edfc; color: #673ab7; }
  &.st-completed { background: #eaf7ee; color: #1d703b; }
  &.st-cancelled { background: #fdecec; color: #b42828; }
}

.mini-action-btn {
  padding: 5px 10px;
  border: 1px solid #dfd9cf;
  background: #faf8f5;
  border-radius: 8px;
  font-size: 0.8rem;
  cursor: pointer;
  white-space: nowrap;

  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
  }
}

.detail-modal {
  width: 620px;
  max-width: 94vw;
  padding: 24px;
  border-radius: 14px;

  .modal-head {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    padding-bottom: 12px;
    border-bottom: 1px solid #ece6dd;
    margin-bottom: 16px;

    .modal-title { margin: 0; font-size: 1.4rem; color: var(--color-burgundy); }
  }

  .summary-strip {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 10px;
    padding: 12px;
    background: #faf8f5;
    border: 1px solid #ece6dd;
    border-radius: 10px;
    margin-bottom: 16px;
    font-size: 0.82rem;

    div { display: flex; flex-direction: column; gap: 3px; }
    span { color: var(--color-muted); }

    @media (max-width: 600px) { grid-template-columns: repeat(2, 1fr); }
  }

  .sub-heading { margin: 0 0 10px; font-size: 0.96rem; font-weight: 600; }

  .adj-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 10px;
    margin-bottom: 12px;

    @media (max-width: 600px) { grid-template-columns: 1fr; }
  }

  .adm-input,
  .adm-textarea {
    width: 100%;
    padding: 8px 11px;
    border: 1px solid var(--color-border);
    border-radius: 8px;
    font-size: 0.88rem;
    outline: none;

    &:focus { border-color: var(--color-burgundy); }
  }

  .f-group {
    display: flex;
    flex-direction: column;
    gap: 4px;
    margin-bottom: 10px;

    label { font-size: 0.8rem; color: var(--color-ink-soft); font-weight: 500; }
  }

  .modal-foot {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 14px;

    .foot-btn { padding: 8px 18px; cursor: pointer; }
  }
}
</style>
