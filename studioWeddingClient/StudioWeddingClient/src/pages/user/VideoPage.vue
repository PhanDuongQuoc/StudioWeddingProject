<template>
  <div class="video-gallery-page">
    <div class="studio-container page-shell">
      <!-- Romantic Editorial Header + Floating Pill Search -->
      <header class="page-head">
        <div class="head-copy">
          <span class="script-kicker">Khoảnh khắc đẹp nhất...</span>
          <h1 class="page-title font-serif">
            Phim cưới Hỷ Sự
            <svg class="title-heart-svg" viewBox="0 0 36 28" fill="none" aria-hidden="true">
              <path
                d="M2 22C8 21 15 16 19 10C21.5 6.5 25.5 5 28 7.5C30.5 10 29 15 24 18C19 21 13.5 17 14 12.5C14.5 8.5 18.5 6 21.5 8.5"
                stroke="currentColor"
                stroke-width="1.35"
                stroke-linecap="round"
              />
            </svg>
          </h1>
          <p class="page-subtitle">
            Những thước phim phóng sự và pre-wedding lưu giữ trọn vẹn âm thanh, ánh sáng và cảm xúc ngày chung đôi.
          </p>
        </div>

        <div class="head-search">
          <i class="fa-solid fa-magnifying-glass search-ico"></i>
          <input
            v-model="searchText"
            type="text"
            class="search-input"
            placeholder="Tìm theo tên phim, cặp đôi, địa điểm..."
            @input="debouncedFetchVideos"
          />
          <button
            v-if="searchText"
            type="button"
            class="search-clear"
            aria-label="Xóa từ khóa"
            @click="clearSearch"
          >
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>
      </header>

      <!-- Loading State -->
      <VintageLoading v-if="isLoading && videos.length === 0" text="Đang tải kho phim cưới..." />

      <template v-else>
        <!-- Signature Split Hero (Matches Reference Design) -->
        <section v-if="featuredVideo && !hasActiveFilter" class="featured-split">
          <!-- Left: Rounded Cinema Video Card -->
          <div class="hero-media-card" @click="playFeaturedInline = true">
            <template v-if="playFeaturedInline">
              <video
                v-if="isUploadSource(featuredVideo)"
                :src="featuredVideo.videoUrl"
                class="hero-player"
                controls
                autoplay
              ></video>
              <iframe
                v-else
                :src="resolveVideoEmbedUrl(featuredVideo, true)"
                :title="featuredVideo.title"
                class="hero-player"
                frameborder="0"
                allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
                allowfullscreen
              ></iframe>
            </template>

            <template v-else>
              <video
                v-if="shouldRenderMp4Frame(featuredVideo)"
                :src="`${featuredVideo.videoUrl}#t=0.5`"
                class="hero-poster"
                preload="metadata"
                muted
                playsinline
              ></video>
              <img
                v-else
                :src="resolveVideoPoster(featuredVideo)"
                :alt="featuredVideo.title"
                class="hero-poster"
                @error="onPosterError($event, featuredVideo)"
              />
              <div class="hero-scrim"></div>
              <button type="button" class="hero-play-btn" aria-label="Phát phim nổi bật">
                <i class="fa-solid fa-play"></i>
              </button>

              <span class="quality-pill">
                <i class="fa-solid fa-circle-play"></i>
                <span>HD 1080p</span>
              </span>

              <span v-if="featuredVideo.durationSeconds > 0" class="duration-pill">
                {{ formatVideoDuration(featuredVideo.durationSeconds) }}
              </span>
            </template>
          </div>

          <!-- Right: Luminous White Floating Detail Card -->
          <div class="hero-info-card">
            <div class="hero-badges">
              <span class="badge-solid">
                <i class="fa-solid fa-clapperboard"></i>
                {{ featuredVideo.categoryName }}
              </span>
              <span class="badge-blush">
                <i class="fa-solid fa-star"></i>
                Phim nổi bật
              </span>
            </div>

            <h2 class="hero-title font-serif">{{ featuredVideo.title }}</h2>

            <p v-if="featuredVideo.description" class="hero-desc">
              {{ featuredVideo.description }}
            </p>

            <div class="hero-facts-row">
              <div v-if="featuredVideo.coupleName" class="fact-item">
                <i class="fa-solid fa-clapperboard fact-ico"></i>
                <div>
                  <span class="fact-lbl">Cặp đôi</span>
                  <strong class="fact-val">{{ featuredVideo.coupleName }}</strong>
                </div>
              </div>

              <div v-if="featuredVideo.location" class="fact-item">
                <i class="fa-solid fa-location-dot fact-ico"></i>
                <div>
                  <span class="fact-lbl">Địa điểm</span>
                  <strong class="fact-val">{{ featuredVideo.location }}</strong>
                </div>
              </div>

              <div class="fact-item">
                <i class="fa-regular fa-eye fact-ico"></i>
                <div>
                  <span class="fact-lbl">Lượt xem</span>
                  <strong class="fact-val">{{ featuredVideo.viewCount.toLocaleString('vi-VN') }}</strong>
                </div>
              </div>
            </div>

            <div class="hero-actions">
              <button type="button" class="pill-btn primary" @click="openQuickPlayer(featuredVideo)">
                <i class="fa-solid fa-circle-play"></i>
                <span>Xem toàn màn hình</span>
              </button>

              <router-link :to="`/video-cuoi/${featuredVideo.slug}`" class="pill-btn outline">
                <i class="fa-solid fa-film"></i>
                <span>Xem chi tiết phim</span>
              </router-link>
            </div>
          </div>
        </section>

        <!-- Floating Category Filter Pills Bar -->
        <div class="filter-bar" role="tablist" aria-label="Danh mục phim cưới">
          <button
            type="button"
            role="tab"
            class="cat-pill"
            :aria-selected="selectedCategory === 'all'"
            :class="{ active: selectedCategory === 'all' }"
            @click="selectCategory('all')"
          >
            <i class="fa-solid fa-table-cells-large"></i>
            <span>Tất cả phim</span>
            <span class="pill-count">{{ totalCategoryCount }}</span>
          </button>

          <button
            v-for="cat in categories"
            :key="cat.categoryId"
            type="button"
            role="tab"
            class="cat-pill"
            :aria-selected="selectedCategory === cat.slug"
            :class="{ active: selectedCategory === cat.slug }"
            @click="selectCategory(cat.slug)"
          >
            <i class="fa-solid" :class="categoryIcon(cat.slug)"></i>
            <span>{{ cat.name }}</span>
            <span class="pill-count">{{ cat.videoCount }}</span>
          </button>
        </div>

        <!-- Empty State -->
        <div v-if="videos.length === 0" class="empty-card">
          <i class="fa-solid fa-film empty-icon"></i>
          <h3 class="empty-title font-serif">Chưa tìm thấy video phù hợp</h3>
          <p class="empty-desc">
            Hãy thử chọn danh mục khác hoặc xóa từ khóa tìm kiếm để xem toàn bộ kho phim cưới.
          </p>
          <button type="button" class="pill-btn primary" @click="resetFilters">
            Xem tất cả video
          </button>
        </div>

        <!-- Minimal-Text Full-Bleed Image-First Film Cards (Matches Reference) -->
        <section v-else class="video-grid" aria-label="Danh sách video cưới">
          <article
            v-for="video in videos"
            :key="video.videoId"
            class="visual-video-card"
            @click="openQuickPlayer(video)"
          >
            <video
              v-if="shouldRenderMp4Frame(video)"
              :src="`${video.videoUrl}#t=0.5`"
              class="card-poster"
              preload="metadata"
              muted
              playsinline
            ></video>
            <img
              v-else
              :src="resolveVideoPoster(video)"
              :alt="video.title"
              class="card-poster"
              loading="lazy"
              @error="onPosterError($event, video)"
            />
            <div class="card-scrim"></div>

            <!-- Top Row: Frosted Category Tag + Favorite Heart -->
            <div class="card-top-bar">
              <span class="card-glass-cat">
                <i class="fa-solid" :class="categoryIcon(video.categorySlug)"></i>
                <span>{{ video.categoryName }}</span>
              </span>

              <button
                type="button"
                class="card-heart-btn"
                :class="{ liked: likedIds.has(video.videoId) }"
                :aria-label="likedIds.has(video.videoId) ? 'Bỏ yêu thích' : 'Yêu thích'"
                @click.stop="toggleLike(video.videoId)"
              >
                <i :class="likedIds.has(video.videoId) ? 'fa-solid fa-heart' : 'fa-regular fa-heart'"></i>
              </button>
            </div>

            <!-- Center Play Hover Reveal -->
            <span class="card-center-play" aria-hidden="true">
              <i class="fa-solid fa-play"></i>
            </span>

            <!-- Bottom Minimal Overlay: Stats + Hover Title & Detail Link -->
            <div class="card-bottom-bar">
              <h3 class="card-hover-title font-serif">{{ video.title }}</h3>
              <div class="card-mini-meta">
                <div class="mini-stats">
                  <span><i class="fa-regular fa-eye"></i> {{ video.viewCount.toLocaleString('vi-VN') }}</span>
                  <span v-if="video.durationSeconds > 0">
                    <i class="fa-regular fa-clock"></i> {{ formatVideoDuration(video.durationSeconds) }}
                  </span>
                </div>

                <router-link
                  :to="`/video-cuoi/${video.slug}`"
                  class="mini-detail-btn"
                  @click.stop
                >
                  Chi tiết
                </router-link>
              </div>
            </div>
          </article>
        </section>
      </template>
    </div>

    <!-- Fullscreen Cinema Modal Player -->
    <q-dialog v-model="playerModalOpen" maximized transition-show="fade" transition-hide="fade">
      <div v-if="activeModalVideo" class="cinema-modal" @click="closeQuickPlayer">
        <header class="modal-topbar" @click.stop>
          <div class="modal-head-info">
            <span class="modal-cat">{{ activeModalVideo.categoryName }}</span>
            <h3 class="modal-title font-serif">{{ activeModalVideo.title }}</h3>
          </div>

          <div class="modal-head-actions">
            <router-link
              :to="`/video-cuoi/${activeModalVideo.slug}`"
              class="modal-detail-btn"
              @click="closeQuickPlayer"
            >
              Mở trang chi tiết
            </router-link>
            <button
              type="button"
              class="modal-close-btn"
              aria-label="Đóng trình phát"
              @click="closeQuickPlayer"
            >
              <i class="fa-solid fa-xmark"></i>
            </button>
          </div>
        </header>

        <div class="modal-stage" @click.stop>
          <div class="modal-player-frame">
            <video
              v-if="isUploadSource(activeModalVideo)"
              :src="activeModalVideo.videoUrl"
              class="modal-media"
              controls
              autoplay
            ></video>
            <iframe
              v-else
              :src="resolveVideoEmbedUrl(activeModalVideo, true)"
              :title="activeModalVideo.title"
              class="modal-media"
              frameborder="0"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              allowfullscreen
            ></iframe>
          </div>
        </div>
      </div>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onBeforeUnmount } from 'vue'
import VintageLoading from '@/components/common/VintageLoading.vue'
import {
  getPublicVideoCategories,
  getPublicVideos
} from '@/services/weddingVideoService'
import {
  formatVideoDuration,
  handleVideoPosterError,
  resolveVideoEmbedUrl,
  resolveVideoPoster,
  type VideoCategoryItem,
  type WeddingVideoCard
} from '@/types/weddingVideo'

const categories = ref<VideoCategoryItem[]>([])
const videos = ref<WeddingVideoCard[]>([])
const isLoading = ref(true)
const selectedCategory = ref('all')
const searchText = ref('')
const playFeaturedInline = ref(false)
const playerModalOpen = ref(false)
const activeModalVideo = ref<WeddingVideoCard | null>(null)
const likedIds = ref<Set<number>>(new Set())
let searchTimer: ReturnType<typeof setTimeout> | null = null

const totalCategoryCount = computed(() =>
  categories.value.reduce((acc, c) => acc + c.videoCount, 0)
)

const hasActiveFilter = computed(() =>
  selectedCategory.value !== 'all' || searchText.value.trim().length > 0
)

const featuredVideo = computed<WeddingVideoCard | null>(() => {
  if (videos.value.length === 0) return null
  return videos.value.find((v) => v.isFeatured) || videos.value[0] || null
})

const failedMp4ThumbIds = ref<Set<number>>(new Set())

function isUploadSource(video: WeddingVideoCard): boolean {
  return (video.videoSource || '').toUpperCase() === 'UPLOAD'
}

function shouldRenderMp4Frame(video: WeddingVideoCard): boolean {
  if (!isUploadSource(video)) return false
  const rawThumb = (video.thumbnailUrl || '').trim()
  const isLegacyPlaceholder = /^\/images\/banner-\d+\.(jpg|png|webp)$/i.test(rawThumb)
  return !rawThumb || isLegacyPlaceholder || failedMp4ThumbIds.value.has(video.videoId)
}

function onPosterError(event: Event, video: WeddingVideoCard) {
  if (isUploadSource(video)) {
    const next = new Set(failedMp4ThumbIds.value)
    next.add(video.videoId)
    failedMp4ThumbIds.value = next
    return
  }
  handleVideoPosterError(event, video)
}

function categoryIcon(slug: string): string {
  const s = (slug || '').toLowerCase()
  if (s.includes('pre-wedding')) return 'fa-clapperboard'
  if (s.includes('sde') || s.includes('phong-su')) return 'fa-heart'
  if (s.includes('gia-tien') || s.includes('thanh-hon')) return 'fa-ring'
  return 'fa-wand-magic-sparkles'
}

function toggleLike(id: number) {
  const next = new Set(likedIds.value)
  if (next.has(id)) next.delete(id)
  else next.add(id)
  likedIds.value = next
}

async function fetchCategories() {
  try {
    categories.value = await getPublicVideoCategories()
  } catch {
    categories.value = []
  }
}

async function fetchVideos() {
  isLoading.value = true
  try {
    videos.value = await getPublicVideos({
      categorySlug: selectedCategory.value === 'all' ? undefined : selectedCategory.value,
      search: searchText.value.trim() || undefined
    })
  } catch {
    videos.value = []
  } finally {
    isLoading.value = false
  }
}

function selectCategory(slug: string) {
  selectedCategory.value = slug
  playFeaturedInline.value = false
  void fetchVideos()
}

function debouncedFetchVideos() {
  if (searchTimer) clearTimeout(searchTimer)
  searchTimer = setTimeout(() => {
    void fetchVideos()
  }, 280)
}

function clearSearch() {
  searchText.value = ''
  void fetchVideos()
}

function resetFilters() {
  selectedCategory.value = 'all'
  searchText.value = ''
  void fetchVideos()
}

function openQuickPlayer(video: WeddingVideoCard) {
  playFeaturedInline.value = false
  activeModalVideo.value = video
  playerModalOpen.value = true
}

function closeQuickPlayer() {
  playerModalOpen.value = false
  activeModalVideo.value = null
}

function onKeydown(e: KeyboardEvent) {
  if (e.key === 'Escape' && playerModalOpen.value) {
    closeQuickPlayer()
  }
}

onMounted(async () => {
  window.addEventListener('keydown', onKeydown)
  await Promise.all([fetchCategories(), fetchVideos()])
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', onKeydown)
  if (searchTimer) clearTimeout(searchTimer)
})
</script>

<style lang="scss" scoped>
.video-gallery-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

.page-shell {
  padding-top: 16px;
  padding-bottom: 54px;
}

/* ==================== ROMANTIC HEADER + PILL SEARCH ==================== */
.page-head {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 20px 32px;
  margin-bottom: 26px;
  flex-wrap: wrap;
}

.head-copy {
  flex: 1 1 460px;
}

.page-title {
  margin: 0 0 8px;
  font-size: clamp(2.15rem, 3.6vw, 3.05rem);
  font-weight: 500;
  line-height: 1.08;
  color: var(--color-ink);
}

.page-subtitle {
  margin: 0;
  max-width: 56ch;
  font-size: 0.92rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

.head-search {
  position: relative;
  width: min(100%, 340px);
  flex-shrink: 0;
}

.search-ico {
  position: absolute;
  left: 18px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 0.86rem;
  color: var(--color-muted);
  pointer-events: none;
}

.search-input {
  width: 100%;
  height: 46px;
  padding: 0 38px 0 44px;
  background-color: rgba(255, 255, 255, 0.94);
  border: 1px solid var(--color-border-light);
  border-radius: 999px;
  box-shadow: var(--shadow-pill);
  font-family: var(--font-sans);
  font-size: 0.86rem;
  color: var(--color-ink);
  transition: border-color 0.2s ease, box-shadow 0.2s ease;

  &:focus {
    outline: none;
    border-color: var(--color-burgundy);
    box-shadow: 0 8px 26px rgba(184, 41, 72, 0.12);
  }
}

.search-clear {
  position: absolute;
  right: 12px;
  top: 50%;
  transform: translateY(-50%);
  width: 26px;
  height: 26px;
  border: none;
  background: transparent;
  color: var(--color-muted);
  cursor: pointer;
}

/* ==================== SPLIT FEATURED HERO (2 FLOATING CARDS) ==================== */
.featured-split {
  display: grid;
  grid-template-columns: minmax(0, 1.45fr) minmax(320px, 1fr);
  gap: 20px;
  align-items: stretch;
  margin-bottom: 26px;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.hero-media-card {
  position: relative;
  aspect-ratio: 16 / 10;
  width: 100%;
  border-radius: 22px;
  overflow: hidden;
  background-color: #1A1416;
  box-shadow: var(--shadow-card);
  cursor: pointer;
}

.hero-player,
.hero-poster {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.hero-poster {
  transition: transform 0.65s cubic-bezier(0.22, 1, 0.36, 1);
}

.hero-media-card:hover .hero-poster {
  transform: scale(1.03);
}

.hero-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(24, 16, 19, 0.42) 0%,
    rgba(24, 16, 19, 0.06) 45%,
    rgba(24, 16, 19, 0.08) 100%
  );
}

.hero-play-btn {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 68px;
  height: 68px;
  border-radius: 50%;
  border: 3px solid rgba(255, 255, 255, 0.92);
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  font-size: 1.3rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding-left: 4px;
  cursor: pointer;
  box-shadow: 0 12px 30px rgba(184, 41, 72, 0.42);
  transition: transform 0.24s ease, background-color 0.24s ease;

  &:hover {
    transform: translate(-50%, -50%) scale(1.08);
    background-color: var(--color-burgundy-dark);
  }
}

.quality-pill {
  position: absolute;
  left: 16px;
  bottom: 16px;
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 12px;
  border-radius: 999px;
  background-color: rgba(24, 18, 20, 0.66);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  font-size: 0.76rem;
  font-weight: 500;
}

.duration-pill {
  position: absolute;
  right: 16px;
  bottom: 16px;
  padding: 5px 11px;
  border-radius: 999px;
  background-color: rgba(24, 18, 20, 0.66);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  font-size: 0.76rem;
  font-weight: 600;
  font-variant-numeric: tabular-nums;
}

.hero-info-card {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  padding: clamp(22px, 2.8vw, 32px);
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.hero-badges {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 14px;
  flex-wrap: wrap;
}

.badge-solid {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 13px;
  border-radius: 999px;
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  font-size: 0.76rem;
  font-weight: 500;
}

.badge-blush {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 5px 13px;
  border-radius: 999px;
  background-color: var(--color-blush-soft);
  color: var(--color-burgundy);
  font-size: 0.76rem;
  font-weight: 600;
}

.hero-title {
  margin: 0 0 10px;
  font-size: clamp(1.7rem, 2.5vw, 2.25rem);
  font-weight: 600;
  line-height: 1.18;
  color: var(--color-ink);
}

.hero-desc {
  margin: 0 0 20px;
  font-size: 0.89rem;
  line-height: 1.65;
  color: var(--color-ink-soft);
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.hero-facts-row {
  display: flex;
  flex-wrap: wrap;
  gap: 14px 22px;
  padding: 16px 0 20px;
  border-top: 1px solid var(--color-border-light);
}

.fact-item {
  display: flex;
  align-items: flex-start;
  gap: 8px;

  .fact-ico {
    margin-top: 3px;
    font-size: 0.82rem;
    color: var(--color-ink-soft);
  }

  .fact-lbl {
    display: block;
    font-size: 0.72rem;
    color: var(--color-muted);
    line-height: 1.25;
  }

  .fact-val {
    display: block;
    font-size: 0.84rem;
    font-weight: 600;
    color: var(--color-ink);
  }
}

.hero-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

/* ==================== PILL BUTTONS ==================== */
.pill-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 10px 20px;
  border-radius: 999px;
  font-family: var(--font-sans);
  font-size: 0.85rem;
  font-weight: 500;
  text-decoration: none;
  cursor: pointer;
  border: 1px solid transparent;
  transition: all 0.2s ease;

  &.primary {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;
    box-shadow: 0 8px 20px rgba(184, 41, 72, 0.24);

    &:hover {
      background-color: var(--color-burgundy-dark);
      transform: translateY(-1px);
    }
  }

  &.outline {
    background-color: #FFFFFF;
    border-color: var(--color-border-dark);
    color: var(--color-ink);

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
      background-color: var(--color-blush-soft);
    }
  }
}

/* ==================== CATEGORY PILLS BAR ==================== */
.filter-bar {
  display: flex;
  align-items: center;
  gap: 10px;
  overflow-x: auto;
  padding: 4px 2px 10px;
  margin-bottom: 18px;
}

.cat-pill {
  flex-shrink: 0;
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 9px 16px;
  background-color: rgba(255, 255, 255, 0.94);
  border: 1px solid var(--color-border-light);
  border-radius: 999px;
  box-shadow: 0 4px 14px rgba(138, 43, 66, 0.04);
  font-family: var(--font-sans);
  font-size: 0.83rem;
  font-weight: 500;
  color: var(--color-ink-soft);
  cursor: pointer;
  transition: all 0.2s ease;

  i {
    font-size: 0.76rem;
    opacity: 0.82;
  }

  .pill-count {
    font-size: 0.72rem;
    min-width: 20px;
    height: 20px;
    padding: 0 6px;
    border-radius: 999px;
    background-color: var(--color-paper-silk);
    color: var(--color-ink-soft);
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-weight: 600;
  }

  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
  }

  &.active {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;
    box-shadow: 0 8px 20px rgba(184, 41, 72, 0.24);

    i {
      opacity: 1;
    }

    .pill-count {
      background-color: rgba(255, 255, 255, 0.24);
      color: #FFFFFF;
    }
  }
}

/* ==================== MINIMAL-TEXT IMAGE-FIRST CARDS ==================== */
.video-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 20px;

  @media (max-width: 960px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.visual-video-card {
  position: relative;
  aspect-ratio: 16 / 10;
  border-radius: 20px;
  overflow: hidden;
  background-color: #1A1416;
  box-shadow: var(--shadow-card);
  cursor: pointer;
  transition: transform 0.28s ease, box-shadow 0.28s ease;

  &:hover {
    transform: translateY(-4px);
    box-shadow: var(--shadow-card-hover);

    .card-poster {
      transform: scale(1.05);
    }

    .card-center-play {
      opacity: 1;
      transform: translate(-50%, -50%) scale(1);
    }

    .card-hover-title {
      opacity: 1;
      transform: translateY(0);
    }
  }
}

.card-poster {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.6s cubic-bezier(0.22, 1, 0.36, 1);
}

.card-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(22, 15, 18, 0.72) 0%,
    rgba(22, 15, 18, 0.14) 44%,
    rgba(22, 15, 18, 0.16) 100%
  );
}

.card-top-bar {
  position: absolute;
  top: 12px;
  left: 12px;
  right: 12px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
  z-index: 2;
}

.card-glass-cat {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 11px;
  border-radius: 999px;
  background-color: rgba(24, 18, 20, 0.56);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  font-size: 0.74rem;
  font-weight: 500;
}

.card-heart-btn {
  width: 34px;
  height: 34px;
  border-radius: 50%;
  border: 1px solid rgba(255, 255, 255, 0.28);
  background-color: rgba(24, 18, 20, 0.45);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.84rem;
  cursor: pointer;
  transition: background-color 0.2s ease, transform 0.2s ease;

  &:hover {
    transform: scale(1.08);
    background-color: rgba(184, 41, 72, 0.85);
  }

  &.liked {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;
  }
}

.card-center-play {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%) scale(0.88);
  width: 50px;
  height: 50px;
  border-radius: 50%;
  background-color: rgba(184, 41, 72, 0.9);
  border: 2px solid rgba(255, 255, 255, 0.9);
  color: #FFFFFF;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding-left: 3px;
  font-size: 0.95rem;
  opacity: 0;
  transition: opacity 0.25s ease, transform 0.25s ease;
  z-index: 2;
}

.card-bottom-bar {
  position: absolute;
  left: 14px;
  right: 14px;
  bottom: 12px;
  z-index: 2;
}

.card-hover-title {
  margin: 0 0 6px;
  font-size: 1.15rem;
  font-weight: 500;
  line-height: 1.25;
  color: #FFFFFF;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  opacity: 0;
  transform: translateY(6px);
  transition: opacity 0.25s ease, transform 0.25s ease;

  @media (hover: none) {
    opacity: 1;
    transform: none;
  }
}

.card-mini-meta {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}

.mini-stats {
  display: inline-flex;
  align-items: center;
  gap: 12px;
  color: rgba(255, 255, 255, 0.92);
  font-size: 0.78rem;
  font-weight: 500;
  font-variant-numeric: tabular-nums;

  i {
    margin-right: 4px;
    font-size: 0.74rem;
  }
}

.mini-detail-btn {
  padding: 3px 10px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.2);
  backdrop-filter: blur(6px);
  color: #FFFFFF;
  font-size: 0.72rem;
  font-weight: 500;
  text-decoration: none;

  &:hover {
    background-color: var(--color-burgundy);
    color: #FFFFFF;
  }
}

/* ==================== EMPTY CARD ==================== */
.empty-card {
  padding: 52px 24px;
  background: rgba(255, 255, 255, 0.9);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  text-align: center;

  .empty-icon {
    font-size: 2rem;
    color: var(--color-burgundy);
    margin-bottom: 10px;
  }

  .empty-title {
    margin: 0 0 6px;
    font-size: 1.55rem;
    font-weight: 500;
  }

  .empty-desc {
    margin: 0 auto 20px;
    max-width: 44ch;
    font-size: 0.9rem;
    color: var(--color-ink-soft);
  }
}

/* ==================== FULLSCREEN CINEMA MODAL ==================== */
.cinema-modal {
  width: 100vw;
  height: 100vh;
  background-color: #120E10;
  color: #FAF6F4;
  display: flex;
  flex-direction: column;
}

.modal-topbar {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding: 14px clamp(16px, 3vw, 32px);
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
}

.modal-head-info {
  min-width: 0;
}

.modal-cat {
  display: block;
  font-size: 0.74rem;
  color: #F4B4C2;
  margin-bottom: 2px;
}

.modal-title {
  margin: 0;
  font-size: 1.25rem;
  font-weight: 500;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.modal-head-actions {
  display: flex;
  align-items: center;
  gap: 10px;
  flex-shrink: 0;
}

.modal-detail-btn {
  padding: 7px 14px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.12);
  color: #FAF6F4;
  font-size: 0.8rem;
  font-weight: 500;
  text-decoration: none;

  &:hover {
    background-color: var(--color-burgundy);
  }
}

.modal-close-btn {
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 1px solid rgba(255, 255, 255, 0.22);
  background: transparent;
  color: #FAF6F4;
  cursor: pointer;

  &:hover {
    background-color: rgba(255, 255, 255, 0.18);
  }
}

.modal-stage {
  flex: 1;
  min-height: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: clamp(16px, 3vw, 36px);
}

.modal-player-frame {
  width: min(100%, 1080px);
  aspect-ratio: 16 / 9;
  max-height: calc(100vh - 110px);
  background-color: #000000;
  border-radius: 16px;
  overflow: hidden;
}

.modal-media {
  width: 100%;
  height: 100%;
  display: block;
}
</style>
