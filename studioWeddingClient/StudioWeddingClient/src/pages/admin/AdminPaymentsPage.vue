<template>
  <div class="admin-table-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm mã đơn, mã giao dịch, khách hàng, SĐT..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh sách giao dịch..."
      empty-text="Không có giao dịch thanh toán nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchPayments"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="PENDING">Chờ xác nhận</option>
          <option value="PAID">Đã thanh toán</option>
          <option value="FAILED">Thất bại</option>
          <option value="REFUNDED">Đã hoàn tiền</option>
        </select>

        <select v-model="filters.method" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả phương thức</option>
          <option value="BANK_TRANSFER">Chuyển khoản</option>
          <option value="CASH">Tiền mặt</option>
          <option value="VNPAY">VNPay</option>
          <option value="MOMO">MoMo</option>
          <option value="CARD">Thẻ</option>
        </select>
      </template>

      <template #actions>
        <button type="button" class="primary-bar-btn" @click="isRecordOpen = true">
          <i class="fa-solid fa-plus"></i>
          <span>Ghi nhận thu tiền</span>
        </button>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th class="sortable" @click="toggleSort('transactionCode')">
              Mã Giao Dịch <i class="fa-solid sort-ico" :class="sortIcon('transactionCode')"></i>
            </th>
            <th class="sortable" @click="toggleSort('createdAt')">
              Ngày Tạo <i class="fa-solid sort-ico" :class="sortIcon('createdAt')"></i>
            </th>
            <th class="sortable" @click="toggleSort('bookingCode')">
              Mã Đơn <i class="fa-solid sort-ico" :class="sortIcon('bookingCode')"></i>
            </th>
            <th class="sortable" @click="toggleSort('customerName')">
              Khách Hàng <i class="fa-solid sort-ico" :class="sortIcon('customerName')"></i>
            </th>
            <th class="sortable" @click="toggleSort('paymentMethod')">
              Phương Thức <i class="fa-solid sort-ico" :class="sortIcon('paymentMethod')"></i>
            </th>
            <th class="sortable text-right" @click="toggleSort('amount')">
              Số Tiền <i class="fa-solid sort-ico" :class="sortIcon('amount')"></i>
            </th>
            <th class="sortable" @click="toggleSort('paymentStatus')">
              Trạng Thái <i class="fa-solid sort-ico" :class="sortIcon('paymentStatus')"></i>
            </th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="p in items" :key="p.paymentId">
            <td>
              <strong class="code-txt">{{ p.transactionCode || `#PAY-${p.paymentId}` }}</strong>
              <div v-if="p.note" class="sub-txt">{{ p.note }}</div>
            </td>
            <td class="num-col">{{ formatDateTime(p.createdAt) }}</td>
            <td><strong class="bold-txt">{{ p.bookingCode }}</strong></td>
            <td>
              <div class="bold-txt">{{ p.customerName }}</div>
              <div class="sub-txt">{{ p.customerPhone }}</div>
            </td>
            <td><span class="method-pill">{{ formatMethod(p.paymentMethod) }}</span></td>
            <td class="text-right num-col">
              <strong class="money-red">{{ formatCurrency(p.amount) }}</strong>
            </td>
            <td>
              <span class="st-pill" :class="`ps-${p.paymentStatus.toLowerCase()}`">
                {{ formatPayStatus(p.paymentStatus) }}
              </span>
              <div v-if="p.paymentDate" class="sub-txt">{{ formatDateTime(p.paymentDate) }}</div>
            </td>
            <td class="text-center">
              <div class="act-group">
                <button
                  v-if="p.paymentStatus === 'PENDING'"
                  type="button"
                  class="act-approve"
                  @click="updateStatus(p.paymentId, 'PAID')"
                >
                  ✓ Đã thu
                </button>
                <button
                  v-if="p.paymentStatus === 'PENDING'"
                  type="button"
                  class="act-fail"
                  @click="updateStatus(p.paymentId, 'FAILED')"
                >
                  Từ chối
                </button>
                <button
                  v-if="p.paymentStatus === 'PAID'"
                  type="button"
                  class="act-refund"
                  @click="updateStatus(p.paymentId, 'REFUNDED')"
                >
                  Hoàn tiền
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- Record Studio Payment Dialog -->
    <q-dialog v-model="isRecordOpen">
      <q-card class="record-modal">
        <div class="modal-head">
          <h3 class="font-serif modal-title">Ghi Nhận Thu Tiền Tại Studio</h3>
          <q-btn flat round dense icon="fa-solid fa-xmark" v-close-popup />
        </div>

        <form @submit.prevent="handleRecordPayment" class="record-form">
          <div class="f-group">
            <label>Mã đơn đặt lịch *</label>
            <input v-model="recordForm.bookingCode" type="text" required class="adm-input" placeholder="VD: HS-20261222-1234" />
          </div>
          <div class="f-row-2">
            <div class="f-group">
              <label>Số tiền (VNĐ) *</label>
              <input v-model.number="recordForm.amount" type="number" min="1000" required class="adm-input" />
            </div>
            <div class="f-group">
              <label>Phương thức *</label>
              <select v-model="recordForm.paymentMethod" class="adm-select">
                <option value="CASH">Tiền mặt</option>
                <option value="BANK_TRANSFER">Chuyển khoản</option>
                <option value="CARD">Quẹt thẻ</option>
                <option value="VNPAY">VNPay</option>
                <option value="MOMO">MoMo</option>
              </select>
            </div>
          </div>
          <div class="f-group">
            <label>Mã giao dịch ngân hàng (tuỳ chọn)</label>
            <input v-model="recordForm.transactionCode" type="text" class="adm-input" placeholder="Bỏ trống sẽ tự sinh" />
          </div>
          <div class="f-group">
            <label>Ghi chú</label>
            <input v-model="recordForm.note" type="text" class="adm-input" placeholder="VD: Khách đóng tiền cọc đợt 1 tại quầy" />
          </div>

          <div class="modal-foot">
            <button type="button" class="btn-vintage-outline foot-btn" v-close-popup>Hủy</button>
            <button type="submit" class="btn-vintage foot-btn" :disabled="isRecording">
              {{ isRecording ? 'Đang lưu...' : 'Xác Nhận Ghi Nhận' }}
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
import adminService from '@/services/adminService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminPaymentRow } from '@/types/admin'

const emit = defineEmits<{ (e: 'refresh-badges'): void }>()
const $q = useQuasar()

const isLoading = ref(false)
const isRecording = ref(false)
const isRecordOpen = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalPages = ref(1)
const totalItems = ref(0)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminPaymentRow[]>([])

const filters = reactive({
  search: '',
  status: 'ALL',
  method: 'ALL'
})

const recordForm = reactive({
  bookingCode: '',
  amount: 0,
  paymentMethod: 'CASH',
  transactionCode: '',
  note: ''
})

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })

const formatMethod = (m: string) =>
  ({ BANK_TRANSFER: 'Chuyển khoản', CASH: 'Tiền mặt', VNPAY: 'VNPay', MOMO: 'MoMo', CARD: 'Thẻ', OTHER: 'Khác' }[m] || m)

const formatPayStatus = (s: string) =>
  ({ PENDING: 'Chờ xác nhận', PAID: 'Đã thanh toán', FAILED: 'Thất bại', REFUNDED: 'Đã hoàn tiền' }[s] || s)

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchPayments()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchPayments() {
  isLoading.value = true
  try {
    const res = await adminService.getPayments({
      search: filters.search.trim() || undefined,
      status: filters.status,
      method: filters.method,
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
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách thanh toán.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchPayments()
}

function changePage(next: number) {
  page.value = next
  void fetchPayments()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchPayments()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_LichSu_ThanhToan',
    'Thanh_Toan',
    items.value.map((p) => ({
      'Mã giao dịch': p.transactionCode || `#PAY-${p.paymentId}`,
      'Ngày tạo': formatDateTime(p.createdAt),
      'Mã đơn': p.bookingCode,
      'Khách hàng': p.customerName,
      'SĐT': p.customerPhone,
      'Phương thức': formatMethod(p.paymentMethod),
      'Số tiền (VNĐ)': p.amount,
      'Trạng thái': formatPayStatus(p.paymentStatus),
      'Ghi chú': p.note || ''
    }))
  )
}

async function updateStatus(paymentId: number, status: string) {
  try {
    const res = await adminService.updatePaymentStatus(paymentId, status)
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      emit('refresh-badges')
      void fetchPayments()
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Cập nhật thất bại.', position: 'top' })
  }
}

async function handleRecordPayment() {
  isRecording.value = true
  try {
    const res = await adminService.recordPayment({
      bookingCode: recordForm.bookingCode.trim(),
      amount: recordForm.amount,
      paymentMethod: recordForm.paymentMethod,
      paymentStatus: 'PAID',
      transactionCode: recordForm.transactionCode.trim() || undefined,
      note: recordForm.note.trim() || undefined
    })
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      isRecordOpen.value = false
      recordForm.bookingCode = ''
      recordForm.amount = 0
      recordForm.transactionCode = ''
      recordForm.note = ''
      emit('refresh-badges')
      void fetchPayments()
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Không thể ghi nhận giao dịch.', position: 'top' })
  } finally {
    isRecording.value = false
  }
}

onMounted(() => {
  void fetchPayments()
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

  &:focus { border-color: var(--color-burgundy); }
}

.primary-bar-btn {
  height: 38px;
  padding: 0 14px;
  border-radius: 10px;
  border: 1px solid var(--color-burgundy);
  background: var(--color-burgundy);
  color: #ffffff;
  font-size: 0.84rem;
  font-weight: 600;
  display: inline-flex;
  align-items: center;
  gap: 6px;
  cursor: pointer;

  &:hover { background: var(--color-burgundy-dark); }
}

.code-txt { color: #1f2421; text-decoration: underline; text-underline-offset: 3px; }
.bold-txt { font-weight: 600; color: #1f2421; }
.sub-txt { font-size: 0.76rem; color: #8c8880; }
.money-red { color: #c42b2b; font-weight: 700; }

.method-pill {
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.76rem;
  background: #f7f5f1;
  border: 1px solid #e6e0d6;
  color: #45433d;
}

.st-pill {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.76rem;
  font-weight: 600;

  &.ps-pending { background: #fef5e7; color: #a35d0c; }
  &.ps-paid { background: #eaf7ee; color: #1d703b; }
  &.ps-failed { background: #fdecec; color: #b42828; }
  &.ps-refunded { background: #eef1f5; color: #475569; }
}

.act-group { display: inline-flex; gap: 6px; justify-content: center; flex-wrap: wrap; }
.act-approve { padding: 4px 10px; border: 1px solid #1f6d3b; background: #ebf5ee; color: #1f6d3b; border-radius: 7px; font-size: 0.78rem; font-weight: 600; cursor: pointer; }
.act-fail { padding: 4px 10px; border: 1px solid #c42b2b; background: #fdeaea; color: #c42b2b; border-radius: 7px; font-size: 0.78rem; cursor: pointer; }
.act-refund { padding: 4px 10px; border: 1px solid #64748b; background: #f1f5f9; color: #334155; border-radius: 7px; font-size: 0.78rem; cursor: pointer; }

.record-modal {
  width: 520px; max-width: 94vw; padding: 24px; border-radius: 14px;
  .modal-head { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; border-bottom: 1px solid #ece6dd; padding-bottom: 10px; }
  .modal-title { margin: 0; font-size: 1.35rem; color: var(--color-ink); }
  .record-form { display: flex; flex-direction: column; gap: 12px; }
  .f-row-2 { display: grid; grid-template-columns: 1fr 1fr; gap: 12px; }
  .f-group { display: flex; flex-direction: column; gap: 5px; label { font-size: 0.82rem; font-weight: 500; } }
  .adm-input, .adm-select { width: 100%; padding: 8px 11px; border: 1px solid var(--color-border); border-radius: 8px; background: #fff; font-size: 0.88rem; }
  .modal-foot { display: flex; justify-content: flex-end; gap: 10px; margin-top: 8px; }
  .foot-btn { padding: 8px 18px; cursor: pointer; }
}
</style>
