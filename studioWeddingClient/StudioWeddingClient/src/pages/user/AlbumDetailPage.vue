<template>
  <div class="album-detail-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở bộ ảnh cưới..." />

    <!-- 2. Error State -->
    <div v-else-if="error || !album" class="album-error-state studio-container">
      <div class="error-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không tìm thấy bộ ảnh</h2>
        <p class="error-desc">
          {{ error || 'Bộ ảnh bạn đang tìm kiếm không tồn tại hoặc đã được ẩn.' }}
        </p>
        <router-link to="/album" class="action-btn primary">
          Quay lại kho Album
        </router-link>
      </div>
    </div>

    <!-- 3. Modern Compact Album Showcase -->
    <main v-else class="album-showcase">
      <div class="studio-container">
        <!-- Breadcrumb Row -->
        <nav class="album-breadcrumb" aria-label="Điều hướng bộ ảnh">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <i class="fa-solid fa-chevron-right sep-icon"></i>
          <router-link to="/album">Album</router-link>
          <template v-if="album.categoryName">
            <i class="fa-solid fa-chevron-right sep-icon"></i>
            <span class="current-crumb">{{ album.categoryName }}</span>
          </template>
        </nav>

        <!-- Compact Modern Header -->
        <header class="album-header">
          <div class="header-main">
            <div class="header-badges">
              <span v-if="album.categoryName" class="category-pill">
                {{ album.categoryName }}
              </span>
              <span v-if="allPhotos.length > 0" class="meta-pill">
                <i class="fa-regular fa-images"></i>
                {{ allPhotos.length }} ảnh
              </span>
              <span v-if="albumYear" class="meta-pill">
                <i class="fa-regular fa-calendar"></i>
                {{ albumYear }}
              </span>
            </div>

            <h1 class="album-title font-serif">{{ album.title }}</h1>

            <p v-if="album.description" class="album-desc">
              {{ album.description }}
            </p>
          </div>

          <div class="header-actions">
            <button type="button" class="action-btn ghost" @click="copyShareLink">
              <i class="fa-solid" :class="isCopied ? 'fa-check' : 'fa-share-nodes'"></i>
              <span>{{ isCopied ? 'Đã chép link' : 'Chia sẻ' }}</span>
            </button>

            <button
              v-if="allPhotos.length > 0"
              type="button"
              class="action-btn primary"
              @click="openLightbox(0, true)"
            >
              <i class="fa-solid fa-play"></i>
              <span>Trình chiếu</span>
            </button>
          </div>
        </header>

        <!-- Above-the-Fold Modern Bento Hero Grid -->
        <section
          v-if="bentoPhotos.length > 0"
          class="bento-showcase"
          :class="`bento-count-${bentoPhotos.length}`"
          aria-label="Ảnh nổi bật của album"
        >
          <figure
            v-for="(photo, idx) in bentoPhotos"
            :key="photo.photoId || idx"
            class="bento-tile"
            :class="{ 'is-lead': idx === 0 }"
            @click="openLightbox(idx)"
          >
            <img
              :src="getPhotoSrc(photo)"
              :alt="photo.caption || `${album.title} ${idx + 1}`"
              class="bento-img"
              :loading="idx === 0 ? 'eager' : 'lazy'"
            />

            <div class="tile-hover-veil">
              <span v-if="photo.caption" class="tile-caption">{{ photo.caption }}</span>
              <span class="tile-expand-icon" aria-hidden="true">
                <i class="fa-solid fa-up-right-and-down-left-from-center"></i>
              </span>
            </div>

            <!-- Last tile "+N ảnh" modern overlay if album has more than 5 photos -->
            <button
              v-if="idx === bentoPhotos.length - 1 && extraPhotoCount > 0"
              type="button"
              class="more-photos-pill"
              @click.stop="openLightbox(idx)"
            >
              <i class="fa-solid fa-grip"></i>
              <span>Xem thêm +{{ extraPhotoCount }} ảnh</span>
            </button>
          </figure>
        </section>

        <!-- Clean All-Photos Gallery Grid (shown when album has > 1 photo) -->
        <section v-if="allPhotos.length > 1" class="gallery-section">
          <div class="gallery-toolbar">
            <div class="toolbar-title-group">
              <h2 class="section-heading font-serif">Tất cả hình ảnh</h2>
              <span class="count-badge">{{ allPhotos.length }}</span>
            </div>

            <div class="density-switch" role="tablist" aria-label="Bố cục lưới ảnh">
              <button
                type="button"
                role="tab"
                :aria-selected="gridCols === 3"
                :class="{ active: gridCols === 3 }"
                @click="gridCols = 3"
              >
                <i class="fa-solid fa-table-cells"></i>
                <span>3 cột</span>
              </button>
              <button
                type="button"
                role="tab"
                :aria-selected="gridCols === 2"
                :class="{ active: gridCols === 2 }"
                @click="gridCols = 2"
              >
                <i class="fa-solid fa-table-cells-large"></i>
                <span>2 cột</span>
              </button>
            </div>
          </div>

          <div class="photo-grid" :class="gridCols === 2 ? 'cols-2' : 'cols-3'">
            <figure
              v-for="(photo, index) in allPhotos"
              :key="photo.photoId || index"
              class="photo-card"
              @click="openLightbox(index)"
            >
              <div class="photo-thumb-wrap">
                <img
                  :src="getPhotoSrc(photo)"
                  :alt="photo.caption || `${album.title} ${index + 1}`"
                  class="photo-thumb"
                  loading="lazy"
                />
                <span class="zoom-badge" aria-hidden="true">
                  <i class="fa-solid fa-magnifying-glass-plus"></i>
                </span>
              </div>

              <figcaption v-if="photo.caption" class="photo-card-caption">
                {{ photo.caption }}
              </figcaption>
            </figure>
          </div>
        </section>

        <!-- Compact Modern CTA Card -->
        <section class="album-cta-card">
          <div class="cta-content">
            <h2 class="cta-title font-serif">Bạn yêu thích phong cách bộ ảnh này?</h2>
            <p class="cta-desc">
              Liên hệ Hỷ Sự Studio để nhận tư vấn concept, trang phục và lịch chụp phù hợp nhất cho hai bạn.
            </p>
          </div>

          <div class="cta-buttons">
            <router-link to="/lien-he" class="action-btn primary large">
              Đặt lịch chụp concept này
            </router-link>
            <router-link to="/goi-cuoi" class="action-btn outline large">
              Xem gói cưới
            </router-link>
          </div>
        </section>

        <!-- Bottom Back Link -->
        <div class="album-footer-nav">
          <router-link to="/album" class="back-link">
            <i class="fa-solid fa-arrow-left"></i>
            <span>Quay lại danh sách Album</span>
          </router-link>
        </div>
      </div>
    </main>

    <!-- Fullscreen Darkroom Lightbox with Filmstrip & Slideshow -->
    <q-dialog v-model="lightboxOpen" maximized transition-show="fade" transition-hide="fade">
      <div class="cinema-lightbox" @click="closeLightbox">
        <header class="lb-topbar" @click.stop>
          <div class="lb-left">
            <span class="lb-counter">{{ currentPhotoIndex + 1 }} / {{ allPhotos.length }}</span>
            <span class="lb-album-name">{{ album?.title }}</span>
          </div>

          <div class="lb-controls">
            <button
              v-if="allPhotos.length > 1"
              type="button"
              class="lb-ctrl-btn"
              :class="{ active: isSlideshowPlaying }"
              @click="toggleSlideshow"
            >
              <i class="fa-solid" :class="isSlideshowPlaying ? 'fa-pause' : 'fa-play'"></i>
              <span>{{ isSlideshowPlaying ? 'Tạm dừng' : 'Tự chạy' }}</span>
            </button>

            <button
              type="button"
              class="lb-close-btn"
              aria-label="Đóng trình xem ảnh"
              @click="closeLightbox"
            >
              <i class="fa-solid fa-xmark"></i>
            </button>
          </div>
        </header>

        <div class="lb-stage" @click.stop>
          <button
            v-if="allPhotos.length > 1"
            type="button"
            class="lb-arrow prev"
            aria-label="Ảnh trước"
            @click="prevPhoto"
          >
            <i class="fa-solid fa-chevron-left"></i>
          </button>

          <figure class="lb-figure">
            <img
              :key="currentPhotoIndex"
              :src="currentMainPhotoUrl"
              :alt="currentMainPhotoCaption || album?.title"
              class="lb-main-img"
            />
            <figcaption v-if="currentMainPhotoCaption" class="lb-caption">
              {{ currentMainPhotoCaption }}
            </figcaption>
          </figure>

          <button
            v-if="allPhotos.length > 1"
            type="button"
            class="lb-arrow next"
            aria-label="Ảnh tiếp theo"
            @click="nextPhoto"
          >
            <i class="fa-solid fa-chevron-right"></i>
          </button>
        </div>

        <footer v-if="allPhotos.length > 1" class="lb-filmstrip" @click.stop>
          <button
            v-for="(photo, idx) in allPhotos"
            :key="photo.photoId || idx"
            type="button"
            class="lb-thumb"
            :class="{ active: currentPhotoIndex === idx }"
            @click="currentPhotoIndex = idx"
          >
            <img
              :src="getThumbSrc(photo)"
              :alt="photo.caption || `Ảnh ${idx + 1}`"
            />
          </button>
        </footer>
      </div>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onBeforeUnmount } from 'vue'
import { useRoute } from 'vue-router'
import { useAlbumDetail } from '@/composables/useAlbumDetail'
import VintageLoading from '@/components/common/VintageLoading.vue'

interface AlbumPhotoItem {
  photoId: number
  imageUrl: string
  thumbnailUrl?: string | null
  caption?: string | null
  displayOrder?: number
}

const route = useRoute()
const { album, isLoading, error, fetchAlbumDetail } = useAlbumDetail()

const gridCols = ref<2 | 3>(3)
const currentPhotoIndex = ref(0)
const lightboxOpen = ref(false)
const isSlideshowPlaying = ref(false)
const isCopied = ref(false)
let slideshowTimer: ReturnType<typeof setInterval> | null = null

const allPhotos = computed<AlbumPhotoItem[]>(() => {
  if (!album.value) return []
  if (album.value.photos && album.value.photos.length > 0) {
    return album.value.photos
  }
  if (album.value.coverImageUrl) {
    return [
      {
        photoId: 0,
        imageUrl: album.value.coverImageUrl,
        thumbnailUrl: album.value.coverImageUrl,
        caption: album.value.title
      }
    ]
  }
  return []
})

const bentoPhotos = computed(() => allPhotos.value.slice(0, 5))

const extraPhotoCount = computed(() => Math.max(0, allPhotos.value.length - 5))

const currentMainPhotoUrl = computed(() => {
  const photos = allPhotos.value
  if (photos.length === 0) return album.value?.coverImageUrl || ''
  const p = photos[currentPhotoIndex.value] || photos[0]
  return p?.imageUrl || p?.thumbnailUrl || ''
})

const currentMainPhotoCaption = computed(() => {
  const photos = allPhotos.value
  if (photos.length === 0) return ''
  return photos[currentPhotoIndex.value]?.caption || ''
})

const albumYear = computed(() => {
  if (!album.value?.createdAt) return ''
  try {
    return new Date(album.value.createdAt).getFullYear().toString()
  } catch {
    return ''
  }
})

function getPhotoSrc(photo: AlbumPhotoItem): string {
  return photo.imageUrl || photo.thumbnailUrl || ''
}

function getThumbSrc(photo: AlbumPhotoItem): string {
  return photo.thumbnailUrl || photo.imageUrl || ''
}

function openLightbox(index: number, autoPlay = false) {
  currentPhotoIndex.value = index
  lightboxOpen.value = true
  if (autoPlay && allPhotos.value.length > 1) {
    startSlideshow()
  } else {
    stopSlideshow()
  }
}

function closeLightbox() {
  stopSlideshow()
  lightboxOpen.value = false
}

function nextPhoto() {
  if (allPhotos.value.length === 0) return
  currentPhotoIndex.value = (currentPhotoIndex.value + 1) % allPhotos.value.length
}

function prevPhoto() {
  if (allPhotos.value.length === 0) return
  currentPhotoIndex.value = (currentPhotoIndex.value - 1 + allPhotos.value.length) % allPhotos.value.length
}

function startSlideshow() {
  stopSlideshow()
  isSlideshowPlaying.value = true
  slideshowTimer = setInterval(() => {
    nextPhoto()
  }, 3600)
}

function stopSlideshow() {
  isSlideshowPlaying.value = false
  if (slideshowTimer) {
    clearInterval(slideshowTimer)
    slideshowTimer = null
  }
}

function toggleSlideshow() {
  if (isSlideshowPlaying.value) stopSlideshow()
  else startSlideshow()
}

async function copyShareLink() {
  try {
    await navigator.clipboard.writeText(window.location.href)
    isCopied.value = true
    setTimeout(() => {
      isCopied.value = false
    }, 2000)
  } catch {
    // Ignore clipboard error
  }
}

function handleKeydown(e: KeyboardEvent) {
  if (!lightboxOpen.value) return
  if (e.key === 'Escape') closeLightbox()
  else if (e.key === 'ArrowRight') nextPhoto()
  else if (e.key === 'ArrowLeft') prevPhoto()
}

watch(lightboxOpen, (open) => {
  if (!open) stopSlideshow()
})

watch(
  () => route.params.slug,
  async (newSlug) => {
    if (typeof newSlug === 'string' && newSlug) {
      currentPhotoIndex.value = 0
      await fetchAlbumDetail(newSlug)
    }
  }
)

onMounted(async () => {
  window.addEventListener('keydown', handleKeydown)
  const slug = route.params.slug as string
  if (slug) {
    await fetchAlbumDetail(slug)
  }
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleKeydown)
  stopSlideshow()
})
</script>

<style lang="scss" scoped>
.album-detail-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

/* ==================== ERROR STATE ==================== */
.album-error-state {
  min-height: 60vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 48px 20px;

  .error-card {
    max-width: 440px;
    width: 100%;
    padding: 36px 28px;
    background-color: #FFFFFF;
    border: 1px solid var(--color-border-light);
    border-radius: 14px;
    text-align: center;
  }

  .error-icon {
    font-size: 2rem;
    color: var(--color-burgundy);
    margin-bottom: 12px;
  }

  .error-title {
    margin: 0 0 8px;
    font-size: 1.7rem;
    font-weight: 500;
  }

  .error-desc {
    margin: 0 0 22px;
    font-size: 0.92rem;
    color: var(--color-ink-soft);
  }
}

/* ==================== MAIN CONTAINER SPACING ==================== */
.album-showcase {
  padding: 22px 0 56px;
}

/* ==================== BREADCRUMB ==================== */
.album-breadcrumb {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 18px;
  font-size: 0.82rem;
  color: var(--color-muted);

  a {
    color: var(--color-ink-soft);
    text-decoration: none;
    transition: color 0.18s ease;

    &:hover {
      color: var(--color-burgundy);
    }
  }

  .sep-icon {
    font-size: 0.62rem;
    opacity: 0.55;
  }

  .current-crumb {
    color: var(--color-burgundy);
    font-weight: 500;
  }
}

/* ==================== COMPACT MODERN HEADER ==================== */
.album-header {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 20px 32px;
  margin-bottom: 24px;
  flex-wrap: wrap;
}

.header-main {
  flex: 1 1 520px;
  min-width: 0;
}

.header-badges {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 8px;
  margin-bottom: 10px;
}

.category-pill {
  display: inline-flex;
  align-items: center;
  padding: 4px 11px;
  background-color: rgba(155, 29, 32, 0.08);
  color: var(--color-burgundy);
  border-radius: 999px;
  font-size: 0.78rem;
  font-weight: 600;
}

.meta-pill {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 4px 10px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  border-radius: 999px;
  font-size: 0.78rem;
  color: var(--color-ink-soft);

  i {
    font-size: 0.72rem;
    color: var(--color-muted);
  }
}

.album-title {
  margin: 0 0 8px;
  font-size: clamp(1.95rem, 3.2vw, 2.75rem);
  font-weight: 500;
  line-height: 1.14;
  color: var(--color-ink);
}

.album-desc {
  margin: 0;
  max-width: 66ch;
  font-size: 0.94rem;
  line-height: 1.62;
  color: var(--color-ink-soft);
}

.header-actions {
  display: flex;
  align-items: center;
  gap: 10px;
  flex-shrink: 0;
}

/* ==================== UNIFIED MODERN BUTTONS ==================== */
.action-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 10px 18px;
  border-radius: 999px;
  font-family: var(--font-sans);
  font-size: 0.85rem;
  font-weight: 500;
  text-decoration: none;
  cursor: pointer;
  transition: background-color 0.2s ease, border-color 0.2s ease, color 0.2s ease, transform 0.15s ease;

  i {
    font-size: 0.78rem;
  }

  &:active {
    transform: scale(0.98);
  }

  &.ghost {
    background-color: #FFFFFF;
    color: var(--color-ink);
    border: 1px solid var(--color-border);

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }

  &.outline {
    background-color: transparent;
    color: var(--color-ink);
    border: 1px solid var(--color-border-dark);

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }

  &.primary {
    background-color: var(--color-burgundy);
    color: #FFFFFF;
    border: 1px solid var(--color-burgundy);

    &:hover {
      background-color: #7D1518;
      border-color: #7D1518;
    }
  }

  &.large {
    padding: 11px 22px;
    font-size: 0.88rem;
  }
}

/* ==================== MODERN BENTO HERO SHOWCASE ==================== */
.bento-showcase {
  display: grid;
  gap: 12px;
  margin-bottom: 40px;
  border-radius: 22px;
  overflow: hidden;
  box-shadow: var(--shadow-card);

  /* 5+ photos: 1 large left (58%) + 2x2 grid right (42%) */
  &.bento-count-5 {
    grid-template-columns: 1.38fr 1fr 1fr;
    grid-template-rows: repeat(2, 235px);

    .bento-tile.is-lead {
      grid-row: 1 / span 2;
      grid-column: 1 / 2;
    }
  }

  /* 4 photos: 1 large left + 1 wide top right + 2 bottom right */
  &.bento-count-4 {
    grid-template-columns: 1.35fr 1fr 1fr;
    grid-template-rows: repeat(2, 230px);

    .bento-tile.is-lead {
      grid-row: 1 / span 2;
      grid-column: 1 / 2;
    }

    .bento-tile:nth-child(2) {
      grid-column: 2 / span 2;
    }
  }

  /* 3 photos: 1 large left + 2 stacked right */
  &.bento-count-3 {
    grid-template-columns: 1.55fr 1fr;
    grid-template-rows: repeat(2, 225px);

    .bento-tile.is-lead {
      grid-row: 1 / span 2;
    }
  }

  /* 2 photos: balanced 2-column showcase */
  &.bento-count-2 {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    grid-template-rows: 420px;
  }

  /* 1 photo: single clean cinematic frame */
  &.bento-count-1 {
    grid-template-columns: 1fr;
    grid-template-rows: clamp(320px, 56vh, 520px);
  }

  @media (max-width: 960px) {
    &.bento-count-5,
    &.bento-count-4 {
      grid-template-columns: repeat(2, minmax(0, 1fr));
      grid-template-rows: 320px 180px 180px;

      .bento-tile.is-lead {
        grid-column: 1 / span 2;
        grid-row: 1 / 2;
      }

      .bento-tile:nth-child(2) {
        grid-column: auto;
      }
    }

    &.bento-count-3 {
      grid-template-columns: repeat(2, minmax(0, 1fr));
      grid-template-rows: 300px 190px;

      .bento-tile.is-lead {
        grid-column: 1 / span 2;
        grid-row: 1 / 2;
      }
    }

    &.bento-count-2 {
      grid-template-rows: 300px;
    }
  }

  @media (max-width: 600px) {
    gap: 8px;
    border-radius: 12px;

    &.bento-count-5,
    &.bento-count-4 {
      grid-template-rows: 240px 140px 140px;
    }

    &.bento-count-3 {
      grid-template-rows: 230px 145px;
    }

    &.bento-count-2 {
      grid-template-columns: 1fr;
      grid-template-rows: 240px 240px;
    }
  }
}

.bento-tile {
  position: relative;
  margin: 0;
  width: 100%;
  height: 100%;
  overflow: hidden;
  background-color: var(--color-paper-silk);
  cursor: zoom-in;

  .bento-img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    transition: transform 0.55s cubic-bezier(0.22, 1, 0.36, 1);
  }

  &:hover .bento-img {
    transform: scale(1.035);
  }

  .tile-hover-veil {
    position: absolute;
    inset: 0;
    background: linear-gradient(
      to top,
      rgba(17, 22, 20, 0.62) 0%,
      rgba(17, 22, 20, 0.08) 42%,
      rgba(17, 22, 20, 0) 100%
    );
    display: flex;
    align-items: flex-end;
    justify-content: space-between;
    gap: 12px;
    padding: 14px 16px;
    opacity: 0;
    transition: opacity 0.24s ease;
  }

  &:hover .tile-hover-veil {
    opacity: 1;
  }

  .tile-caption {
    color: #FFFFFF;
    font-size: 0.84rem;
    line-height: 1.35;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
    overflow: hidden;
  }

  .tile-expand-icon {
    flex-shrink: 0;
    width: 30px;
    height: 30px;
    border-radius: 50%;
    background-color: rgba(255, 255, 255, 0.9);
    color: var(--color-ink);
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-size: 0.72rem;
    margin-left: auto;
  }

  .more-photos-pill {
    position: absolute;
    right: 12px;
    bottom: 12px;
    z-index: 2;
    display: inline-flex;
    align-items: center;
    gap: 7px;
    padding: 8px 13px;
    background-color: rgba(255, 255, 255, 0.94);
    color: var(--color-ink);
    border: 1px solid rgba(28, 27, 24, 0.12);
    border-radius: 8px;
    font-family: var(--font-sans);
    font-size: 0.8rem;
    font-weight: 600;
    cursor: pointer;
    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.14);
    transition: background-color 0.2s ease, color 0.2s ease;

    &:hover {
      background-color: var(--color-burgundy);
      color: #FFFFFF;
      border-color: var(--color-burgundy);
    }
  }
}

/* ==================== CLEAN ALL-PHOTOS GALLERY ==================== */
.gallery-section {
  margin-bottom: 44px;
}

.gallery-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding-bottom: 16px;
  margin-bottom: 20px;
  border-bottom: 1px solid var(--color-border-light);
  flex-wrap: wrap;
}

.toolbar-title-group {
  display: flex;
  align-items: center;
  gap: 10px;
}

.section-heading {
  margin: 0;
  font-size: 1.55rem;
  font-weight: 500;
  color: var(--color-ink);
}

.count-badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 26px;
  height: 24px;
  padding: 0 8px;
  border-radius: 999px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  font-size: 0.76rem;
  font-weight: 600;
  color: var(--color-ink-soft);
}

.density-switch {
  display: inline-flex;
  padding: 3px;
  background-color: #FFFFFF;
  border: 1px solid var(--color-border-light);
  border-radius: 9px;
  gap: 2px;

  button {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 6px 12px;
    border: none;
    border-radius: 6px;
    background: transparent;
    color: var(--color-ink-soft);
    font-family: var(--font-sans);
    font-size: 0.8rem;
    font-weight: 500;
    cursor: pointer;
    transition: background-color 0.18s ease, color 0.18s ease;

    &.active {
      background-color: var(--color-paper);
      color: var(--color-burgundy);
      font-weight: 600;
    }
  }
}

.photo-grid {
  display: grid;
  gap: 18px;

  &.cols-3 {
    grid-template-columns: repeat(3, minmax(0, 1fr));

    .photo-thumb-wrap {
      aspect-ratio: 4 / 3;
    }
  }

  &.cols-2 {
    grid-template-columns: repeat(2, minmax(0, 1fr));

    .photo-thumb-wrap {
      aspect-ratio: 3 / 2;
    }
  }

  @media (max-width: 900px) {
    &.cols-3 {
      grid-template-columns: repeat(2, minmax(0, 1fr));
    }
  }

  @media (max-width: 560px) {
    gap: 14px;

    &.cols-3,
    &.cols-2 {
      grid-template-columns: 1fr;
    }
  }
}

.photo-card {
  margin: 0;
  background: rgba(255, 255, 255, 0.94);
  border: 1px solid var(--color-border-light);
  border-radius: 18px;
  box-shadow: var(--shadow-card);
  overflow: hidden;
  cursor: zoom-in;
  transition: transform 0.24s ease, border-color 0.24s ease, box-shadow 0.24s ease;

  &:hover {
    transform: translateY(-3px);
    border-color: var(--color-blush-border);
    box-shadow: var(--shadow-card-hover);

    .photo-thumb {
      transform: scale(1.03);
    }

    .zoom-badge {
      opacity: 1;
    }
  }
}

.photo-thumb-wrap {
  position: relative;
  width: 100%;
  overflow: hidden;
  background-color: var(--color-paper-silk);

  .photo-thumb {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    transition: transform 0.5s cubic-bezier(0.22, 1, 0.36, 1);
  }

  .zoom-badge {
    position: absolute;
    right: 10px;
    bottom: 10px;
    width: 32px;
    height: 32px;
    border-radius: 50%;
    background-color: rgba(255, 255, 255, 0.92);
    color: var(--color-ink);
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-size: 0.78rem;
    opacity: 0;
    transition: opacity 0.2s ease;
  }
}

.photo-card-caption {
  padding: 11px 14px;
  font-size: 0.85rem;
  line-height: 1.45;
  color: var(--color-ink-soft);
}

/* ==================== COMPACT MODERN CTA CARD ==================== */
.album-cta-card {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px 32px;
  padding: 28px 34px;
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  flex-wrap: wrap;

  @media (max-width: 640px) {
    padding: 22px 20px;
  }
}

.cta-content {
  flex: 1 1 380px;
}

.cta-title {
  margin: 0 0 6px;
  font-size: clamp(1.35rem, 2.2vw, 1.7rem);
  font-weight: 500;
  color: var(--color-ink);
}

.cta-desc {
  margin: 0;
  font-size: 0.9rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

.cta-buttons {
  display: flex;
  align-items: center;
  gap: 10px;
  flex-wrap: wrap;
}

/* ==================== BOTTOM BACK NAV ==================== */
.album-footer-nav {
  margin-top: 24px;
}

.back-link {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  font-size: 0.86rem;
  font-weight: 500;
  color: var(--color-ink-soft);
  text-decoration: none;
  transition: color 0.18s ease;

  &:hover {
    color: var(--color-burgundy);
  }
}

/* ==================== FULLSCREEN DARKROOM LIGHTBOX ==================== */
.cinema-lightbox {
  width: 100vw;
  height: 100vh;
  background-color: #0F1413;
  color: #F4EFE5;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

.lb-topbar {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding: 14px clamp(16px, 3vw, 32px);
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
}

.lb-left {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 0;
}

.lb-counter {
  padding: 3px 9px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.1);
  font-size: 0.78rem;
  font-weight: 600;
  color: #F4EFE5;
  font-variant-numeric: tabular-nums;
}

.lb-album-name {
  font-size: 0.94rem;
  font-weight: 500;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.lb-controls {
  display: flex;
  align-items: center;
  gap: 10px;
}

.lb-ctrl-btn {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 7px 14px;
  background-color: rgba(255, 255, 255, 0.08);
  color: #F4EFE5;
  border: 1px solid rgba(255, 255, 255, 0.18);
  border-radius: 8px;
  font-family: var(--font-sans);
  font-size: 0.8rem;
  cursor: pointer;

  &.active,
  &:hover {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;
  }
}

.lb-close-btn {
  width: 36px;
  height: 36px;
  border-radius: 8px;
  border: 1px solid rgba(255, 255, 255, 0.18);
  background: rgba(255, 255, 255, 0.06);
  color: #F4EFE5;
  cursor: pointer;

  &:hover {
    background-color: rgba(255, 255, 255, 0.18);
    color: #FFFFFF;
  }
}

.lb-stage {
  flex: 1;
  min-height: 0;
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 16px clamp(52px, 7vw, 88px);

  @media (max-width: 600px) {
    padding: 12px 14px;
  }
}

.lb-figure {
  margin: 0;
  max-width: 100%;
  max-height: 100%;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.lb-main-img {
  max-width: 100%;
  max-height: calc(100vh - 210px);
  border-radius: 8px;
  object-fit: contain;
  display: block;
  animation: lbFade 0.24s ease;
}

@keyframes lbFade {
  from {
    opacity: 0.25;
    transform: scale(0.985);
  }
  to {
    opacity: 1;
    transform: scale(1);
  }
}

.lb-caption {
  margin: 12px 0 0;
  font-size: 0.92rem;
  color: rgba(244, 239, 229, 0.88);
  text-align: center;
}

.lb-arrow {
  position: absolute;
  top: 50%;
  transform: translateY(-50%);
  width: 42px;
  height: 42px;
  border-radius: 50%;
  border: 1px solid rgba(255, 255, 255, 0.22);
  background-color: rgba(15, 20, 19, 0.72);
  color: #FFFFFF;
  cursor: pointer;
  transition: background-color 0.2s ease, border-color 0.2s ease;

  &.prev {
    left: 16px;
  }

  &.next {
    right: 16px;
  }

  &:hover {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
  }
}

.lb-filmstrip {
  flex-shrink: 0;
  display: flex;
  justify-content: center;
  gap: 8px;
  padding: 12px 20px 16px;
  overflow-x: auto;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}

.lb-thumb {
  flex-shrink: 0;
  width: 64px;
  height: 46px;
  padding: 0;
  border: 2px solid transparent;
  border-radius: 6px;
  background: transparent;
  opacity: 0.45;
  cursor: pointer;
  overflow: hidden;
  transition: opacity 0.2s ease, border-color 0.2s ease;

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
  }
}
</style>
