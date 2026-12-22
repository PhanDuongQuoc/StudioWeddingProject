<template>
  <div class="booking-lookup-page">
    <div class="studio-container">
      <nav class="breadcrumb-trail font-serif" aria-label="Breadcrumb">
        <router-link to="/trang-chu">Trang chủ</router-link>
        <span class="sep">/</span>
        <span class="current-crumb">Tra cứu lịch đặt</span>
      </nav>

      <div class="lookup-hero">
        <span class="sub-tag font-chinese">喜事・訂單查詢</span>
        <h1 class="main-title font-serif">Tra Cứu Đơn Đặt Lịch Cưới</h1>
        <p class="subtitle font-serif">
          Nhập Mã đặt lịch và Số điện thoại đã đăng ký để xem tiến độ xử lý & thông tin thanh toán đặt cọc.
        </p>
      </div>

      <form @submit.prevent="handleLookup" class="lookup-form paper-card">
        <div class="lookup-grid">
          <div class="field-group">
            <label class="field-label font-serif">Mã đặt lịch *</label>
            <input
              v-model="bookingCode"
              type="text"
              required
              class="vintage-input font-serif"
              placeholder="Ví dụ: HS-20261222-1234"
            />
          </div>

          <div class="field-group">
            <label class="field-label font-serif">Số điện thoại *</label>
            <input
              v-model="phone"
              type="tel"
              required
              class="vintage-input font-serif"
              placeholder="0901234567"
            />
          </div>

          <button type="submit" class="btn-vintage lookup-btn font-serif" :disabled="isLoading">
            <i class="fa-solid fa-magnifying-glass q-mr-xs"></i>
            <span>{{ isLoading ? 'Đang tra cứu...' : 'Tra Cứu Ngay' }}</span>
          </button>
        </div>
      </form>

      <div v-if="errorMsg" class="lookup-error paper-card font-serif">
        <i class="fa-solid fa-circle-exclamation q-mr-xs"></i>
        <span>{{ errorMsg }}</span>
      </div>

      <div v-if="result" class="lookup-result-stack">
        <section class="result-card paper-card">
          <div class="result-head">
            <div>
              <h2 class="code-title font-serif">{{ result.bookingCode }}</h2>
              <p class="meta-text">
                Khách hàng: <strong>{{ result.customerName }}</strong> · SĐT: {{ result.customerPhone }}
                <span v-if="result.eventDate"> · Ngày sự kiện: <strong>{{ formatDateOnly(result.eventDate) }}</strong></span>
              </p>
            </div>
            <span class="status-badge" :class="`st-${result.status.toLowerCase()}`">
              {{ formatStatus(result.status) }}
            </span>
          </div>

          <div class="items-list">
            <div v-for="item in result.items" :key="item.bookingItemId" class="item-row">
              <span class="item-name font-serif">{{ item.itemName }} × {{ item.quantity }}</span>
              <strong class="item-price font-serif">{{ formatCurrency(item.totalPrice) }}</strong>
            </div>
          </div>
        </section>

        <PaymentDepositCard
          :booking-code="result.bookingCode"
          :phone="result.customerPhone"
          @updated="handleLookup"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import bookingService from '@/services/bookingService'
import PaymentDepositCard from '@/components/user/booking/PaymentDepositCard.vue'
import type { BookingDetailDto } from '@/types/booking'

const bookingCode = ref('')
const phone = ref('')
const isLoading = ref(false)
const errorMsg = ref('')
const result = ref<BookingDetailDto | null>(null)

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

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

async function handleLookup() {
  if (!bookingCode.value.trim() || !phone.value.trim()) return

  isLoading.value = true
  errorMsg.value = ''
  try {
    const res = await bookingService.lookupBooking(bookingCode.value.trim(), phone.value.trim())
    if (res.success && res.booking) {
      result.value = res.booking
    } else {
      result.value = null
      errorMsg.value = res.message || 'Không tìm thấy đơn đặt lịch.'
    }
  } catch (err: unknown) {
    result.value = null
    const e = err as { response?: { data?: { message?: string } } }
    errorMsg.value = e.response?.data?.message || 'Không tìm thấy đơn khớp với thông tin đã nhập.'
  } finally {
    isLoading.value = false
  }
}
</script>

<style scoped lang="scss">
.booking-lookup-page {
  min-height: 82vh;
  padding: 28px 0 80px;
  background-color: var(--color-paper);
}

.breadcrumb-trail {
  margin-bottom: 20px;
}

.lookup-hero {
  text-align: center;
  margin-bottom: 28px;

  .sub-tag {
    color: var(--color-burgundy);
    font-size: 0.85rem;
    letter-spacing: 2px;
  }

  .main-title {
    margin: 6px 0 8px;
    font-size: clamp(1.8rem, 3vw, 2.35rem);
  }

  .subtitle {
    margin: 0;
    color: var(--color-muted);
    font-size: 1rem;
  }
}

.lookup-form {
  max-width: 820px;
  margin: 0 auto 24px;
  padding: 24px 28px;
  &:hover { transform: none; }

  .lookup-grid {
    display: grid;
    grid-template-columns: 1fr 1fr auto;
    gap: 14px;
    align-items: end;

    @media (max-width: 720px) {
      grid-template-columns: 1fr;
    }
  }

  .field-group {
    display: flex;
    flex-direction: column;
    gap: 6px;

    .field-label {
      font-size: 0.9rem;
      font-weight: 500;
    }

    .vintage-input {
      padding: 10px 12px;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      font-size: 0.95rem;
      outline: none;

      &:focus {
        border-color: var(--color-burgundy);
      }
    }
  }

  .lookup-btn {
    padding: 11px 22px;
    cursor: pointer;
    height: 43px;
  }
}

.lookup-error {
  max-width: 820px;
  margin: 0 auto 20px;
  padding: 14px 20px;
  background: #fdeaea;
  border-color: #eab3b3;
  color: #a12626;
  &:hover { transform: none; }
}

.lookup-result-stack {
  max-width: 960px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.result-card {
  padding: 24px 26px;
  &:hover { transform: none; }

  .result-head {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    flex-wrap: wrap;
    gap: 12px;
    padding-bottom: 14px;
    border-bottom: 1px solid var(--color-border-light);

    .code-title {
      margin: 0 0 4px;
      font-size: 1.55rem;
      color: var(--color-burgundy);
    }

    .meta-text {
      margin: 0;
      font-size: 0.9rem;
      color: var(--color-ink-soft);
    }
  }

  .items-list {
    display: flex;
    flex-direction: column;
    gap: 10px;
    margin-top: 14px;

    .item-row {
      display: flex;
      justify-content: space-between;
      padding: 10px 12px;
      background: #faf8f5;
      border: 1px solid var(--color-border-light);

      .item-price {
        color: var(--color-burgundy);
      }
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
</style>
