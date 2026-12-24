<template>
  <div class="booking-checkout-page">
    <!-- Breadcrumb Bar -->
    <section class="page-breadcrumb-bar">
      <div class="studio-container">
        <nav class="breadcrumb-trail" aria-label="Breadcrumb">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <span class="sep">/</span>
          <span class="current-crumb">Đặt lịch cưới</span>
        </nav>
      </div>
    </section>

    <div class="studio-container page-body">
      <!-- State A: Booking Success + Immediate Deposit Payment -->
      <div v-if="createdBooking" class="booking-success-wrap">
        <div class="success-banner">
          <div class="success-seal font-chinese" aria-hidden="true">囍</div>
          <span class="sub-tag">ĐẶT LỊCH THÀNH CÔNG · 預約成功</span>
          <h1 class="success-title font-serif">Đã Tiếp Nhận Lịch Đặt Cưới</h1>
          <p class="success-desc">
            Mã đơn của hai bạn là <strong class="code-highlight">{{ createdBooking.bookingCode }}</strong>.
            Vui lòng lưu lại mã đơn hoặc hoàn tất đặt cọc 30% bên dưới để giữ khung lịch chụp đẹp nhất.
          </p>
          <div class="success-actions">
            <router-link
              v-if="authStore.isAuthenticated"
              :to="`/don-dat-cua-toi/${createdBooking.bookingCode}`"
              class="btn-vintage"
            >
              Xem Chi Tiết Đơn Đặt
            </router-link>
            <router-link to="/tra-cuu" class="btn-vintage-outline">
              Trang Tra Cứu Đơn
            </router-link>
            <router-link to="/goi-cuoi" class="btn-vintage-outline">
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
      <div v-else-if="cartStore.isEmpty" class="empty-cart-box">
        <span class="empty-seal font-chinese" aria-hidden="true">囍</span>
        <h2 class="empty-title font-serif">Giỏ Đặt Lịch Đang Trống</h2>
        <p class="empty-desc">
          Hãy chọn Gói cưới trọn gói hoặc các Dịch vụ lẻ mà hai bạn yêu thích để bắt đầu lên lịch cùng Hỷ Sự Studio.
        </p>
        <div class="empty-actions">
          <router-link to="/goi-cuoi" class="btn-vintage">Xem Gói Cưới</router-link>
          <router-link to="/dich-vu" class="btn-vintage-outline">Xem Dịch Vụ Lẻ</router-link>
        </div>
      </div>

      <!-- State C: Checkout Form + Cart Summary -->
      <div v-else>
        <header class="page-masthead">
          <div>
            <span class="masthead-kicker">ĐẶT LỊCH TRỰC TUYẾN · 線上預約</span>
            <h1 class="masthead-title font-serif">Xác Nhận Lịch Đặt Dịch Vụ Cưới</h1>
          </div>
          <p class="masthead-lead">
            Kiểm tra lại các hạng mục đã chọn và điền thông tin liên hệ để Studio giữ lịch và chuẩn bị tư vấn chu đáo cho hai bạn.
          </p>
        </header>

        <div class="checkout-grid">
          <!-- Left: Customer & Event Date Form -->
          <section class="checkout-form-card">
            <div class="card-head">
              <span class="step-tag">BƯỚC 01</span>
              <h2 class="card-section-title font-serif">Thông Tin Cặp Đôi &amp; Ngày Sự Kiện</h2>
            </div>

            <form @submit.prevent="handleSubmitBooking" class="checkout-form">
              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label">Họ và tên khách hàng <span class="req">*</span></label>
                  <input
                    v-model="form.fullName"
                    type="text"
                    required
                    class="editorial-input"
                    placeholder="Nguyễn Văn A & Trần Thị B"
                  />
                </div>
                <div class="form-field">
                  <label class="field-label">Số điện thoại / Zalo <span class="req">*</span></label>
                  <input
                    v-model="form.phone"
                    type="tel"
                    required
                    class="editorial-input"
                    placeholder="0901234567"
                  />
                </div>
              </div>

              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label">Email nhận thông báo</label>
                  <input
                    v-model="form.email"
                    type="email"
                    class="editorial-input"
                    placeholder="email@example.com"
                  />
                </div>
                <div class="form-field">
                  <label class="field-label">Ngày dự kiến chụp / tổ chức <span class="req">*</span></label>
                  <input
                    v-model="form.eventDate"
                    type="date"
                    :min="todayStr"
                    required
                    class="editorial-input"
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
                <label class="field-label">Địa chỉ liên hệ</label>
                <input
                  v-model="form.address"
                  type="text"
                  class="editorial-input"
                  placeholder="Quận/Huyện, TP. Hồ Chí Minh..."
                />
              </div>

              <div class="form-field">
                <label class="field-label">Ghi chú concept / yêu cầu riêng</label>
                <textarea
                  v-model="form.note"
                  rows="3"
                  class="editorial-textarea"
                  placeholder="Ví dụ: Muốn thử áo dài cưới trước 1 tuần, chụp tone màu film cổ điển..."
                ></textarea>
              </div>

              <button
                type="submit"
                class="btn-vintage submit-booking-btn"
                :disabled="isSubmitting"
              >
                <i class="fa-regular fa-paper-plane"></i>
                <span>{{ isSubmitting ? 'Đang khởi tạo đơn đặt lịch...' : 'Xác Nhận Đặt Lịch Cưới' }}</span>
              </button>
            </form>
          </section>

          <!-- Right: Cart Items & Price Breakdown -->
          <aside class="cart-summary-card">
            <div class="summary-header">
              <div>
                <span class="step-tag">BƯỚC 02</span>
                <h2 class="card-section-title font-serif">Hạng Mục Đã Chọn ({{ cartStore.totalQuantity }})</h2>
              </div>
              <button type="button" class="clear-btn" @click="cartStore.clearCart()">Xóa hết</button>
            </div>

            <div class="cart-items-list">
              <div v-for="item in cartStore.items" :key="item.key" class="cart-item-row">
                <img
                  :src="item.imageUrl || fallbackImg"
                  :alt="item.name"
                  class="cart-thumb film-photo"
                />
                <div class="cart-item-info">
                  <span class="item-type-tag">
                    {{ item.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ lẻ' }}
                  </span>
                  <h4 class="item-name font-serif">{{ item.name }}</h4>
                  <span class="item-unit-price">{{ formatCurrency(item.price) }}</span>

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

            <!-- Darkroom Folio Totals Summary -->
            <div class="totals-block">
              <div class="total-row">
                <span>Tạm tính</span>
                <span>{{ formatCurrency(cartStore.subtotal) }}</span>
              </div>
              <div class="total-row">
                <span>Giảm giá</span>
                <span>0 ₫</span>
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

.page-masthead {
  display: grid;
  grid-template-columns: minmax(0, 1.15fr) minmax(0, 0.85fr);
  gap: 20px 48px;
  align-items: end;
  padding-bottom: 28px;
  margin-bottom: 36px;
  border-bottom: 1px solid var(--color-border);

  @media (max-width: 840px) {
    grid-template-columns: 1fr;
  }

  .masthead-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 10px;
  }

  .masthead-title {
    font-size: clamp(2rem, 4vw, 2.9rem);
    font-weight: 500;
    line-height: 1.08;
    margin: 0;
  }

  .masthead-lead {
    font-size: 0.92rem;
    line-height: 1.72;
    color: var(--color-ink-soft);
    margin: 0;
  }
}

.checkout-grid {
  display: grid;
  grid-template-columns: minmax(0, 1.12fr) minmax(0, 0.88fr);
  gap: 32px;
  align-items: start;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.checkout-form-card,
.cart-summary-card {
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  padding: clamp(24px, 3.5vw, 34px);
}

.checkout-form-card {
  border-top: 3px solid var(--color-burgundy);
}

.step-tag {
  display: block;
  font-size: 0.68rem;
  letter-spacing: 0.16em;
  color: var(--color-burgundy);
  font-weight: 600;
  margin-bottom: 4px;
}

.card-section-title {
  font-size: 1.55rem;
  font-weight: 500;
  margin: 0 0 22px;
  color: var(--color-ink);
}

.checkout-form {
  display: flex;
  flex-direction: column;
  gap: 18px;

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
    gap: 7px;

    .field-label {
      font-size: 0.82rem;
      font-weight: 500;
      color: var(--color-ink);

      .req {
        color: var(--color-burgundy);
      }
    }

    .editorial-input,
    .editorial-textarea {
      width: 100%;
      padding: 11px 14px;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      background: #FFFFFF;
      font-family: var(--font-sans);
      font-size: 0.9rem;
      color: var(--color-ink);
      transition: border-color 0.2s ease, box-shadow 0.2s ease;

      &:focus {
        outline: none;
        border-color: var(--color-burgundy);
        box-shadow: 0 0 0 2px rgba(155, 29, 32, 0.08);
      }
    }
  }

  .availability-banner {
    display: flex;
    align-items: flex-start;
    gap: 9px;
    padding: 11px 14px;
    border-radius: var(--radius-xs);
    font-size: 0.84rem;
    line-height: 1.5;

    &.avail-available {
      background: #EAF4EE;
      color: #1D4B46;
      border: 1px solid #BDDAC8;
    }

    &.avail-limited {
      background: #FDF3E7;
      color: #9A5B13;
      border: 1px solid #EBD0AC;
    }

    &.avail-full {
      background: #FDF3F3;
      color: #9B1D20;
      border: 1px solid #E5B4B5;
    }
  }

  .submit-booking-btn {
    width: 100%;
    padding: 13px 20px;
    font-size: 0.92rem;
    gap: 8px;
    margin-top: 4px;
  }
}

.summary-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 12px;

  .clear-btn {
    background: none;
    border: none;
    color: var(--color-muted);
    font-family: var(--font-sans);
    font-size: 0.8rem;
    cursor: pointer;
    text-decoration: underline;
    padding-top: 4px;

    &:hover {
      color: var(--color-burgundy);
    }
  }
}

.cart-items-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
  margin-bottom: 22px;
}

.cart-item-row {
  display: flex;
  gap: 14px;
  padding-bottom: 16px;
  border-bottom: 1px solid var(--color-border-light);

  .cart-thumb {
    width: 72px;
    height: 72px;
    object-fit: cover;
    border: 1px solid var(--color-border);
    flex-shrink: 0;
  }

  .cart-item-info {
    flex: 1;
    min-width: 0;

    .item-type-tag {
      font-size: 0.66rem;
      text-transform: uppercase;
      letter-spacing: 0.14em;
      color: var(--color-burgundy);
      font-weight: 600;
    }

    .item-name {
      margin: 2px 0;
      font-size: 1.15rem;
      font-weight: 500;
      color: var(--color-ink);
    }

    .item-unit-price {
      font-size: 0.82rem;
      color: var(--color-muted);
    }

    .qty-controls {
      display: flex;
      align-items: center;
      gap: 8px;
      margin-top: 9px;

      .qty-btn {
        width: 26px;
        height: 26px;
        border: 1px solid var(--color-border);
        background: #FFFFFF;
        cursor: pointer;
        color: var(--color-ink);

        &:hover {
          border-color: var(--color-burgundy);
          color: var(--color-burgundy);
        }
      }

      .qty-val {
        font-size: 0.86rem;
        min-width: 20px;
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
    font-weight: 600;
    color: var(--color-burgundy);
    font-size: 1.15rem;
    white-space: nowrap;
  }
}

.totals-block {
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 20px 22px;
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);

  .total-row {
    display: flex;
    justify-content: space-between;
    align-items: baseline;
    font-size: 0.86rem;
    color: rgba(244, 239, 229, 0.78);

    &.grand-total {
      padding-top: 12px;
      margin-top: 4px;
      border-top: 1px solid rgba(244, 239, 229, 0.16);
      font-size: 0.96rem;
      color: var(--color-ivory-on-dark);

      .font-serif {
        font-size: 1.45rem;
        font-weight: 500;
      }
    }

    &.deposit-row {
      color: var(--color-amber);
      font-weight: 500;

      .font-serif {
        font-size: 1.35rem;
      }
    }
  }
}

.add-more-links {
  display: flex;
  justify-content: center;
  gap: 12px;
  margin-top: 16px;
  font-size: 0.84rem;
  color: var(--color-burgundy);

  a:hover {
    text-decoration: underline;
  }
}

.empty-cart-box {
  max-width: 560px;
  margin: 48px auto;
  padding: 52px 36px;
  text-align: center;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-top: 3px solid var(--color-burgundy);

  .empty-seal {
    width: 48px;
    height: 48px;
    margin: 0 auto 18px;
    background-color: var(--color-burgundy);
    color: var(--color-ivory-on-dark);
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.3rem;
  }

  .empty-title {
    margin: 0 0 10px;
    font-size: 1.9rem;
    font-weight: 500;
  }

  .empty-desc {
    color: var(--color-ink-soft);
    font-size: 0.92rem;
    margin: 0 0 26px;
    line-height: 1.7;
  }

  .empty-actions {
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    gap: 12px;
  }
}

.booking-success-wrap {
  display: flex;
  flex-direction: column;
  gap: 28px;
}

.success-banner {
  padding: 40px 32px;
  text-align: center;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-top: 3px solid var(--color-burgundy);

  .success-seal {
    width: 48px;
    height: 48px;
    margin: 0 auto 14px;
    background-color: var(--color-burgundy);
    color: var(--color-ivory-on-dark);
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.3rem;
  }

  .sub-tag {
    display: block;
    color: var(--color-burgundy);
    letter-spacing: 0.18em;
    font-size: 0.72rem;
    font-weight: 600;
    margin-bottom: 8px;
  }

  .success-title {
    margin: 0 0 12px;
    font-size: clamp(1.8rem, 3.5vw, 2.4rem);
    font-weight: 500;
  }

  .success-desc {
    max-width: 620px;
    margin: 0 auto 26px;
    color: var(--color-ink-soft);
    font-size: 0.94rem;
    line-height: 1.7;

    .code-highlight {
      color: var(--color-burgundy);
      font-size: 1.05rem;
    }
  }

  .success-actions {
    display: flex;
    justify-content: center;
    flex-wrap: wrap;
    gap: 12px;
  }
}
</style>
