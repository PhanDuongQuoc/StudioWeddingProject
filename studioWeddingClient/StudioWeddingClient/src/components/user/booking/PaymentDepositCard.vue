<template>
  <div class="payment-deposit-card paper-card">
    <div class="card-header-row">
      <div>
        <span class="sub-tag font-chinese">喜事・付款訂金</span>
        <h3 class="card-title font-serif">Thanh Toán & Lịch Sử Công Nợ</h3>
      </div>
      <span class="deposit-status-badge font-serif" :class="depositBadgeClass">
        {{ depositBadgeLabel }}
      </span>
    </div>

    <div v-if="isLoading" class="loading-box">
      <q-spinner-dots color="primary" size="28px" />
      <span class="font-serif">Đang tải thông tin thanh toán...</span>
    </div>

    <div v-else-if="summary" class="payment-body">
      <!-- Financial Progress Strip -->
      <div class="money-summary-grid">
        <div class="money-box">
          <span class="money-label">Tổng giá trị đơn</span>
          <span class="money-val font-serif">{{ formatCurrency(summary.totalAmount) }}</span>
        </div>
        <div class="money-box">
          <span class="money-label">Cọc yêu cầu (30%)</span>
          <span class="money-val deposit font-serif">{{ formatCurrency(summary.depositAmount) }}</span>
        </div>
        <div class="money-box">
          <span class="money-label">Đã thanh toán</span>
          <span class="money-val paid font-serif">{{ formatCurrency(summary.paidAmount) }}</span>
        </div>
        <div class="money-box">
          <span class="money-label">Còn lại</span>
          <span class="money-val remaining font-serif">{{ formatCurrency(summary.remainingAmount) }}</span>
        </div>
      </div>

      <!-- Progress Bar -->
      <div class="progress-track-wrap">
        <div class="progress-track">
          <div class="progress-fill" :style="{ width: `${paidPercent}%` }"></div>
        </div>
        <span class="progress-percent font-serif">Đã thanh toán {{ paidPercent }}%</span>
      </div>

      <!-- Active Payment Creation & QR Section -->
      <div v-if="summary.remainingAmount > 0 && summary.bookingStatus !== 'CANCELLED'" class="pay-action-grid">
        <!-- Left: Payment Form -->
        <div class="pay-form-panel">
          <h4 class="panel-title font-serif">Tạo giao dịch thanh toán mới</h4>

          <div class="quick-amount-row">
            <button
              v-if="!summary.isDepositCompleted && suggestedDepositRemaining > 0"
              type="button"
              class="quick-chip"
              :class="{ active: amountInput === suggestedDepositRemaining }"
              @click="amountInput = suggestedDepositRemaining"
            >
              Đặt cọc ({{ formatCurrency(suggestedDepositRemaining) }})
            </button>
            <button
              type="button"
              class="quick-chip"
              :class="{ active: amountInput === summary.remainingAmount }"
              @click="amountInput = summary.remainingAmount"
            >
              Thanh toán hết ({{ formatCurrency(summary.remainingAmount) }})
            </button>
          </div>

          <div class="field-group">
            <label class="field-label">Số tiền thanh toán (VNĐ)</label>
            <input
              v-model.number="amountInput"
              type="number"
              min="1000"
              :max="summary.remainingAmount"
              step="10000"
              class="vintage-input font-serif"
            />
          </div>

          <div class="field-group">
            <label class="field-label">Phương thức thanh toán</label>
            <div class="method-grid">
              <button
                v-for="m in paymentMethods"
                :key="m.value"
                type="button"
                class="method-btn"
                :class="{ active: selectedMethod === m.value }"
                @click="selectedMethod = m.value"
              >
                <i :class="m.icon"></i>
                <span>{{ m.label }}</span>
              </button>
            </div>
          </div>

          <div class="field-group">
            <label class="field-label">Ghi chú giao dịch (tuỳ chọn)</label>
            <input
              v-model="noteInput"
              type="text"
              class="vintage-input font-serif"
              placeholder="Ví dụ: Đặt cọc đợt 1 gói chụp cưới..."
            />
          </div>

          <button
            type="button"
            class="btn-vintage full-width submit-pay-btn font-serif"
            :disabled="isSubmitting"
            @click="handleCreatePayment"
          >
            <i class="fa-solid fa-credit-card q-mr-xs"></i>
            <span>{{ isSubmitting ? 'Đang khởi tạo...' : 'Khởi Tạo Giao Dịch Thanh Toán' }}</span>
          </button>
        </div>

        <!-- Right: VietQR & Bank Transfer Guide -->
        <div class="qr-panel">
          <h4 class="panel-title font-serif">Thông Tin Chuyển Khoản VietQR</h4>
          <div class="qr-image-frame">
            <img
              :src="dynamicQrUrl"
              alt="Mã QR chuyển khoản đặt cọc Hỷ Sự Studio"
              class="qr-img"
              loading="lazy"
            />
          </div>
          <div class="bank-info-list">
            <div class="bank-row">
              <span class="bank-k">Ngân hàng:</span>
              <span class="bank-v">{{ summary.bankTransferInfo.bankName }}</span>
            </div>
            <div class="bank-row">
              <span class="bank-k">Số tài khoản:</span>
              <span class="bank-v highlight">
                {{ summary.bankTransferInfo.accountNumber }}
                <button type="button" class="copy-mini-btn" @click="copyText(summary.bankTransferInfo.accountNumber, 'số tài khoản')">
                  <i class="fa-regular fa-copy"></i>
                </button>
              </span>
            </div>
            <div class="bank-row">
              <span class="bank-k">Chủ tài khoản:</span>
              <span class="bank-v">{{ summary.bankTransferInfo.accountName }}</span>
            </div>
            <div class="bank-row">
              <span class="bank-k">Nội dung CK:</span>
              <span class="bank-v highlight">
                {{ summary.bankTransferInfo.transferContent }}
                <button type="button" class="copy-mini-btn" @click="copyText(summary.bankTransferInfo.transferContent, 'nội dung chuyển khoản')">
                  <i class="fa-regular fa-copy"></i>
                </button>
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- Payment History Table -->
      <div class="history-section">
        <h4 class="panel-title font-serif">Lịch Sử Giao Dịch ({{ summary.payments.length }})</h4>

        <div v-if="summary.payments.length === 0" class="empty-history font-serif">
          Chưa có giao dịch thanh toán nào được ghi nhận cho đơn hàng này.
        </div>

        <div v-else class="history-list">
          <div v-for="pay in summary.payments" :key="pay.paymentId" class="history-item">
            <div class="history-left">
              <div class="history-top">
                <span class="tx-code">{{ pay.transactionCode || `#PAY-${pay.paymentId}` }}</span>
                <span class="method-pill">{{ formatMethod(pay.paymentMethod) }}</span>
                <span class="pay-status-pill" :class="`status-${pay.paymentStatus.toLowerCase()}`">
                  {{ formatPaymentStatus(pay.paymentStatus) }}
                </span>
              </div>
              <div class="history-meta">
                <span>Tạo lúc: {{ formatDateTime(pay.createdAt) }}</span>
                <span v-if="pay.paymentDate"> · Thanh toán: {{ formatDateTime(pay.paymentDate) }}</span>
                <span v-if="pay.note"> · {{ pay.note }}</span>
              </div>
            </div>

            <div class="history-right">
              <span class="history-amount font-serif">{{ formatCurrency(pay.amount) }}</span>
              <button
                v-if="pay.paymentStatus === 'PENDING'"
                type="button"
                class="btn-confirm-demo"
                :disabled="confirmingId === pay.paymentId"
                @click="handleConfirmDemo(pay.paymentId)"
              >
                <i class="fa-solid fa-check-double q-mr-xs"></i>
                {{ confirmingId === pay.paymentId ? 'Đang xác nhận...' : 'Xác nhận đã chuyển (Demo)' }}
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import paymentService from '@/services/paymentService'
import type { BookingPaymentSummary, PaymentMethod } from '@/types/payment'

const props = defineProps<{
  bookingCode: string
  phone?: string | null
}>()

const emit = defineEmits<{
  (e: 'updated', summary: BookingPaymentSummary): void
}>()

const $q = useQuasar()
const isLoading = ref(false)
const isSubmitting = ref(false)
const confirmingId = ref<number | null>(null)
const summary = ref<BookingPaymentSummary | null>(null)

const amountInput = ref(0)
const selectedMethod = ref<PaymentMethod>('BANK_TRANSFER')
const noteInput = ref('')

const paymentMethods: { value: PaymentMethod; label: string; icon: string }[] = [
  { value: 'BANK_TRANSFER', label: 'Chuyển khoản QR', icon: 'fa-solid fa-qrcode' },
  { value: 'VNPAY', label: 'VNPay', icon: 'fa-solid fa-building-columns' },
  { value: 'MOMO', label: 'Ví MoMo', icon: 'fa-solid fa-wallet' },
  { value: 'CASH', label: 'Tiền mặt tại Studio', icon: 'fa-solid fa-money-bill-wave' }
]

const suggestedDepositRemaining = computed(() => {
  if (!summary.value) return 0
  return Math.max(0, summary.value.depositAmount - summary.value.paidAmount)
})

const paidPercent = computed(() => {
  if (!summary.value || summary.value.totalAmount <= 0) return 0
  return Math.min(100, Math.round((summary.value.paidAmount / summary.value.totalAmount) * 100))
})

const depositBadgeLabel = computed(() => {
  if (!summary.value) return ''
  if (summary.value.remainingAmount <= 0) return 'Đã thanh toán đủ'
  if (summary.value.isDepositCompleted) return 'Đã hoàn tất đặt cọc'
  return 'Chờ đặt cọc'
})

const depositBadgeClass = computed(() => {
  if (!summary.value) return ''
  if (summary.value.remainingAmount <= 0) return 'badge-paid'
  if (summary.value.isDepositCompleted) return 'badge-confirmed'
  return 'badge-pending'
})

const dynamicQrUrl = computed(() => {
  if (!summary.value) return ''
  const info = summary.value.bankTransferInfo
  const amt = amountInput.value > 0 ? Math.round(amountInput.value) : Math.round(info.suggestedAmount)
  const addInfo = encodeURIComponent(info.transferContent)
  const accName = encodeURIComponent(info.accountName)
  return `https://img.vietqr.io/image/${info.bankCode}-${info.accountNumber}-compact2.png?amount=${amt}&addInfo=${addInfo}&accountName=${accName}`
})

const formatCurrency = (val: number | undefined | null) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })

const formatMethod = (method: string) => {
  const map: Record<string, string> = {
    BANK_TRANSFER: 'Chuyển khoản',
    VNPAY: 'VNPay',
    MOMO: 'MoMo',
    CASH: 'Tiền mặt',
    CARD: 'Thẻ',
    OTHER: 'Khác'
  }
  return map[method] || method
}

const formatPaymentStatus = (status: string) => {
  const map: Record<string, string> = {
    PENDING: 'Chờ xác nhận',
    PAID: 'Đã thanh toán',
    FAILED: 'Thất bại',
    REFUNDED: 'Đã hoàn tiền'
  }
  return map[status] || status
}

async function loadSummary() {
  if (!props.bookingCode) return
  isLoading.value = true
  try {
    const res = await paymentService.getBookingPaymentSummary(props.bookingCode, props.phone)
    if (res.success && res.summary) {
      summary.value = res.summary
      const nextAmt = !res.summary.isDepositCompleted
        ? Math.max(0, res.summary.depositAmount - res.summary.paidAmount)
        : res.summary.remainingAmount
      amountInput.value = nextAmt > 0 ? nextAmt : res.summary.remainingAmount
    }
  } catch (err) {
    console.error('Lỗi tải thông tin thanh toán:', err)
  } finally {
    isLoading.value = false
  }
}

async function handleCreatePayment() {
  if (!summary.value) return
  if (!amountInput.value || amountInput.value <= 0) {
    $q.notify({ type: 'warning', message: 'Vui lòng nhập số tiền hợp lệ.', position: 'top' })
    return
  }

  isSubmitting.value = true
  try {
    const res = await paymentService.createPayment({
      bookingCode: summary.value.bookingCode,
      phone: props.phone || null,
      amount: amountInput.value,
      paymentMethod: selectedMethod.value,
      note: noteInput.value.trim() || null
    })

    if (res.success && res.summary) {
      summary.value = res.summary
      noteInput.value = ''
      emit('updated', res.summary)
      $q.notify({ type: 'positive', message: res.message, position: 'top', timeout: 3500 })
    } else {
      $q.notify({ type: 'negative', message: res.message || 'Không thể tạo giao dịch.', position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Lỗi khi khởi tạo thanh toán.',
      position: 'top'
    })
  } finally {
    isSubmitting.value = false
  }
}

async function handleConfirmDemo(paymentId: number) {
  confirmingId.value = paymentId
  try {
    const res = await paymentService.confirmDemoPayment(paymentId, props.phone)
    if (res.success && res.summary) {
      summary.value = res.summary
      const nextAmt = res.summary.remainingAmount
      amountInput.value = nextAmt
      emit('updated', res.summary)
      $q.notify({ type: 'positive', message: res.message, position: 'top', timeout: 4000 })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Không thể xác nhận thanh toán.',
      position: 'top'
    })
  } finally {
    confirmingId.value = null
  }
}

async function copyText(text: string, label: string) {
  try {
    await navigator.clipboard.writeText(text)
    $q.notify({ type: 'positive', message: `Đã sao chép ${label}!`, position: 'top', timeout: 2000 })
  } catch {
    // Ignore clipboard error
  }
}

onMounted(() => {
  void loadSummary()
})

watch(() => props.bookingCode, () => {
  void loadSummary()
})
</script>

<style scoped lang="scss">
.payment-deposit-card {
  padding: 28px;
  &:hover {
    transform: none;
  }
}

.card-header-row {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: 12px;
  margin-bottom: 22px;
  padding-bottom: 14px;
  border-bottom: 1px solid var(--color-border-light);

  .sub-tag {
    font-size: 0.8rem;
    color: var(--color-burgundy);
    letter-spacing: 1.5px;
    display: block;
    margin-bottom: 4px;
  }

  .card-title {
    font-size: 1.45rem;
    margin: 0;
    color: var(--color-ink);
  }
}

.deposit-status-badge {
  padding: 4px 12px;
  border-radius: 20px;
  font-size: 0.85rem;
  font-weight: 600;

  &.badge-pending {
    background: #fdf3e7;
    color: #9a5b13;
    border: 1px solid #ecc99b;
  }

  &.badge-confirmed {
    background: #ebf5ee;
    color: #1f6d3b;
    border: 1px solid #a8d8b9;
  }

  &.badge-paid {
    background: #e6f2f1;
    color: var(--color-film-teal);
    border: 1px solid #9dc3c0;
  }
}

.loading-box {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  padding: 36px 0;
  color: var(--color-muted);
}

.money-summary-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 12px;
  margin-bottom: 16px;

  @media (max-width: 768px) {
    grid-template-columns: repeat(2, 1fr);
  }
}

.money-box {
  background: #faf8f5;
  border: 1px solid var(--color-border-light);
  border-radius: var(--radius-xs);
  padding: 12px 14px;
  display: flex;
  flex-direction: column;
  gap: 4px;

  .money-label {
    font-size: 0.78rem;
    color: var(--color-muted);
  }

  .money-val {
    font-size: 1.15rem;
    font-weight: 700;
    color: var(--color-ink);

    &.deposit { color: var(--color-burgundy); }
    &.paid { color: #1f6d3b; }
    &.remaining { color: var(--color-film-teal); }
  }
}

.progress-track-wrap {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 24px;

  .progress-track {
    flex: 1;
    height: 8px;
    background: #ece7df;
    border-radius: 99px;
    overflow: hidden;

    .progress-fill {
      height: 100%;
      background: linear-gradient(90deg, var(--color-burgundy), #b74a4a);
      transition: width 0.4s ease;
    }
  }

  .progress-percent {
    font-size: 0.85rem;
    color: var(--color-ink-soft);
    white-space: nowrap;
  }
}

.pay-action-grid {
  display: grid;
  grid-template-columns: 1.15fr 0.85fr;
  gap: 24px;
  padding: 20px;
  background: #fcfaf7;
  border: 1px solid var(--color-border-light);
  border-radius: var(--radius-xs);
  margin-bottom: 24px;

  @media (max-width: 820px) {
    grid-template-columns: 1fr;
  }
}

.panel-title {
  font-size: 1.12rem;
  font-weight: 600;
  margin: 0 0 14px;
  color: var(--color-ink);
}

.quick-amount-row {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 14px;
}

.quick-chip {
  padding: 6px 12px;
  font-size: 0.82rem;
  background: #fff;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  color: var(--color-ink-soft);
  cursor: pointer;
  transition: all 0.2s;

  &.active,
  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
    background: #fdf6f6;
  }
}

.field-group {
  margin-bottom: 14px;

  .field-label {
    display: block;
    font-size: 0.84rem;
    color: var(--color-ink-soft);
    margin-bottom: 6px;
    font-weight: 500;
  }

  .vintage-input {
    width: 100%;
    padding: 9px 12px;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    background: #fff;
    font-size: 0.95rem;
    outline: none;

    &:focus {
      border-color: var(--color-burgundy);
    }
  }
}

.method-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 8px;
}

.method-btn {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 9px 12px;
  background: #fff;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  font-size: 0.85rem;
  color: var(--color-ink-soft);
  cursor: pointer;
  transition: all 0.2s;

  &.active,
  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
    background: #fdf6f6;
    font-weight: 600;
  }
}

.submit-pay-btn {
  padding: 11px 16px;
  cursor: pointer;
  font-size: 0.98rem;
}

.qr-panel {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  border-left: 1px dashed var(--color-border);
  padding-left: 20px;

  @media (max-width: 820px) {
    border-left: none;
    border-top: 1px dashed var(--color-border);
    padding-left: 0;
    padding-top: 20px;
  }

  .qr-image-frame {
    width: 210px;
    max-width: 100%;
    padding: 8px;
    background: #fff;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    margin-bottom: 12px;

    .qr-img {
      width: 100%;
      height: auto;
      display: block;
    }
  }

  .bank-info-list {
    width: 100%;
    display: flex;
    flex-direction: column;
    gap: 6px;
    text-align: left;
    font-size: 0.84rem;
  }

  .bank-row {
    display: flex;
    justify-content: space-between;
    gap: 8px;

    .bank-k {
      color: var(--color-muted);
    }

    .bank-v {
      color: var(--color-ink);
      font-weight: 500;
      text-align: right;

      &.highlight {
        color: var(--color-burgundy);
        font-weight: 700;
      }
    }
  }

  .copy-mini-btn {
    border: none;
    background: none;
    color: var(--color-ink-soft);
    cursor: pointer;
    margin-left: 4px;
    padding: 0 3px;

    &:hover {
      color: var(--color-burgundy);
    }
  }
}

.history-section {
  .empty-history {
    padding: 18px;
    text-align: center;
    background: #faf8f5;
    border: 1px dashed var(--color-border);
    color: var(--color-muted);
    font-size: 0.92rem;
  }

  .history-list {
    display: flex;
    flex-direction: column;
    gap: 10px;
  }

  .history-item {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 12px;
    padding: 12px 16px;
    background: #faf8f5;
    border: 1px solid var(--color-border-light);
    border-radius: var(--radius-xs);
  }

  .history-top {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 8px;
    margin-bottom: 4px;

    .tx-code {
      font-weight: 600;
      font-size: 0.88rem;
      color: var(--color-ink);
    }

    .method-pill {
      font-size: 0.75rem;
      padding: 2px 8px;
      background: #fff;
      border: 1px solid var(--color-border);
      border-radius: 12px;
      color: var(--color-ink-soft);
    }

    .pay-status-pill {
      font-size: 0.75rem;
      padding: 2px 8px;
      border-radius: 12px;
      font-weight: 600;

      &.status-pending { background: #fdf3e7; color: #9a5b13; }
      &.status-paid { background: #ebf5ee; color: #1f6d3b; }
      &.status-failed { background: #fdeaea; color: #a12626; }
      &.status-refunded { background: #eef1f5; color: #475569; }
    }
  }

  .history-meta {
    font-size: 0.8rem;
    color: var(--color-muted);
  }

  .history-right {
    display: flex;
    flex-direction: column;
    align-items: flex-end;
    gap: 6px;

    .history-amount {
      font-size: 1.05rem;
      font-weight: 700;
      color: var(--color-burgundy);
    }

    .btn-confirm-demo {
      font-size: 0.76rem;
      padding: 4px 10px;
      border-radius: var(--radius-xs);
      border: 1px solid #1f6d3b;
      background: #ebf5ee;
      color: #1f6d3b;
      cursor: pointer;
      transition: all 0.2s;

      &:hover:not(:disabled) {
        background: #1f6d3b;
        color: #fff;
      }

      &:disabled {
        opacity: 0.6;
        cursor: not-allowed;
      }
    }
  }
}
</style>
