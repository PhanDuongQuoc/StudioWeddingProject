<template>
  <div class="album-detail-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở cuộn phim bộ ảnh cưới..." />

    <!-- 2. Error State -->
    <div v-else-if="error || !album" class="album-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không tìm thấy Album</h2>
        <p class="error-desc">{{ error || 'Album bạn đang tìm kiếm không tồn tại hoặc đã được ẩn.' }}</p>
        <router-link to="/album" class="btn-vintage">
          <i class="fa-solid fa-arrow-left"></i>
          <span>Quay lại kho Album</span>
        </router-link>
      </div>
    </div>

    <!-- 3. Main Content -->
    <main v-else class="album-detail-main">
      <!-- Breadcrumb Bar -->
      <section class="page-breadcrumb-bar">
        <div class="studio-container breadcrumb-inner">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <router-link to="/album">Album</router-link>
            <template v-if="album.categoryName">
              <span class="sep">/</span>
              <span class="current-crumb">{{ album.categoryName }}</span>
            </template>
          </nav>

          <span class="frame-counter" v-if="allPhotos.length > 0">
            KHUNG HÌNH {{ String(currentPhotoIndex + 1).padStart(2, '0') }} / {{ String(allPhotos.length).padStart(2, '0') }}
          </span>
        </div>
      </section>

      <!-- Darkroom Cinema Screening Stage -->
      <section class="screening-stage">
        <div class="studio-container">
          <div class="showcase-grid" :class="{ 'single-photo': allPhotos.length <= 1 }">
            <!-- Left: Main Framed Photo -->
            <div class="main-photo-wrap">
              <div class="main-photo-frame" @click="openLightbox(currentPhotoIndex)">
                <img
                  :src="currentMainPhotoUrl"
                  :alt="currentMainPhotoCaption || album.title"
                  class="main-img film-photo"
                />
                <button type="button" class="expand-hint" aria-label="Xem toàn màn hình">
                  <i class="fa-solid fa-expand"></i>
                  <span>Phóng to</span>
                </button>
              </div>
              <div v-if="currentMainPhotoCaption" class="main-photo-caption">
                <span class="caption-index">{{ String(currentPhotoIndex + 1).padStart(2, '0') }}</span>
                <p class="caption-text font-serif">{{ currentMainPhotoCaption }}</p>
              </div>
            </div>

            <!-- Right: Vertical Film Strip Thumbnails -->
            <div v-if="allPhotos.length > 1" class="side-thumbnails-col">
              <div class="thumbnails-stack">
                <button
                  v-for="(photo, idx) in visibleSideThumbnails"
                  :key="photo.photoId || idx"
                  type="button"
                  class="thumb-box"
                  :class="{ active: currentPhotoIndex === photo.originalIndex }"
                  @click="setMainPhoto(photo.originalIndex)"
                >
                  <img
                    :src="photo.thumbnailUrl || photo.imageUrl"
                    :alt="photo.caption || `${album.title} thumbnail ${idx + 1}`"
                    class="thumb-img film-photo"
                  />
                  <span class="thumb-num">{{ String(photo.originalIndex + 1).padStart(2, '0') }}</span>
                </button>
              </div>

              <div class="thumb-nav-arrows">
                <button type="button" class="thumb-arrow-btn" @click="prevThumbnail" title="Ảnh trước">
                  <i class="fa-solid fa-chevron-left"></i>
                </button>
                <span class="nav-pos">{{ String(currentPhotoIndex + 1).padStart(2, '0') }} / {{ String(allPhotos.length).padStart(2, '0') }}</span>
                <button type="button" class="thumb-arrow-btn" @click="nextThumbnail" title="Ảnh tiếp theo">
                  <i class="fa-solid fa-chevron-right"></i>
                </button>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Editorial Info & Story Section -->
      <section class="album-info-section">
        <div class="studio-container info-grid">
          <div class="info-main">
            <span class="album-kicker">BỘ ẢNH LƯU TRỮ · {{ album.categoryName || 'HỶ SỰ STUDIO' }}</span>
            <h1 class="album-title font-serif">{{ album.title }}</h1>
            <p v-if="album.description" class="album-description">
              {{ album.description }}
            </p>
          </div>

          <aside class="info-colophon">
            <dl class="meta-ledger">
              <div class="ledger-row" v-if="allPhotos.length > 0">
                <dt>Số lượng</dt>
                <dd>{{ allPhotos.length }} khung hình</dd>
              </div>
              <div class="ledger-row" v-if="albumYear">
                <dt>Thực hiện</dt>
                <dd>Năm {{ albumYear }}</dd>
              </div>
              <div class="ledger-row" v-if="album.categoryName">
                <dt>Chủ đề</dt>
                <dd>{{ album.categoryName }}</dd>
              </div>
            </dl>

            <router-link to="/lien-he" class="btn-vintage cta-full">
              <span>Đặt lịch chụp concept này</span>
              <i class="fa-solid fa-arrow-right-long"></i>
            </router-link>
          </aside>
        </div>
      </section>

      <!-- Contact Sheet Gallery Grid -->
      <section v-if="allPhotos.length > 0" class="bottom-gallery-section">
        <div class="studio-container">
          <div class="sheet-header">
            <span class="sheet-kicker">CONTACT SHEET · TOÀN BỘ KHUNG HÌNH</span>
            <span class="sheet-count">{{ allPhotos.length }} ảnh</span>
          </div>

          <div class="bottom-photos-grid">
            <button
              v-for="(photo, index) in allPhotos"
              :key="photo.photoId || index"
              type="button"
              class="gallery-photo-item"
              :class="{ active: currentPhotoIndex === index }"
              @click="setMainPhoto(index)"
            >
              <img
                :src="photo.thumbnailUrl || photo.imageUrl"
                :alt="photo.caption || `${album.title} ${index + 1}`"
                class="gallery-thumb-img film-photo"
                loading="lazy"
              />
              <span class="sheet-index">{{ String(index + 1).padStart(2, '0') }}</span>
            </button>
          </div>
        </div>
      </section>
    </main>

    <!-- Fullscreen Darkroom Lightbox Modal -->
    <q-dialog v-model="lightboxOpen" maximized transition-show="fade" transition-hide="fade">
      <div class="lightbox-container" @click="lightboxOpen = false">
        <div class="lightbox-topbar" @click.stop>
          <span class="lb-counter">{{ String(currentPhotoIndex + 1).padStart(2, '0') }} / {{ String(allPhotos.length).padStart(2, '0') }}</span>
          <span class="lb-title font-serif">{{ album?.title }}</span>
          <button type="button" class="lightbox-close-btn" @click="lightboxOpen = false" aria-label="Đóng">
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>

        <div class="lightbox-inner" @click.stop>
          <button type="button" class="lightbox-nav-btn prev" @click.stop="prevPhoto" aria-label="Ảnh trước">
            <i class="fa-solid fa-chevron-left"></i>
          </button>

          <div class="lightbox-figure">
            <img
              :src="currentMainPhotoUrl"
              :alt="currentMainPhotoCaption || album?.title"
              class="lightbox-img"
            />
            <p v-if="currentMainPhotoCaption" class="lightbox-caption font-serif">
              {{ currentMainPhotoCaption }}
            </p>
          </div>

          <button type="button" class="lightbox-nav-btn next" @click.stop="nextPhoto" aria-label="Ảnh tiếp theo">
            <i class="fa-solid fa-chevron-right"></i>
          </button>
        </div>
      </div>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { useAlbumDetail } from '@/composables/useAlbumDetail'
import VintageLoading from '@/components/common/VintageLoading.vue'
import VintageLightbox from '@/components/common/VintageLightbox.vue'

const route = useRoute()
const { album, isLoading, error, fetchAlbumDetail } = useAlbumDetail()

const currentPhotoIndex = ref(0)
const thumbWindowStart = ref(0)
const lightboxOpen = ref(false)

const allPhotos = computed(() => {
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
        caption: album.value.title,
        displayOrder: 1,
        isActive: true,
        createdAt: album.value.createdAt
      }
    ]
  }
  return []
})

const currentMainPhotoUrl = computed(() => {
  const photos = allPhotos.value
  if (photos.length === 0) return album.value?.coverImageUrl || ''
  const p = photos[currentPhotoIndex.value] || photos[0]
  return p.imageUrl || p.thumbnailUrl || ''
})

const currentMainPhotoCaption = computed(() => {
  const photos = allPhotos.value
  if (photos.length === 0) return ''
  const p = photos[currentPhotoIndex.value]
  return p?.caption || ''
})

const albumYear = computed(() => {
  if (!album.value?.createdAt) return '2024'
  try {
    return new Date(album.value.createdAt).getFullYear().toString()
  } catch {
    return '2024'
  }
})

const visibleSideThumbnails = computed(() => {
  const photos = allPhotos.value
  if (photos.length <= 1) return []
  const count = 3
  const start = thumbWindowStart.value % photos.length
  const res = []
  for (let i = 0; i < Math.min(count, photos.length); i++) {
    const idx = (start + i) % photos.length
    res.push({
      ...photos[idx],
      originalIndex: idx
    })
  }
  return res
})

function setMainPhoto(index: number) {
  currentPhotoIndex.value = index
}

function nextThumbnail() {
  const photos = allPhotos.value
  if (photos.length === 0) return
  thumbWindowStart.value = (thumbWindowStart.value + 1) % photos.length
  currentPhotoIndex.value = (currentPhotoIndex.value + 1) % photos.length
}

function prevThumbnail() {
  const photos = allPhotos.value
  if (photos.length === 0) return
  thumbWindowStart.value = (thumbWindowStart.value - 1 + photos.length) % photos.length
  currentPhotoIndex.value = (currentPhotoIndex.value - 1 + photos.length) % photos.length
}

function openLightbox(index: number) {
  currentPhotoIndex.value = index
  lightboxOpen.value = true
}

onMounted(async () => {
  const slug = route.params.slug as string
  if (slug) {
    await fetchAlbumDetail(slug)
  }
})
</script>

<style lang="scss" scoped>
.album-detail-page {
  min-height: 100vh;
  background-color: var(--color-paper);
  color: var(--color-ink);
}

.page-breadcrumb-bar {
  background-color: var(--color-paper-light);
  border-bottom: 1px solid var(--color-border-light);
  padding: 13px 0;

  .breadcrumb-inner {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    flex-wrap: wrap;
  }

  .frame-counter {
    font-size: 0.72rem;
    letter-spacing: 0.16em;
    color: var(--color-muted);
    font-weight: 500;
  }
}

// Darkroom Screening Stage
.screening-stage {
  background-color: var(--color-film-dark);
  padding: clamp(28px, 4vw, 48px) 0;
  border-bottom: 1px solid rgba(244, 239, 229, 0.12);

  .showcase-grid {
    display: grid;
    grid-template-columns: minmax(0, 1fr) 230px;
    gap: 18px;
    align-items: stretch;

    &.single-photo {
      grid-template-columns: 1fr;
    }

    @media (max-width: 860px) {
      grid-template-columns: 1fr;
      gap: 14px;
    }
  }

  .main-photo-wrap {
    display: flex;
    flex-direction: column;
    gap: 12px;
  }

  .main-photo-frame {
    position: relative;
    width: 100%;
    aspect-ratio: 16 / 10;
    overflow: hidden;
    background-color: #0B1615;
    border: 1px solid rgba(244, 239, 229, 0.14);
    cursor: zoom-in;

    .main-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .expand-hint {
      position: absolute;
      bottom: 14px;
      right: 14px;
      display: inline-flex;
      align-items: center;
      gap: 7px;
      padding: 6px 12px;
      background-color: rgba(17, 34, 32, 0.78);
      border: 1px solid rgba(244, 239, 229, 0.25);
      color: var(--color-ivory-on-dark);
      font-family: var(--font-sans);
      font-size: 0.75rem;
      cursor: pointer;
      opacity: 0.85;
      transition: opacity 0.2s ease, background-color 0.2s ease;
    }

    &:hover .expand-hint {
      opacity: 1;
      background-color: var(--color-burgundy);
      border-color: var(--color-burgundy);
    }
  }

  .main-photo-caption {
    display: flex;
    align-items: baseline;
    gap: 12px;
    color: var(--color-ivory-on-dark);

    .caption-index {
      font-size: 0.72rem;
      letter-spacing: 0.16em;
      color: var(--color-amber);
    }

    .caption-text {
      font-size: 1.05rem;
      font-style: italic;
      color: rgba(244, 239, 229, 0.84);
      margin: 0;
    }
  }

  .side-thumbnails-col {
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    gap: 12px;

    .thumbnails-stack {
      display: flex;
      flex-direction: column;
      gap: 10px;
      flex-grow: 1;

      @media (max-width: 860px) {
        flex-direction: row;
      }

      .thumb-box {
        position: relative;
        width: 100%;
        flex: 1;
        padding: 0;
        overflow: hidden;
        background-color: #0B1615;
        border: 1px solid rgba(244, 239, 229, 0.16);
        cursor: pointer;
        opacity: 0.62;
        transition: opacity 0.2s ease, border-color 0.2s ease;

        @media (max-width: 860px) {
          aspect-ratio: 4 / 3;
        }

        .thumb-img {
          width: 100%;
          height: 100%;
          object-fit: cover;
          display: block;
          transition: transform 0.3s ease;
        }

        .thumb-num {
          position: absolute;
          bottom: 6px;
          left: 8px;
          font-size: 0.65rem;
          letter-spacing: 0.12em;
          color: var(--color-ivory-on-dark);
          background-color: rgba(17, 34, 32, 0.72);
          padding: 1px 5px;
        }

        &:hover,
        &.active {
          opacity: 1;
          border-color: var(--color-amber);
        }
      }
    }

    .thumb-nav-arrows {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 10px;
      padding-top: 4px;

      .nav-pos {
        font-size: 0.72rem;
        letter-spacing: 0.14em;
        color: var(--color-muted-on-dark);
      }

      .thumb-arrow-btn {
        background: rgba(244, 239, 229, 0.06);
        border: 1px solid rgba(244, 239, 229, 0.2);
        width: 34px;
        height: 34px;
        display: inline-flex;
        align-items: center;
        justify-content: center;
        font-size: 0.78rem;
        color: var(--color-ivory-on-dark);
        cursor: pointer;
        transition: background-color 0.2s ease, border-color 0.2s ease;

        &:hover {
          background-color: var(--color-burgundy);
          border-color: var(--color-burgundy);
        }
      }
    }
  }
}

// Editorial Info Section
.album-info-section {
  padding: clamp(44px, 6vw, 72px) 0;
  background-color: var(--color-paper);

  .info-grid {
    display: grid;
    grid-template-columns: minmax(0, 1.35fr) minmax(0, 0.65fr);
    gap: clamp(28px, 5vw, 64px);
    align-items: start;

    @media (max-width: 860px) {
      grid-template-columns: 1fr;
    }
  }

  .album-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    text-transform: uppercase;
    margin-bottom: 12px;
  }

  .album-title {
    font-size: clamp(2rem, 4vw, 3rem);
    font-weight: 500;
    line-height: 1.1;
    color: var(--color-ink);
    margin: 0 0 18px;
  }

  .album-description {
    font-size: 0.96rem;
    line-height: 1.8;
    color: var(--color-ink-soft);
    margin: 0;
    max-width: 680px;
  }

  .info-colophon {
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);
    padding: 24px;

    .meta-ledger {
      margin: 0 0 22px;

      .ledger-row {
        display: flex;
        align-items: baseline;
        justify-content: space-between;
        gap: 16px;
        padding: 10px 0;
        border-bottom: 1px solid var(--color-border-light);
        font-size: 0.86rem;

        &:first-child {
          padding-top: 0;
        }

        dt {
          color: var(--color-muted);
        }

        dd {
          margin: 0;
          font-weight: 500;
          color: var(--color-ink);
        }
      }
    }

    .cta-full {
      width: 100%;
      justify-content: center;
      gap: 10px;
    }
  }
}

// Contact Sheet Gallery
.bottom-gallery-section {
  padding: clamp(44px, 6vw, 72px) 0 88px;
  background-color: var(--color-paper-silk);
  border-top: 1px solid var(--color-border-light);

  .sheet-header {
    display: flex;
    align-items: baseline;
    justify-content: space-between;
    margin-bottom: 22px;

    .sheet-kicker {
      font-size: 0.72rem;
      letter-spacing: 0.18em;
      color: var(--color-burgundy);
      font-weight: 600;
    }

    .sheet-count {
      font-size: 0.82rem;
      color: var(--color-muted);
    }
  }

  .bottom-photos-grid {
    display: grid;
    grid-template-columns: repeat(5, 1fr);
    gap: 14px;

    @media (max-width: 1024px) {
      grid-template-columns: repeat(4, 1fr);
    }

    @media (max-width: 640px) {
      grid-template-columns: repeat(2, 1fr);
      gap: 10px;
    }

    .gallery-photo-item {
      position: relative;
      padding: 6px;
      background-color: var(--color-paper-light);
      width: 100%;
      aspect-ratio: 4 / 3;
      overflow: hidden;
      border: 1px solid var(--color-border);
      cursor: pointer;
      transition: border-color 0.2s ease, transform 0.2s ease;

      .gallery-thumb-img {
        width: 100%;
        height: 100%;
        object-fit: cover;
        display: block;
      }

      .sheet-index {
        position: absolute;
        bottom: 10px;
        right: 10px;
        padding: 1px 6px;
        background-color: rgba(17, 34, 32, 0.76);
        color: var(--color-ivory-on-dark);
        font-size: 0.65rem;
        letter-spacing: 0.1em;
      }

      .photo-overlay-zoom {
        position: absolute;
        inset: 0;
        background: rgba(20, 26, 26, 0.45);
        display: flex;
        align-items: center;
        justify-content: center;
        opacity: 0;
        transition: opacity 0.25s ease;
        color: #FAF7F0;
        font-size: 1.25rem;
      }

      &:hover {
        border-color: var(--color-burgundy);
        transform: translateY(-2px);
      }

      &.active {
        border-color: var(--color-burgundy);
        box-shadow: 0 0 0 1px var(--color-burgundy);
      }
    }
  }
}

// Lightbox
.lightbox-container {
  position: fixed;
  inset: 0;
  background: rgba(11, 22, 21, 0.96);
  display: flex;
  flex-direction: column;
  z-index: 9999;

  .lightbox-topbar {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 18px 28px;
    border-bottom: 1px solid rgba(244, 239, 229, 0.12);

    .lb-counter {
      font-size: 0.76rem;
      letter-spacing: 0.16em;
      color: var(--color-amber);
    }

    .lb-title {
      font-size: 1.2rem;
      color: var(--color-ivory-on-dark);
    }

    .lightbox-close-btn {
      background: transparent;
      border: 1px solid rgba(244, 239, 229, 0.25);
      color: var(--color-ivory-on-dark);
      width: 38px;
      height: 38px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      font-size: 1.1rem;
      cursor: pointer;
      transition: background-color 0.2s ease, border-color 0.2s ease;

      &:hover {
        background-color: var(--color-burgundy);
        border-color: var(--color-burgundy);
      }
    }
  }

  .lightbox-inner {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 20px;
    padding: 24px 28px;
    min-height: 0;

    .lightbox-figure {
      flex: 1;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-width: 0;
      max-height: 100%;

      .lightbox-img {
        max-width: 100%;
        max-height: 76vh;
        object-fit: contain;
      }

      .lightbox-caption {
        margin: 14px 0 0;
        color: rgba(244, 239, 229, 0.8);
        font-size: 1.05rem;
        font-style: italic;
        text-align: center;
      }
    }

    .lightbox-nav-btn {
      background: rgba(244, 239, 229, 0.08);
      border: 1px solid rgba(244, 239, 229, 0.22);
      color: var(--color-ivory-on-dark);
      width: 44px;
      height: 44px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      flex-shrink: 0;
      transition: background-color 0.2s ease, border-color 0.2s ease;

      &:hover {
        background-color: var(--color-burgundy);
        border-color: var(--color-burgundy);
      }
    }
  }
}

.album-error-state {
  min-height: 55vh;
  display: flex;
  align-items: center;
  justify-content: center;

  .error-box {
    max-width: 480px;
    padding: 44px 36px;
    text-align: center;
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);

    .error-icon {
      font-size: 2rem;
      color: var(--color-burgundy);
      margin-bottom: 14px;
    }

    .error-title {
      font-size: 1.55rem;
      margin: 0 0 8px;
    }

    .error-desc {
      color: var(--color-ink-soft);
      font-size: 0.9rem;
      margin: 0 0 24px;
    }
  }
}
</style>
