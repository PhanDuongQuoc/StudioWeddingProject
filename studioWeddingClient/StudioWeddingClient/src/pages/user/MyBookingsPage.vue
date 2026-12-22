<template>
  <div class="my-bookings-page">
    <!-- Breadcrumb Bar -->
    <section class="page-breadcrumb-bar">
      <div class="studio-container">
        <nav class="breadcrumb-trail" aria-label="Breadcrumb">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <span class="sep">/</span>
          <span class="current-crumb">Lịch đặt của tôi</span>
        </nav>
      </div>
    </section>

    <div class="studio-container page-body">
      <header class="header-row">
        <div>
          <span class="masthead-kicker">HỒ SƠ LỊCH ĐẶT · 我的預約</span>
          <h1 class="main-title font-serif">Lịch Đặt Cưới Của Tôi</h1>
        </div>
        <router-link to="/dat-lich" class="btn-vintage new-booking-btn">
          <i class="fa-solid fa-plus"></i>
          <span>Đặt Lịch Mới</span>
        </router-link>
      </header>

      <!-- Editorial Underline Status Tabs -->
      <div class="status-tabs" role="tablist">
        <button
          v-for="tab in statusTabs"
          :key="tab.value"
          type="button"
          class="status-tab"
          :class="{ active: activeStatus === tab.value }"
          @click="selectStatus(tab.value)"
        >
          {{ tab.label }}
        </button>
      </div>

      <VintageLoading v-if="isLoading" text="Đang mở sổ lịch đặt của bạn..." />

      <div v-else-if="bookings.length === 0" class="empty-box">
        <h3 class="font-serif">Chưa có đơn đặt lịch nào</h3>
        <p>Hãy khám phá các gói chụp ảnh và dịch vụ cưới nghệ thuật của Hỷ Sự Studio để lên lịch ngay.</p>
        <router-link to="/goi-cuoi" class="btn-vintage">Khám Phá Gói Cưới</router-link>
      </div>

      <div v-else class="bookings-list">
        <article v-for="b in bookings" :key="b.bookingId" class="booking-card">
          <div class="card-top">
            <div class="code-group">
              <span class="booking-code font-serif">{{ b.bookingCode }}</span>
              <span class="booking-date">Đặt ngày {{ formatDateTime(b.bookingDate) }}</span>
              <span v-if="b.eventDate" class="event-date">
                <i class="fa-regular fa-calendar"></i>
                Ngày sự kiện: <strong>{{ formatDateOnly(b.eventDate) }}</strong>
              </span>
            </div>
            <span class="status-badge" :class="`st-${b.status.toLowerCase()}`">
              {{ formatStatus(b.status) }}
            </span>
          </div>

          <div class="items-preview">
            <div v-for="it in b.items" :key="it.bookingItemId" class="item-chip">
              <span class="chip-type">{{ it.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ' }}</span>
              <span class="chip-name">{{ it.itemName }}</span>
              <span class="chip-qty">× {{ it.quantity }}</span>
              <span class="chip-price font-serif">{{ formatCurrency(it.totalPrice) }}</span>
            </div>
          </div>

          <div class="card-bottom">
            <div class="money-strip">
              <div class="money-cell">
                <span class="m-lbl">Tổng tiền</span>
                <strong class="m-val font-serif">{{ formatCurrency(b.totalAmount) }}</strong>
              </div>
              <div class="money-cell">
                <span class="m-lbl">Đã thanh toán</span>
                <strong class="m-val paid font-serif">{{ formatCurrency(b.paidAmount) }}</strong>
              </div>
              <div class="money-cell">
                <span class="m-lbl">Còn lại</span>
                <strong class="m-val remaining font-serif">{{ formatCurrency(b.remainingAmount) }}</strong>
              </div>
            </div>

            <div class="actions-row">
              <router-link :to="`/don-dat-cua-toi/${b.bookingCode}`" class="btn-vintage-outline act-btn">
                Xem chi tiết &amp; Thanh toán
              </router-link>

              <button
                v-if="b.canReview"
                type="button"
                class="btn-vintage act-btn"
                @click="openReviewModal(b)"
              >
                <i class="fa-regular fa-star"></i>
                <span>Viết đánh giá</span>
              </button>

              <span v-else-if="b.review" class="reviewed-badge">
                <i class="fa-solid fa-star"></i>
                <span>Đã đánh giá {{ b.review.rating }}/5 ({{ b.review.isApproved ? 'Đã hiển thị' : 'Chờ duyệt' }})</span>
              </span>

              <button
                v-if="b.canCancel"
                type="button"
                class="cancel-btn"
                @click="confirmCancel(b)"
              >
                Hủy đơn
              </button>
            </div>
          </div>
        </article>
      </div>

      <!-- Pagination -->
      <div v-if="totalPages > 1" class="pagination-row">
        <button type="button" class="page-btn" :disabled="page <= 1" @click="changePage(page - 1)">
          <i class="fa-solid fa-chevron-left"></i>
        </button>
        <span class="page-indicator">{{ String(page).padStart(2, '0') }} / {{ String(totalPages).padStart(2, '0') }}</span>
        <button type="button" class="page-btn" :disabled="page >= totalPages" @click="changePage(page + 1)">
          <i class="fa-solid fa-chevron-right"></i>
        </button>
      </div>
    </div>

    <BookingReviewModal
      v-if="reviewTarget"
      v-model="isReviewModalOpen"
      :booking-id="reviewTarget.bookingId"
      :booking-code="reviewTarget.bookingCode"
      @submitted="fetchBookings"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import VintageLoading from '@/components/common/VintageLoading.vue'
import BookingReviewModal from '@/components/user/booking/BookingReviewModal.vue'
import bookingService from '@/services/bookingService'
import type { BookingDetailDto } from '@/types/booking'

const $q = useQuasar()

const isLoading = ref(true)
const activeStatus = ref('ALL')
const page = ref(1)
const totalPages = ref(1)
const bookings = ref<BookingDetailDto[]>([])

const isReviewModalOpen = ref(false)
const reviewTarget = ref<BookingDetailDto | null>(null)

const statusTabs = [
  { value: 'ALL', label: 'Tất cả' },
  { value: 'PENDING', label: 'Chờ xác nhận' },
  { value: 'CONFIRMED', label: 'Đã xác nhận' },
  { value: 'IN_PROGRESS', label: 'Đang thực hiện' },
  { value: 'COMPLETED', label: 'Hoàn thành' },
  { value: 'CANCELLED', label: 'Đã hủy' }
]

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })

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

async function fetchBookings() {
  isLoading.value = true
  try {
    const res = await bookingService.getMyBookings(activeStatus.value, page.value, 8)
    if (res.success) {
      bookings.value = res.items
      totalPages.value = res.totalPages || 1
    }
  } catch (err) {
    console.error('Lỗi tải danh sách đơn:', err)
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách lịch đặt.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function selectStatus(status: string) {
  activeStatus.value = status
  page.value = 1
  void fetchBookings()
}

function changePage(next: number) {
  page.value = next
  void fetchBookings()
}

function openReviewModal(booking: BookingDetailDto) {
  reviewTarget.value = booking
  isReviewModalOpen.value = true
}

function confirmCancel(booking: BookingDetailDto) {
  $q.dialog({
    title: 'Xác nhận hủy lịch đặt',
    message: `Bạn chắc chắn muốn hủy đơn ${booking.bookingCode}? Bạn có thể nhập lý do hủy (tuỳ chọn):`,
    prompt: {
      model: '',
      type: 'text',
      placeholder: 'Ví dụ: Thay đổi ngày cưới dự kiến...'
    },
    cancel: { label: 'Quay lại', flat: true },
    ok: { label: 'Xác nhận hủy', color: 'negative' },
    persistent: true
  }).onOk((reason: string) => {
    void handleCancelBooking(booking.bookingId, reason)
  })
}

async function handleCancelBooking(bookingId: number, reason?: string) {
  try {
    const res = await bookingService.cancelBooking(bookingId, reason)
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      void fetchBookings()
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Không thể hủy đơn lúc này.',
      position: 'top'
    })
  }
}

onMounted(() => {
  void fetchBookings()
})
</script>

<style scoped lang="scss">
.my-bookings-page {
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
  padding-top: clamp(32px, 5vw, 52px);
}

.header-row {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  flex-wrap: wrap;
  gap: 16px;
  margin-bottom: 28px;

  .masthead-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 8px;
  }

  .main-title {
    margin: 0;
    font-size: clamp(2rem, 3.8vw, 2.8rem);
    font-weight: 500;
    line-height: 1.08;
  }

  .new-booking-btn {
    padding: 11px 20px;
    font-size: 0.86rem;
    gap: 8px;
  }
}

.status-tabs {
  display: flex;
  flex-wrap: wrap;
  gap: 24px;
  margin-bottom: 28px;
  border-bottom: 1px solid var(--color-border);

  .status-tab {
    position: relative;
    padding: 10px 0 13px;
    border: none;
    background: transparent;
    font-family: var(--font-sans);
    font-size: 0.88rem;
    color: var(--color-ink-soft);
    cursor: pointer;
    transition: color 0.2s ease;

    &::after {
      content: '';
      position: absolute;
      left: 0;
      right: 0;
      bottom: -1px;
      height: 2px;
      background-color: var(--color-burgundy);
      transform: scaleX(0);
      transition: transform 0.25s ease;
    }

    &:hover,
    &.active {
      color: var(--color-burgundy);
    }

    &.active {
      font-weight: 600;

      &::after {
        transform: scaleX(1);
      }
    }
  }
}

.empty-box {
  text-align: center;
  padding: 64px 24px;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);

  h3 {
    margin: 0 0 10px;
    font-size: 1.7rem;
    font-weight: 500;
  }

  p {
    color: var(--color-ink-soft);
    font-size: 0.9rem;
    margin: 0 0 24px;
  }
}

.bookings-list {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.booking-card {
  padding: 24px 28px;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  transition: border-color 0.2s ease;

  &:hover {
    border-color: var(--color-burgundy);
  }
}

.card-top {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: 12px;
  padding-bottom: 16px;
  border-bottom: 1px solid var(--color-border-light);

  .code-group {
    display: flex;
    flex-wrap: wrap;
    align-items: baseline;
    gap: 10px 18px;

    .booking-code {
      font-size: 1.5rem;
      font-weight: 600;
      color: var(--color-burgundy);
    }

    .booking-date,
    .event-date {
      font-size: 0.84rem;
      color: var(--color-ink-soft);
      display: inline-flex;
      align-items: center;
      gap: 6px;
    }
  }
}

.status-badge {
  padding: 4px 12px;
  border-radius: var(--radius-xs);
  font-size: 0.76rem;
  font-weight: 600;

  &.st-pending { background: #FDF3E7; color: #9A5B13; border: 1px solid #EBD0AC; }
  &.st-confirmed { background: #EDF3F8; color: #1F4E79; border: 1px solid #C5D9EC; }
  &.st-in_progress { background: #F2EDF8; color: #5B308F; border: 1px solid #D7C6EB; }
  &.st-completed { background: #EAF4EE; color: #1D4B46; border: 1px solid #BDDAC8; }
  &.st-cancelled { background: #FDF3F3; color: #9B1D20; border: 1px solid #E5B4B5; }
}

.items-preview {
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 16px 0;
  border-bottom: 1px solid var(--color-border-light);

  .item-chip {
    display: flex;
    align-items: center;
    gap: 12px;
    font-size: 0.9rem;

    .chip-type {
      font-size: 0.68rem;
      letter-spacing: 0.08em;
      text-transform: uppercase;
      padding: 2px 8px;
      background: var(--color-paper);
      border: 1px solid var(--color-border);
      color: var(--color-burgundy);
      font-weight: 600;
    }

    .chip-name {
      flex: 1;
      font-weight: 500;
      color: var(--color-ink);
    }

    .chip-qty {
      color: var(--color-muted);
      font-size: 0.84rem;
    }

    .chip-price {
      font-size: 1.12rem;
      font-weight: 600;
      color: var(--color-ink);
    }
  }
}

.card-bottom {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 18px;
  padding-top: 16px;

  .money-strip {
    display: flex;
    flex-wrap: wrap;
    gap: 24px;

    .money-cell {
      display: flex;
      flex-direction: column;
      gap: 2px;

      .m-lbl {
        font-size: 0.72rem;
        letter-spacing: 0.08em;
        text-transform: uppercase;
        color: var(--color-muted);
      }

      .m-val {
        font-size: 1.25rem;
        font-weight: 600;
        color: var(--color-ink);

        &.paid { color: #1D4B46; }
        &.remaining { color: var(--color-burgundy); }
      }
    }
  }

  .actions-row {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;

    .act-btn {
      padding: 8px 16px;
      font-size: 0.84rem;
      gap: 6px;
    }

    .reviewed-badge {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      font-size: 0.8rem;
      color: #8C5B1A;
      background: #FEF8EB;
      border: 1px solid #EBD0AC;
      padding: 6px 12px;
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

.pagination-row {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 16px;
  margin-top: 36px;

  .page-btn {
    width: 36px;
    height: 36px;
    border: 1px solid var(--color-border);
    background: var(--color-paper-light);
    color: var(--color-ink);
    cursor: pointer;

    &:hover:not(:disabled) {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }

    &:disabled {
      opacity: 0.35;
      cursor: not-allowed;
    }
  }

  .page-indicator {
    font-size: 0.84rem;
    letter-spacing: 0.14em;
    color: var(--color-ink-soft);
  }
}
</style>
