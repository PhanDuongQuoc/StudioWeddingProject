<template>
  <div class="video-detail-page">
    <VintageLoading v-if="isLoading" text="Đang mở thước phim cưới..." />

    <div v-else-if="error || !video" class="error-wrap studio-container">
      <div class="error-card">
        <i class="fa-solid fa-film error-icon"></i>
        <h2 class="error-title font-serif">Không tìm thấy video cưới</h2>
        <p class="error-desc">{{ error || 'Video bạn tìm không tồn tại hoặc đã tạm ẩn.' }}</p>
        <router-link to="/video-cuoi" class="film-btn primary">Quay lại kho Video</router-link>
      </div>
    </div>

    <main v-else class="detail-shell">
      <div class="studio-container">
        <!-- Breadcrumb -->
        <nav class="detail-breadcrumb" aria-label="Điều hướng video">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <i class="fa-solid fa-chevron-right sep"></i>
          <router-link to="/video-cuoi">Video cưới</router-link>
          <i class="fa-solid fa-chevron-right sep"></i>
          <span class="current">{{ video.categoryName }}</span>
        </nav>

        <!-- Full-Width Cinema Theater Stage -->
        <section class="theater-stage">
          <div class="player-shell">
            <video
              v-if="isUploadSource"
              :src="video.videoUrl"
              :poster="resolveVideoPoster(video)"
              class="theater-media"
              controls
            ></video>
            <iframe
              v-else
              :src="resolveVideoEmbedUrl(video, false)"
              :title="video.title"
              class="theater-media"
              frameborder="0"
              allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
              allowfullscreen
            ></iframe>
          </div>
        </section>

        <!-- 2-Column Content: Story & Details | Linked Album & Booking -->
        <section class="detail-grid">
          <div class="detail-main-card">
            <div class="meta-top-row">
              <span class="cat-badge">{{ video.categoryName }}</span>
              <div class="top-utility">
                <button type="button" class="share-btn" @click="copyShareLink">
                  <i class="fa-solid" :class="isCopied ? 'fa-check' : 'fa-share-nodes'"></i>
                  <span>{{ isCopied ? 'Đã chép link' : 'Chia sẻ phim' }}</span>
                </button>
              </div>
            </div>

            <h1 class="detail-title font-serif">{{ video.title }}</h1>

            <dl class="facts-bar">
              <div v-if="video.coupleName">
                <dt>Cặp đôi</dt>
                <dd>{{ video.coupleName }}</dd>
              </div>
              <div v-if="video.location">
                <dt>Địa điểm quay</dt>
                <dd>{{ video.location }}</dd>
              </div>
              <div v-if="video.shootDate">
                <dt>Ngày thực hiện</dt>
                <dd>{{ formatDate(video.shootDate) }}</dd>
              </div>
              <div v-if="video.durationSeconds > 0">
                <dt>Thời lượng</dt>
                <dd>{{ formatVideoDuration(video.durationSeconds) }}</dd>
              </div>
              <div>
                <dt>Lượt xem</dt>
                <dd>{{ video.viewCount.toLocaleString('vi-VN') }}</dd>
              </div>
            </dl>

            <div v-if="video.description" class="story-block">
              <h2 class="block-label">Câu chuyện bộ phim</h2>
              <p class="story-text">{{ video.description }}</p>
            </div>
          </div>

          <aside class="detail-sidebar">
            <!-- Linked Album Card (if this video belongs to an Album) -->
            <div v-if="video.linkedAlbum" class="side-card linked-album-card">
              <span class="side-tag">Bộ ảnh đi kèm</span>
              <router-link :to="`/album/${video.linkedAlbum.slug}`" class="linked-album-media">
                <img
                  :src="video.linkedAlbum.coverImageUrl || '/images/banner-1.jpg'"
                  :alt="video.linkedAlbum.title"
                />
              </router-link>
              <h3 class="side-title font-serif">{{ video.linkedAlbum.title }}</h3>
              <p class="side-meta">{{ video.linkedAlbum.photoCount }} khung hình cưới</p>
              <router-link :to="`/album/${video.linkedAlbum.slug}`" class="film-btn outline full">
                Xem trọn bộ ảnh
              </router-link>
            </div>

            <!-- Booking Consultation Card -->
            <div class="side-card cta-side-card">
              <h3 class="side-title font-serif">Đặt lịch quay concept này</h3>
              <p class="side-desc">
                Nhận tư vấn kịch bản, ekip quay phim và báo giá trọn gói phù hợp ngày cưới của bạn.
              </p>
              <div class="side-actions">
                <router-link to="/lien-he" class="film-btn primary full">
                  Liên hệ tư vấn ngay
                </router-link>
                <router-link to="/goi-cuoi" class="film-btn outline full">
                  Xem gói cưới
                </router-link>
              </div>
            </div>
          </aside>
        </section>

        <!-- Related Wedding Films -->
        <section v-if="video.relatedVideos && video.relatedVideos.length > 0" class="related-section">
          <div class="related-head">
            <h2 class="related-heading font-serif">Phim cưới liên quan</h2>
            <router-link to="/video-cuoi" class="see-all-link">Xem toàn bộ kho phim</router-link>
          </div>

          <div class="related-grid">
            <router-link
              v-for="item in video.relatedVideos"
              :key="item.videoId"
              :to="`/video-cuoi/${item.slug}`"
              class="related-card"
            >
              <div class="rel-thumb">
                <img
                  :src="resolveVideoPoster(item)"
                  :alt="item.title"
                  loading="lazy"
                  @error="handleVideoPosterError($event, item)"
                />
                <span class="rel-play"><i class="fa-solid fa-play"></i></span>
                <span v-if="item.durationSeconds > 0" class="rel-duration">
                  {{ formatVideoDuration(item.durationSeconds) }}
                </span>
              </div>
              <div class="rel-body">
                <span class="rel-cat">{{ item.categoryName }}</span>
                <h3 class="rel-title font-serif">{{ item.title }}</h3>
              </div>
            </router-link>
          </div>
        </section>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import VintageLoading from '@/components/common/VintageLoading.vue'
import { getPublicVideoDetail } from '@/services/weddingVideoService'
import {
  formatVideoDuration,
  handleVideoPosterError,
  resolveVideoEmbedUrl,
  resolveVideoPoster,
  type WeddingVideoDetail
} from '@/types/weddingVideo'

const route = useRoute()
const video = ref<WeddingVideoDetail | null>(null)
const isLoading = ref(true)
const error = ref('')
const isCopied = ref(false)

const isUploadSource = computed(() => (video.value?.videoSource || '').toUpperCase() === 'UPLOAD')

async function loadVideo(slug: string) {
  isLoading.value = true
  error.value = ''
  try {
    const data = await getPublicVideoDetail(slug)
    video.value = data
    if (!data) {
      error.value = 'Video bạn tìm không tồn tại.'
    }
  } catch {
    video.value = null
    error.value = 'Không thể tải thông tin video cưới.'
  } finally {
    isLoading.value = false
  }
}

function formatDate(dateStr: string): string {
  try {
    return new Intl.DateTimeFormat('vi-VN', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    }).format(new Date(dateStr))
  } catch {
    return dateStr
  }
}

async function copyShareLink() {
  try {
    await navigator.clipboard.writeText(window.location.href)
    isCopied.value = true
    setTimeout(() => {
      isCopied.value = false
    }, 2000)
  } catch {
    // ignore clipboard errors
  }
}

watch(
  () => route.params.slug,
  (newSlug) => {
    if (typeof newSlug === 'string' && newSlug) {
      window.scrollTo({ top: 0, behavior: 'smooth' })
      void loadVideo(newSlug)
    }
  }
)

onMounted(() => {
  const slug = route.params.slug as string
  if (slug) {
    void loadVideo(slug)
  }
})
</script>

<style lang="scss" scoped>
.video-detail-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

.error-wrap {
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
  }

  .error-desc {
    margin: 0 0 22px;
    color: var(--color-ink-soft);
    font-size: 0.92rem;
  }
}

.detail-shell {
  padding: 22px 0 60px;
}

.detail-breadcrumb {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 16px;
  font-size: 0.82rem;
  color: var(--color-muted);
  flex-wrap: wrap;

  a {
    color: var(--color-ink-soft);
    text-decoration: none;

    &:hover {
      color: var(--color-burgundy);
    }
  }

  .sep {
    font-size: 0.62rem;
    opacity: 0.5;
  }

  .current {
    color: var(--color-burgundy);
    font-weight: 500;
  }
}

/* ==================== THEATER STAGE ==================== */
.theater-stage {
  background-color: #161013;
  border-radius: 24px;
  padding: clamp(8px, 1.4vw, 14px);
  margin-bottom: 24px;
  box-shadow: var(--shadow-card);
}

.player-shell {
  width: 100%;
  aspect-ratio: 16 / 9;
  max-height: 74vh;
  background-color: #000000;
  border-radius: 16px;
  overflow: hidden;
}

.theater-media {
  width: 100%;
  height: 100%;
  display: block;
}

/* ==================== DETAIL 2-COLUMN GRID ==================== */
.detail-grid {
  display: grid;
  grid-template-columns: minmax(0, 1.65fr) minmax(290px, 0.9fr);
  gap: 22px;
  align-items: start;
  margin-bottom: 44px;

  @media (max-width: 920px) {
    grid-template-columns: 1fr;
  }
}

.detail-main-card {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  padding: clamp(22px, 3vw, 34px);
}

.meta-top-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
  flex-wrap: wrap;
}

.cat-badge {
  padding: 4px 11px;
  border-radius: 999px;
  background-color: rgba(155, 29, 32, 0.08);
  color: var(--color-burgundy);
  font-size: 0.78rem;
  font-weight: 600;
}

.share-btn {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 7px 13px;
  background-color: var(--color-paper);
  border: 1px solid var(--color-border);
  border-radius: 8px;
  font-family: var(--font-sans);
  font-size: 0.8rem;
  font-weight: 500;
  color: var(--color-ink);
  cursor: pointer;

  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
  }
}

.detail-title {
  margin: 0 0 18px;
  font-size: clamp(1.75rem, 3vw, 2.45rem);
  font-weight: 500;
  line-height: 1.18;
}

.facts-bar {
  display: flex;
  flex-wrap: wrap;
  gap: 14px 28px;
  margin: 0 0 22px;
  padding: 16px 0;
  border-top: 1px solid var(--color-border-light);
  border-bottom: 1px solid var(--color-border-light);

  dt {
    font-size: 0.74rem;
    color: var(--color-muted);
    margin-bottom: 2px;
  }

  dd {
    margin: 0;
    font-size: 0.9rem;
    font-weight: 500;
    color: var(--color-ink);
  }
}

.block-label {
  margin: 0 0 8px;
  font-size: 0.88rem;
  font-weight: 600;
  color: var(--color-ink);
}

.story-text {
  margin: 0;
  font-size: 0.94rem;
  line-height: 1.72;
  color: var(--color-ink-soft);
  white-space: pre-line;
}

/* ==================== SIDEBAR ==================== */
.detail-sidebar {
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.side-card {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  padding: 22px;
}

.side-tag {
  display: inline-block;
  font-size: 0.76rem;
  font-weight: 600;
  color: var(--color-burgundy);
  margin-bottom: 10px;
}

.linked-album-media {
  display: block;
  aspect-ratio: 16 / 10;
  border-radius: 10px;
  overflow: hidden;
  margin-bottom: 12px;
  background-color: var(--color-paper-silk);

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }
}

.side-title {
  margin: 0 0 6px;
  font-size: 1.32rem;
  font-weight: 500;
  line-height: 1.25;
}

.side-meta,
.side-desc {
  margin: 0 0 16px;
  font-size: 0.86rem;
  line-height: 1.55;
  color: var(--color-ink-soft);
}

.side-actions {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.film-btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 10px 20px;
  border-radius: 999px;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  font-weight: 500;
  text-decoration: none;
  cursor: pointer;
  border: 1px solid transparent;
  transition: all 0.2s ease;

  &.full {
    width: 100%;
  }

  &.primary {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy);
    color: #FFFFFF;
    box-shadow: 0 8px 20px rgba(184, 41, 72, 0.22);

    &:hover {
      background-color: var(--color-burgundy-dark);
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

/* ==================== RELATED VIDEOS ==================== */
.related-head {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 18px;
  flex-wrap: wrap;
}

.related-heading {
  margin: 0;
  font-size: 1.65rem;
  font-weight: 500;
}

.see-all-link {
  font-size: 0.86rem;
  font-weight: 600;
  color: var(--color-burgundy);
  text-decoration: none;

  &:hover {
    text-decoration: underline;
  }
}

.related-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 16px;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 540px) {
    grid-template-columns: 1fr;
  }
}

.related-card {
  background: rgba(255, 255, 255, 0.94);
  border: 1px solid var(--color-border-light);
  border-radius: 18px;
  box-shadow: var(--shadow-card);
  overflow: hidden;
  text-decoration: none;
  color: inherit;
  transition: transform 0.24s ease, box-shadow 0.24s ease;

  &:hover {
    transform: translateY(-3px);
    box-shadow: var(--shadow-card-hover);

    .rel-title {
      color: var(--color-burgundy);
    }
  }
}

.rel-thumb {
  position: relative;
  aspect-ratio: 16 / 9;
  background-color: #112220;
  overflow: hidden;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }

  .rel-play {
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 38px;
    height: 38px;
    border-radius: 50%;
    background-color: rgba(17, 34, 32, 0.78);
    border: 1.5px solid rgba(255, 255, 255, 0.85);
    color: #FFFFFF;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-size: 0.78rem;
    padding-left: 2px;
  }

  .rel-duration {
    position: absolute;
    right: 8px;
    bottom: 8px;
    padding: 2px 6px;
    border-radius: 5px;
    background-color: rgba(17, 22, 20, 0.8);
    color: #FFFFFF;
    font-size: 0.7rem;
    font-variant-numeric: tabular-nums;
  }
}

.rel-body {
  padding: 12px 14px 14px;
}

.rel-cat {
  display: block;
  font-size: 0.74rem;
  color: var(--color-burgundy);
  font-weight: 500;
  margin-bottom: 4px;
}

.rel-title {
  margin: 0;
  font-size: 1.08rem;
  font-weight: 500;
  line-height: 1.3;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>
