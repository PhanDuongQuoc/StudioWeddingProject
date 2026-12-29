<template>
  <!-- =================================================================
       TEMPLATE 3: SONG HỶ ĐỎ SON TRUYỀN THỐNG — Thiệp Hồng Mỹ Thuật
       Imperial crimson wax-seal envelope, antique-gold corner fretwork,
       arched ceremonial portrait, symmetrical elder-friendly typography,
       visual crimson calendar, framed Lightbox gallery, Gift QR popup.
       ================================================================= -->
  <article class="classic-red" :class="{ 'envelope-locked': !envelopeOpened }">
    <WeddingEnvelopeOverlay
      :opened="envelopeOpened"
      theme="classic-red"
      :groom-name="groomName"
      :bride-name="brideName"
      :guest-name="resolvedGuestName"
      :event-date-label="formattedEventDate"
      @open="openEnvelope"
    />

    <!-- 1. CEREMONIAL CRIMSON & GOLD FOLDING CARD HERO -->
    <header class="cr-hero" :class="{ 'is-entered': envelopeOpened }">
      <button
        v-if="showEnvelope"
        type="button"
        class="cr-replay-env"
        title="Xem lại hiệu ứng mở phong bì"
        @click="replayEnvelope"
      >
        <i class="fa-regular fa-envelope"></i>
      </button>

      <div class="cr-gold-frame">
        <!-- Minimal Architectural Gold Corner Ornaments -->
        <svg class="cr-corner tl" viewBox="0 0 36 36" fill="none" aria-hidden="true">
          <path d="M1 35V1H35M8 35V8H35" stroke="#D6AD66" stroke-width="1.2" />
        </svg>
        <svg class="cr-corner tr" viewBox="0 0 36 36" fill="none" aria-hidden="true">
          <path d="M1 35V1H35M8 35V8H35" stroke="#D6AD66" stroke-width="1.2" />
        </svg>
        <svg class="cr-corner bl" viewBox="0 0 36 36" fill="none" aria-hidden="true">
          <path d="M1 35V1H35M8 35V8H35" stroke="#D6AD66" stroke-width="1.2" />
        </svg>
        <svg class="cr-corner br" viewBox="0 0 36 36" fill="none" aria-hidden="true">
          <path d="M1 35V1H35M8 35V8H35" stroke="#D6AD66" stroke-width="1.2" />
        </svg>

        <div class="cr-seal font-chinese" aria-hidden="true">囍</div>
        <p class="cr-guest-line">Trân trọng kính mời {{ resolvedGuestName }}</p>
        <p class="cr-ceremony-line">{{ content.headline }}</p>

        <h1 class="cr-names font-serif">
          <span>{{ groomName || 'Quốc Bảo' }}</span>
          <span class="cr-amp">&amp;</span>
          <span>{{ brideName || 'Minh Anh' }}</span>
        </h1>

        <p v-if="formattedEventDateLong" class="cr-date">{{ formattedEventDateLong }}</p>
        <p v-if="venueName" class="cr-venue">{{ venueName }}</p>

        <figure class="cr-arch-portrait">
          <img :src="coverPhoto" :alt="`${groomName} & ${brideName}`" />
        </figure>

        <blockquote v-if="content.quote" class="cr-quote font-serif">
          “{{ content.quote }}”
        </blockquote>
      </div>
    </header>

    <!-- 2. SYMMETRICAL TWO FAMILIES TRIBUTE -->
    <section class="cr-section">
      <div class="cr-wrap">
        <h2 class="cr-h2 font-serif">Trân trọng kính báo</h2>

        <div v-reveal="'stagger'" class="cr-family-grid">
          <div class="cr-family-card">
            <span class="cr-family-tag">Ông Bà Nhà Trai</span>
            <p v-if="content.groomParents" class="cr-parents">{{ content.groomParents }}</p>
            <div class="cr-gold-rule"></div>
            <h3 class="cr-person font-serif">{{ groomName || 'Quốc Bảo' }}</h3>
            <p v-if="content.groomBio" class="cr-bio">{{ content.groomBio }}</p>
          </div>

          <div class="cr-family-card">
            <span class="cr-family-tag">Ông Bà Nhà Gái</span>
            <p v-if="content.brideParents" class="cr-parents">{{ content.brideParents }}</p>
            <div class="cr-gold-rule"></div>
            <h3 class="cr-person font-serif">{{ brideName || 'Minh Anh' }}</h3>
            <p v-if="content.brideBio" class="cr-bio">{{ content.brideBio }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- 3. VISUAL CRIMSON WEDDING CALENDAR + COUNTDOWN -->
    <section v-reveal="'scale'" class="cr-section cr-silk">
      <div class="cr-wrap">
        <h2 class="cr-h2 font-serif">Ngày lành tháng tốt</h2>
        <WeddingCalendarWidget
          :calendar="calendarData"
          :countdown="countdown"
          theme="classic-red"
        />
      </div>
    </section>

    <!-- 4. SCHEDULE CEREMONY CARDS -->
    <section v-if="content.scheduleEvents.length > 0" class="cr-section">
      <div class="cr-wrap">
        <h2 class="cr-h2 font-serif">Nghi lễ &amp; Tiệc cưới</h2>

        <div v-reveal="'stagger'" class="cr-schedule-grid">
          <article
            v-for="(ev, idx) in content.scheduleEvents"
            :key="idx"
            class="cr-schedule-card"
          >
            <span class="cr-ev-time">{{ ev.time || '18:00' }} — {{ ev.date || formattedEventDate }}</span>
            <h3 class="cr-ev-name font-serif">{{ ev.name }}</h3>
            <p class="cr-ev-venue">{{ ev.venue }}</p>
            <p v-if="ev.address" class="cr-ev-addr">{{ ev.address }}</p>
            <a
              v-if="ev.mapUrl"
              :href="ev.mapUrl"
              target="_blank"
              rel="noopener noreferrer"
              class="cr-map-btn"
            >
              Xem chỉ đường bản đồ
            </a>
          </article>
        </div>
      </div>
    </section>

    <!-- 5. FRAMED HEIRLOOM GALLERY (CLICK -> LIGHTBOX) -->
    <section v-if="resolvedGallery.length > 0" class="cr-section cr-silk">
      <div class="cr-wrap">
        <h2 class="cr-h2 font-serif">Album hình cưới</h2>
        <p class="cr-lead">Chạm vào từng bức hình để xem cỡ lớn</p>

        <div v-reveal="'stagger'" class="cr-gallery">
          <figure
            v-for="(imgUrl, idx) in resolvedGallery"
            :key="`${imgUrl}-${idx}`"
            class="cr-photo-frame"
            @click="openLightbox(idx)"
          >
            <img :src="imgUrl" :alt="`Ảnh cưới ${idx + 1}`" loading="lazy" />
          </figure>
        </div>
      </div>
    </section>

    <!-- 6. LOVE STORY -->
    <section v-if="content.storyMilestones.length > 0" class="cr-section">
      <div class="cr-wrap cr-narrow">
        <h2 class="cr-h2 font-serif">Chặng đường nên duyên</h2>

        <div v-reveal="'stagger'" class="cr-story-stack">
          <article
            v-for="(item, idx) in content.storyMilestones"
            :key="idx"
            class="cr-story-card"
          >
            <span class="cr-story-date">{{ item.date }}</span>
            <h3 class="cr-story-title font-serif">{{ item.title }}</h3>
            <p class="cr-story-desc">{{ item.description }}</p>
          </article>
        </div>
      </div>
    </section>

    <!-- 7. DISCREET GIFT BOX CALLOUT -->
    <section v-if="hasBankGift" class="cr-section cr-silk">
      <div class="cr-wrap cr-narrow cr-center">
        <h2 class="cr-h2 font-serif">Hộp mừng cưới trực tuyến</h2>
        <p class="cr-lead">
          Nếu quý vị ở xa không tiện tham dự, có thể gửi chút tình cảm chúc phúc tới cô dâu chú rể qua mã VietQR.
        </p>
        <button type="button" class="cr-submit-btn" @click="giftModalOpen = true">
          Mở hộp mừng cưới (VietQR)
        </button>
      </div>
    </section>

    <!-- 8. RSVP -->
    <section class="cr-section">
      <div class="cr-wrap cr-narrow">
        <h2 class="cr-h2 font-serif">Xác nhận tham dự tiệc cưới</h2>
        <p class="cr-lead">
          Kính mong quý vị xác nhận tham dự để gia đình hai họ đón tiếp chu đáo nhất.
        </p>

        <div v-if="rsvpDoneMessage" class="cr-done">{{ rsvpDoneMessage }}</div>

        <form v-else class="cr-form" @submit.prevent="handleRsvpSubmit">
          <div class="cr-row-2">
            <label class="cr-field">
              <span>Họ và tên quý khách *</span>
              <input v-model="rsvpForm.guestName" type="text" required placeholder="Nguyễn Hải Đăng" />
            </label>
            <label class="cr-field">
              <span>Số điện thoại</span>
              <input v-model="rsvpForm.phone" type="tel" placeholder="0909 123 456" />
            </label>
          </div>

          <div class="cr-row-3">
            <label class="cr-field">
              <span>Khách mời phía</span>
              <select v-model="rsvpForm.guestSide">
                <option value="BOTH">Cả hai gia đình</option>
                <option value="GROOM">Nhà trai</option>
                <option value="BRIDE">Nhà gái</option>
              </select>
            </label>
            <label class="cr-field">
              <span>Trạng thái</span>
              <select v-model="rsvpForm.attendanceStatus">
                <option value="ATTENDING">Sẽ tham dự</option>
                <option value="MAYBE">Đang sắp xếp</option>
                <option value="DECLINED">Rất tiếc bận</option>
              </select>
            </label>
            <label class="cr-field">
              <span>Số người tham dự</span>
              <input
                v-model.number="rsvpForm.guestCount"
                type="number"
                min="0"
                max="20"
                :disabled="rsvpForm.attendanceStatus === 'DECLINED'"
              />
            </label>
          </div>

          <label class="cr-field">
            <span>Ghi chú (ăn chay, có trẻ nhỏ...)</span>
            <input v-model="rsvpForm.note" type="text" placeholder="Không bắt buộc" />
          </label>

          <p v-if="rsvpErrorMessage" class="cr-err">{{ rsvpErrorMessage }}</p>

          <button type="submit" class="cr-submit-btn" :disabled="isSubmittingRsvp || isPreview">
            {{ isPreview ? 'Bản xem trước' : isSubmittingRsvp ? 'Đang gửi...' : 'Gửi xác nhận tham dự' }}
          </button>
        </form>
      </div>
    </section>

    <!-- 9. WISHES -->
    <section class="cr-section cr-silk">
      <div class="cr-wrap cr-narrow">
        <h2 class="cr-h2 font-serif">Sổ lưu bút chúc phúc</h2>

        <form class="cr-form" @submit.prevent="handleWishSubmit">
          <div class="cr-row-2">
            <label class="cr-field">
              <span>Họ tên của bạn *</span>
              <input v-model="wishForm.guestName" type="text" required placeholder="Trần Minh Quân" />
            </label>
            <label class="cr-field">
              <span>Mối quan hệ</span>
              <input v-model="wishForm.relationship" type="text" placeholder="Họ hàng, Bạn thân..." />
            </label>
          </div>
          <label class="cr-field">
            <span>Lời chúc mừng *</span>
            <textarea v-model="wishForm.message" rows="3" required placeholder="Kính chúc hai bạn trăm năm hạnh phúc..."></textarea>
          </label>
          <p v-if="wishErrorMessage" class="cr-err">{{ wishErrorMessage }}</p>
          <button type="submit" class="cr-submit-btn" :disabled="isSubmittingWish || isPreview">
            {{ isPreview ? 'Bản xem trước' : isSubmittingWish ? 'Đang gửi...' : 'Gửi lời chúc phúc' }}
          </button>
        </form>

        <div v-if="localWishes.length > 0" class="cr-wishes">
          <article v-for="w in localWishes" :key="w.wishId" class="cr-wish-card">
            <div class="cr-wish-head">
              <strong>{{ w.guestName }}</strong>
              <span v-if="w.relationship">{{ w.relationship }}</span>
            </div>
            <p>{{ w.message }}</p>
          </article>
        </div>
      </div>
    </section>

    <footer class="cr-footer">
      <span class="font-serif">Thiệp hồng điện tử — Hỷ Sự Studio</span>
    </footer>

    <WeddingInteractiveOverlays
      :gallery="resolvedGallery"
      :lightbox-index="lightboxIndex"
      :gift-open="giftModalOpen"
      :groom-name="groomName"
      :bride-name="brideName"
      :groom-bank="content.groomBank"
      :bride-bank="content.brideBank"
      :groom-qr-url="groomQrUrl"
      :bride-qr-url="brideQrUrl"
      @close-lightbox="closeLightbox"
      @prev-lightbox="prevLightbox"
      @next-lightbox="nextLightbox"
      @close-gift="giftModalOpen = false"
    />
  </article>
</template>

<script setup lang="ts">
import { toRef } from 'vue'
import { useWeddingInvitation, type WeddingTemplateProps } from './useWeddingInvitation'
import WeddingEnvelopeOverlay from './parts/WeddingEnvelopeOverlay.vue'
import WeddingCalendarWidget from './parts/WeddingCalendarWidget.vue'
import WeddingInteractiveOverlays from './parts/WeddingInteractiveOverlays.vue'

const props = withDefaults(defineProps<WeddingTemplateProps>(), {
  slug: '',
  eventDate: null,
  venueName: null,
  coverImageUrl: null,
  wishes: () => [],
  isPreview: false,
  showEnvelope: false,
  guestName: ''
})

const {
  resolvedGuestName,
  envelopeOpened,
  openEnvelope,
  replayEnvelope,
  coverPhoto,
  resolvedGallery,
  formattedEventDate,
  formattedEventDateLong,
  calendarData,
  countdown,
  groomQrUrl,
  brideQrUrl,
  hasBankGift,
  giftModalOpen,
  lightboxIndex,
  openLightbox,
  closeLightbox,
  prevLightbox,
  nextLightbox,
  rsvpForm,
  isSubmittingRsvp,
  rsvpDoneMessage,
  rsvpErrorMessage,
  handleRsvpSubmit,
  localWishes,
  wishForm,
  isSubmittingWish,
  wishErrorMessage,
  handleWishSubmit
} = useWeddingInvitation('classic-red', props, toRef(props, 'wishes'))
</script>

<style lang="scss" scoped>
.classic-red {
  position: relative;
  background-color: #FFFDF8;
  color: #241614;
  font-family: var(--font-sans);

  &.envelope-locked {
    min-height: 620px;
    max-height: 100vh;
    overflow: hidden;
  }
}

.cr-wrap {
  width: 100%;
  max-width: 900px;
  margin: 0 auto;
  padding: 0 clamp(18px, 4.5vw, 40px);

  &.cr-narrow {
    max-width: 660px;
  }
}

.cr-center {
  text-align: center;
}

/* --- 1. IMPERIAL CRIMSON & GOLD HERO --- */
.cr-hero {
  position: relative;
  background-color: #7D1316;
  color: #FFF9EE;
  padding: clamp(20px, 4vw, 38px);
}

.cr-replay-env {
  position: absolute;
  top: 20px;
  right: 20px;
  z-index: 4;
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 1px solid rgba(214, 173, 102, 0.55);
  background-color: rgba(88, 12, 15, 0.65);
  color: #F4D89E;
  cursor: pointer;
}

.cr-gold-frame {
  position: relative;
  max-width: 780px;
  margin: 0 auto;
  padding: clamp(34px, 6vw, 60px) clamp(20px, 5vw, 48px);
  border: 1px solid rgba(214, 173, 102, 0.52);
  text-align: center;
  background-color: rgba(110, 16, 19, 0.42);
}

.cr-corner {
  position: absolute;
  width: 28px;
  height: 28px;

  &.tl { top: 8px; left: 8px; }
  &.tr { top: 8px; right: 8px; transform: rotate(90deg); }
  &.br { bottom: 8px; right: 8px; transform: rotate(180deg); }
  &.bl { bottom: 8px; left: 8px; transform: rotate(270deg); }
}

.cr-seal {
  width: 58px;
  height: 58px;
  margin: 0 auto 14px;
  border-radius: 50%;
  border: 1.5px solid #D6AD66;
  color: #F4D89E;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 1.75rem;
  box-shadow: 0 0 0 0 rgba(214, 173, 102, 0.35);
  animation: crGoldGlow 3.2s ease-in-out infinite;
}

@keyframes crGoldGlow {
  0%,
  100% {
    box-shadow: 0 0 0 0 rgba(214, 173, 102, 0.25);
  }
  50% {
    box-shadow: 0 0 0 10px rgba(214, 173, 102, 0);
  }
}

.cr-arch-portrait {
  opacity: 0;
  transform: scale(0.95) translateY(14px);
  transition:
    opacity 620ms cubic-bezier(0.22, 1, 0.36, 1) 180ms,
    transform 680ms cubic-bezier(0.22, 1, 0.36, 1) 180ms;
}

.cr-hero.is-entered .cr-arch-portrait {
  opacity: 1;
  transform: scale(1) translateY(0);
}

.cr-guest-line {
  margin: 0 0 6px;
  font-size: 0.86rem;
  color: #FFF4DD;
}

.cr-ceremony-line {
  margin: 0 0 12px;
  font-size: 0.9rem;
  color: #F4D89E;
}

.cr-names {
  margin: 0;
  font-size: clamp(2.5rem, 5.8vw, 4.1rem);
  font-weight: 400;
  line-height: 1.1;
  color: #FFFDF8;
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 6px 16px;

  .cr-amp {
    color: #E2BE7A;
    font-style: italic;
  }
}

.cr-date {
  margin: 14px 0 4px;
  font-size: 0.98rem;
  color: #F4D89E;
  text-transform: capitalize;
}

.cr-venue {
  margin: 0;
  font-size: 0.88rem;
  color: rgba(255, 249, 238, 0.88);
}

.cr-arch-portrait {
  width: min(310px, 84%);
  aspect-ratio: 3 / 4;
  margin: 28px auto 22px;
  padding: 8px;
  border: 1.5px solid rgba(214, 173, 102, 0.72);
  border-radius: 170px 170px 6px 6px;
  overflow: hidden;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    border-radius: 164px 164px 4px 4px;
  }
}

.cr-quote {
  margin: 0 auto;
  max-width: 46ch;
  font-size: 1.12rem;
  line-height: 1.55;
  font-style: italic;
  color: #F9EBD0;
}

/* --- SECTIONS --- */
.cr-section {
  padding: clamp(46px, 7vw, 78px) 0;
  border-bottom: 1px solid rgba(155, 29, 32, 0.14);

  &.cr-silk {
    background-color: #F9F2E8;
  }
}

.cr-h2 {
  margin: 0 0 24px;
  text-align: center;
  font-size: clamp(1.85rem, 3.6vw, 2.45rem);
  font-weight: 500;
  color: #8E191C;
}

.cr-lead {
  margin: -10px auto 26px;
  max-width: 54ch;
  text-align: center;
  font-size: 0.92rem;
  color: #63514C;
  line-height: 1.6;
}

/* --- TWO FAMILIES --- */
.cr-family-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 20px;

  @media (max-width: 620px) {
    grid-template-columns: 1fr;
  }
}

.cr-family-card {
  padding: 28px 24px;
  background-color: #FFFFFF;
  border: 1px solid rgba(182, 139, 64, 0.42);
  border-top: 3px solid #8E191C;
  text-align: center;
}

.cr-family-tag {
  display: inline-block;
  font-size: 0.84rem;
  font-weight: 600;
  color: #8E191C;
  margin-bottom: 8px;
}

.cr-parents {
  margin: 0;
  font-size: 0.92rem;
  color: #3D2B27;
}

.cr-gold-rule {
  width: 52px;
  height: 1px;
  background-color: #B68B40;
  margin: 14px auto;
}

.cr-person {
  margin: 0 0 8px;
  font-size: 1.95rem;
  font-weight: 500;
}

.cr-bio {
  margin: 0;
  font-size: 0.88rem;
  line-height: 1.6;
  color: #63514C;
}

/* --- SCHEDULE --- */
.cr-schedule-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
}

.cr-schedule-card {
  padding: 26px 22px;
  background-color: #FFFFFF;
  border: 1px solid rgba(182, 139, 64, 0.42);
  text-align: center;
}

.cr-ev-time {
  display: inline-block;
  font-size: 0.86rem;
  font-weight: 600;
  color: #8E191C;
  margin-bottom: 8px;
}

.cr-ev-name {
  margin: 0 0 8px;
  font-size: 1.55rem;
  font-weight: 500;
}

.cr-ev-venue {
  margin: 0 0 4px;
  font-size: 0.92rem;
  font-weight: 500;
}

.cr-ev-addr {
  margin: 0 0 16px;
  font-size: 0.86rem;
  color: #63514C;
}

.cr-map-btn {
  display: inline-block;
  padding: 8px 16px;
  background-color: #8E191C;
  color: #FFFDF8;
  font-size: 0.84rem;
  text-decoration: none;
  border-radius: 2px;

  &:hover {
    background-color: #6E1013;
  }
}

/* --- GALLERY --- */
.cr-gallery {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(190px, 1fr));
  gap: 14px;
}

.cr-photo-frame {
  margin: 0;
  padding: 7px;
  background-color: #FFFFFF;
  border: 1px solid rgba(182, 139, 64, 0.45);
  aspect-ratio: 4 / 5;
  cursor: pointer;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    transition: transform 0.55s ease;
  }

  &:hover img {
    transform: scale(1.03);
  }
}

/* --- STORY --- */
.cr-story-stack {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.cr-story-card {
  padding: 18px 20px;
  background-color: #FFFFFF;
  border: 1px solid rgba(182, 139, 64, 0.35);
  border-left: 3px solid #8E191C;
}

.cr-story-date {
  font-size: 0.82rem;
  font-weight: 600;
  color: #8E191C;
}

.cr-story-title {
  margin: 5px 0;
  font-size: 1.4rem;
  font-weight: 500;
}

.cr-story-desc {
  margin: 0;
  font-size: 0.9rem;
  line-height: 1.6;
  color: #63514C;
}

/* --- FORMS --- */
.cr-form {
  padding: 24px 22px;
  background-color: #FFFFFF;
  border: 1px solid rgba(182, 139, 64, 0.45);
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.cr-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.cr-row-3 {
  display: grid;
  grid-template-columns: 1fr 1fr 1fr;
  gap: 12px;

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.cr-field {
  display: flex;
  flex-direction: column;
  gap: 5px;

  span {
    font-size: 0.82rem;
    color: #54413C;
  }

  input,
  select,
  textarea {
    width: 100%;
    padding: 9px 11px;
    font-family: var(--font-sans);
    font-size: 0.9rem;
    color: #241614;
    background-color: #FFFDF8;
    border: 1px solid rgba(182, 139, 64, 0.48);
    outline: none;

    &:focus {
      border-color: #8E191C;
    }
  }
}

.cr-submit-btn {
  padding: 11px 24px;
  background-color: #8E191C;
  color: #FFFDF8;
  border: none;
  font-family: var(--font-sans);
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;

  &:hover:not(:disabled) {
    background-color: #6E1013;
  }

  &:disabled {
    opacity: 0.55;
    cursor: not-allowed;
  }
}

.cr-done {
  padding: 18px 20px;
  text-align: center;
  background-color: #FFFFFF;
  border: 1px solid #8E191C;
}

.cr-err {
  margin: 0;
  font-size: 0.84rem;
  color: #8E191C;
}

/* --- WISHES --- */
.cr-wishes {
  margin-top: 20px;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.cr-wish-card {
  padding: 16px 18px;
  background-color: #FFFFFF;
  border: 1px solid rgba(182, 139, 64, 0.36);

  .cr-wish-head {
    display: flex;
    justify-content: space-between;
    gap: 8px;
    margin-bottom: 6px;

    span {
      font-size: 0.8rem;
      color: #8E191C;
    }
  }

  p {
    margin: 0;
    font-size: 0.9rem;
    line-height: 1.55;
    color: #54413C;
  }
}

.cr-footer {
  padding: 26px 18px;
  background-color: #7D1316;
  color: #F4D89E;
  text-align: center;
  font-size: 0.9rem;
}
</style>
