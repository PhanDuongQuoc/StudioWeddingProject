<template>
  <div class="booking-lookup-page">
    <!-- Breadcrumb Bar -->
    <section class="page-breadcrumb-bar">
      <div class="studio-container">
        <nav class="breadcrumb-trail" aria-label="Breadcrumb">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <span class="sep">/</span>
          <span class="current-crumb">Tra cứu đơn</span>
        </nav>
      </div>
    </section>

    <div class="studio-container page-body">
      <!-- Romantic Editorial Header -->
      <header class="page-masthead">
        <div class="masthead-left">
          <span class="script-kicker">Theo dõi lịch hẹn...</span>
          <h1 class="masthead-title font-serif">
            Tra Cứu Đơn Đặt Lịch
            <svg class="title-heart-svg" viewBox="0 0 36 28" fill="none" aria-hidden="true">
              <path
                d="M2 22C8 21 15 16 19 10C21.5 6.5 25.5 5 28 7.5C30.5 10 29 15 24 18C19 21 13.5 17 14 12.5C14.5 8.5 18.5 6 21.5 8.5"
                stroke="currentColor"
                stroke-width="1.35"
                stroke-linecap="round"
              />
            </svg>
          </h1>
        </div>
        <p class="masthead-lead">
          Nhập Mã đặt lịch và Số điện thoại đã đăng ký để kiểm tra tiến độ xử lý và thanh toán đặt cọc.
        </p>
      </header>

      <!-- Stationery Lookup Bar -->
      <form @submit.prevent="handleLookup" class="lookup-sheet">
        <div class="lookup-grid">
          <div class="field-group">
            <label class="field-label" for="lookup-code">Mã đặt lịch <span class="req">*</span></label>
            <input
              id="lookup-code"
              v-model="bookingCode"
              type="text"
              required
              class="editorial-input"
              placeholder="Ví dụ: HS-20261222-1234"
            />
          </div>

          <div class="field-group">
            <label class="field-label" for="lookup-phone">Số điện thoại <span class="req">*</span></label>
            <input
              id="lookup-phone"
              v-model="phone"
              type="tel"
              required
              class="editorial-input"
              placeholder="0901234567"
            />
          </div>

          <button type="submit" class="btn-vintage lookup-btn" :disabled="isLoading">
            <i class="fa-solid fa-magnifying-glass"></i>
            <span>{{ isLoading ? 'Đang tra cứu...' : 'Tra Cứu Ngay' }}</span>
          </button>
        </div>
      </form>

      <!-- Error Banner -->
      <div v-if="errorMsg" class="lookup-error">
        <i class="fa-solid fa-circle-exclamation"></i>
        <span>{{ errorMsg }}</span>
      </div>

      <!-- Result Stack -->
      <div v-if="result" class="lookup-result-stack">
        <section class="result-card">
          <div class="result-head">
            <div>
              <span class="result-kicker">HỒ SƠ ĐẶT LỊCH</span>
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
              <span class="item-name">{{ item.itemName }} <em class="item-qty">× {{ item.quantity }}</em></span>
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
  padding-bottom: 72px;
  background: transparent;
  color: var(--color-ink);
}

.page-breadcrumb-bar {
  display: none;
}

.page-body {
  padding-top: 20px;
}

.page-masthead {
  display: grid;
  grid-template-columns: minmax(0, 1.15fr) minmax(0, 0.85fr);
  gap: 18px 40px;
  align-items: end;
  margin-bottom: 28px;

  @media (max-width: 840px) {
    grid-template-columns: 1fr;
  }

  .masthead-title {
    font-size: clamp(2.15rem, 3.6vw, 3.05rem);
    font-weight: 500;
    line-height: 1.08;
    margin: 0;
  }

  .masthead-lead {
    font-size: 0.92rem;
    line-height: 1.65;
    color: var(--color-ink-soft);
    margin: 0;
  }
}

.lookup-sheet {
  max-width: 960px;
  margin: 0 auto 28px;
  padding: clamp(24px, 3.5vw, 34px);
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 24px;
  box-shadow: var(--shadow-card);

  .lookup-grid {
    display: grid;
    grid-template-columns: 1fr 1fr auto;
    gap: 16px;
    align-items: end;

    @media (max-width: 720px) {
      grid-template-columns: 1fr;
    }
  }

  .field-group {
    display: flex;
    flex-direction: column;
    gap: 7px;

    .field-label {
      font-size: 0.82rem;
      font-weight: 500;
      color: var(--color-ink);

      .req {
        color: var(--color-burgundy);
      }
    }

    .editorial-input {
      padding: 12px 16px;
      border: 1px solid var(--color-border);
      border-radius: 12px;
      background-color: #FFFFFF;
      font-family: var(--font-sans);
      font-size: 0.9rem;
      color: var(--color-ink);
      transition: border-color 0.2s ease, box-shadow 0.2s ease;

      &:focus {
        outline: none;
        border-color: var(--color-burgundy);
        box-shadow: 0 0 0 3px rgba(184, 41, 72, 0.1);
      }
    }
  }

  .lookup-btn {
    padding: 0 26px;
    height: 46px;
    font-size: 0.88rem;
    gap: 8px;
  }
}

.lookup-error {
  max-width: 920px;
  margin: 0 auto 24px;
  padding: 14px 20px;
  display: flex;
  align-items: center;
  gap: 10px;
  background: #FDF3F3;
  border: 1px solid #E5B4B5;
  color: #8C1B1E;
  font-size: 0.9rem;
}

.lookup-result-stack {
  max-width: 960px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.result-card {
  padding: 28px 30px;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);

  .result-head {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    flex-wrap: wrap;
    gap: 14px;
    padding-bottom: 18px;
    border-bottom: 1px solid var(--color-border-light);

    .result-kicker {
      display: block;
      font-size: 0.68rem;
      letter-spacing: 0.16em;
      color: var(--color-muted);
      margin-bottom: 4px;
    }

    .code-title {
      margin: 0 0 6px;
      font-size: 1.8rem;
      font-weight: 600;
      color: var(--color-burgundy);
    }

    .meta-text {
      margin: 0;
      font-size: 0.88rem;
      color: var(--color-ink-soft);
    }
  }

  .items-list {
    display: flex;
    flex-direction: column;
    margin-top: 8px;

    .item-row {
      display: flex;
      justify-content: space-between;
      align-items: baseline;
      gap: 16px;
      padding: 13px 0;
      border-bottom: 1px solid var(--color-border-light);
      font-size: 0.92rem;

      &:last-child {
        border-bottom: none;
        padding-bottom: 0;
      }

      .item-qty {
        font-style: normal;
        color: var(--color-muted);
        margin-left: 4px;
      }

      .item-price {
        font-size: 1.2rem;
        color: var(--color-burgundy);
      }
    }
  }
}

.status-badge {
  padding: 5px 14px;
  border-radius: var(--radius-xs);
  font-size: 0.78rem;
  font-weight: 600;
  letter-spacing: 0.03em;

  &.st-pending { background: #FDF3E7; color: #9A5B13; border: 1px solid #EBD0AC; }
  &.st-confirmed { background: #EDF3F8; color: #1F4E79; border: 1px solid #C5D9EC; }
  &.st-in_progress { background: #F2EDF8; color: #5B308F; border: 1px solid #D7C6EB; }
  &.st-completed { background: #EAF4EE; color: #1D4B46; border: 1px solid #BDDAC8; }
  &.st-cancelled { background: #FDF3F3; color: #9B1D20; border: 1px solid #E5B4B5; }
}
</style>
