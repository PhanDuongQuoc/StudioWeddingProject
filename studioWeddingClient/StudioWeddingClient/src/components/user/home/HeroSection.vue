<template>
  <section class="cinema-hero" aria-label="Giới thiệu Hỷ Sự Studio">
    <!-- Full-Bleed 35mm Stage -->
    <div class="hero-stage">
      <transition name="reel-fade" mode="out-in">
        <img
          :key="currentImageUrl"
          :src="currentImageUrl"
          :alt="currentImageAlt"
          class="hero-backdrop"
        />
      </transition>

      <!-- Atmospheric Jade-Shadow Vignette & Subtle Analog Grain -->
      <div class="hero-vignette" aria-hidden="true"></div>
      <div class="hero-grain" aria-hidden="true"></div>

      <!-- Restraint Hán-Việt Cinema Mark (Top Right) -->
      <div class="cinema-mark font-chinese" aria-hidden="true">
        <span>喜事</span>
        <span class="mark-year">一九九六</span>
      </div>

      <!-- Main Editorial Copy (One Orchestrated Reveal) -->
      <div class="studio-container hero-body">
        <div class="hero-copy animate-fade-in-up">
          <h1 class="hero-title font-serif">
            {{ currentBanner?.title || 'Lưu giữ tình yêu qua ánh sáng phim nhựa thập niên 90' }}
          </h1>
          <p class="hero-subtitle">
            {{
              currentBanner?.description ||
                'Hỷ Sự Studio kể lại ngày chung đôi bằng nước ảnh hoài niệm Sài Gòn xưa và chất lãng mạn trầm lắng của điện ảnh Hương Cảng.'
            }}
          </p>

          <div class="hero-actions">
            <a href="#albums" class="btn-vintage hero-primary-btn">
              Khám phá bộ ảnh
            </a>
            <router-link to="/dat-lich" class="hero-secondary-link">
              Đặt lịch hẹn tại Studio
            </router-link>
          </div>
        </div>
      </div>

      <!-- Bottom 35mm Contact Strip Bar -->
      <div class="hero-reel-bar">
        <div class="studio-container reel-inner">
          <div class="reel-meta">
            <span class="reel-counter">{{ paddedIndex }} / {{ paddedTotal }}</span>
            <span class="reel-imprint" aria-hidden="true">'96 10 26</span>
          </div>

          <div v-if="bannerImages.length > 1" class="reel-frames" role="tablist" aria-label="Chọn khung hình mở đầu">
            <button
              v-for="(img, idx) in bannerImages"
              :key="img.imageBannerId || idx"
              type="button"
              role="tab"
              :aria-selected="activeIndex === idx"
              :aria-label="`Xem khung hình ${idx + 1}`"
              class="reel-thumb"
              :class="{ active: activeIndex === idx }"
              @click="selectFrame(idx)"
            >
              <img :src="img.imageUrl" :alt="img.altText || `Khung hình ${idx + 1}`" />
              <span class="frame-num">0{{ idx + 1 }}</span>
            </button>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'
import type { HomeBanner, HomeImageBanner } from '@/types/home'

const props = defineProps<{
  banners?: HomeBanner[]
}>()

const activeIndex = ref(0)
let timer: ReturnType<typeof setInterval> | null = null

const currentBanner = computed<HomeBanner | null>(() => {
  if (!props.banners || props.banners.length === 0) return null
  return props.banners[0] || null
})

const bannerImages = computed<HomeImageBanner[]>(() => {
  if (!currentBanner.value?.images || currentBanner.value.images.length === 0) {
    return [
      {
        imageBannerId: 1,
        imageUrl: 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=1600&auto=format&fit=crop',
        altText: 'Ảnh cưới phong cách Hong Kong thập niên 90'
      },
      {
        imageBannerId: 2,
        imageUrl: 'https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=1600&auto=format&fit=crop',
        altText: 'Khoảnh khắc cưới lãng mạn ánh đèn vàng'
      },
      {
        imageBannerId: 3,
        imageUrl: 'https://images.unsplash.com/photo-1511285560929-80b456fea0bc?q=80&w=1600&auto=format&fit=crop',
        altText: 'Cặp đôi trên phố cổ Sài Gòn'
      }
    ]
  }
  return currentBanner.value.images
})

const currentImageUrl = computed<string>(() => {
  const active = bannerImages.value[activeIndex.value] || bannerImages.value[0]
  return active?.imageUrl || ''
})

const currentImageAlt = computed<string>(() => {
  const active = bannerImages.value[activeIndex.value] || bannerImages.value[0]
  return active?.altText || currentBanner.value?.title || 'Hỷ Sự Studio'
})

const paddedIndex = computed(() => String(activeIndex.value + 1).padStart(2, '0'))
const paddedTotal = computed(() => String(Math.max(bannerImages.value.length, 1)).padStart(2, '0'))

function selectFrame(idx: number) {
  activeIndex.value = idx
  if (timer) {
    clearInterval(timer)
    timer = null
  }
}

onMounted(() => {
  const prefersReduced =
    typeof window !== 'undefined' &&
    window.matchMedia('(prefers-reduced-motion: reduce)').matches

  if (!prefersReduced && bannerImages.value.length > 1) {
    timer = setInterval(() => {
      activeIndex.value = (activeIndex.value + 1) % bannerImages.value.length
    }, 6500)
  }
})

onBeforeUnmount(() => {
  if (timer) {
    clearInterval(timer)
    timer = null
  }
})
</script>

<style lang="scss" scoped>
.cinema-hero {
  position: relative;
  width: 100%;
  background-color: var(--color-film-dark);
}

.hero-stage {
  position: relative;
  width: 100%;
  min-height: clamp(580px, 86vh, 840px);
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
  overflow: hidden;
  background-color: var(--color-film-dark);
}

.hero-backdrop {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  object-position: center 28%;
  filter: saturate(0.84) contrast(1.04) sepia(0.08);
}

.hero-vignette {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(95deg, rgba(17, 34, 32, 0.84) 0%, rgba(17, 34, 32, 0.45) 52%, rgba(17, 34, 32, 0.22) 100%),
    linear-gradient(0deg, rgba(17, 34, 32, 0.9) 0%, rgba(17, 34, 32, 0.12) 45%, rgba(17, 34, 32, 0.3) 100%);
  pointer-events: none;
}

// Ultra-light inline film grain texture
.hero-grain {
  position: absolute;
  inset: 0;
  opacity: 0.055;
  pointer-events: none;
  background-image: url("data:image/svg+xml,%3Csvg viewBox='0 0 200 200' xmlns='http://www.w3.org/2000/svg'%3E%3Cfilter id='n'%3E%3CfeTurbulence type='fractalNoise' baseFrequency='0.85' numOctaves='3' stitchTiles='stitch'/%3E%3C/filter%3E%3Crect width='100%25' height='100%25' filter='url(%23n)'/%3E%3C/svg%3E");
}

.cinema-mark {
  position: absolute;
  top: clamp(28px, 5vh, 52px);
  right: clamp(20px, 4.5vw, 64px);
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  color: rgba(244, 239, 229, 0.72);
  font-size: 1.35rem;
  letter-spacing: 5px;
  writing-mode: vertical-rl;
  pointer-events: none;
  z-index: 2;

  .mark-year {
    font-size: 0.78rem;
    letter-spacing: 4px;
    color: rgba(201, 138, 58, 0.82);
  }

  @media (max-width: 640px) {
    font-size: 1.05rem;
    top: 20px;
  }
}

.hero-body {
  position: relative;
  z-index: 2;
  padding-top: 96px;
  padding-bottom: clamp(36px, 5vh, 60px);
}

.hero-copy {
  max-width: 640px;
  color: var(--color-ivory-on-dark);
}

.hero-title {
  font-size: clamp(2.45rem, 5vw, 4.45rem);
  font-weight: 500;
  line-height: 1.07;
  letter-spacing: -0.018em;
  color: var(--color-ivory-on-dark);
  margin: 0 0 20px;
}

.hero-subtitle {
  font-size: clamp(0.95rem, 1.15vw, 1.06rem);
  line-height: 1.7;
  color: rgba(244, 239, 229, 0.84);
  font-weight: 300;
  max-width: 52ch;
  margin: 0 0 32px;
}

.hero-actions {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 24px;
}

.hero-primary-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding: 13px 28px;
  font-size: 0.92rem;
  font-weight: 500;
}

.hero-secondary-link {
  color: var(--color-ivory-on-dark);
  font-size: 0.92rem;
  font-weight: 400;
  padding-bottom: 4px;
  border-bottom: 1px solid rgba(244, 239, 229, 0.45);
  transition: border-color 0.25s ease, color 0.25s ease;

  &:hover {
    color: var(--color-amber);
    border-bottom-color: var(--color-amber);
  }
}

// Bottom 35mm Contact Strip
.hero-reel-bar {
  position: relative;
  z-index: 2;
  border-top: 1px solid rgba(244, 239, 229, 0.14);
  background: rgba(17, 34, 32, 0.56);
  backdrop-filter: blur(6px);
  padding: 16px 0;
}

.reel-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  flex-wrap: wrap;
}

.reel-meta {
  display: flex;
  align-items: center;
  gap: 20px;

  .reel-counter {
    font-size: 0.84rem;
    letter-spacing: 0.12em;
    color: var(--color-ivory-on-dark);
    font-weight: 500;
  }

  .reel-imprint {
    font-family: 'Courier New', Courier, monospace;
    font-size: 0.92rem;
    font-weight: 700;
    letter-spacing: 2px;
    color: var(--color-amber);
    opacity: 0.92;
  }
}

.reel-frames {
  display: flex;
  align-items: center;
  gap: 10px;
}

.reel-thumb {
  position: relative;
  width: 78px;
  height: 46px;
  padding: 0;
  border: 1px solid rgba(244, 239, 229, 0.28);
  background: #0d1a18;
  cursor: pointer;
  overflow: hidden;
  opacity: 0.62;
  transition: opacity 0.25s ease, border-color 0.25s ease;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }

  .frame-num {
    position: absolute;
    left: 5px;
    bottom: 3px;
    font-size: 0.65rem;
    color: #F4EFE5;
    text-shadow: 0 1px 3px rgba(0, 0, 0, 0.8);
    letter-spacing: 0.08em;
  }

  &:hover {
    opacity: 0.92;
  }

  &.active {
    opacity: 1;
    border-color: var(--color-amber);
  }

  @media (max-width: 600px) {
    width: 58px;
    height: 36px;
  }
}

.reel-fade-enter-active,
.reel-fade-leave-active {
  transition: opacity 0.55s ease;
}

.reel-fade-enter-from,
.reel-fade-leave-to {
  opacity: 0;
}
</style>
