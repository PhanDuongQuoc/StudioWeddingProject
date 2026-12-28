<template>
  <section id="lien-he" class="contact-section">
    <div class="studio-container">
      <div class="stationery-split">
        <!-- Left: Atmospheric Portrait & Studio Details Directly on Paper -->
        <div class="studio-side">
          <SectionTitle
            tag="Đặt lịch hẹn..."
            title="Hẹn một buổi trà tại Studio"
            subtitle="Ghé thăm Hỷ Sự để xem trực tiếp các cuốn photobook, thử váy cưới và trò chuyện cùng nhiếp ảnh gia."
          />

          <div class="studio-details">
            <div class="detail-row">
              <span class="detail-label">Địa chỉ</span>
              <span class="detail-val">123 Nguyễn Văn Cừ, Phường 4, Quận 5, TP. Hồ Chí Minh</span>
            </div>
            <div class="detail-row">
              <span class="detail-label">Điện thoại</span>
              <a href="tel:+84912345678" class="detail-val">+84 912 345 678</a>
            </div>
            <div class="detail-row">
              <span class="detail-label">Email</span>
              <a href="mailto:contact@hysustudio.vn" class="detail-val">contact@hysustudio.vn</a>
            </div>
            <div class="detail-row">
              <span class="detail-label">Giờ đón khách</span>
              <span class="detail-val">08:00 – 21:00 (Thứ 2 đến Chủ Nhật)</span>
            </div>
          </div>

          <div class="studio-portrait">
            <img
              src="https://images.unsplash.com/photo-1511285560929-80b456fea0bc?q=80&w=900&auto=format&fit=crop"
              alt="Không gian Hỷ Sự Studio"
              class="portrait-img film-photo"
              loading="lazy"
            />
          </div>
        </div>

        <!-- Right: Underline Vintage Stationery Letter Form -->
        <div class="letter-form-side">
          <h3 class="letter-form-heading font-serif">Gửi lời nhắn cho Hỷ Sự Studio</h3>
          <p class="letter-form-sub">
            Không ràng buộc đặt cọc. Chúng tôi sẽ liên hệ lại trong vòng 24 giờ để gợi ý concept và lịch chụp phù hợp.
          </p>

          <form @submit.prevent="handleSubmit" class="stationery-form">
            <div class="form-row">
              <div class="form-field">
                <label for="cta-name">Họ và tên *</label>
                <input
                  id="cta-name"
                  v-model="form.fullName"
                  type="text"
                  placeholder="Nguyễn Minh Anh"
                  required
                />
              </div>

              <div class="form-field">
                <label for="cta-phone">Số điện thoại *</label>
                <input
                  id="cta-phone"
                  v-model="form.phone"
                  type="tel"
                  placeholder="0912 345 678"
                  required
                />
              </div>
            </div>

            <div class="form-row">
              <div class="form-field">
                <label for="cta-email">Email *</label>
                <input
                  id="cta-email"
                  v-model="form.email"
                  type="email"
                  placeholder="minhanh@gmail.com"
                  required
                />
              </div>

              <div class="form-field">
                <label for="cta-date">Ngày cưới dự kiến</label>
                <input
                  id="cta-date"
                  v-model="form.weddingDate"
                  type="date"
                />
              </div>
            </div>

            <div class="form-field">
              <label for="cta-msg">Chia sẻ mong muốn của hai bạn</label>
              <textarea
                id="cta-msg"
                v-model="form.message"
                rows="4"
                placeholder="Phong cách chụp, địa điểm yêu thích hoặc gói cưới bạn đang cân nhắc..."
              ></textarea>
            </div>

            <button
              type="submit"
              class="btn-vintage submit-btn"
              :disabled="isSubmitting"
            >
              <span v-if="!isSubmitting">Gửi yêu cầu tư vấn</span>
              <span v-else>
                <i class="fa-solid fa-spinner fa-spin q-mr-xs"></i>
                Đang gửi thông tin...
              </span>
            </button>
          </form>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { ref, reactive } from 'vue'
import { useQuasar } from 'quasar'
import SectionTitle from '@/components/common/SectionTitle.vue'
import { sendContactEmail } from '@/services/homeService'

const $q = useQuasar()
const isSubmitting = ref(false)

const form = reactive({
  fullName: '',
  phone: '',
  email: '',
  weddingDate: '',
  message: ''
})

const handleSubmit = async () => {
  if (!form.fullName.trim() || !form.phone.trim() || !form.email.trim()) {
    $q.notify({
      type: 'warning',
      message: 'Vui lòng điền đầy đủ Họ tên, Số điện thoại và Email.',
      position: 'top',
      icon: 'fa-solid fa-circle-exclamation',
      timeout: 3000
    })
    return
  }

  isSubmitting.value = true

  try {
    const payload = {
      nameCutomer: form.fullName.trim(),
      phoneNumber: form.phone.trim(),
      emailCustomer: form.email.trim(),
      dataWedding: form.weddingDate ? new Date(form.weddingDate).toISOString() : new Date().toISOString(),
      note: form.message.trim()
    }

    const response = await sendContactEmail(payload)

    if (response && response.status) {
      $q.notify({
        type: 'positive',
        message: `Cảm ơn ${form.fullName}! Hỷ Sự Studio đã nhận được lời nhắn và sẽ liên hệ sớm nhất.`,
        position: 'top',
        icon: 'fa-solid fa-circle-check',
        timeout: 4500
      })

      form.fullName = ''
      form.phone = ''
      form.email = ''
      form.weddingDate = ''
      form.message = ''
    } else {
      $q.notify({
        type: 'negative',
        message: response?.message || 'Không thể gửi yêu cầu lúc này. Vui lòng thử lại.',
        position: 'top',
        timeout: 3500
      })
    }
  } catch (err: unknown) {
    console.error('Lỗi khi gửi email liên hệ:', err)
    const errorObj = err as { response?: { data?: { message?: string } }; message?: string }
    $q.notify({
      type: 'negative',
      message: errorObj.response?.data?.message || 'Có lỗi xảy ra khi gửi thông tin. Vui lòng kiểm tra lại.',
      position: 'top',
      timeout: 3500
    })
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style lang="scss" scoped>
.contact-section {
  padding: clamp(40px, 6vw, 72px) 0 44px;
  background: transparent;
}

.stationery-split {
  display: grid;
  grid-template-columns: 1fr 1.1fr;
  gap: clamp(28px, 5vw, 64px);
  align-items: start;

  @media (max-width: 920px) {
    grid-template-columns: 1fr;
    gap: 32px;
  }
}

.studio-details {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 20px 24px;
  background: rgba(255, 255, 255, 0.9);
  border: 1px solid var(--color-border-light);
  border-radius: 20px;
  box-shadow: var(--shadow-card);
  margin-bottom: 20px;
}

.detail-row {
  display: grid;
  grid-template-columns: 112px 1fr;
  gap: 12px;
  font-size: 0.9rem;
  line-height: 1.55;

  @media (max-width: 480px) {
    grid-template-columns: 1fr;
    gap: 2px;
  }

  .detail-label {
    color: var(--color-muted);
    font-weight: 400;
  }

  .detail-val {
    color: var(--color-ink);
    font-weight: 400;
  }
}

.studio-portrait {
  overflow: hidden;
  border-radius: 20px;
  box-shadow: var(--shadow-card);

  .portrait-img {
    width: 100%;
    aspect-ratio: 16 / 9;
    object-fit: cover;
    display: block;
  }
}

.letter-form-side {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 24px;
  box-shadow: var(--shadow-card);
  padding: clamp(26px, 3.8vw, 42px);
}

.letter-form-heading {
  margin: 0 0 8px;
  font-size: clamp(1.65rem, 2.4vw, 2.1rem);
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.2;
}

.letter-form-sub {
  margin: 0 0 30px;
  font-size: 0.9rem;
  line-height: 1.65;
  color: var(--color-ink-soft);
  font-weight: 300;
}

.stationery-form {
  display: flex;
  flex-direction: column;
  gap: 22px;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.form-field {
  display: flex;
  flex-direction: column;
  gap: 6px;

  label {
    font-size: 0.82rem;
    font-weight: 500;
    color: var(--color-ink-soft);
  }

  input,
  textarea {
    width: 100%;
    padding: 10px 2px;
    background: transparent;
    border: none;
    border-bottom: 1px solid var(--color-border-dark);
    border-radius: 0;
    font-family: var(--font-sans);
    font-size: 0.94rem;
    color: var(--color-ink);
    outline: none;
    transition: border-color 0.25s ease;

    &::placeholder {
      color: var(--color-muted);
      font-weight: 300;
    }

    &:focus {
      border-bottom-color: var(--color-burgundy);
    }
  }

  textarea {
    resize: vertical;
  }
}

.submit-btn {
  margin-top: 8px;
  padding: 14px 28px;
  font-size: 0.94rem;
  font-weight: 500;
  cursor: pointer;
  align-self: flex-start;

  @media (max-width: 600px) {
    width: 100%;
    align-self: stretch;
  }
}
</style>
