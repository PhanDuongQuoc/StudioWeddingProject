<template>
  <!-- =================================================================
       TEMPLATE 1: SÀI GÒN TẠP CHÍ (Korean Mobile × 1990s Editorial)
       Wax-seal ivory envelope, full-bleed soft-fade magazine cover,
       monogram greeting, visual monthly calendar, lookbook Lightbox,
       discreet Gift QR popup, underline stationery guestbook.
       ================================================================= -->
  <article class="sg-editorial" :class="{ 'envelope-locked': !envelopeOpened }">
    <WeddingEnvelopeOverlay
      :opened="envelopeOpened"
      theme="saigon-90s"
      :groom-name="groomName"
      :bride-name="brideName"
      :guest-name="resolvedGuestName"
      :event-date-label="formattedEventDate"
      @open="openEnvelope"
    />

    <!-- 1. VOGUE / KOREAN EDITORIAL FULL-BLEED COVER -->
    <header class="sg-hero" :class="{ 'is-entered': envelopeOpened }">
      <div class="sg-hero-frame">
        <img :src="coverPhoto" :alt="`${groomName} & ${brideName}`" class="sg-hero-photo" />
        <div class="sg-hero-mist"></div>

        <button
          v-if="showEnvelope"
          type="button"
          class="sg-replay-env"
          title="Xem lại hiệu ứng mở phong bì"
          @click="replayEnvelope"
        >
          <i class="fa-regular fa-envelope"></i>
        </button>

        <div class="sg-hero-top">
          <span class="sg-italic-kicker font-serif">Save the Date</span>
          <span v-if="formattedEventDate" class="sg-date-num">{{ formattedEventDate }}</span>
        </div>

        <div class="sg-hero-bottom">
          <p class="sg-guest-greet">Trân trọng kính mời {{ resolvedGuestName }}</p>
          <h1 class="sg-couple-title font-serif">
            <span>{{ groomName || 'Quốc Bảo' }}</span>
            <span class="sg-amp">&amp;</span>
            <span>{{ brideName || 'Minh Anh' }}</span>
          </h1>
          <p v-if="formattedEventDateLong" class="sg-date-line">{{ formattedEventDateLong }}</p>
          <p v-if="venueName" class="sg-venue-line">{{ venueName }}</p>
        </div>
      </div>
    </header>

    <!-- 2. MONOGRAM INVITATION LETTER & TWO FAMILIES -->
    <section v-reveal="'fade-up'" class="sg-section">
      <div class="sg-wrap sg-narrow">
        <div class="sg-monogram font-serif" aria-hidden="true">
          <span>{{ coupleInitials.groom }}</span>
          <i>&amp;</i>
          <span>{{ coupleInitials.bride }}</span>
        </div>

        <p class="sg-letter-headline">{{ content.headline }}</p>
        <blockquote v-if="content.quote" class="sg-letter-quote font-serif">
          “{{ content.quote }}”
        </blockquote>

        <div class="sg-families-box">
          <div class="sg-fam-col">
            <span class="sg-fam-label">Nhà trai</span>
            <p v-if="content.groomParents" class="sg-fam-parents">{{ content.groomParents }}</p>
            <strong class="sg-fam-child font-serif">{{ groomName || 'Quốc Bảo' }}</strong>
            <p v-if="content.groomBio" class="sg-fam-bio">{{ content.groomBio }}</p>
          </div>

          <div class="sg-fam-divider" aria-hidden="true"></div>

          <div class="sg-fam-col">
            <span class="sg-fam-label">Nhà gái</span>
            <p v-if="content.brideParents" class="sg-fam-parents">{{ content.brideParents }}</p>
            <strong class="sg-fam-child font-serif">{{ brideName || 'Minh Anh' }}</strong>
            <p v-if="content.brideBio" class="sg-fam-bio">{{ content.brideBio }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- 3. VISUAL MONTHLY WEDDING CALENDAR + COUNTDOWN -->
    <section v-reveal="'scale'" class="sg-section sg-soft-band">
      <div class="sg-wrap">
        <h2 class="sg-h2 font-serif">Ngày chung đôi</h2>
        <WeddingCalendarWidget
          :calendar="calendarData"
          :countdown="countdown"
          theme="saigon-90s"
        />
      </div>
    </section>

    <!-- 4. LOOKBOOK GALLERY WITH LIGHTBOX -->
    <section v-if="resolvedGallery.length > 0" class="sg-section">
      <div class="sg-wrap">
        <h2 class="sg-h2 font-serif">Khoảnh khắc lưu giữ</h2>
        <p class="sg-section-note">Chạm vào từng bức ảnh để xem toàn màn hình</p>

        <div v-reveal="'stagger'" class="sg-lookbook">
          <figure
            v-for="(imgUrl, idx) in resolvedGallery"
            :key="`${imgUrl}-${idx}`"
            class="sg-look-item"
            :class="{ 'is-tall': idx === 0 }"
            @click="openLightbox(idx)"
          >
            <img :src="imgUrl" :alt="`Ảnh cưới ${idx + 1}`" loading="lazy" />
          </figure>
        </div>
      </div>
    </section>

    <!-- 5. LOVE STORY CHRONICLE -->
    <section v-if="content.storyMilestones.length > 0" class="sg-section sg-soft-band">
      <div class="sg-wrap sg-narrow">
        <h2 class="sg-h2 font-serif">Chuyện tình của chúng mình</h2>

        <div v-reveal="'stagger'" class="sg-story-list">
          <article
            v-for="(item, idx) in content.storyMilestones"
            :key="idx"
            class="sg-story-item"
          >
            <span class="sg-story-date font-serif">{{ item.date }}</span>
            <div>
              <h3 class="sg-story-title font-serif">{{ item.title }}</h3>
              <p class="sg-story-desc">{{ item.description }}</p>
            </div>
          </article>
        </div>
      </div>
    </section>

    <!-- 6. SCHEDULE & GOOGLE MAPS -->
    <section v-if="content.scheduleEvents.length > 0" class="sg-section">
      <div class="sg-wrap">
        <h2 class="sg-h2 font-serif">Thời gian &amp; Địa điểm</h2>

        <div v-reveal="'stagger'" class="sg-schedule-grid">
          <article
            v-for="(ev, idx) in content.scheduleEvents"
            :key="idx"
            class="sg-schedule-card"
          >
            <span class="sg-ev-time font-serif">{{ ev.time || '18:00' }}</span>
            <span class="sg-ev-date">{{ ev.date || formattedEventDate }}</span>
            <h3 class="sg-ev-name font-serif">{{ ev.name }}</h3>
            <p class="sg-ev-venue">{{ ev.venue }}</p>
            <p v-if="ev.address" class="sg-ev-addr">{{ ev.address }}</p>
            <a
              v-if="ev.mapUrl"
              :href="ev.mapUrl"
              target="_blank"
              rel="noopener noreferrer"
              class="sg-map-link"
            >
              Xem bản đồ chỉ đường
            </a>
          </article>
        </div>
      </div>
    </section>

    <!-- 7. DISCREET GIFT BOX CALLOUT (OPENS VIETQR POPUP) -->
    <section v-if="hasBankGift" class="sg-section sg-soft-band">
      <div class="sg-wrap sg-narrow sg-center-box">
        <h2 class="sg-h2 font-serif">Gửi lời chúc &amp; Quà mừng</h2>
        <p class="sg-section-note">
          Sự hiện diện của bạn là món quà quý giá nhất. Nếu ở xa không thể chung vui trực tiếp, bạn có thể gửi quà mừng qua mã VietQR.
        </p>
        <button type="button" class="sg-gift-btn" @click="giftModalOpen = true">
          <i class="fa-solid fa-gift" aria-hidden="true"></i>
          <span>Mở hộp mừng cưới (VietQR)</span>
        </button>
      </div>
    </section>

    <!-- 8. UNDERLINE STATIONERY RSVP -->
    <section id="section-rsvp" class="sg-section">
      <div class="sg-wrap sg-narrow">
        <h2 class="sg-h2 font-serif">Xác nhận tham dự</h2>
        <p class="sg-section-note">
          Xin cho gia đình chúng mình biết sự hiện diện của bạn để sắp xếp bàn tiệc chu đáo nhất.
        </p>

        <div v-if="rsvpDoneMessage" class="sg-done-box">{{ rsvpDoneMessage }}</div>

        <form v-else class="sg-form" @submit.prevent="handleRsvpSubmit">
          <div class="sg-row-2">
            <label class="sg-field">
              <span>Họ và tên của bạn *</span>
              <input v-model="rsvpForm.guestName" type="text" required placeholder="Nguyễn Hải Đăng" />
            </label>
            <label class="sg-field">
              <span>Số điện thoại</span>
              <input v-model="rsvpForm.phone" type="tel" placeholder="0909 123 456" />
            </label>
          </div>

          <div class="sg-row-3">
            <label class="sg-field">
              <span>Khách mời phía</span>
              <select v-model="rsvpForm.guestSide">
                <option value="BOTH">Cả hai gia đình</option>
                <option value="GROOM">Nhà trai</option>
                <option value="BRIDE">Nhà gái</option>
              </select>
            </label>
            <label class="sg-field">
              <span>Xác nhận</span>
              <select v-model="rsvpForm.attendanceStatus">
                <option value="ATTENDING">Sẽ tham dự</option>
                <option value="MAYBE">Đang sắp xếp</option>
                <option value="DECLINED">Rất tiếc bận</option>
              </select>
            </label>
            <label class="sg-field">
              <span>Số người đi cùng</span>
              <input
                v-model.number="rsvpForm.guestCount"
                type="number"
                min="0"
                max="20"
                :disabled="rsvpForm.attendanceStatus === 'DECLINED'"
              />
            </label>
          </div>

          <label class="sg-field">
            <span>Ghi chú (ăn chay, có trẻ nhỏ...)</span>
            <input v-model="rsvpForm.note" type="text" placeholder="Không bắt buộc" />
          </label>

          <p v-if="rsvpErrorMessage" class="sg-err">{{ rsvpErrorMessage }}</p>

          <div class="sg-form-cta">
            <button type="submit" class="sg-primary-btn" :disabled="isSubmittingRsvp || isPreview">
              {{ isPreview ? 'Chế độ xem trước' : isSubmittingRsvp ? 'Đang gửi...' : 'Gửi xác nhận tham dự' }}
            </button>
          </div>
        </form>
      </div>
    </section>

    <!-- 9. GUESTBOOK WISHES -->
    <section id="section-wishes" class="sg-section sg-soft-band">
      <div class="sg-wrap sg-narrow">
        <h2 class="sg-h2 font-serif">Sổ lưu bút chúc phúc</h2>

        <form class="sg-form" @submit.prevent="handleWishSubmit">
          <div class="sg-row-2">
            <label class="sg-field">
              <span>Tên của bạn *</span>
              <input v-model="wishForm.guestName" type="text" required placeholder="Trần Minh Quân" />
            </label>
            <label class="sg-field">
              <span>Mối quan hệ</span>
              <input v-model="wishForm.relationship" type="text" placeholder="Bạn đại học, Đồng nghiệp..." />
            </label>
          </div>
          <label class="sg-field">
            <span>Lời chúc gửi tới hai bạn *</span>
            <textarea v-model="wishForm.message" rows="2" required placeholder="Chúc hai bạn trăm năm hạnh phúc..."></textarea>
          </label>
          <p v-if="wishErrorMessage" class="sg-err">{{ wishErrorMessage }}</p>
          <div class="sg-form-cta">
            <button type="submit" class="sg-primary-btn" :disabled="isSubmittingWish || isPreview">
              {{ isPreview ? 'Chế độ xem trước' : isSubmittingWish ? 'Đang gửi...' : 'Ghi vào sổ lưu bút' }}
            </button>
          </div>
        </form>

        <div v-if="localWishes.length > 0" class="sg-wishes">
          <article v-for="w in localWishes" :key="w.wishId" class="sg-wish-entry">
            <p class="sg-wish-quote font-serif">“{{ w.message }}”</p>
            <div class="sg-wish-author">
              <strong>{{ w.guestName }}</strong>
              <span v-if="w.relationship">{{ w.relationship }}</span>
            </div>
          </article>
        </div>
      </div>
    </section>

    <footer class="sg-footer">
      <p class="font-serif">Ấn phẩm thiệp cưới điện tử — <strong>Hỷ Sự Studio</strong></p>
    </footer>

    <!-- Lightbox & Discreet VietQR Gift Popup -->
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
  coupleInitials,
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
} = useWeddingInvitation('saigon-90s', props, toRef(props, 'wishes'))
</script>

<style lang="scss" scoped>
.sg-editorial {
  position: relative;
  background-color: #FBF8F3;
  color: #1D1A16;
  font-family: var(--font-sans);

  &.envelope-locked {
    min-height: 620px;
    max-height: 100vh;
    overflow: hidden;
  }
}

.sg-wrap {
  width: 100%;
  max-width: 880px;
  margin: 0 auto;
  padding: 0 clamp(20px, 5vw, 42px);

  &.sg-narrow {
    max-width: 640px;
  }
}

/* --- 1. KOREAN / VOGUE EDITORIAL COVER --- */
.sg-hero {
  background-color: #FBF8F3;
}

.sg-hero-frame {
  position: relative;
  min-height: 640px;
  height: min(92vh, 840px);
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  overflow: hidden;
}

.sg-hero-photo {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  filter: saturate(0.86) contrast(1.02) sepia(0.05);
  transform: scale(1.07);
  transition: transform 6.5s cubic-bezier(0.22, 1, 0.36, 1);
}

.sg-hero.is-entered .sg-hero-photo {
  transform: scale(1);
}

.sg-hero-bottom > * {
  opacity: 0;
  transform: translateY(16px);
  transition:
    opacity 520ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 560ms cubic-bezier(0.22, 1, 0.36, 1);
}

.sg-hero.is-entered .sg-hero-bottom > * {
  opacity: 1;
  transform: translateY(0);

  &:nth-child(1) { transition-delay: 80ms; }
  &:nth-child(2) { transition-delay: 180ms; }
  &:nth-child(3) { transition-delay: 290ms; }
  &:nth-child(4) { transition-delay: 380ms; }
}

.sg-hero-mist {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    180deg,
    rgba(29, 26, 22, 0.34) 0%,
    rgba(29, 26, 22, 0.05) 38%,
    rgba(251, 248, 243, 0.72) 78%,
    #FBF8F3 100%
  );
}

.sg-replay-env {
  position: absolute;
  top: 18px;
  right: 18px;
  z-index: 4;
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 1px solid rgba(255, 255, 255, 0.45);
  background-color: rgba(29, 26, 22, 0.35);
  color: #FFFFFF;
  cursor: pointer;
}

.sg-hero-top {
  position: relative;
  z-index: 2;
  padding: 28px clamp(20px, 5vw, 44px) 0;
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  color: #FFFFFF;

  .sg-italic-kicker {
    font-size: 1.55rem;
    font-style: italic;
    font-weight: 400;
    text-shadow: 0 2px 12px rgba(0, 0, 0, 0.35);
  }

  .sg-date-num {
    font-size: 0.86rem;
    letter-spacing: 0.16em;
    text-shadow: 0 2px 10px rgba(0, 0, 0, 0.35);
  }
}

.sg-hero-bottom {
  position: relative;
  z-index: 2;
  padding: 0 20px 36px;
  text-align: center;
}

.sg-guest-greet {
  margin: 0 0 10px;
  font-size: 0.84rem;
  color: #9B1D20;
  font-weight: 500;
}

.sg-couple-title {
  margin: 0;
  font-size: clamp(2.6rem, 6.2vw, 4.4rem);
  font-weight: 400;
  line-height: 1.06;
  color: #1D1A16;
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 6px 14px;

  .sg-amp {
    font-style: italic;
    color: #9B1D20;
    font-size: 0.84em;
  }
}

.sg-date-line {
  margin: 14px 0 4px;
  font-size: 0.94rem;
  font-weight: 500;
  text-transform: capitalize;
  color: #2E2924;
}

.sg-venue-line {
  margin: 0;
  font-size: 0.86rem;
  color: #6B6358;
}

/* --- SECTIONS --- */
.sg-section {
  padding: clamp(50px, 7.5vw, 84px) 0;

  &.sg-soft-band {
    background-color: #F3EDE2;
  }
}

.sg-h2 {
  margin: 0 0 18px;
  text-align: center;
  font-size: clamp(1.8rem, 3.6vw, 2.45rem);
  font-weight: 400;
  color: #1D1A16;
}

.sg-section-note {
  margin: -6px auto 28px;
  max-width: 50ch;
  text-align: center;
  font-size: 0.88rem;
  line-height: 1.65;
  color: #6B6358;
}

/* --- MONOGRAM & FAMILIES --- */
.sg-monogram {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  margin-bottom: 18px;
  font-size: 2.2rem;
  color: #1D1A16;

  i {
    font-size: 1.35rem;
    color: #9B1D20;
  }
}

.sg-letter-headline {
  margin: 0 0 12px;
  text-align: center;
  font-size: 0.9rem;
  color: #9B1D20;
}

.sg-letter-quote {
  margin: 0 auto 38px;
  max-width: 48ch;
  text-align: center;
  font-size: 1.24rem;
  line-height: 1.6;
  font-style: italic;
  color: #3E3932;
}

.sg-families-box {
  display: grid;
  grid-template-columns: 1fr 1px 1fr;
  gap: 24px;
  padding-top: 28px;
  border-top: 1px solid #DFD6C7;

  @media (max-width: 580px) {
    grid-template-columns: 1fr;
    gap: 20px;
  }
}

.sg-fam-divider {
  background-color: #DFD6C7;

  @media (max-width: 580px) {
    height: 1px;
  }
}

.sg-fam-col {
  text-align: center;
}

.sg-fam-label {
  display: inline-block;
  font-size: 0.78rem;
  font-weight: 500;
  color: #9B1D20;
  margin-bottom: 8px;
}

.sg-fam-parents {
  margin: 0 0 8px;
  font-size: 0.85rem;
  color: #5C554B;
}

.sg-fam-child {
  display: block;
  margin-bottom: 8px;
  font-size: 1.75rem;
  font-weight: 400;
}

.sg-fam-bio {
  margin: 0;
  font-size: 0.84rem;
  line-height: 1.58;
  color: #6B6358;
}

/* --- LOOKBOOK GALLERY --- */
.sg-lookbook {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 12px;

  @media (max-width: 540px) {
    gap: 8px;
  }
}

.sg-look-item {
  margin: 0;
  aspect-ratio: 4 / 3;
  overflow: hidden;
  cursor: pointer;
  background-color: #EAE2D3;

  &.is-tall {
    grid-row: span 2;
    aspect-ratio: auto;
  }

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    filter: saturate(0.88);
    transition: transform 0.6s cubic-bezier(0.22, 1, 0.36, 1);
  }

  &:hover img {
    transform: scale(1.03);
  }
}

/* --- STORY --- */
.sg-story-list {
  margin-top: 24px;
  border-top: 1px solid #DCD2C3;
}

.sg-story-item {
  display: grid;
  grid-template-columns: 150px 1fr;
  gap: 18px;
  padding: 20px 0;
  border-bottom: 1px solid #DCD2C3;

  @media (max-width: 560px) {
    grid-template-columns: 1fr;
    gap: 4px;
  }
}

.sg-story-date {
  font-size: 1.15rem;
  color: #9B1D20;
}

.sg-story-title {
  margin: 0 0 5px;
  font-size: 1.4rem;
  font-weight: 400;
}

.sg-story-desc {
  margin: 0;
  font-size: 0.88rem;
  line-height: 1.62;
  color: #5C554B;
}

/* --- SCHEDULE --- */
.sg-schedule-grid {
  margin-top: 24px;
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
}

.sg-schedule-card {
  padding: 28px 22px;
  background-color: #FFFFFF;
  border: 1px solid #E5DDD0;
  text-align: center;
}

.sg-ev-time {
  display: block;
  font-size: 2.15rem;
  line-height: 1;
  color: #9B1D20;
}

.sg-ev-date {
  display: block;
  margin-top: 6px;
  font-size: 0.8rem;
  color: #6B6358;
}

.sg-ev-name {
  margin: 14px 0 6px;
  font-size: 1.48rem;
  font-weight: 400;
}

.sg-ev-venue {
  margin: 0 0 4px;
  font-size: 0.9rem;
  font-weight: 500;
}

.sg-ev-addr {
  margin: 0 0 16px;
  font-size: 0.83rem;
  color: #6B6358;
}

.sg-map-link {
  display: inline-block;
  font-size: 0.82rem;
  color: #9B1D20;
  padding-bottom: 2px;
  border-bottom: 1px solid #9B1D20;
  text-decoration: none;
}

/* --- GIFT CTA --- */
.sg-center-box {
  text-align: center;
}

.sg-gift-btn {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  padding: 12px 26px;
  background-color: #FFFFFF;
  color: #9B1D20;
  border: 1px solid #9B1D20;
  border-radius: 2px;
  font-size: 0.88rem;
  font-weight: 500;
  cursor: pointer;
  transition: background-color 0.2s ease, color 0.2s ease;

  &:hover {
    background-color: #9B1D20;
    color: #FFFFFF;
  }
}

/* --- FORMS --- */
.sg-form {
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.sg-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 18px;

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.sg-row-3 {
  display: grid;
  grid-template-columns: 1fr 1fr 1fr;
  gap: 18px;

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.sg-field {
  display: flex;
  flex-direction: column;
  gap: 5px;

  span {
    font-size: 0.79rem;
    color: #6B6358;
  }

  input,
  select,
  textarea {
    width: 100%;
    padding: 8px 0;
    font-family: var(--font-sans);
    font-size: 0.9rem;
    color: #1D1A16;
    background: transparent;
    border: none;
    border-bottom: 1px solid #C9BFAE;
    outline: none;

    &:focus {
      border-bottom-color: #9B1D20;
    }
  }
}

.sg-form-cta {
  text-align: center;
  margin-top: 6px;
}

.sg-primary-btn {
  padding: 11px 30px;
  background-color: #9B1D20;
  color: #FBF8F3;
  border: none;
  font-family: var(--font-sans);
  font-size: 0.88rem;
  font-weight: 500;
  cursor: pointer;

  &:hover:not(:disabled) {
    background-color: #7A1417;
  }

  &:disabled {
    opacity: 0.55;
    cursor: not-allowed;
  }
}

.sg-done-box {
  padding: 18px;
  text-align: center;
  background-color: #FFFFFF;
  border: 1px solid #9B1D20;
}

.sg-err {
  margin: 0;
  font-size: 0.83rem;
  color: #9B1D20;
}

/* --- WISHES --- */
.sg-wishes {
  margin-top: 28px;
  border-top: 1px solid #DCD2C3;
}

.sg-wish-entry {
  padding: 18px 0;
  border-bottom: 1px solid #DCD2C3;
}

.sg-wish-quote {
  margin: 0 0 6px;
  font-size: 1.15rem;
  font-style: italic;
  line-height: 1.5;
}

.sg-wish-author {
  display: flex;
  gap: 10px;
  font-size: 0.8rem;
  color: #6B6358;

  strong {
    color: #1D1A16;
    font-weight: 500;
  }
}

.sg-footer {
  padding: 28px 18px;
  text-align: center;
  font-size: 0.88rem;
  color: #6B6358;
}
</style>
