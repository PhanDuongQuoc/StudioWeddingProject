<template>
  <div class="contact-page">
    <!-- Top Breadcrumb Bar -->
    <section class="page-breadcrumb-bar">
      <div class="studio-container">
        <nav class="breadcrumb-trail" aria-label="Breadcrumb">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <span class="sep">/</span>
          <span class="current-crumb">Liên hệ</span>
        </nav>
      </div>
    </section>

    <main class="contact-main studio-container">
      <!-- Romantic Editorial Header -->
      <header class="page-masthead">
        <div class="masthead-left">
          <span class="script-kicker">Gửi lời hẹn tư vấn...</span>
          <h1 class="masthead-title font-serif">
            Liên Hệ Phòng Ảnh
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
          Chia sẻ ngày cưới dự kiến và mong muốn của hai bạn — Hỷ Sự Studio sẽ chuẩn bị tư vấn chi tiết trong vòng 24 giờ.
        </p>
      </header>

      <!-- Main Editorial 2-Column Split -->
      <div class="contact-grid">
        <!-- Left: Stationery Consultation Sheet -->
        <section class="stationery-sheet">
          <div class="sheet-head">
            <div>
              <span class="sheet-kicker">PHIẾU HẸN TƯ VẤN · 預約單</span>
              <h2 class="sheet-title font-serif">Gửi Yêu Cầu Tư Vấn</h2>
            </div>
            <span class="sheet-seal font-chinese" aria-hidden="true">囍</span>
          </div>

          <form @submit.prevent="handleSubmit" class="consultation-form">
            <div class="form-row-2">
              <div class="form-field">
                <label class="field-label" for="contact-name">Họ và tên <span class="req">*</span></label>
                <input
                  id="contact-name"
                  v-model="form.fullName"
                  type="text"
                  class="editorial-input"
                  placeholder="Ví dụ: Nguyễn Minh Anh"
                  required
                />
              </div>

              <div class="form-field">
                <label class="field-label" for="contact-phone">Số điện thoại <span class="req">*</span></label>
                <input
                  id="contact-phone"
                  v-model="form.phone"
                  type="tel"
                  class="editorial-input"
                  placeholder="0912 345 678"
                  required
                />
              </div>
            </div>

            <div class="form-row-2">
              <div class="form-field">
                <label class="field-label" for="contact-email">Email liên hệ</label>
                <input
                  id="contact-email"
                  v-model="form.email"
                  type="email"
                  class="editorial-input"
                  placeholder="email@example.com"
                />
              </div>

              <div class="form-field">
                <label class="field-label" for="contact-date">Ngày cưới dự kiến</label>
                <input
                  id="contact-date"
                  v-model="form.weddingDate"
                  type="date"
                  class="editorial-input"
                />
              </div>
            </div>

            <div class="form-field">
              <label class="field-label" for="contact-note">Chia sẻ về mong muốn của bạn</label>
              <textarea
                id="contact-note"
                v-model="form.message"
                rows="5"
                class="editorial-textarea"
                placeholder="Gói chụp bạn quan tâm, phong cách trang phục, bối cảnh Sài Gòn hay phim trường..."
              ></textarea>
            </div>

            <div class="form-footer">
              <p class="form-note">Thông tin của bạn được bảo mật và chỉ dùng để liên hệ tư vấn lịch chụp.</p>
              <button
                type="submit"
                class="btn-vintage submit-btn"
                :disabled="isSubmitting"
              >
                <span v-if="!isSubmitting">Gửi yêu cầu tư vấn</span>
                <span v-else class="loading-state">
                  <i class="fa-solid fa-spinner fa-spin"></i>
                  <span>Đang gửi yêu cầu...</span>
                </span>
              </button>
            </div>
          </form>
        </section>

        <!-- Right: Editorial Portrait + Concierge Details + Map -->
        <aside class="studio-concierge">
          <figure class="concierge-portrait">
            <img
              src="https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=900&q=80"
              alt="Không gian Hỷ Sự Studio"
              class="portrait-img film-photo"
              loading="lazy"
            />
            <span class="vertical-colophon font-chinese">喜事 · 百年好合</span>
          </figure>

          <div class="concierge-ledger">
            <div class="ledger-item">
              <span class="item-label">Địa chỉ phòng ảnh</span>
              <span class="item-val">123 Nguyễn Văn Cừ, Quận 5, TP. Hồ Chí Minh</span>
            </div>
            <div class="ledger-item">
              <span class="item-label">Hotline tư vấn</span>
              <a href="tel:+84912345678" class="item-val item-link">+84 912 345 678</a>
            </div>
            <div class="ledger-item">
              <span class="item-label">Thư điện tử</span>
              <a href="mailto:hello@weddingstudio.vn" class="item-val item-link">hello@weddingstudio.vn</a>
            </div>
            <div class="ledger-item">
              <span class="item-label">Giờ đón khách</span>
              <span class="item-val">08:00 — 20:00 (Thứ 2 — Chủ Nhật)</span>
            </div>
          </div>

          <div class="map-frame">
            <iframe
              src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3919.6512356598586!2d106.68002637480546!3d10.76133998938634!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752f1b7c3ed289%3A0xa06651894598e488!2zMTIzIMSQLiBOZ3V54buFbiBWxINuIEPhu6ssIFBoxrDhu51uZyA0LCBRdeG6rW4gNSwgSOG7kyBDaMOtIE1pbmgsIFZp4buHdCBOYW0!5e0!3m2!1svi!2s!4v1710000000000!5m2!1svi!2s"
              class="map-iframe"
              :allowfullscreen="true"
              loading="lazy"
              referrerpolicy="no-referrer-when-downgrade"
              title="Bản đồ chỉ đường đến Hỷ Sự Studio"
            ></iframe>
          </div>
        </aside>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useQuasar } from 'quasar'
import { sendContactEmail } from '@/services/homeService'

const $q = useQuasar()
const isSubmitting = ref(false)

const form = reactive({
  fullName: '',
  phone: '',
  email: '',
  weddingDate: '',
  message: '',
})

async function handleSubmit() {
  if (!form.fullName.trim() || !form.phone.trim()) {
    $q.notify({
      type: 'warning',
      message: 'Vui lòng nhập Họ tên và Số điện thoại liên hệ.',
      position: 'top',
      timeout: 2500,
    })
    return
  }

  isSubmitting.value = true

  try {
    const payload = {
      nameCutomer: form.fullName.trim(),
      phoneNumber: form.phone.trim(),
      emailCustomer: form.email.trim() || 'khachhang@weddingstudio.vn',
      dataWedding: form.weddingDate ? new Date(form.weddingDate).toISOString() : new Date().toISOString(),
      note: form.message.trim(),
    }

    const response = await sendContactEmail(payload)

    if (response && response.status) {
      $q.notify({
        type: 'positive',
        message: `Cảm ơn bạn ${form.fullName}! Hỷ Sự Studio đã nhận được yêu cầu tư vấn và sẽ liên hệ trong thời gian sớm nhất.`,
        position: 'top',
        timeout: 4000,
      })

      form.fullName = ''
      form.phone = ''
      form.email = ''
      form.weddingDate = ''
      form.message = ''
    } else {
      $q.notify({
        type: 'negative',
        message: response?.message || 'Không thể gửi yêu cầu lúc này. Vui lòng thử lại!',
        position: 'top',
        timeout: 3000,
      })
    }
  } catch (err: unknown) {
    console.error('Lỗi khi gửi email liên hệ:', err)
    const errorObj = err as { response?: { data?: { message?: string } }; message?: string }
    $q.notify({
      type: 'negative',
      message: errorObj.response?.data?.message || 'Có lỗi xảy ra khi gửi thông tin. Vui lòng kiểm tra lại!',
      position: 'top',
      timeout: 3000,
    })
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style lang="scss" scoped>
.contact-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
  padding-bottom: 64px;
}

.page-breadcrumb-bar {
  display: none;
}

.contact-main {
  padding-top: 20px;
}

// Masthead
.page-masthead {
  display: grid;
  grid-template-columns: minmax(0, 1.15fr) minmax(0, 0.85fr);
  gap: 18px 40px;
  align-items: end;
  margin-bottom: 28px;

  @media (max-width: 840px) {
    grid-template-columns: 1fr;
    gap: 12px;
  }

  .masthead-title {
    font-size: clamp(2.15rem, 3.6vw, 3.05rem);
    font-weight: 500;
    line-height: 1.08;
    margin: 0;
    color: var(--color-ink);
  }

  .masthead-lead {
    font-size: 0.92rem;
    line-height: 1.65;
    color: var(--color-ink-soft);
    margin: 0;
  }
}

// Main 2-Column Editorial Split
.contact-grid {
  display: grid;
  grid-template-columns: minmax(0, 1.15fr) minmax(0, 0.85fr);
  gap: clamp(22px, 3.5vw, 36px);
  align-items: start;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

// Left: Stationery Form
.stationery-sheet {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 24px;
  box-shadow: var(--shadow-card);
  padding: clamp(26px, 3.8vw, 42px);

  .sheet-head {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: 16px;
    padding-bottom: 22px;
    margin-bottom: 28px;
    border-bottom: 1px solid var(--color-border-light);

    .sheet-kicker {
      display: block;
      font-size: 0.7rem;
      letter-spacing: 0.16em;
      color: var(--color-muted);
      margin-bottom: 6px;
    }

    .sheet-title {
      font-size: 1.75rem;
      font-weight: 500;
      margin: 0;
      color: var(--color-ink);
    }

    .sheet-seal {
      width: 36px;
      height: 36px;
      background-color: var(--color-burgundy);
      color: var(--color-ivory-on-dark);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1rem;
      flex-shrink: 0;
    }
  }

  .consultation-form {
    display: flex;
    flex-direction: column;
    gap: 20px;
  }

  .form-row-2 {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    gap: 18px;

    @media (max-width: 600px) {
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
      background-color: #FFFFFF;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      padding: 11px 14px;
      font-family: var(--font-sans);
      font-size: 0.9rem;
      color: var(--color-ink);
      transition: border-color 0.2s ease, box-shadow 0.2s ease;

      &:focus {
        outline: none;
        border-color: var(--color-burgundy);
        box-shadow: 0 0 0 2px rgba(155, 29, 32, 0.08);
      }

      &::placeholder {
        color: var(--color-muted);
      }
    }

    .editorial-textarea {
      resize: vertical;
      line-height: 1.65;
    }
  }

  .form-footer {
    display: flex;
    flex-direction: column;
    gap: 14px;
    padding-top: 8px;

    .form-note {
      font-size: 0.78rem;
      color: var(--color-muted);
      margin: 0;
    }

    .submit-btn {
      width: 100%;
      padding: 13px 24px;
      font-size: 0.92rem;
      font-weight: 500;

      .loading-state {
        display: inline-flex;
        align-items: center;
        gap: 8px;
      }

      &:disabled {
        opacity: 0.65;
        cursor: not-allowed;
      }
    }
  }
}

// Right: Concierge Column
.studio-concierge {
  display: flex;
  flex-direction: column;
  gap: 24px;

  .concierge-portrait {
    position: relative;
    margin: 0;
    aspect-ratio: 16 / 10;
    overflow: hidden;
    border: 1px solid var(--color-border);
    background-color: var(--color-paper-dark);

    .portrait-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .vertical-colophon {
      position: absolute;
      top: 14px;
      right: 14px;
      writing-mode: vertical-rl;
      background-color: rgba(155, 29, 32, 0.92);
      color: var(--color-ivory-on-dark);
      padding: 10px 6px;
      font-size: 0.84rem;
      letter-spacing: 0.25em;
    }
  }

  .concierge-ledger {
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);
    padding: 6px 24px;

    .ledger-item {
      display: flex;
      flex-direction: column;
      gap: 3px;
      padding: 14px 0;
      border-bottom: 1px solid var(--color-border-light);

      &:last-child {
        border-bottom: none;
      }

      .item-label {
        font-size: 0.72rem;
        letter-spacing: 0.12em;
        text-transform: uppercase;
        color: var(--color-muted);
      }

      .item-val {
        font-size: 0.92rem;
        font-weight: 500;
        color: var(--color-ink);
      }

      .item-link {
        transition: color 0.2s ease;

        &:hover {
          color: var(--color-burgundy);
        }
      }
    }
  }

  .map-frame {
    width: 100%;
    height: 210px;
    border: 1px solid var(--color-border);
    overflow: hidden;
    background-color: var(--color-paper-light);

    .map-iframe {
      width: 100%;
      height: 100%;
      border: 0;
      filter: saturate(0.8) contrast(0.96);
    }
  }
}
</style>
