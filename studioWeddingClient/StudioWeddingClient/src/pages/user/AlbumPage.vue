<template>
  <div class="album-page">
    <VintageLoading v-if="isLoading" text="Đang mở thư viện ảnh cưới..." />

    <div v-else-if="error" class="album-error-state studio-container">
      <div class="error-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải danh sách Album</h2>
        <p class="error-desc">{{ error }}</p>
        <button type="button" class="btn-vintage retry-btn" @click="fetchAlbums">
          Thử lại
        </button>
      </div>
    </div>

    <main v-else class="album-main">
      <div class="studio-container page-body">
        <!-- Romantic Editorial Header -->
        <header class="page-head">
          <div class="head-copy">
            <span class="script-kicker">Ký ức qua từng khung hình...</span>
            <h1 class="page-title font-serif">
              Album Ảnh Cưới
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
              Khám phá những bộ ảnh cưới tinh tế, nhẹ nhàng và đầy cảm xúc được thực hiện bởi Hỷ Sự Studio.
            </p>
          </div>
        </header>

        <!-- Floating Category Filter Pills -->
        <div class="filter-bar" role="tablist" aria-label="Danh mục Album">
          <button
            type="button"
            role="tab"
            class="cat-pill"
            :aria-selected="selectedCategory === 'all'"
            :class="{ active: selectedCategory === 'all' }"
            @click="onCategoryChange('all')"
          >
            <i class="fa-solid fa-table-cells-large"></i>
            <span>Tất cả bộ ảnh</span>
            <span class="pill-count">{{ totalAllAlbumsCount }}</span>
          </button>

          <button
            v-for="cat in categories"
            :key="cat.categoryId"
            type="button"
            role="tab"
            class="cat-pill"
            :aria-selected="selectedCategory === cat.slug"
            :class="{ active: selectedCategory === cat.slug }"
            @click="onCategoryChange(cat.slug)"
          >
            <i class="fa-regular fa-images"></i>
            <span>{{ cat.name }}</span>
            <span class="pill-count">{{ cat.albumCount || 0 }}</span>
          </button>
        </div>

        <!-- Empty State -->
        <div v-if="albums.length === 0" class="empty-card">
          <h3 class="empty-title font-serif">Chưa có bộ ảnh nào trong chủ đề này</h3>
          <p class="empty-desc">Mời bạn khám phá toàn bộ bộ sưu tập ảnh cưới của Hỷ Sự Studio.</p>
          <button type="button" class="btn-vintage retry-btn" @click="onCategoryChange('all')">
            Xem tất cả Album
          </button>
        </div>

        <!-- Minimal-Text Full-Bleed Image-First Album Grid -->
        <section v-else class="albums-grid" aria-label="Danh sách album ảnh cưới">
          <router-link
            v-for="album in albums"
            :key="album.albumId"
            :to="`/album/${album.slug}`"
            class="visual-album-card"
          >
            <img
              :src="album.coverImageUrl || defaultAlbumCover"
              :alt="album.title"
              class="card-img"
              loading="lazy"
            />
            <div class="card-scrim"></div>

            <div class="card-top">
              <span class="glass-pill">
                <i class="fa-regular fa-images"></i>
                {{ album.totalPhotos || 0 }} ảnh
              </span>
              <span class="glass-arrow" aria-hidden="true">
                <i class="fa-solid fa-arrow-up-right-from-square"></i>
              </span>
            </div>

            <div class="card-bottom">
              <h2 class="card-title font-serif">{{ album.title }}</h2>
            </div>
          </router-link>
        </section>

        <!-- Clean Pill Pagination -->
        <div v-if="totalPages > 1" class="pagination-row">
          <button
            type="button"
            class="page-arrow-btn"
            :disabled="page <= 1"
            @click="setPage(page - 1)"
            title="Trang trước"
          >
            <i class="fa-solid fa-chevron-left"></i>
          </button>

          <span class="page-indicator">
            {{ page }} / {{ totalPages }}
          </span>

          <button
            type="button"
            class="page-arrow-btn"
            :disabled="page >= totalPages"
            @click="setPage(page + 1)"
            title="Trang sau"
          >
            <i class="fa-solid fa-chevron-right"></i>
          </button>
        </div>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAlbum } from '@/composables/useAlbum'
import VintageLoading from '@/components/common/VintageLoading.vue'

const route = useRoute()
const router = useRouter()

const {
  albums,
  categories,
  selectedCategory,
  page,
  totalItems,
  totalPages,
  isLoading,
  error,
  fetchAlbums,
  setCategory,
  setPage,
} = useAlbum()

const defaultAlbumCover =
  'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80'

const totalAllAlbumsCount = computed(() => {
  return categories.value.reduce((acc, cat) => acc + (cat.albumCount || 0), 0) || totalItems.value
})

async function onCategoryChange(slug: string) {
  await setCategory(slug)
  const query: Record<string, string> = {}
  if (slug !== 'all') {
    query.category = slug
  }
  await router.replace({ query })
}

onMounted(async () => {
  if (route.query.category && typeof route.query.category === 'string') {
    selectedCategory.value = route.query.category
  }
  await fetchAlbums()
})

watch(
  () => route.query,
  async (newQuery) => {
    const cat = (newQuery.category as string) || 'all'
    if (cat !== selectedCategory.value) {
      selectedCategory.value = cat
      await fetchAlbums()
    }
  }
)
</script>

<style lang="scss" scoped>
.album-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

.page-body {
  padding-top: 16px;
  padding-bottom: 56px;
}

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
    background: rgba(255, 255, 255, 0.94);
    border: 1px solid var(--color-border-light);
    border-radius: 22px;
    box-shadow: var(--shadow-card);
    text-align: center;
  }

  .error-icon {
    font-size: 2rem;
    color: var(--color-burgundy);
    margin-bottom: 12px;
  }

  .error-title {
    margin: 0 0 8px;
    font-size: 1.6rem;
  }

  .error-desc {
    margin: 0 0 22px;
    color: var(--color-ink-soft);
    font-size: 0.9rem;
  }
}

.retry-btn {
  padding: 10px 24px;
  font-size: 0.88rem;
  cursor: pointer;
}

/* ==================== HEADER ==================== */
.page-head {
  margin-bottom: 24px;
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
  max-width: 54ch;
  font-size: 0.92rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

/* ==================== FILTER PILLS ==================== */
.filter-bar {
  display: flex;
  align-items: center;
  gap: 10px;
  overflow-x: auto;
  padding: 4px 2px 10px;
  margin-bottom: 22px;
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

    .pill-count {
      background-color: rgba(255, 255, 255, 0.24);
      color: #FFFFFF;
    }
  }
}

/* ==================== MINIMAL-TEXT VISUAL ALBUM GRID ==================== */
.albums-grid {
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

.visual-album-card {
  position: relative;
  display: block;
  aspect-ratio: 4 / 3.4;
  border-radius: 20px;
  overflow: hidden;
  background-color: #1F181B;
  box-shadow: var(--shadow-card);
  text-decoration: none;
  color: #FFFFFF;
  transition: transform 0.28s ease, box-shadow 0.28s ease;

  &:hover {
    transform: translateY(-4px);
    box-shadow: var(--shadow-card-hover);

    .card-img {
      transform: scale(1.05);
    }

    .glass-arrow {
      background-color: var(--color-burgundy);
      border-color: var(--color-burgundy);
    }
  }
}

.card-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.65s cubic-bezier(0.22, 1, 0.36, 1);
}

.card-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(24, 16, 19, 0.76) 0%,
    rgba(24, 16, 19, 0.12) 48%,
    rgba(24, 16, 19, 0.14) 100%
  );
}

.card-top {
  position: absolute;
  top: 14px;
  left: 14px;
  right: 14px;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.glass-pill {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 12px;
  border-radius: 999px;
  background-color: rgba(24, 18, 20, 0.56);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  font-size: 0.75rem;
  font-weight: 500;
}

.glass-arrow {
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
  font-size: 0.74rem;
  transition: background-color 0.2s ease, border-color 0.2s ease;
}

.card-bottom {
  position: absolute;
  left: 18px;
  right: 18px;
  bottom: 16px;
}

.card-title {
  margin: 0;
  font-size: clamp(1.32rem, 1.8vw, 1.62rem);
  font-weight: 500;
  line-height: 1.22;
  color: #FFFFFF;
}

/* ==================== EMPTY & PAGINATION ==================== */
.empty-card {
  padding: 52px 24px;
  background: rgba(255, 255, 255, 0.92);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  text-align: center;

  .empty-title {
    margin: 0 0 8px;
    font-size: 1.55rem;
  }

  .empty-desc {
    margin: 0 0 20px;
    color: var(--color-ink-soft);
    font-size: 0.9rem;
  }
}

.pagination-row {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 14px;
  margin-top: 36px;
}

.page-arrow-btn {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  border: 1px solid var(--color-border);
  background-color: #FFFFFF;
  color: var(--color-ink);
  cursor: pointer;
  box-shadow: 0 4px 12px rgba(138, 43, 66, 0.05);
  transition: all 0.2s ease;

  &:hover:not(:disabled) {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
  }

  &:disabled {
    opacity: 0.4;
    cursor: not-allowed;
  }
}

.page-indicator {
  font-size: 0.88rem;
  font-weight: 600;
  color: var(--color-ink-soft);
}
</style>
