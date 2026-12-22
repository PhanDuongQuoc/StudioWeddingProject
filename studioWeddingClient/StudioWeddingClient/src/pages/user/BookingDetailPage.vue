<template>
  <div class="booking-detail-page">
    <!-- Breadcrumb Bar -->
    <section class="page-breadcrumb-bar">
      <div class="studio-container">
        <nav class="breadcrumb-trail" aria-label="Breadcrumb">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <span class="sep">/</span>
          <router-link to="/don-dat-cua-toi">Lịch đặt của tôi</router-link>
          <span class="sep">/</span>
          <span class="current-crumb">{{ booking?.bookingCode || 'Chi tiết đơn' }}</span>
        </nav>
      </div>
    </section>

    <div class="studio-container page-body">
      <VintageLoading v-if="isLoading" text="Đang mở hồ sơ chi tiết đơn đặt..." />

      <div v-else-if="error || !booking" class="error-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="font-serif">Không tìm thấy đơn đặt lịch</h2>
        <p>{{ error || 'Mã đơn không tồn tại hoặc không thuộc tài khoản của bạn.' }}</p>
        <router-link to="/don-dat-cua-toi" class="btn-vintage">
          Quay lại Lịch đặt của tôi
        </router-link>
      </div>

      <div v-else class="detail-stack">
        <!-- Header Ledger + Progress Rail -->
        <section class="header-card">
          <div class="top-row">
            <div>
              <span class="sub-tag">HỒ SƠ ĐƠN ĐẶT · 預約詳情</span>
              <h1 class="booking-code font-serif">{{ booking.bookingCode }}</h1>
              <p class="meta-line">
                Ngày tạo: {{ formatDateTime(booking.bookingDate) }}
                <span v-if="booking.eventDate"> · Ngày sự kiện: <strong>{{ formatDateOnly(booking.eventDate) }}</strong></span>
              </p>
            </div>

            <div class="top-actions">
              <span class="status-badge" :class="`st-${booking.status.toLowerCase()}`">
                {{ formatStatus(booking.status) }}
              </span>
              <button
                v-if="booking.canReview"
                type="button"
                class="btn-vintage action-btn"
                @click="isReviewModalOpen = true"
              >
                <i class="fa-regular fa-star"></i>
                <span>Viết đánh giá</span>
              </button>
              <button
                v-if="booking.canCancel"
                type="button"
                class="cancel-btn"
                @click="confirmCancel"
              >
                Hủy đơn
              </button>
            </div>
          </div>

          <!-- Progress Stepper -->
          <div v-if="booking.status !== 'CANCELLED'" class="progress-stepper">
            <div
              v-for="(step, idx) in statusSteps"
              :key="step.key"
              class="step-node"
              :class="{ done: currentStepIndex >= idx, active: currentStepIndex === idx }"
            >
              <div class="step-dot">{{ String(idx + 1).padStart(2, '0') }}</div>
              <span class="step-label">{{ step.label }}</span>
            </div>
          </div>

          <dl class="customer-info-grid">
            <div class="info-cell"><dt>Khách hàng</dt><dd>{{ booking.customerName }}</dd></div>
            <div class="info-cell"><dt>Điện thoại</dt><dd>{{ booking.customerPhone }}</dd></div>
            <div v-if="booking.customerEmail" class="info-cell"><dt>Email</dt><dd>{{ booking.customerEmail }}</dd></div>
            <div v-if="booking.customerAddress" class="info-cell"><dt>Địa chỉ</dt><dd>{{ booking.customerAddress }}</dd></div>
            <div v-if="booking.note" class="info-cell full-span"><dt>Ghi chú</dt><dd>{{ booking.note }}</dd></div>
          </dl>
        </section>

        <!-- Booked Items Breakdown -->
        <section class="items-card">
          <h3 class="section-heading font-serif">Danh Sách Hạng Mục Đã Đặt</h3>
          <div class="items-list">
            <div v-for="item in booking.items" :key="item.bookingItemId" class="item-row">
              <div class="item-main">
                <span class="type-pill">{{ item.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ' }}</span>
                <router-link
                  v-if="item.slug"
                  :to="item.itemType === 'PACKAGE' ? `/goi-cuoi/${item.slug}` : `/dich-vu/${item.slug}`"
                  class="item-link"
                >
                  {{ item.itemName }}
                </router-link>
                <span v-else class="item-link">{{ item.itemName }}</span>
              </div>
              <div class="item-calc">
                <span>{{ formatCurrency(item.unitPrice) }} × {{ item.quantity }}</span>
                <strong class="line-total font-serif">{{ formatCurrency(item.totalPrice) }}</strong>
              </div>
            </div>
          </div>
        </section>

        <!-- Payment & Deposit Card -->
        <PaymentDepositCard
          :booking-code="booking.bookingCode"
          @updated="fetchDetail"
        />

        <!-- Existing Review Summary -->
        <section v-if="booking.review" class="review-summary-card">
          <div class="rev-head">
            <h3 class="section-heading font-serif">Đánh Giá Của Bạn</h3>
            <span class="approval-tag" :class="{ approved: booking.review.isApproved }">
              {{ booking.review.isApproved ? 'Đã duyệt & hiển thị công khai' : 'Đang chờ Studio duyệt' }}
            </span>
          </div>
          <div class="rev-stars">
            <i
              v-for="s in 5"
              :key="s"
              class="fa-solid fa-star"
              :class="{ filled: s <= booking.review.rating }"
            ></i>
          </div>
          <h4 v-if="booking.review.title" class="rev-title font-serif">“{{ booking.review.title }}”</h4>
          <p class="rev-comment">{{ booking.review.comment }}</p>
        </section>
      </div>
    </div>

    <BookingReviewModal
      v-if="booking"
      v-model="isReviewModalOpen"
      :booking-id="booking.bookingId"
      :booking-code="booking.bookingCode"
      @submitted="fetchDetail"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { useQuasar } from 'quasar'
import VintageLoading from '@/components/common/VintageLoading.vue'
import PaymentDepositCard from '@/components/user/booking/PaymentDepositCard.vue'
import BookingReviewModal from '@/components/user/booking/BookingReviewModal.vue'
import bookingService from '@/services/bookingService'
import type { BookingDetailDto } from '@/types/booking'

const route = useRoute()
const $q = useQuasar()

const isLoading = ref(true)
const error = ref('')
const booking = ref<BookingDetailDto | null>(null)
const isReviewModalOpen = ref(false)

const statusSteps = [
  { key: 'PENDING', label: 'Chờ xác nhận' },
  { key: 'CONFIRMED', label: 'Đã xác nhận' },
  { key: 'IN_PROGRESS', label: 'Đang thực hiện' },
  { key: 'COMPLETED', label: 'Hoàn thành' }
]

const currentStepIndex = computed(() => {
  if (!booking.value) return 0
  return Math.max(0, statusSteps.findIndex((s) => s.key === booking.value?.status))
})

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })

const formatDateOnly = (dateStr: string) => {
  const parts = dateStr.split('-')
  return parts.length === 3 ? `${parts[2]}/${parts[1]}/${parts[0]}` : dateStr
}

const formatStatus = (status: string) => {
  const map: Record<string, string> = {
    PENDING: 'Chờ xác nhận',
    CONFIRMED: 'Đã xác nhận',
    IN_PROGRESS: 'Đang thực hiện',
    COMPLETED: 'Hoàn thành',
    CANCELLED: 'Đã hủy'
  }
  return map[status] || status
}

async function fetchDetail() {
  const code = route.params.bookingCode as string
  if (!code) return

  isLoading.value = true
  error.value = ''
  try {
    const res = await bookingService.getBookingDetail(code)
    if (res.success && res.booking) {
      booking.value = res.booking
    } else {
      error.value = res.message || 'Không tìm thấy đơn đặt lịch.'
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    error.value = e.response?.data?.message || 'Không thể tải chi tiết đơn đặt lịch.'
  } finally {
    isLoading.value = false
  }
}

function confirmCancel() {
  if (!booking.value) return
  $q.dialog({
    title: 'Xác nhận hủy đơn đặt lịch',
    message: `Nhập lý do hủy đơn ${booking.value.bookingCode} (tuỳ chọn):`,
    prompt: { model: '', type: 'text' },
    cancel: { label: 'Quay lại', flat: true },
    ok: { label: 'Xác nhận hủy', color: 'negative' },
    persistent: true
  }).onOk((reason: string) => {
    void handleCancel(reason)
  })
}

async function handleCancel(reason?: string) {
  if (!booking.value) return
  try {
    const res = await bookingService.cancelBooking(booking.value.bookingId, reason)
    if (res.success && res.booking) {
      booking.value = res.booking
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Hủy đơn thất bại.', position: 'top' })
  }
}

onMounted(() => {
  void fetchDetail()
})

watch(() => route.params.bookingCode, () => {
  void fetchDetail()
})
</script>

<style scoped lang="scss">
.booking-detail-page {
  min-height: 82vh;
  padding-bottom: 88px;
  background-color: var(--color-paper);
  color: var(--color-ink);
}

.page-breadcrumb-bar {
  background-color: var(--color-paper-light);
  border-bottom: 1px solid var(--color-border-light);
  padding: 13px 0;
}

.page-body {
  padding-top: clamp(28px, 4.5vw, 48px);
}

.error-card {
  max-width: 520px;
  margin: 48px auto;
  padding: 44px 32px;
  text-align: center;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);

  .error-icon {
    font-size: 2.2rem;
    color: var(--color-burgundy);
    margin-bottom: 14px;
  }

  h2 { margin: 0 0 10px; font-size: 1.7rem; }
  p { color: var(--color-ink-soft); margin: 0 0 24px; font-size: 0.92rem; }
}

.detail-stack {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.header-card,
.items-card,
.review-summary-card {
  padding: clamp(24px, 3.5vw, 32px);
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
}

.header-card {
  border-top: 3px solid var(--color-burgundy);
}

.top-row {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: 16px;
  margin-bottom: 24px;

  .sub-tag {
    display: block;
    font-size: 0.7rem;
    letter-spacing: 0.16em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 6px;
  }

  .booking-code {
    margin: 0 0 6px;
    font-size: clamp(1.75rem, 3vw, 2.3rem);
    font-weight: 600;
    color: var(--color-burgundy);
  }

  .meta-line {
    margin: 0;
    color: var(--color-ink-soft);
    font-size: 0.88rem;
  }

  .top-actions {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;

    .action-btn {
      padding: 8px 16px;
      font-size: 0.84rem;
      gap: 6px;
    }

    .cancel-btn {
      padding: 8px 14px;
      border: 1px solid rgba(155, 29, 32, 0.35);
      background: transparent;
      color: var(--color-burgundy);
      border-radius: var(--radius-xs);
      cursor: pointer;
      font-family: var(--font-sans);
      font-size: 0.84rem;

      &:hover {
        background: #FDF3F3;
      }
    }
  }
}

.status-badge {
  padding: 5px 14px;
  border-radius: var(--radius-xs);
  font-size: 0.78rem;
  font-weight: 600;

  &.st-pending { background: #FDF3E7; color: #9A5B13; border: 1px solid #EBD0AC; }
  &.st-confirmed { background: #EDF3F8; color: #1F4E79; border: 1px solid #C5D9EC; }
  &.st-in_progress { background: #F2EDF8; color: #5B308F; border: 1px solid #D7C6EB; }
  &.st-completed { background: #EAF4EE; color: #1D4B46; border: 1px solid #BDDAC8; }
  &.st-cancelled { background: #FDF3F3; color: #9B1D20; border: 1px solid #E5B4B5; }
}

.progress-stepper {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 12px;
  padding: 18px 20px;
  background-color: var(--color-paper);
  border: 1px solid var(--color-border-light);
  margin-bottom: 24px;

  @media (max-width: 640px) {
    grid-template-columns: repeat(2, 1fr);
  }

  .step-node {
    display: flex;
    align-items: center;
    gap: 10px;
    color: var(--color-muted);
    font-size: 0.86rem;

    .step-dot {
      width: 30px;
      height: 30px;
      border: 1px solid var(--color-border-dark);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 0.72rem;
      letter-spacing: 0.08em;
      font-weight: 600;
      flex-shrink: 0;
    }

    &.done {
      color: var(--color-ink);

      .step-dot {
        background: var(--color-burgundy);
        border-color: var(--color-burgundy);
        color: var(--color-ivory-on-dark);
      }
    }

    &.active {
      font-weight: 600;
      color: var(--color-burgundy);
    }
  }
}

.customer-info-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 14px 28px;
  margin: 0;
  padding-top: 20px;
  border-top: 1px solid var(--color-border-light);

  @media (max-width: 640px) {
    grid-template-columns: 1fr;
  }

  .info-cell {
    display: flex;
    flex-direction: column;
    gap: 3px;

    &.full-span {
      grid-column: 1 / -1;
    }

    dt {
      font-size: 0.72rem;
      letter-spacing: 0.1em;
      text-transform: uppercase;
      color: var(--color-muted);
    }

    dd {
      margin: 0;
      font-size: 0.92rem;
      color: var(--color-ink);
    }
  }
}

.section-heading {
  margin: 0 0 18px;
  font-size: 1.55rem;
  font-weight: 500;
  color: var(--color-ink);
}

.items-list {
  display: flex;
  flex-direction: column;

  .item-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 12px;
    padding: 14px 0;
    border-bottom: 1px solid var(--color-border-light);

    &:first-child {
      padding-top: 0;
    }

    &:last-child {
      border-bottom: none;
      padding-bottom: 0;
    }

    .item-main {
      display: flex;
      align-items: center;
      gap: 12px;

      .type-pill {
        font-size: 0.68rem;
        letter-spacing: 0.08em;
        text-transform: uppercase;
        padding: 2px 8px;
        background: var(--color-paper);
        border: 1px solid var(--color-border);
        color: var(--color-burgundy);
        font-weight: 600;
      }

      .item-link {
        font-size: 0.96rem;
        font-weight: 500;
        color: var(--color-ink);

        &:hover {
          color: var(--color-burgundy);
        }
      }
    }

    .item-calc {
      display: flex;
      align-items: baseline;
      gap: 16px;
      font-size: 0.84rem;
      color: var(--color-muted);

      .line-total {
        font-size: 1.25rem;
        font-weight: 600;
        color: var(--color-burgundy);
      }
    }
  }
}

.review-summary-card {
  .rev-head {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;
    margin-bottom: 12px;

    .section-heading {
      margin: 0;
    }
  }

  .approval-tag {
    font-size: 0.76rem;
    padding: 4px 10px;
    background: #FDF3E7;
    border: 1px solid #EBD0AC;
    color: #9A5B13;

    &.approved {
      background: #EAF4EE;
      border-color: #BDDAC8;
      color: #1D4B46;
    }
  }

  .rev-stars {
    color: #DED6C9;
    margin-bottom: 10px;
    display: flex;
    gap: 4px;
    font-size: 0.9rem;

    .filled { color: var(--color-amber); }
  }

  .rev-title {
    margin: 0 0 8px;
    font-size: 1.25rem;
    font-style: italic;
  }

  .rev-comment {
    margin: 0;
    color: var(--color-ink-soft);
    font-size: 0.92rem;
    line-height: 1.7;
  }
}
</style>
