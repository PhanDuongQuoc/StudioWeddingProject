<template>
  <div class="video-gallery-page">
    <div class="studio-container page-shell">
      <!-- Compact Modern Page Header -->
      <header class="page-head">
        <div class="head-copy">
          <h1 class="page-title font-serif">Phim cưới Hỷ Sự</h1>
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
        <!-- Signature Screening Room Hero (Featured Film) -->
        <section v-if="featuredVideo && !hasActiveFilter" class="screening-hero">
          <div class="hero-stage" @click="playFeaturedInline = true">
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
              <img
                :src="resolveVideoPoster(featuredVideo)"
                :alt="featuredVideo.title"
                class="hero-poster"
              />
              <div class="hero-scrim"></div>
              <button type="button" class="hero-play-btn" aria-label="Phát phim nổi bật">
                <i class="fa-solid fa-play"></i>
              </button>
              <span v-if="featuredVideo.durationSeconds > 0" class="duration-chip on-hero">
                {{ formatVideoDuration(featuredVideo.durationSeconds) }}
              </span>
            </template>
          </div>

          <div class="hero-info">
            <div class="hero-meta-top">
              <span class="hero-category">{{ featuredVideo.categoryName }}</span>
              <span class="hero-featured-tag">Phim nổi bật</span>
            </div>

            <h2 class="hero-title font-serif">{{ featuredVideo.title }}</h2>

            <p v-if="featuredVideo.description" class="hero-desc">
              {{ featuredVideo.description }}
            </p>

            <dl class="hero-facts">
              <div v-if="featuredVideo.coupleName">
                <dt>Cặp đôi</dt>
                <dd>{{ featuredVideo.coupleName }}</dd>
              </div>
              <div v-if="featuredVideo.location">
                <dt>Địa điểm</dt>
                <dd>{{ featuredVideo.location }}</dd>
              </div>
              <div>
                <dt>Lượt xem</dt>
                <dd>{{ featuredVideo.viewCount.toLocaleString('vi-VN') }}</dd>
              </div>
            </dl>

            <div class="hero-actions">
              <button type="button" class="film-btn primary" @click="openQuickPlayer(featuredVideo)">
                <i class="fa-solid fa-play"></i>
                <span>Xem toàn màn hình</span>
              </button>
              <router-link :to="`/video-cuoi/${featuredVideo.slug}`" class="film-btn ghost-dark">
                Xem chi tiết phim
              </router-link>
            </div>
          </div>
        </section>

        <!-- Category Filter Tabs -->
        <div class="filter-bar" role="tablist" aria-label="Danh mục phim cưới">
          <button
            type="button"
            role="tab"
            class="cat-pill"
            :aria-selected="selectedCategory === 'all'"
            :class="{ active: selectedCategory === 'all' }"
            @click="selectCategory('all')"
          >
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
          <button type="button" class="film-btn primary" @click="resetFilters">
            Xem tất cả video
          </button>
        </div>

        <!-- Modern 3-Column Video Cards Grid -->
        <section v-else class="video-grid" aria-label="Danh sách video cưới">
          <article v-for="video in videos" :key="video.videoId" class="video-card">
            <div class="card-poster-wrap" @click="openQuickPlayer(video)">
              <img
                :src="resolveVideoPoster(video)"
                :alt="video.title"
                class="card-poster"
                loading="lazy"
              />
              <div class="card-poster-overlay">
                <span class="card-play-circle" aria-hidden="true">
                  <i class="fa-solid fa-play"></i>
                </span>
              </div>
              <span class="card-cat-tag">{{ video.categoryName }}</span>
              <span v-if="video.durationSeconds > 0" class="duration-chip">
                {{ formatVideoDuration(video.durationSeconds) }}
              </span>
            </div>

            <div class="card-body">
              <router-link :to="`/video-cuoi/${video.slug}`" class="card-title font-serif">
                {{ video.title }}
              </router-link>

              <p v-if="video.coupleName || video.location" class="card-sub">
                <span v-if="video.coupleName">{{ video.coupleName }}</span>
                <span v-if="video.coupleName && video.location" class="sub-sep">/</span>
                <span v-if="video.location">{{ video.location }}</span>
              </p>

              <div class="card-footer">
                <span class="card-views">
                  <i class="fa-regular fa-eye"></i>
                  {{ video.viewCount.toLocaleString('vi-VN') }} lượt xem
                </span>

                <router-link :to="`/video-cuoi/${video.slug}`" class="card-detail-link">
                  Chi tiết
                </router-link>
              </div>
            </div>
          </article>
        </section>

        <!-- Compact Consultation CTA Card -->
        <section class="video-cta-card">
          <div class="cta-copy">
            <h2 class="cta-title font-serif">Lưu giữ câu chuyện ngày cưới bằng thước phim điện ảnh</h2>
            <p class="cta-desc">
              Đội ngũ quay dựng của Hỷ Sự Studio tư vấn kịch bản Pre-wedding Film và gói quay Phóng sự cưới SDE phù hợp lịch trình hai bạn.
            </p>
          </div>
          <div class="cta-actions">
            <router-link to="/lien-he" class="film-btn primary">Đặt lịch tư vấn quay phim</router-link>
            <router-link to="/goi-cuoi" class="film-btn outline">Xem bảng giá gói cưới</router-link>
          </div>
        </section>
      </template>
    </div>

    <!-- Quick Cinema Modal Player -->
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

function isUploadSource(video: WeddingVideoCard): boolean {
  return (video.videoSource || '').toUpperCase() === 'UPLOAD'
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
  background-color: var(--color-paper);
  color: var(--color-ink);
}

.page-shell {
  padding: 28px 0 60px;
}

/* ==================== COMPACT HEADER ==================== */
.page-head {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 18px 32px;
  margin-bottom: 26px;
  flex-wrap: wrap;
}

.head-copy {
  flex: 1 1 460px;
}

.page-title {
  margin: 0 0 6px;
  font-size: clamp(2rem, 3.4vw, 2.85rem);
  font-weight: 500;
  line-height: 1.12;
  color: var(--color-ink);
}

.page-subtitle {
  margin: 0;
  max-width: 60ch;
  font-size: 0.94rem;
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
  left: 14px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 0.84rem;
  color: var(--color-muted);
  pointer-events: none;
}

.search-input {
  width: 100%;
  height: 42px;
  padding: 0 36px 0 38px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border);
  border-radius: 10px;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  color: var(--color-ink);
  transition: border-color 0.2s ease;

  &:focus {
    outline: none;
    border-color: var(--color-burgundy);
  }
}

.search-clear {
  position: absolute;
  right: 8px;
  top: 50%;
  transform: translateY(-50%);
  width: 26px;
  height: 26px;
  border: none;
  background: transparent;
  color: var(--color-muted);
  cursor: pointer;

  &:hover {
    color: var(--color-ink);
  }
}

/* ==================== SIGNATURE SCREENING HERO ==================== */
.screening-hero {
  display: grid;
  grid-template-columns: minmax(0, 1.52fr) minmax(300px, 1fr);
  background-color: #112220;
  color: #F4EFE5;
  border-radius: 16px;
  overflow: hidden;
  margin-bottom: 30px;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.hero-stage {
  position: relative;
  aspect-ratio: 16 / 9;
  width: 100%;
  background-color: #0B1413;
  overflow: hidden;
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

.hero-stage:hover .hero-poster {
  transform: scale(1.03);
}

.hero-scrim {
  position: absolute;
  inset: 0;
  background: radial-gradient(circle at center, rgba(11, 20, 19, 0.15) 0%, rgba(11, 20, 19, 0.45) 100%);
}

.hero-play-btn {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 68px;
  height: 68px;
  border-radius: 50%;
  border: 2px solid rgba(255, 255, 255, 0.85);
  background-color: rgba(155, 29, 32, 0.92);
  color: #FFFFFF;
  font-size: 1.3rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding-left: 4px;
  cursor: pointer;
  transition: transform 0.25s ease, background-color 0.25s ease;

  &:hover {
    transform: translate(-50%, -50%) scale(1.08);
    background-color: #9B1D20;
  }
}

.hero-info {
  padding: clamp(24px, 3vw, 34px);
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.hero-meta-top {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 12px;
  flex-wrap: wrap;
}

.hero-category {
  padding: 4px 10px;
  border-radius: 999px;
  background-color: rgba(201, 138, 58, 0.18);
  color: #E7B977;
  font-size: 0.76rem;
  font-weight: 600;
}

.hero-featured-tag {
  padding: 4px 10px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.1);
  color: rgba(244, 239, 229, 0.85);
  font-size: 0.75rem;
}

.hero-title {
  margin: 0 0 10px;
  font-size: clamp(1.6rem, 2.3vw, 2.15rem);
  font-weight: 500;
  line-height: 1.2;
  color: #FAF6EE;
}

.hero-desc {
  margin: 0 0 20px;
  font-size: 0.9rem;
  line-height: 1.65;
  color: rgba(244, 239, 229, 0.78);
  display: -webkit-box;
  -webkit-line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.hero-facts {
  display: flex;
  flex-wrap: wrap;
  gap: 14px 26px;
  margin: 0 0 24px;
  padding-top: 16px;
  border-top: 1px solid rgba(244, 239, 229, 0.14);

  dt {
    font-size: 0.73rem;
    color: rgba(244, 239, 229, 0.56);
    margin-bottom: 2px;
  }

  dd {
    margin: 0;
    font-size: 0.86rem;
    font-weight: 500;
    color: #FAF6EE;
  }
}

.hero-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

/* ==================== BUTTONS ==================== */
.film-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 10px 18px;
  border-radius: 8px;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  font-weight: 500;
  text-decoration: none;
  cursor: pointer;
  border: 1px solid transparent;
  transition: background-color 0.2s ease, border-color 0.2s ease, color 0.2s ease;

  &.primary {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;

    &:hover {
      background-color: #7D1518;
      border-color: #7D1518;
    }
  }

  &.ghost-dark {
    background-color: rgba(255, 255, 255, 0.08);
    border-color: rgba(255, 255, 255, 0.22);
    color: #FAF6EE;

    &:hover {
      background-color: rgba(255, 255, 255, 0.16);
    }
  }

  &.outline {
    background-color: transparent;
    border-color: var(--color-border-dark);
    color: var(--color-ink);

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }
}

/* ==================== CATEGORY FILTER BAR ==================== */
.filter-bar {
  display: flex;
  align-items: center;
  gap: 8px;
  overflow-x: auto;
  padding-bottom: 6px;
  margin-bottom: 22px;
}

.cat-pill {
  flex-shrink: 0;
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 8px 14px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  border-radius: 999px;
  font-family: var(--font-sans);
  font-size: 0.84rem;
  font-weight: 500;
  color: var(--color-ink-soft);
  cursor: pointer;
  transition: border-color 0.18s ease, background-color 0.18s ease, color 0.18s ease;

  .pill-count {
    font-size: 0.74rem;
    padding: 1px 7px;
    border-radius: 999px;
    background-color: var(--color-paper);
    color: var(--color-muted);
  }

  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
  }

  &.active {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;

    .pill-count {
      background-color: rgba(255, 255, 255, 0.22);
      color: #FFFFFF;
    }
  }
}

/* ==================== VIDEO GRID ==================== */
.video-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 20px;
  margin-bottom: 44px;

  @media (max-width: 960px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.video-card {
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  border-radius: 12px;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  transition: transform 0.22s ease, border-color 0.22s ease, box-shadow 0.22s ease;

  &:hover {
    transform: translateY(-2px);
    border-color: var(--color-border);
    box-shadow: 0 10px 24px rgba(28, 27, 24, 0.06);

    .card-poster {
      transform: scale(1.035);
    }

    .card-play-circle {
      transform: scale(1.08);
      background-color: var(--color-burgundy);
    }
  }
}

.card-poster-wrap {
  position: relative;
  aspect-ratio: 16 / 9;
  background-color: #112220;
  overflow: hidden;
  cursor: pointer;
}

.card-poster {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.55s cubic-bezier(0.22, 1, 0.36, 1);
}

.card-poster-overlay {
  position: absolute;
  inset: 0;
  background: linear-gradient(to top, rgba(17, 22, 20, 0.45) 0%, rgba(17, 22, 20, 0.05) 55%);
  display: flex;
  align-items: center;
  justify-content: center;
}

.card-play-circle {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  background-color: rgba(17, 34, 32, 0.78);
  border: 1.5px solid rgba(255, 255, 255, 0.85);
  color: #FFFFFF;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding-left: 3px;
  font-size: 0.95rem;
  transition: transform 0.22s ease, background-color 0.22s ease;
}

.card-cat-tag {
  position: absolute;
  left: 10px;
  top: 10px;
  padding: 3px 9px;
  border-radius: 6px;
  background-color: rgba(17, 22, 20, 0.72);
  color: #FFFFFF;
  font-size: 0.72rem;
  font-weight: 500;
}

.duration-chip {
  position: absolute;
  right: 10px;
  bottom: 10px;
  padding: 3px 8px;
  border-radius: 6px;
  background-color: rgba(17, 22, 20, 0.82);
  color: #FFFFFF;
  font-size: 0.74rem;
  font-weight: 600;
  font-variant-numeric: tabular-nums;

  &.on-hero {
    right: 14px;
    bottom: 14px;
  }
}

.card-body {
  padding: 15px 16px 16px;
  display: flex;
  flex-direction: column;
  flex: 1;
}

.card-title {
  font-size: 1.2rem;
  font-weight: 500;
  line-height: 1.3;
  color: var(--color-ink);
  text-decoration: none;
  margin-bottom: 6px;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;

  &:hover {
    color: var(--color-burgundy);
  }
}

.card-sub {
  margin: 0 0 12px;
  font-size: 0.83rem;
  color: var(--color-ink-soft);

  .sub-sep {
    margin: 0 6px;
    opacity: 0.45;
  }
}

.card-footer {
  margin-top: auto;
  padding-top: 10px;
  border-top: 1px solid var(--color-border-light);
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-size: 0.78rem;
}

.card-views {
  color: var(--color-muted);
  display: inline-flex;
  align-items: center;
  gap: 5px;
}

.card-detail-link {
  color: var(--color-burgundy);
  font-weight: 600;
  text-decoration: none;

  &:hover {
    text-decoration: underline;
  }
}

/* ==================== EMPTY & CTA CARDS ==================== */
.empty-card {
  padding: 52px 24px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  border-radius: 14px;
  text-align: center;
  margin-bottom: 40px;

  .empty-icon {
    font-size: 2rem;
    color: var(--color-muted);
    margin-bottom: 10px;
  }

  .empty-title {
    margin: 0 0 6px;
    font-size: 1.5rem;
    font-weight: 500;
  }

  .empty-desc {
    margin: 0 auto 20px;
    max-width: 44ch;
    font-size: 0.9rem;
    color: var(--color-ink-soft);
  }
}

.video-cta-card {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px 32px;
  padding: 28px 32px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  border-radius: 14px;
  flex-wrap: wrap;

  @media (max-width: 640px) {
    padding: 22px 20px;
  }
}

.cta-copy {
  flex: 1 1 400px;
}

.cta-title {
  margin: 0 0 6px;
  font-size: clamp(1.35rem, 2.2vw, 1.7rem);
  font-weight: 500;
}

.cta-desc {
  margin: 0;
  font-size: 0.9rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

.cta-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

/* ==================== QUICK CINEMA MODAL ==================== */
.cinema-modal {
  width: 100vw;
  height: 100vh;
  background-color: #0D1413;
  color: #FAF6EE;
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
  color: #E7B977;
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
  padding: 7px 13px;
  border-radius: 8px;
  background-color: rgba(255, 255, 255, 0.1);
  color: #FAF6EE;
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
  border-radius: 8px;
  border: 1px solid rgba(255, 255, 255, 0.2);
  background: transparent;
  color: #FAF6EE;
  cursor: pointer;

  &:hover {
    background-color: rgba(255, 255, 255, 0.16);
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
  border-radius: 10px;
  overflow: hidden;
}

.modal-media {
  width: 100%;
  height: 100%;
  display: block;
}
</style>
