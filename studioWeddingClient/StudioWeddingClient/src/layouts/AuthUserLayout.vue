<template>
  <div class="auth-cinema-split">
    <!-- Monumental Single Full-Bleed Wedding Cinema Photograph -->
    <aside class="cinema-photo-pane" aria-hidden="true">
      <img
        src="https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=2000&q=90"
        alt=""
        class="hero-photograph"
      />
      <div class="photo-vignette"></div>

      <!-- Quiet Lower-Left Signature Caption -->
      <div class="photo-colophon">
        <span class="vermilion-chop font-chinese">囍</span>
        <div class="colophon-copy">
          <p class="colophon-headline font-serif">Một đời chung đôi</p>
          <p class="colophon-prose">
            Giữ nguyên ánh nhìn e ấp và sắc phim ấm của Sài Gòn những năm chín mươi.
          </p>
        </div>
      </div>
    </aside>

    <!-- Quiet Warm Blush Stationery Sign-In Column -->
    <main class="stationery-pane">
      <img src="/images/floral-corner-tr.jpg" alt="" class="auth-floral-tr" aria-hidden="true" />
      <header class="stationery-header">
        <router-link to="/trang-chu" class="brand-mark">
          <svg class="flower-icon" viewBox="0 0 24 24" width="28" height="28" fill="none" aria-hidden="true">
            <circle cx="12" cy="12" r="11" fill="#B82948" stroke="#FAF6F4" stroke-width="0.75" />
            <path
              d="M12 4C13 6.5 14.5 8.5 17 9C14.5 10.5 13 12.5 12 15C11 12.5 9.5 10.5 7 9C9.5 8.5 11 6.5 12 4Z"
              fill="#FAF6F4"
            />
            <path
              d="M20 12C17.5 13 15.5 14.5 15 17C13.5 14.5 11.5 13 9 12C11.5 11 13.5 9.5 15 7C15.5 9.5 17.5 11 20 12Z"
              fill="#FAF6F4"
            />
            <path
              d="M12 20C11 17.5 9.5 15.5 7 15C9.5 13.5 11 11.5 12 9C13 11.5 14.5 13.5 17 15C14.5 15.5 13 17.5 12 20Z"
              fill="#FAF6F4"
            />
            <path
              d="M4 12C6.5 11 8.5 9.5 9 7C10.5 9.5 12.5 11 15 12C12.5 13 10.5 14.5 9 17C8.5 14.5 6.5 13 4 12Z"
              fill="#FAF6F4"
            />
            <circle cx="12" cy="12" r="2.2" fill="#B82948" stroke="#FAF6F4" stroke-width="0.6" />
          </svg>
          <span class="brand-wordmark font-serif">Hỷ Sự Studio</span>
        </router-link>

        <router-link to="/trang-chu" class="quiet-back-link">
          Về trang chủ
        </router-link>
      </header>

      <div class="stationery-body">
        <router-view #default="{ Component }">
          <transition name="page-settle" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </div>

      <footer class="stationery-footer">
        <router-link to="/tra-cuu" class="footer-link">Tra cứu đơn đặt lịch</router-link>
        <router-link to="/lien-he" class="footer-link">Liên hệ phòng ảnh</router-link>
      </footer>
    </main>
  </div>
</template>

<script setup lang="ts">
</script>

<style scoped lang="scss">
.auth-cinema-split {
  display: grid;
  grid-template-columns: minmax(0, 1fr) clamp(430px, 37vw, 520px);
  width: 100%;
  min-height: 100vh;
  background-color: #FAF7F2;

  @media (max-width: 920px) {
    grid-template-columns: 1fr;
    grid-template-rows: 34vh minmax(66vh, 1fr);
  }
}

// ==================== LEFT: MONUMENTAL SINGLE PHOTOGRAPH ====================
.cinema-photo-pane {
  position: relative;
  overflow: hidden;
  background-color: #112220;
  display: flex;
  align-items: flex-end;
  padding: clamp(28px, 4.5vw, 60px);

  .hero-photograph {
    position: absolute;
    inset: 0;
    width: 100%;
    height: 100%;
    object-fit: cover;
    object-position: center 28%;
    filter: saturate(0.86) contrast(1.03) sepia(0.06);
    animation: photoSettle 1.2s cubic-bezier(0.22, 1, 0.36, 1) both;
  }

  .photo-vignette {
    position: absolute;
    inset: 0;
    background:
      linear-gradient(
        180deg,
        rgba(17, 34, 32, 0.14) 0%,
        rgba(17, 34, 32, 0.04) 46%,
        rgba(17, 34, 32, 0.78) 100%
      ),
      linear-gradient(
        90deg,
        rgba(17, 34, 32, 0.28) 0%,
        transparent 45%
      );
  }

  .photo-colophon {
    position: relative;
    z-index: 2;
    display: flex;
    align-items: flex-end;
    gap: 20px;
    max-width: 520px;

    @media (max-width: 920px) {
      gap: 14px;
    }
  }

  .vermilion-chop {
    width: 48px;
    height: 48px;
    background-color: #9B1D20;
    color: #FAF7F2;
    border: 1px solid rgba(250, 247, 242, 0.45);
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.4rem;
    flex-shrink: 0;

    @media (max-width: 920px) {
      width: 38px;
      height: 38px;
      font-size: 1.1rem;
    }
  }

  .colophon-copy {
    color: #F4EFE5;

    .colophon-headline {
      margin: 0 0 6px;
      font-size: clamp(1.8rem, 3.2vw, 2.75rem);
      font-weight: 500;
      line-height: 1.06;
      letter-spacing: -0.01em;
    }

    .colophon-prose {
      margin: 0;
      font-size: clamp(0.84rem, 1.1vw, 0.94rem);
      line-height: 1.65;
      color: rgba(244, 239, 229, 0.84);
      max-width: 44ch;

      @media (max-width: 600px) {
        display: none;
      }
    }
  }
}

@keyframes photoSettle {
  from {
    transform: scale(1.04);
    opacity: 0.92;
  }
  to {
    transform: scale(1);
    opacity: 1;
  }
}

// ==================== RIGHT: QUIET BLUSH STATIONERY COLUMN ====================
.stationery-pane {
  position: relative;
  overflow: hidden;
  background-color: #FAF6F4;
  border-left: 1px solid #EBE0E2;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding: clamp(24px, 3vw, 36px) clamp(26px, 4.2vw, 56px);

  @media (max-width: 920px) {
    border-left: none;
    border-top: 1px solid #EBE0E2;
    padding: 28px 22px 32px;
  }
}

.auth-floral-tr {
  position: absolute;
  top: -14px;
  right: -14px;
  width: 220px;
  opacity: 0.72;
  mix-blend-mode: multiply;
  filter: brightness(1.07) contrast(1.06);
  -webkit-mask-image: radial-gradient(ellipse 68% 68% at 100% 0%, #000 36%, transparent 82%);
  mask-image: radial-gradient(ellipse 68% 68% at 100% 0%, #000 36%, transparent 82%);
  pointer-events: none;
  z-index: 0;
}

.stationery-header,
.stationery-body,
.stationery-footer {
  position: relative;
  z-index: 1;
}

.stationery-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;

  .brand-mark {
    display: inline-flex;
    align-items: center;
    gap: 10px;
    text-decoration: none;
    color: #1C1B18;

    .brand-wordmark {
      font-size: 1.45rem;
      font-weight: 600;
      letter-spacing: 0.01em;
    }
  }

  .quiet-back-link {
    font-size: 0.84rem;
    color: #6B655B;
    text-decoration: none;
    padding: 4px 0;
    border-bottom: 1px solid transparent;
    transition: color 0.2s ease, border-color 0.2s ease;

    &:hover {
      color: #9B1D20;
      border-bottom-color: #9B1D20;
    }
  }
}

.stationery-body {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: clamp(28px, 4.5vh, 52px) 0;
}

.stationery-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  padding-top: 18px;
  border-top: 1px solid #EAE2D6;

  .footer-link {
    font-size: 0.8rem;
    color: #7C766B;
    text-decoration: none;
    transition: color 0.2s ease;

    &:hover {
      color: #9B1D20;
    }
  }
}

.page-settle-enter-active,
.page-settle-leave-active {
  transition: opacity 0.28s ease;
}

.page-settle-enter-from,
.page-settle-leave-to {
  opacity: 0;
}
</style>
