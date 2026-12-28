<template>
  <section class="cinema-hero" aria-label="Giới thiệu Hỷ Sự Studio">
    <div class="studio-container">
      <div class="hero-card-stage">
        <transition name="reel-fade" mode="out-in">
          <img
            :key="currentImageUrl"
            :src="currentImageUrl"
            :alt="currentImageAlt"
            class="hero-backdrop"
          />
        </transition>

        <div class="hero-vignette" aria-hidden="true"></div>

        <!-- Editorial Copy Overlay -->
        <div class="hero-body">
          <div class="hero-copy animate-fade-in-up">
            <span class="hero-script font-script">Khoảnh khắc trăm năm...</span>
            <h1 class="hero-title font-serif">
              {{ currentBanner?.title || 'Lưu giữ tình yêu trong từng khung hình tinh tế' }}
            </h1>
            <p class="hero-subtitle">
              {{
                currentBanner?.description ||
                  'Hỷ Sự Studio kể lại ngày chung đôi bằng ánh sáng tự nhiên, sắc màu lãng mạn và cảm xúc chân thật nhất.'
              }}
            </p>

            <div class="hero-actions">
              <a href="#albums" class="hero-pill-primary">
                <span>Khám phá bộ ảnh</span>
              </a>
              <router-link to="/video-cuoi" class="hero-pill-glass">
                <i class="fa-solid fa-play"></i>
                <span>Xem phim cưới</span>
              </router-link>
            </div>
          </div>

          <!-- Bottom Minimal Reel Thumbnails -->
          <div v-if="bannerImages.length > 1" class="hero-reel-row">
            <div class="reel-frames" role="tablist" aria-label="Chọn khung hình mở đầu">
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
              </button>
            </div>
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
        altText: 'Ảnh cưới lãng mạn Hỷ Sự Studio'
      },
      {
        imageBannerId: 2,
        imageUrl: 'https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=1600&auto=format&fit=crop',
        altText: 'Khoảnh khắc cưới ánh sáng tự nhiên'
      },
      {
        imageBannerId: 3,
        imageUrl: 'https://images.unsplash.com/photo-1511285560929-80b456fea0bc?q=80&w=1600&auto=format&fit=crop',
        altText: 'Bộ ảnh cưới ngoài trời'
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
  padding: 14px 0 18px;
}

.hero-card-stage {
  position: relative;
  width: 100%;
  min-height: clamp(460px, 68vh, 640px);
  border-radius: 26px;
  overflow: hidden;
  background-color: #1F181B;
  box-shadow: var(--shadow-card-hover);
  display: flex;
  align-items: flex-end;
}

.hero-backdrop {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  object-position: center 26%;
}

.hero-vignette {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(
      90deg,
      rgba(26, 17, 21, 0.72) 0%,
      rgba(26, 17, 21, 0.36) 52%,
      rgba(26, 17, 21, 0.14) 100%
    ),
    linear-gradient(
      to top,
      rgba(26, 17, 21, 0.68) 0%,
      rgba(26, 17, 21, 0.05) 55%
    );
}

.hero-body {
  position: relative;
  z-index: 2;
  width: 100%;
  padding: clamp(28px, 4.5vw, 56px);
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24px;
  flex-wrap: wrap;
}

.hero-copy {
  max-width: 600px;
}

.hero-script {
  display: inline-block;
  font-size: clamp(1.35rem, 2.2vw, 1.75rem);
  color: #FAD3DC;
  margin-bottom: 6px;
}

.hero-title {
  margin: 0 0 12px;
  font-size: clamp(2.15rem, 4.2vw, 3.5rem);
  font-weight: 500;
  line-height: 1.08;
  color: #FFFFFF;
}

.hero-subtitle {
  margin: 0 0 26px;
  font-size: clamp(0.9rem, 1.1vw, 0.98rem);
  line-height: 1.65;
  color: rgba(255, 250, 250, 0.88);
  max-width: 50ch;
}

.hero-actions {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 12px;
}

.hero-pill-primary {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 12px 26px;
  border-radius: 999px;
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  font-size: 0.88rem;
  font-weight: 500;
  text-decoration: none;
  box-shadow: 0 10px 24px rgba(184, 41, 72, 0.36);
  transition: transform 0.2s ease, background-color 0.2s ease;

  &:hover {
    background-color: var(--color-burgundy-dark);
    color: #FFFFFF;
    transform: translateY(-1px);
  }
}

.hero-pill-glass {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 12px 24px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.16);
  backdrop-filter: blur(10px);
  border: 1px solid rgba(255, 255, 255, 0.36);
  color: #FFFFFF;
  font-size: 0.88rem;
  font-weight: 500;
  text-decoration: none;
  transition: background-color 0.2s ease;

  i {
    font-size: 0.76rem;
  }

  &:hover {
    background-color: rgba(255, 255, 255, 0.28);
    color: #FFFFFF;
  }
}

.hero-reel-row {
  flex-shrink: 0;
}

.reel-frames {
  display: flex;
  align-items: center;
  gap: 10px;
}

.reel-thumb {
  width: 68px;
  height: 46px;
  padding: 0;
  border-radius: 10px;
  overflow: hidden;
  border: 2px solid rgba(255, 255, 255, 0.35);
  background: transparent;
  opacity: 0.68;
  cursor: pointer;
  transition: opacity 0.2s ease, border-color 0.2s ease, transform 0.2s ease;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }

  &.active,
  &:hover {
    opacity: 1;
    border-color: #FFFFFF;
    transform: translateY(-2px);
  }
}

.reel-fade-enter-active,
.reel-fade-leave-active {
  transition: opacity 0.6s ease;
}

.reel-fade-enter-from,
.reel-fade-leave-to {
  opacity: 0;
}
</style>
