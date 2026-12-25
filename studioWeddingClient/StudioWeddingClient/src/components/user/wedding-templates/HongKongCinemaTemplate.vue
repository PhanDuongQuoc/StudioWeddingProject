<template>
  <!-- =================================================================
       TEMPLATE 2: ĐIỆN ẢNH HONG KONG 35MM (CineLove Nocturnal Poster)
       Midnight-jade wax-seal envelope, full-screen cinema poster with
       amber film subtitles, darkroom calendar, screening-ticket schedule,
       widescreen 21:9 filmstrip Lightbox, discreet Gift QR popup.
       ================================================================= -->
  <article class="hk-cinema" :class="{ 'envelope-locked': !envelopeOpened }">
    <WeddingEnvelopeOverlay
      :opened="envelopeOpened"
      theme="hk-cinema"
      :groom-name="groomName"
      :bride-name="brideName"
      :guest-name="resolvedGuestName"
      :event-date-label="formattedEventDate"
      @open="openEnvelope"
    />

    <!-- 1. WIDESCREEN CINEMA POSTER HERO -->
    <header class="hk-poster" :class="{ 'is-entered': envelopeOpened }">
      <img :src="coverPhoto" :alt="`${groomName} & ${brideName}`" class="hk-poster-img" />
      <div class="hk-poster-vignette"></div>

      <button
        v-if="showEnvelope"
        type="button"
        class="hk-replay-env"
        title="Xem lại hiệu ứng mở phong bì"
        @click="replayEnvelope"
      >
        <i class="fa-regular fa-envelope"></i>
      </button>

      <div class="hk-poster-inner">
        <div class="hk-credit-top">
          <span>Hỷ Sự Studio trình chiếu</span>
          <span v-if="formattedEventDate">{{ formattedEventDate }}</span>
        </div>

        <div class="hk-title-block">
          <p class="hk-guest-line">Kính mời {{ resolvedGuestName }}</p>
          <p class="hk-intro">{{ content.headline }}</p>
          <h1 class="hk-names font-serif">
            <span>{{ groomName || 'Quốc Bảo' }}</span>
            <span class="hk-amp">&amp;</span>
            <span>{{ brideName || 'Minh Anh' }}</span>
          </h1>
          <p v-if="venueName" class="hk-venue">{{ venueName }}</p>
        </div>

        <p v-if="content.quote" class="hk-subtitle-quote">
          {{ content.quote }}
        </p>
      </div>
    </header>

    <!-- 2. DARKROOM MONTHLY CALENDAR + COUNTDOWN -->
    <section v-reveal="'scale'" class="hk-section hk-deep">
      <div class="hk-wrap">
        <h2 class="hk-h2 font-serif">Ngày công chiếu hạnh phúc</h2>
        <WeddingCalendarWidget
          :calendar="calendarData"
          :countdown="countdown"
          theme="hk-cinema"
        />
      </div>
    </section>

    <!-- 3. TWO FAMILIES — THEATRICAL BILLING -->
    <section class="hk-section">
      <div class="hk-wrap">
        <h2 class="hk-h2 font-serif">Nhân vật chính &amp; Gia đình</h2>

        <div v-reveal="'stagger'" class="hk-cast-grid">
          <div class="hk-cast-panel">
            <span class="hk-amber-tag">Nhà trai</span>
            <h3 class="hk-cast-name font-serif">{{ groomName || 'Quốc Bảo' }}</h3>
            <p v-if="content.groomParents" class="hk-cast-parents">{{ content.groomParents }}</p>
            <p v-if="content.groomBio" class="hk-cast-bio">{{ content.groomBio }}</p>
          </div>

          <div class="hk-cast-panel">
            <span class="hk-amber-tag">Nhà gái</span>
            <h3 class="hk-cast-name font-serif">{{ brideName || 'Minh Anh' }}</h3>
            <p v-if="content.brideParents" class="hk-cast-parents">{{ content.brideParents }}</p>
            <p v-if="content.brideBio" class="hk-cast-bio">{{ content.brideBio }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- 4. WIDESCREEN FILMSTRIP GALLERY (CLICK -> LIGHTBOX) -->
    <section v-if="resolvedGallery.length > 0" class="hk-section hk-deep">
      <div class="hk-wrap">
        <h2 class="hk-h2 font-serif">Thước phim 35mm</h2>
        <p class="hk-lead">Chạm vào từng khung hình để phóng to xem trọn bộ ảnh</p>

        <div v-reveal="'stagger'" class="hk-filmstrip">
          <figure
            v-for="(imgUrl, idx) in resolvedGallery"
            :key="`${imgUrl}-${idx}`"
            class="hk-still"
            :class="{ 'is-widescreen': idx === 0 }"
            @click="openLightbox(idx)"
          >
            <img :src="imgUrl" :alt="`Khung hình ${idx + 1}`" loading="lazy" />
          </figure>
        </div>
      </div>
    </section>

    <!-- 5. LOVE STORY SCENES -->
    <section v-if="content.storyMilestones.length > 0" class="hk-section">
      <div class="hk-wrap">
        <h2 class="hk-h2 font-serif">Những phân cảnh đáng nhớ</h2>

        <div v-reveal="'stagger'" class="hk-scenes">
          <article
            v-for="(item, idx) in content.storyMilestones"
            :key="idx"
            class="hk-scene-row"
          >
            <span class="hk-scene-time">{{ item.date }}</span>
            <div>
              <h3 class="hk-scene-title font-serif">{{ item.title }}</h3>
              <p class="hk-scene-desc">{{ item.description }}</p>
            </div>
          </article>
        </div>
      </div>
    </section>

    <!-- 6. SCREENING TICKET SCHEDULE -->
    <section v-if="content.scheduleEvents.length > 0" class="hk-section hk-deep">
      <div class="hk-wrap">
        <h2 class="hk-h2 font-serif">Vé mời đón khách</h2>

        <div v-reveal="'stagger'" class="hk-tickets">
          <article
            v-for="(ev, idx) in content.scheduleEvents"
            :key="idx"
            class="hk-ticket"
          >
            <div class="hk-ticket-stub">
              <strong class="font-serif">{{ ev.time || '18:00' }}</strong>
              <span>{{ ev.date || formattedEventDate }}</span>
            </div>

            <div class="hk-ticket-main">
              <h3 class="hk-ticket-name font-serif">{{ ev.name }}</h3>
              <p class="hk-ticket-venue">{{ ev.venue }}</p>
              <p v-if="ev.address" class="hk-ticket-addr">{{ ev.address }}</p>
              <a
                v-if="ev.mapUrl"
                :href="ev.mapUrl"
                target="_blank"
                rel="noopener noreferrer"
                class="hk-map-link"
              >
                Xem bản đồ chỉ đường
              </a>
            </div>
          </article>
        </div>
      </div>
    </section>

    <!-- 7. DISCREET GIFT BOX CALLOUT -->
    <section v-if="hasBankGift" class="hk-section">
      <div class="hk-wrap hk-narrow hk-center">
        <h2 class="hk-h2 font-serif">Hộp mừng cưới trực tuyến</h2>
        <p class="hk-lead">
          Cảm ơn tình cảm của bạn gửi tới chúng mình. Bấm bên dưới để mở mã VietQR và sao chép số tài khoản.
        </p>
        <button type="button" class="hk-gift-btn" @click="giftModalOpen = true">
          <i class="fa-solid fa-gift" aria-hidden="true"></i>
          <span>Mở hộp mừng cưới (VietQR)</span>
        </button>
      </div>
    </section>

    <!-- 8. RSVP -->
    <section class="hk-section hk-deep">
      <div class="hk-wrap hk-narrow">
        <h2 class="hk-h2 font-serif">Xác nhận tham dự</h2>
        <p class="hk-lead">
          Hân hạnh đón tiếp bạn đến chung vui trong đêm tiệc. Vui lòng để lại xác nhận để gia đình chuẩn bị chỗ ngồi.
        </p>

        <div v-if="rsvpDoneMessage" class="hk-done">{{ rsvpDoneMessage }}</div>

        <form v-else class="hk-form" @submit.prevent="handleRsvpSubmit">
          <div class="hk-row-2">
            <label class="hk-field">
              <span>Họ và tên *</span>
              <input v-model="rsvpForm.guestName" type="text" required placeholder="Nguyễn Hải Đăng" />
            </label>
            <label class="hk-field">
              <span>Số điện thoại</span>
              <input v-model="rsvpForm.phone" type="tel" placeholder="0909 123 456" />
            </label>
          </div>

          <div class="hk-row-3">
            <label class="hk-field">
              <span>Khách phía</span>
              <select v-model="rsvpForm.guestSide">
                <option value="BOTH">Cả hai gia đình</option>
                <option value="GROOM">Nhà trai</option>
                <option value="BRIDE">Nhà gái</option>
              </select>
            </label>
            <label class="hk-field">
              <span>Trạng thái</span>
              <select v-model="rsvpForm.attendanceStatus">
                <option value="ATTENDING">Sẽ tham dự</option>
                <option value="MAYBE">Đang sắp xếp</option>
                <option value="DECLINED">Rất tiếc bận</option>
              </select>
            </label>
            <label class="hk-field">
              <span>Số khách</span>
              <input
                v-model.number="rsvpForm.guestCount"
                type="number"
                min="0"
                max="20"
                :disabled="rsvpForm.attendanceStatus === 'DECLINED'"
              />
            </label>
          </div>

          <label class="hk-field">
            <span>Ghi chú thêm</span>
            <input v-model="rsvpForm.note" type="text" placeholder="Ăn chay, có trẻ nhỏ..." />
          </label>

          <p v-if="rsvpErrorMessage" class="hk-err">{{ rsvpErrorMessage }}</p>

          <button type="submit" class="hk-btn" :disabled="isSubmittingRsvp || isPreview">
            {{ isPreview ? 'Chế độ xem trước' : isSubmittingRsvp ? 'Đang gửi...' : 'Gửi xác nhận tham dự' }}
          </button>
        </form>
      </div>
    </section>

    <!-- 9. WISHES -->
    <section class="hk-section">
      <div class="hk-wrap hk-narrow">
        <h2 class="hk-h2 font-serif">Lời chúc từ khách mời</h2>

        <form class="hk-form" @submit.prevent="handleWishSubmit">
          <div class="hk-row-2">
            <label class="hk-field">
              <span>Tên của bạn *</span>
              <input v-model="wishForm.guestName" type="text" required placeholder="Trần Minh Quân" />
            </label>
            <label class="hk-field">
              <span>Mối quan hệ</span>
              <input v-model="wishForm.relationship" type="text" placeholder="Bạn thân, Đồng nghiệp..." />
            </label>
          </div>
          <label class="hk-field">
            <span>Lời chúc *</span>
            <textarea v-model="wishForm.message" rows="2" required placeholder="Gửi lời chúc tới cô dâu & chú rể..."></textarea>
          </label>
          <p v-if="wishErrorMessage" class="hk-err">{{ wishErrorMessage }}</p>
          <button type="submit" class="hk-btn" :disabled="isSubmittingWish || isPreview">
            {{ isPreview ? 'Chế độ xem trước' : isSubmittingWish ? 'Đang gửi...' : 'Gửi lời chúc' }}
          </button>
        </form>

        <div v-if="localWishes.length > 0" class="hk-wishes">
          <article v-for="w in localWishes" :key="w.wishId" class="hk-wish-item">
            <p class="hk-wish-text">“{{ w.message }}”</p>
            <div class="hk-wish-meta">
              <strong>{{ w.guestName }}</strong>
              <span v-if="w.relationship">{{ w.relationship }}</span>
            </div>
          </article>
        </div>
      </div>
    </section>

    <footer class="hk-footer">
      <span class="font-serif">Hỷ Sự Studio — Thiệp cưới điện ảnh 35mm</span>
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
} = useWeddingInvitation('hk-cinema', props, toRef(props, 'wishes'))
</script>

<style lang="scss" scoped>
.hk-cinema {
  position: relative;
  background-color: #0D1B1A;
  color: #F2ECE0;
  font-family: var(--font-sans);

  &.envelope-locked {
    min-height: 620px;
    max-height: 100vh;
    overflow: hidden;
  }
}

.hk-wrap {
  width: 100%;
  max-width: 920px;
  margin: 0 auto;
  padding: 0 clamp(20px, 4.5vw, 44px);

  &.hk-narrow {
    max-width: 650px;
  }
}

.hk-center {
  text-align: center;
}

/* --- 1. CINEMA POSTER HERO --- */
.hk-poster {
  position: relative;
  min-height: 640px;
  height: min(92vh, 840px);
  display: flex;
  align-items: stretch;
  overflow: hidden;
  border-bottom: 1px solid rgba(212, 154, 74, 0.32);
}

.hk-poster-img {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  filter: saturate(0.8) contrast(1.08) brightness(0.75);
  transform: scale(1.08);
  transition: transform 7.5s cubic-bezier(0.22, 1, 0.36, 1);
}

.hk-poster.is-entered .hk-poster-img {
  transform: scale(1);
}

.hk-title-block > *,
.hk-subtitle-quote {
  opacity: 0;
  transform: translateY(16px);
  transition:
    opacity 540ms cubic-bezier(0.22, 1, 0.36, 1),
    transform 580ms cubic-bezier(0.22, 1, 0.36, 1);
}

.hk-poster.is-entered .hk-title-block > * {
  opacity: 1;
  transform: translateY(0);

  &:nth-child(1) { transition-delay: 80ms; }
  &:nth-child(2) { transition-delay: 170ms; }
  &:nth-child(3) { transition-delay: 260ms; }
  &:nth-child(4) { transition-delay: 360ms; }
}

.hk-poster.is-entered .hk-subtitle-quote {
  opacity: 1;
  transform: translateY(0);
  transition-delay: 480ms;
}

.hk-poster-vignette {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    180deg,
    rgba(13, 27, 26, 0.72) 0%,
    rgba(13, 27, 26, 0.22) 45%,
    rgba(13, 27, 26, 0.94) 100%
  );
}

.hk-replay-env {
  position: absolute;
  top: 18px;
  right: 18px;
  z-index: 4;
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 1px solid rgba(212, 154, 74, 0.5);
  background-color: rgba(13, 27, 26, 0.55);
  color: #F6CF88;
  cursor: pointer;
}

.hk-poster-inner {
  position: relative;
  z-index: 1;
  width: 100%;
  padding: clamp(24px, 4.5vw, 48px);
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  align-items: center;
  text-align: center;
}

.hk-credit-top {
  width: 100%;
  max-width: 820px;
  display: flex;
  justify-content: space-between;
  font-size: 0.82rem;
  color: rgba(242, 236, 224, 0.82);
  border-bottom: 1px solid rgba(212, 154, 74, 0.3);
  padding-bottom: 12px;
}

.hk-title-block {
  margin: auto 0;
}

.hk-guest-line {
  margin: 0 0 8px;
  font-size: 0.84rem;
  color: rgba(242, 236, 224, 0.85);
}

.hk-intro {
  margin: 0 0 12px;
  font-size: 0.9rem;
  color: #D49A4A;
}

.hk-names {
  margin: 0;
  font-size: clamp(2.8rem, 6.2vw, 4.8rem);
  font-weight: 400;
  line-height: 1.06;
  letter-spacing: 0.02em;
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 8px 18px;

  .hk-amp {
    color: #D49A4A;
    font-style: italic;
  }
}

.hk-venue {
  margin: 14px 0 0;
  font-size: 0.9rem;
  color: rgba(242, 236, 224, 0.84);
}

.hk-subtitle-quote {
  margin: 0;
  max-width: 54ch;
  padding: 8px 16px;
  font-size: 0.94rem;
  line-height: 1.55;
  color: #F6CF88;
  text-shadow: 0 2px 10px rgba(0, 0, 0, 0.85);
}

/* --- SECTIONS --- */
.hk-section {
  padding: clamp(48px, 7vw, 82px) 0;
  border-bottom: 1px solid rgba(212, 154, 74, 0.16);

  &.hk-deep {
    background-color: #122321;
  }
}

.hk-h2 {
  margin: 0 0 24px;
  text-align: center;
  font-size: clamp(1.85rem, 3.5vw, 2.45rem);
  font-weight: 400;
  color: #F2ECE0;
}

.hk-lead {
  margin: -10px auto 26px;
  max-width: 52ch;
  text-align: center;
  font-size: 0.88rem;
  color: #B4BCB8;
  line-height: 1.62;
}

.hk-amber-tag {
  display: inline-block;
  font-size: 0.8rem;
  color: #D49A4A;
  margin-bottom: 8px;
}

/* --- CAST --- */
.hk-cast-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 22px;

  @media (max-width: 620px) {
    grid-template-columns: 1fr;
  }
}

.hk-cast-panel {
  padding: 28px 24px;
  border: 1px solid rgba(212, 154, 74, 0.26);
  background-color: rgba(18, 35, 33, 0.72);
  text-align: center;
}

.hk-cast-name {
  margin: 0 0 10px;
  font-size: 1.95rem;
  font-weight: 400;
}

.hk-cast-parents {
  margin: 0 0 10px;
  font-size: 0.86rem;
  color: #D8D2C5;
}

.hk-cast-bio {
  margin: 0;
  font-size: 0.86rem;
  line-height: 1.6;
  color: #A5B0AC;
}

/* --- FILMSTRIP GALLERY --- */
.hk-filmstrip {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 12px;

  @media (max-width: 580px) {
    grid-template-columns: 1fr;
  }
}

.hk-still {
  margin: 0;
  aspect-ratio: 16 / 10;
  overflow: hidden;
  border: 1px solid rgba(212, 154, 74, 0.28);
  background-color: #091312;
  cursor: pointer;

  &.is-widescreen {
    grid-column: 1 / -1;
    aspect-ratio: 21 / 9;

    @media (max-width: 580px) {
      aspect-ratio: 16 / 10;
    }
  }

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    filter: saturate(0.84) contrast(1.06);
    transition: transform 0.6s cubic-bezier(0.22, 1, 0.36, 1);
  }

  &:hover img {
    transform: scale(1.03);
  }
}

/* --- SCENES --- */
.hk-scenes {
  max-width: 720px;
  margin: 0 auto;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.hk-scene-row {
  display: grid;
  grid-template-columns: 155px 1fr;
  gap: 18px;
  padding: 20px 22px;
  background-color: #122321;
  border: 1px solid rgba(212, 154, 74, 0.22);
  border-left: 2px solid #D49A4A;

  @media (max-width: 580px) {
    grid-template-columns: 1fr;
    gap: 6px;
  }
}

.hk-scene-time {
  font-size: 0.84rem;
  color: #D49A4A;
  padding-top: 4px;
}

.hk-scene-title {
  margin: 0 0 5px;
  font-size: 1.4rem;
  font-weight: 400;
}

.hk-scene-desc {
  margin: 0;
  font-size: 0.88rem;
  line-height: 1.6;
  color: #B4BCB8;
}

/* --- SCREENING TICKETS --- */
.hk-tickets {
  display: flex;
  flex-direction: column;
  gap: 18px;
  max-width: 720px;
  margin: 0 auto;
}

.hk-ticket {
  display: grid;
  grid-template-columns: 168px 1fr;
  border: 1px solid rgba(212, 154, 74, 0.35);
  background-color: #0D1B1A;

  @media (max-width: 580px) {
    grid-template-columns: 1fr;
  }
}

.hk-ticket-stub {
  padding: 22px 16px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  border-right: 1px dashed rgba(212, 154, 74, 0.45);
  background-color: rgba(212, 154, 74, 0.08);

  @media (max-width: 580px) {
    border-right: none;
    border-bottom: 1px dashed rgba(212, 154, 74, 0.45);
  }

  strong {
    font-size: 2.1rem;
    font-weight: 400;
    color: #D49A4A;
    line-height: 1;
  }

  span {
    margin-top: 6px;
    font-size: 0.8rem;
    color: #C9C3B7;
  }
}

.hk-ticket-main {
  padding: 22px 24px;
}

.hk-ticket-name {
  margin: 0 0 6px;
  font-size: 1.5rem;
  font-weight: 400;
}

.hk-ticket-venue {
  margin: 0 0 4px;
  font-size: 0.9rem;
  font-weight: 500;
}

.hk-ticket-addr {
  margin: 0 0 14px;
  font-size: 0.84rem;
  color: #A5B0AC;
}

.hk-map-link {
  display: inline-block;
  font-size: 0.82rem;
  color: #D49A4A;
  border-bottom: 1px solid #D49A4A;
  padding-bottom: 2px;
  text-decoration: none;
}

.hk-gift-btn {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  padding: 12px 26px;
  background-color: transparent;
  color: #D49A4A;
  border: 1px solid #D49A4A;
  font-size: 0.88rem;
  font-weight: 500;
  cursor: pointer;

  &:hover {
    background-color: #D49A4A;
    color: #0D1B1A;
  }
}

/* --- FORMS --- */
.hk-form {
  display: flex;
  flex-direction: column;
  gap: 16px;
  padding: 24px 22px;
  background-color: #0D1B1A;
  border: 1px solid rgba(212, 154, 74, 0.24);
}

.hk-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 14px;

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.hk-row-3 {
  display: grid;
  grid-template-columns: 1fr 1fr 1fr;
  gap: 14px;

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.hk-field {
  display: flex;
  flex-direction: column;
  gap: 6px;

  span {
    font-size: 0.78rem;
    color: #B4BCB8;
  }

  input,
  select,
  textarea {
    width: 100%;
    padding: 9px 11px;
    font-family: var(--font-sans);
    font-size: 0.88rem;
    color: #F2ECE0;
    background-color: #132523;
    border: 1px solid rgba(212, 154, 74, 0.28);
    outline: none;

    &:focus {
      border-color: #D49A4A;
    }
  }
}

.hk-btn {
  padding: 11px 22px;
  background-color: #D49A4A;
  color: #0D1B1A;
  border: none;
  font-family: var(--font-sans);
  font-size: 0.9rem;
  font-weight: 600;
  cursor: pointer;

  &:hover:not(:disabled) {
    background-color: #E2AE65;
  }

  &:disabled {
    opacity: 0.55;
    cursor: not-allowed;
  }
}

.hk-done {
  padding: 18px 20px;
  text-align: center;
  border: 1px solid #D49A4A;
  background-color: #0D1B1A;
}

.hk-err {
  margin: 0;
  font-size: 0.83rem;
  color: #F87171;
}

/* --- WISHES --- */
.hk-wishes {
  margin-top: 24px;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.hk-wish-item {
  padding: 16px 18px;
  background-color: #122321;
  border-left: 2px solid #D49A4A;
}

.hk-wish-text {
  margin: 0 0 8px;
  font-size: 0.9rem;
  line-height: 1.6;
}

.hk-wish-meta {
  display: flex;
  gap: 10px;
  font-size: 0.8rem;
  color: #D49A4A;

  strong {
    color: #F2ECE0;
  }
}

.hk-footer {
  padding: 28px 18px;
  text-align: center;
  font-size: 0.86rem;
  color: #9DA9A5;
}
</style>
