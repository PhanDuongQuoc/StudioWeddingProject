<template>
  <div class="my-bookings-page">
    <div class="studio-container">
      <nav class="breadcrumb-trail font-serif" aria-label="Breadcrumb">
        <router-link to="/trang-chu">Trang chủ</router-link>
        <span class="sep">/</span>
        <span class="current-crumb">Lịch đặt của tôi</span>
      </nav>

      <div class="header-row">
        <div>
          <span class="sub-tag font-chinese">喜事・我的預約</span>
          <h1 class="main-title font-serif">Lịch Đặt Cưới Của Tôi</h1>
        </div>
        <router-link to="/dat-lich" class="btn-vintage new-booking-btn font-serif">
          <i class="fa-solid fa-plus q-mr-xs"></i>
          <span>Đặt Lịch Mới</span>
        </router-link>
      </div>

      <!-- Status Filter Tabs -->
      <div class="status-tabs">
        <button
          v-for="tab in statusTabs"
          :key="tab.value"
          type="button"
          class="status-tab font-serif"
          :class="{ active: activeStatus === tab.value }"
          @click="selectStatus(tab.value)"
        >
          {{ tab.label }}
        </button>
      </div>

      <VintageLoading v-if="isLoading" text="Đang tải danh sách lịch đặt..." />

      <div v-else-if="bookings.length === 0" class="empty-box paper-card">
        <i class="fa-regular fa-calendar-xmark empty-icon"></i>
        <h3 class="font-serif">Chưa có đơn đặt lịch nào</h3>
        <p>Hãy khám phá các gói chụp ảnh và dịch vụ cưới nghệ thuật của Hỷ Sự Studio để lên lịch ngay.</p>
        <router-link to="/goi-cuoi" class="btn-vintage empty-cta font-serif">Khám Phá Gói Cưới</router-link>
      </div>

      <div v-else class="bookings-list">
        <article v-for="b in bookings" :key="b.bookingId" class="booking-card paper-card">
          <div class="card-top">
            <div class="code-group">
              <span class="booking-code font-serif">{{ b.bookingCode }}</span>
              <span class="booking-date">Đặt ngày: {{ formatDateTime(b.bookingDate) }}</span>
              <span v-if="b.eventDate" class="event-date">
                <i class="fa-regular fa-calendar q-mr-xs"></i>Ngày sự kiện: <strong>{{ formatDateOnly(b.eventDate) }}</strong>
              </span>
            </div>
            <span class="status-badge" :class="`st-${b.status.toLowerCase()}`">
              {{ formatStatus(b.status) }}
            </span>
          </div>

          <!-- Items preview -->
          <div class="items-preview">
            <div v-for="it in b.items" :key="it.bookingItemId" class="item-chip">
              <span class="chip-type">{{ it.itemType === 'PACKAGE' ? 'Gói' : 'Dịch vụ' }}</span>
              <span class="chip-name font-serif">{{ it.itemName }}</span>
              <span class="chip-qty">× {{ it.quantity }}</span>
              <span class="chip-price font-serif">{{ formatCurrency(it.totalPrice) }}</span>
            </div>
          </div>

          <div class="card-bottom">
            <div class="money-strip">
              <div>
                <span class="m-lbl">Tổng tiền:</span>
                <strong class="m-val font-serif">{{ formatCurrency(b.totalAmount) }}</strong>
              </div>
              <div>
                <span class="m-lbl">Đã thanh toán:</span>
                <strong class="m-val paid font-serif">{{ formatCurrency(b.paidAmount) }}</strong>
              </div>
              <div>
                <span class="m-lbl">Còn lại:</span>
                <strong class="m-val remaining font-serif">{{ formatCurrency(b.remainingAmount) }}</strong>
              </div>
            </div>

            <div class="actions-row">
              <router-link :to="`/don-dat-cua-toi/${b.bookingCode}`" class="btn-vintage-outline act-btn font-serif">
                Xem chi tiết & Thanh toán
              </router-link>

              <button
                v-if="b.canReview"
                type="button"
                class="btn-vintage act-btn font-serif"
                @click="openReviewModal(b)"
              >
                <i class="fa-regular fa-star q-mr-xs"></i>Viết đánh giá
              </button>

              <span v-else-if="b.review" class="reviewed-badge font-serif">
                <i class="fa-solid fa-star"></i>
                Đã đánh giá {{ b.review.rating }}/5
                ({{ b.review.isApproved ? 'Đã hiển thị' : 'Chờ duyệt' }})
              </span>

              <button
                v-if="b.canCancel"
                type="button"
                class="cancel-btn font-serif"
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
        <span class="font-serif">Trang {{ page }} / {{ totalPages }}</span>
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
  padding: 28px 0 80px;
  background-color: var(--color-paper);
}

.breadcrumb-trail {
  margin-bottom: 18px;
}

.header-row {
  display: flex;
  justify-content: space-between;
  align-items: flex-end;
  flex-wrap: wrap;
  gap: 14px;
  margin-bottom: 24px;

  .sub-tag {
    color: var(--color-burgundy);
    font-size: 0.85rem;
    letter-spacing: 2px;
  }

  .main-title {
    margin: 4px 0 0;
    font-size: clamp(1.75rem, 3vw, 2.3rem);
  }

  .new-booking-btn {
    padding: 9px 18px;
  }
}

.status-tabs {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 24px;
  padding-bottom: 14px;
  border-bottom: 1px solid var(--color-border-light);

  .status-tab {
    padding: 7px 16px;
    border: 1px solid var(--color-border);
    background: #fff;
    border-radius: 20px;
    font-size: 0.9rem;
    color: var(--color-ink-soft);
    cursor: pointer;
    transition: all 0.2s;

    &.active,
    &:hover {
      background: var(--color-burgundy);
      border-color: var(--color-burgundy);
      color: #faf7f0;
    }
  }
}

.empty-box {
  text-align: center;
  padding: 48px 24px;
  &:hover { transform: none; }

  .empty-icon {
    font-size: 2.8rem;
    color: var(--color-border-dark);
    margin-bottom: 12px;
  }

  h3 { margin: 0 0 8px; font-size: 1.6rem; }
  p { color: var(--color-muted); margin-bottom: 20px; }
  .empty-cta { padding: 10px 22px; }
}

.bookings-list {
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.booking-card {
  padding: 22px 24px;
  &:hover { transform: translateY(-2px); }
}

.card-top {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: 12px;
  padding-bottom: 14px;
  border-bottom: 1px solid var(--color-border-light);

  .code-group {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 14px;

    .booking-code {
      font-size: 1.2rem;
      font-weight: 700;
      color: var(--color-burgundy);
    }

    .booking-date,
    .event-date {
      font-size: 0.86rem;
      color: var(--color-ink-soft);
    }
  }
}

.status-badge {
  padding: 4px 12px;
  border-radius: 16px;
  font-size: 0.8rem;
  font-weight: 600;

  &.st-pending { background: #fdf3e7; color: #9a5b13; }
  &.st-confirmed { background: #e8f1fb; color: #1e4f8a; }
  &.st-in_progress { background: #f2ecfa; color: #5b308f; }
  &.st-completed { background: #ebf5ee; color: #1f6d3b; }
  &.st-cancelled { background: #fdeaea; color: #a12626; }
}

.items-preview {
  display: flex;
  flex-direction: column;
  gap: 8px;
  padding: 14px 0;
  border-bottom: 1px solid var(--color-border-light);

  .item-chip {
    display: flex;
    align-items: center;
    gap: 10px;
    font-size: 0.92rem;

    .chip-type {
      font-size: 0.72rem;
      padding: 2px 7px;
      background: #faf6f0;
      border: 1px solid var(--color-border);
      color: var(--color-burgundy);
      border-radius: 2px;
    }

    .chip-name {
      flex: 1;
      font-weight: 600;
      color: var(--color-ink);
    }

    .chip-qty {
      color: var(--color-muted);
    }

    .chip-price {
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
  gap: 16px;
  padding-top: 14px;

  .money-strip {
    display: flex;
    flex-wrap: wrap;
    gap: 18px;
    font-size: 0.88rem;

    .m-lbl { color: var(--color-muted); margin-right: 4px; }
    .m-val { font-size: 1rem; color: var(--color-ink); }
    .m-val.paid { color: #1f6d3b; }
    .m-val.remaining { color: var(--color-burgundy); }
  }

  .actions-row {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 10px;

    .act-btn {
      padding: 7px 14px;
      font-size: 0.9rem;
      cursor: pointer;
    }

    .reviewed-badge {
      font-size: 0.85rem;
      color: #b47812;
      background: #fef8eb;
      border: 1px solid #eed59e;
      padding: 5px 12px;
      border-radius: var(--radius-xs);
    }

    .cancel-btn {
      padding: 7px 14px;
      border: 1px solid rgba(161, 38, 38, 0.35);
      background: none;
      color: #a12626;
      border-radius: var(--radius-xs);
      cursor: pointer;
      font-size: 0.88rem;

      &:hover {
        background: #fdeaea;
      }
    }
  }
}

.pagination-row {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 14px;
  margin-top: 28px;

  .page-btn {
    width: 34px;
    height: 34px;
    border: 1px solid var(--color-border);
    background: #fff;
    cursor: pointer;

    &:disabled {
      opacity: 0.45;
      cursor: not-allowed;
    }
  }
}
</style>
