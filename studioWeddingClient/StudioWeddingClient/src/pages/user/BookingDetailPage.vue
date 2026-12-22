<template>
  <div class="booking-detail-page">
    <div class="studio-container">
      <nav class="breadcrumb-trail font-serif" aria-label="Breadcrumb">
        <router-link to="/trang-chu">Trang chủ</router-link>
        <span class="sep">/</span>
        <router-link to="/don-dat-cua-toi">Lịch đặt của tôi</router-link>
        <span class="sep">/</span>
        <span class="current-crumb">{{ booking?.bookingCode || 'Chi tiết đơn' }}</span>
      </nav>

      <VintageLoading v-if="isLoading" text="Đang tải chi tiết đơn đặt lịch..." />

      <div v-else-if="error || !booking" class="error-card paper-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="font-serif">Không tìm thấy đơn đặt lịch</h2>
        <p>{{ error || 'Mã đơn không tồn tại hoặc không thuộc tài khoản của bạn.' }}</p>
        <router-link to="/don-dat-cua-toi" class="btn-vintage back-btn font-serif">
          Quay lại Lịch đặt của tôi
        </router-link>
      </div>

      <div v-else class="detail-stack">
        <!-- Header Card + Progress Timeline -->
        <section class="header-card paper-card">
          <div class="top-row">
            <div>
              <span class="sub-tag font-chinese">喜事・預約詳情</span>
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
                class="btn-vintage action-btn font-serif"
                @click="isReviewModalOpen = true"
              >
                <i class="fa-regular fa-star q-mr-xs"></i>Viết đánh giá
              </button>
              <button
                v-if="booking.canCancel"
                type="button"
                class="cancel-btn font-serif"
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
              <div class="step-dot">{{ idx + 1 }}</div>
              <span class="step-label font-serif">{{ step.label }}</span>
            </div>
          </div>

          <div class="customer-info-grid">
            <div><strong>Khách hàng:</strong> {{ booking.customerName }}</div>
            <div><strong>Điện thoại:</strong> {{ booking.customerPhone }}</div>
            <div v-if="booking.customerEmail"><strong>Email:</strong> {{ booking.customerEmail }}</div>
            <div v-if="booking.customerAddress"><strong>Địa chỉ:</strong> {{ booking.customerAddress }}</div>
            <div v-if="booking.note" class="full-span"><strong>Ghi chú:</strong> {{ booking.note }}</div>
          </div>
        </section>

        <!-- Booked Items Table -->
        <section class="items-card paper-card">
          <h3 class="section-heading font-serif">Danh Sách Hạng Mục Đã Đặt</h3>
          <div class="items-list">
            <div v-for="item in booking.items" :key="item.bookingItemId" class="item-row">
              <div class="item-main">
                <span class="type-pill">{{ item.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ' }}</span>
                <router-link
                  v-if="item.slug"
                  :to="item.itemType === 'PACKAGE' ? `/goi-cuoi/${item.slug}` : `/dich-vu/${item.slug}`"
                  class="item-link font-serif"
                >
                  {{ item.itemName }}
                </router-link>
                <span v-else class="item-link font-serif">{{ item.itemName }}</span>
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

        <!-- Existing Review Card (if submitted) -->
        <section v-if="booking.review" class="review-summary-card paper-card">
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
  padding: 28px 0 80px;
  background-color: var(--color-paper);
}

.breadcrumb-trail {
  margin-bottom: 20px;
}

.error-card {
  max-width: 520px;
  margin: 40px auto;
  padding: 40px 28px;
  text-align: center;
  &:hover { transform: none; }

  .error-icon {
    font-size: 2.6rem;
    color: var(--color-burgundy);
    margin-bottom: 12px;
  }

  .back-btn {
    padding: 10px 20px;
    display: inline-block;
    margin-top: 12px;
  }
}

.detail-stack {
  display: flex;
  flex-direction: column;
  gap: 22px;
}

.header-card,
.items-card,
.review-summary-card {
  padding: 26px 28px;
  &:hover { transform: none; }
}

.top-row {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: 14px;
  margin-bottom: 20px;

  .sub-tag {
    font-size: 0.8rem;
    color: var(--color-burgundy);
    letter-spacing: 1.5px;
  }

  .booking-code {
    margin: 4px 0;
    font-size: 1.8rem;
    color: var(--color-burgundy);
  }

  .meta-line {
    margin: 0;
    color: var(--color-ink-soft);
    font-size: 0.9rem;
  }

  .top-actions {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;

    .action-btn { padding: 7px 14px; cursor: pointer; }
    .cancel-btn {
      padding: 7px 14px;
      border: 1px solid rgba(161, 38, 38, 0.35);
      background: none;
      color: #a12626;
      border-radius: var(--radius-xs);
      cursor: pointer;
    }
  }
}

.status-badge {
  padding: 5px 14px;
  border-radius: 16px;
  font-size: 0.84rem;
  font-weight: 600;

  &.st-pending { background: #fdf3e7; color: #9a5b13; }
  &.st-confirmed { background: #e8f1fb; color: #1e4f8a; }
  &.st-in_progress { background: #f2ecfa; color: #5b308f; }
  &.st-completed { background: #ebf5ee; color: #1f6d3b; }
  &.st-cancelled { background: #fdeaea; color: #a12626; }
}

.progress-stepper {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 12px;
  padding: 18px;
  background: #faf8f5;
  border: 1px solid var(--color-border-light);
  border-radius: var(--radius-xs);
  margin-bottom: 20px;

  @media (max-width: 640px) {
    grid-template-columns: repeat(2, 1fr);
  }

  .step-node {
    display: flex;
    align-items: center;
    gap: 10px;
    color: var(--color-muted);

    .step-dot {
      width: 28px;
      height: 28px;
      border-radius: 50%;
      border: 1px solid var(--color-border-dark);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 0.82rem;
      font-weight: 600;
      flex-shrink: 0;
    }

    &.done {
      color: var(--color-ink);

      .step-dot {
        background: var(--color-burgundy);
        border-color: var(--color-burgundy);
        color: #faf7f0;
      }
    }

    &.active {
      font-weight: 700;
      color: var(--color-burgundy);
    }
  }
}

.customer-info-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 10px 20px;
  font-size: 0.92rem;
  color: var(--color-ink-soft);

  .full-span {
    grid-column: 1 / -1;
  }

  @media (max-width: 640px) {
    grid-template-columns: 1fr;
  }
}

.section-heading {
  margin: 0 0 16px;
  font-size: 1.35rem;
  color: var(--color-ink);
}

.items-list {
  display: flex;
  flex-direction: column;
  gap: 12px;

  .item-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;
    padding: 12px 14px;
    background: #faf8f5;
    border: 1px solid var(--color-border-light);
    border-radius: var(--radius-xs);

    .item-main {
      display: flex;
      align-items: center;
      gap: 10px;

      .type-pill {
        font-size: 0.72rem;
        padding: 2px 8px;
        background: #fff;
        border: 1px solid var(--color-border);
        color: var(--color-burgundy);
      }

      .item-link {
        font-size: 1.05rem;
        font-weight: 600;
      }
    }

    .item-calc {
      display: flex;
      align-items: center;
      gap: 14px;
      font-size: 0.88rem;
      color: var(--color-muted);

      .line-total {
        font-size: 1.08rem;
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
  }

  .approval-tag {
    font-size: 0.8rem;
    padding: 4px 10px;
    border-radius: 14px;
    background: #fdf3e7;
    color: #9a5b13;

    &.approved {
      background: #ebf5ee;
      color: #1f6d3b;
    }
  }

  .rev-stars {
    color: #ded6c9;
    margin-bottom: 8px;
    .filled { color: #d49428; }
  }

  .rev-title {
    margin: 0 0 6px;
    font-size: 1.1rem;
  }

  .rev-comment {
    margin: 0;
    color: var(--color-ink-soft);
    line-height: 1.6;
  }
}
</style>
