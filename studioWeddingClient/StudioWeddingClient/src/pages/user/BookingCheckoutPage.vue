<template>
  <div class="booking-checkout-page">
    <div class="studio-container">
      <nav class="breadcrumb-trail font-serif" aria-label="Breadcrumb">
        <router-link to="/trang-chu">Trang chủ</router-link>
        <span class="sep">/</span>
        <span class="current-crumb">Đặt lịch cưới</span>
      </nav>

      <!-- State A: Booking Success + Immediate Deposit Payment -->
      <div v-if="createdBooking" class="booking-success-wrap">
        <div class="success-banner paper-card">
          <div class="success-icon"><i class="fa-solid fa-circle-check"></i></div>
          <span class="sub-tag font-chinese">喜事・預約成功</span>
          <h1 class="success-title font-serif">Đặt Lịch Cưới Thành Công!</h1>
          <p class="success-desc font-serif">
            Mã đơn của hai bạn là <strong class="code-highlight">{{ createdBooking.bookingCode }}</strong>.
            Vui lòng lưu lại mã đơn hoặc hoàn tất đặt cọc 30% bên dưới để giữ lịch chụp đẹp nhất.
          </p>
          <div class="success-actions">
            <router-link
              v-if="authStore.isAuthenticated"
              :to="`/don-dat-cua-toi/${createdBooking.bookingCode}`"
              class="btn-vintage action-btn font-serif"
            >
              Xem Chi Tiết Đơn Đặt
            </router-link>
            <router-link to="/tra-cuu" class="btn-vintage-outline action-btn font-serif">
              Trang Tra Cứu Đơn
            </router-link>
            <router-link to="/goi-cuoi" class="btn-vintage-outline action-btn font-serif">
              Tiếp Tục Khám Phá
            </router-link>
          </div>
        </div>

        <PaymentDepositCard
          :booking-code="createdBooking.bookingCode"
          :phone="createdBooking.customerPhone"
        />
      </div>

      <!-- State B: Empty Cart -->
      <div v-else-if="cartStore.isEmpty" class="empty-cart-box paper-card">
        <i class="fa-regular fa-calendar-plus empty-icon"></i>
        <h2 class="empty-title font-serif">Giỏ Đặt Lịch Đang Trống</h2>
        <p class="empty-desc">
          Hãy chọn Gói cưới trọn gói hoặc các Dịch vụ lẻ mà hai bạn yêu thích để bắt đầu lên lịch cùng Hỷ Sự Studio.
        </p>
        <div class="empty-actions">
          <router-link to="/goi-cuoi" class="btn-vintage empty-btn font-serif">Xem Gói Cưới</router-link>
          <router-link to="/dich-vu" class="btn-vintage-outline empty-btn font-serif">Xem Dịch Vụ Lẻ</router-link>
        </div>
      </div>

      <!-- State C: Checkout Form + Cart Summary -->
      <div v-else>
        <div class="page-heading">
          <span class="sub-tag font-chinese">喜事・線上預約</span>
          <h1 class="main-title font-serif">Xác Nhận Lịch Đặt Dịch Vụ Cưới</h1>
        </div>

        <div class="checkout-grid">
          <!-- Left: Customer & Event Date Form -->
          <section class="checkout-form-card paper-card">
            <h2 class="card-section-title font-serif">1. Thông Tin Cặp Đôi & Ngày Sự Kiện</h2>

            <form @submit.prevent="handleSubmitBooking" class="checkout-form">
              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label font-serif">Họ và tên khách hàng *</label>
                  <input
                    v-model="form.fullName"
                    type="text"
                    required
                    class="vintage-input font-serif"
                    placeholder="Nguyễn Văn A & Trần Thị B"
                  />
                </div>
                <div class="form-field">
                  <label class="field-label font-serif">Số điện thoại / Zalo *</label>
                  <input
                    v-model="form.phone"
                    type="tel"
                    required
                    class="vintage-input font-serif"
                    placeholder="0901234567"
                  />
                </div>
              </div>

              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label font-serif">Email nhận thông báo</label>
                  <input
                    v-model="form.email"
                    type="email"
                    class="vintage-input font-serif"
                    placeholder="email@example.com"
                  />
                </div>
                <div class="form-field">
                  <label class="field-label font-serif">Ngày dự kiến chụp / tổ chức *</label>
                  <input
                    v-model="form.eventDate"
                    type="date"
                    :min="todayStr"
                    required
                    class="vintage-input font-serif"
                    @change="onDateChange"
                  />
                </div>
              </div>

              <!-- Live Date Availability Badge -->
              <div v-if="form.eventDate" class="availability-banner" :class="`avail-${selectedDateStatus.toLowerCase()}`">
                <i class="fa-regular fa-calendar-check"></i>
                <span>{{ availabilityMessage }}</span>
              </div>

              <div class="form-field">
                <label class="field-label font-serif">Địa chỉ liên hệ</label>
                <input
                  v-model="form.address"
                  type="text"
                  class="vintage-input font-serif"
                  placeholder="Quận/Huyện, TP. Hồ Chí Minh..."
                />
              </div>

              <div class="form-field">
                <label class="field-label font-serif">Ghi chú concept / yêu cầu riêng</label>
                <textarea
                  v-model="form.note"
                  rows="3"
                  class="vintage-textarea font-serif"
                  placeholder="Ví dụ: Muốn thử áo dài cưới trước 1 tuần, chụp tone màu film cổ điển..."
                ></textarea>
              </div>

              <button
                type="submit"
                class="btn-vintage full-width submit-booking-btn font-serif"
                :disabled="isSubmitting"
              >
                <i class="fa-regular fa-paper-plane q-mr-xs"></i>
                <span>{{ isSubmitting ? 'Đang khởi tạo đơn đặt lịch...' : 'Xác Nhận Đặt Lịch Cưới' }}</span>
              </button>
            </form>
          </section>

          <!-- Right: Cart Items & Price Breakdown -->
          <aside class="cart-summary-card paper-card">
            <div class="summary-header">
              <h2 class="card-section-title font-serif">2. Hạng Mục Đã Chọn ({{ cartStore.totalQuantity }})</h2>
              <button type="button" class="clear-btn" @click="cartStore.clearCart()">Xóa hết</button>
            </div>

            <div class="cart-items-list">
              <div v-for="item in cartStore.items" :key="item.key" class="cart-item-row">
                <img
                  :src="item.imageUrl || fallbackImg"
                  :alt="item.name"
                  class="cart-thumb"
                />
                <div class="cart-item-info">
                  <span class="item-type-tag">
                    {{ item.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ lẻ' }}
                  </span>
                  <h4 class="item-name font-serif">{{ item.name }}</h4>
                  <span class="item-unit-price font-serif">{{ formatCurrency(item.price) }}</span>

                  <div class="qty-controls">
                    <button
                      type="button"
                      class="qty-btn"
                      @click="cartStore.updateQuantity(item.key, item.quantity - 1)"
                    >
                      −
                    </button>
                    <span class="qty-val">{{ item.quantity }}</span>
                    <button
                      type="button"
                      class="qty-btn"
                      @click="cartStore.updateQuantity(item.key, item.quantity + 1)"
                    >
                      +
                    </button>
                    <button
                      type="button"
                      class="remove-item-btn"
                      title="Xóa hạng mục"
                      @click="cartStore.removeItem(item.key)"
                    >
                      <i class="fa-regular fa-trash-can"></i>
                    </button>
                  </div>
                </div>
                <div class="cart-line-total font-serif">
                  {{ formatCurrency(item.price * item.quantity) }}
                </div>
              </div>
            </div>

            <div class="totals-block">
              <div class="total-row">
                <span>Tạm tính</span>
                <span class="font-serif">{{ formatCurrency(cartStore.subtotal) }}</span>
              </div>
              <div class="total-row">
                <span>Giảm giá</span>
                <span class="font-serif">0 ₫</span>
              </div>
              <div class="total-row grand-total">
                <span>Tổng cộng</span>
                <span class="font-serif">{{ formatCurrency(cartStore.subtotal) }}</span>
              </div>
              <div class="total-row deposit-row">
                <span>Tiền cọc giữ lịch dự kiến (30%)</span>
                <span class="font-serif">{{ formatCurrency(cartStore.depositAmount) }}</span>
              </div>
            </div>

            <div class="add-more-links">
              <router-link to="/goi-cuoi">+ Thêm gói cưới</router-link>
              <span>·</span>
              <router-link to="/dich-vu">+ Thêm dịch vụ lẻ</router-link>
            </div>
          </aside>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import { useAuthStore } from '@/stores/authStore'
import { useBookingCartStore } from '@/stores/bookingCartStore'
import bookingService from '@/services/bookingService'
import profileService from '@/services/profileService'
import PaymentDepositCard from '@/components/user/booking/PaymentDepositCard.vue'
import type { BookingDetailDto, DateAvailabilityDto } from '@/types/booking'

const $q = useQuasar()
const authStore = useAuthStore()
const cartStore = useBookingCartStore()

const fallbackImg = 'https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=400&auto=format&fit=crop'
const todayStr = new Date().toISOString().split('T')[0] || ''

const isSubmitting = ref(false)
const createdBooking = ref<BookingDetailDto | null>(null)
const monthDates = ref<DateAvailabilityDto[]>([])
const loadedMonthKey = ref('')

const form = reactive({
  fullName: '',
  phone: '',
  email: '',
  address: '',
  eventDate: '',
  note: ''
})

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const selectedDateInfo = computed(() =>
  monthDates.value.find((d) => d.date === form.eventDate) || null
)

const selectedDateStatus = computed<'AVAILABLE' | 'LIMITED' | 'FULL'>(() => {
  return selectedDateInfo.value?.status || 'AVAILABLE'
})

const availabilityMessage = computed(() => {
  if (!form.eventDate) return ''
  const count = selectedDateInfo.value?.bookingCount || 0
  if (selectedDateStatus.value === 'FULL') {
    return `Ngày ${form.eventDate} hiện đã có ${count} lịch đặt (đã kín suất chính). Bạn vẫn có thể gửi đơn, Studio sẽ liên hệ sắp xếp khung giờ phù hợp.`
  }
  if (selectedDateStatus.value === 'LIMITED') {
    return `Ngày ${form.eventDate} chỉ còn 1 suất chụp cuối cùng (đã có ${count} cặp đôi đặt). Nên đặt cọc sớm để giữ lịch!`
  }
  return `Ngày ${form.eventDate} còn lịch trống đẹp (${count} lịch đã đặt).`
})

async function fetchMonthAvailability(dateStr: string) {
  if (!dateStr) return
  const parts = dateStr.split('-')
  const year = Number(parts[0])
  const month = Number(parts[1])
  const key = `${year}-${month}`
  if (!year || !month || loadedMonthKey.value === key) return

  try {
    const res = await bookingService.getMonthAvailability(year, month)
    if (res.success) {
      monthDates.value = res.dates
      loadedMonthKey.value = key
    }
  } catch {
    // Non-blocking availability hint
  }
}

function onDateChange() {
  void fetchMonthAvailability(form.eventDate)
}

async function prefillFromProfile() {
  if (!authStore.isAuthenticated) return
  try {
    const res = await profileService.getMyProfile()
    if (res.success && res.profile) {
      form.fullName = res.profile.fullName || ''
      form.phone = res.profile.phone || ''
      form.email = res.profile.email || ''
      form.address = res.profile.address || ''
    }
  } catch {
    if (authStore.currentUser) {
      form.fullName = authStore.currentUser.fullName || ''
      form.email = authStore.currentUser.email || ''
    }
  }
}

async function handleSubmitBooking() {
  if (cartStore.isEmpty) {
    $q.notify({ type: 'warning', message: 'Giỏ đặt lịch đang trống.', position: 'top' })
    return
  }

  isSubmitting.value = true
  try {
    const res = await bookingService.createBooking({
      fullName: form.fullName.trim(),
      phone: form.phone.trim(),
      email: form.email.trim() || null,
      address: form.address.trim() || null,
      eventDate: form.eventDate,
      note: form.note.trim() || null,
      items: cartStore.items.map((item) => ({
        packageId: item.packageId ?? null,
        serviceId: item.serviceId ?? null,
        quantity: item.quantity
      }))
    })

    if (res.success && res.booking) {
      createdBooking.value = res.booking
      cartStore.clearCart()
      window.scrollTo({ top: 0, behavior: 'smooth' })
      $q.notify({ type: 'positive', message: res.message, position: 'top', timeout: 4500 })
    } else {
      $q.notify({ type: 'negative', message: res.message || 'Đặt lịch thất bại.', position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Có lỗi xảy ra khi tạo đơn đặt lịch.',
      position: 'top'
    })
  } finally {
    isSubmitting.value = false
  }
}

onMounted(() => {
  void prefillFromProfile()
})
</script>

<style scoped lang="scss">
.booking-checkout-page {
  min-height: 82vh;
  padding: 28px 0 80px;
  background-color: var(--color-paper);
}

.breadcrumb-trail {
  margin-bottom: 20px;
}

.page-heading {
  margin-bottom: 28px;

  .sub-tag {
    font-size: 0.85rem;
    color: var(--color-burgundy);
    letter-spacing: 2px;
  }

  .main-title {
    margin: 4px 0 0;
    font-size: clamp(1.75rem, 3vw, 2.3rem);
    color: var(--color-ink);
  }
}

.checkout-grid {
  display: grid;
  grid-template-columns: 1.15fr 0.85fr;
  gap: 28px;
  align-items: start;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.checkout-form-card,
.cart-summary-card {
  padding: 28px;

  &:hover {
    transform: none;
  }

  @media (max-width: 600px) {
    padding: 20px;
  }
}

.card-section-title {
  font-size: 1.3rem;
  margin: 0 0 18px;
  color: var(--color-ink);
}

.checkout-form {
  display: flex;
  flex-direction: column;
  gap: 16px;

  .form-row-2 {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 16px;

    @media (max-width: 640px) {
      grid-template-columns: 1fr;
    }
  }

  .form-field {
    display: flex;
    flex-direction: column;
    gap: 6px;

    .field-label {
      font-size: 0.9rem;
      font-weight: 500;
      color: var(--color-ink);
    }

    .vintage-input,
    .vintage-textarea {
      width: 100%;
      padding: 10px 12px;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      background: #fff;
      font-size: 0.94rem;
      outline: none;

      &:focus {
        border-color: var(--color-burgundy);
      }
    }
  }

  .availability-banner {
    display: flex;
    align-items: flex-start;
    gap: 8px;
    padding: 10px 14px;
    border-radius: var(--radius-xs);
    font-size: 0.86rem;

    &.avail-available {
      background: #ebf5ee;
      color: #1f6d3b;
      border: 1px solid #a8d8b9;
    }

    &.avail-limited {
      background: #fdf3e7;
      color: #9a5b13;
      border: 1px solid #ecc99b;
    }

    &.avail-full {
      background: #fdeaea;
      color: #a12626;
      border: 1px solid #eab3b3;
    }
  }

  .submit-booking-btn {
    padding: 12px 20px;
    font-size: 1.04rem;
    cursor: pointer;
    margin-top: 4px;
  }
}

.summary-header {
  display: flex;
  justify-content: space-between;
  align-items: center;

  .clear-btn {
    background: none;
    border: none;
    color: var(--color-muted);
    font-size: 0.82rem;
    cursor: pointer;
    text-decoration: underline;

    &:hover {
      color: var(--color-burgundy);
    }
  }
}

.cart-items-list {
  display: flex;
  flex-direction: column;
  gap: 14px;
  margin-bottom: 20px;
}

.cart-item-row {
  display: flex;
  gap: 12px;
  padding-bottom: 14px;
  border-bottom: 1px solid var(--color-border-light);

  .cart-thumb {
    width: 68px;
    height: 68px;
    object-fit: cover;
    border-radius: var(--radius-xs);
    border: 1px solid var(--color-border);
    flex-shrink: 0;
  }

  .cart-item-info {
    flex: 1;
    min-width: 0;

    .item-type-tag {
      font-size: 0.7rem;
      text-transform: uppercase;
      letter-spacing: 0.8px;
      color: var(--color-burgundy);
      font-weight: 600;
    }

    .item-name {
      margin: 2px 0;
      font-size: 1rem;
      color: var(--color-ink);
    }

    .item-unit-price {
      font-size: 0.86rem;
      color: var(--color-muted);
    }

    .qty-controls {
      display: flex;
      align-items: center;
      gap: 8px;
      margin-top: 8px;

      .qty-btn {
        width: 24px;
        height: 24px;
        border: 1px solid var(--color-border);
        background: #fff;
        cursor: pointer;
      }

      .qty-val {
        font-size: 0.88rem;
        min-width: 18px;
        text-align: center;
      }

      .remove-item-btn {
        margin-left: 8px;
        border: none;
        background: none;
        color: var(--color-muted);
        cursor: pointer;

        &:hover {
          color: var(--color-burgundy);
        }
      }
    }
  }

  .cart-line-total {
    font-weight: 700;
    color: var(--color-burgundy);
    font-size: 0.98rem;
    white-space: nowrap;
  }
}

.totals-block {
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 14px;
  background: #faf8f5;
  border: 1px solid var(--color-border-light);
  border-radius: var(--radius-xs);

  .total-row {
    display: flex;
    justify-content: space-between;
    font-size: 0.92rem;
    color: var(--color-ink-soft);

    &.grand-total {
      padding-top: 10px;
      border-top: 1px dashed var(--color-border);
      font-size: 1.12rem;
      font-weight: 700;
      color: var(--color-ink);
    }

    &.deposit-row {
      color: var(--color-burgundy);
      font-weight: 600;
    }
  }
}

.add-more-links {
  display: flex;
  justify-content: center;
  gap: 10px;
  margin-top: 14px;
  font-size: 0.86rem;
  color: var(--color-burgundy);
}

.empty-cart-box {
  max-width: 560px;
  margin: 40px auto;
  padding: 48px 32px;
  text-align: center;

  &:hover {
    transform: none;
  }

  .empty-icon {
    font-size: 3rem;
    color: var(--color-burgundy);
    margin-bottom: 14px;
  }

  .empty-title {
    margin: 0 0 8px;
    font-size: 1.8rem;
  }

  .empty-desc {
    color: var(--color-muted);
    margin-bottom: 24px;
    line-height: 1.6;
  }

  .empty-actions {
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    gap: 12px;

    .empty-btn {
      padding: 10px 22px;
    }
  }
}

.booking-success-wrap {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.success-banner {
  padding: 36px 28px;
  text-align: center;

  &:hover {
    transform: none;
  }

  .success-icon {
    font-size: 3rem;
    color: #1f6d3b;
    margin-bottom: 10px;
  }

  .sub-tag {
    color: var(--color-burgundy);
    letter-spacing: 2px;
    font-size: 0.85rem;
  }

  .success-title {
    margin: 6px 0 10px;
    font-size: 2rem;
  }

  .success-desc {
    max-width: 620px;
    margin: 0 auto 22px;
    color: var(--color-ink-soft);
    font-size: 1.02rem;

    .code-highlight {
      color: var(--color-burgundy);
      font-size: 1.15rem;
    }
  }

  .success-actions {
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    gap: 12px;

    .action-btn {
      padding: 9px 20px;
    }
  }
}
</style>
