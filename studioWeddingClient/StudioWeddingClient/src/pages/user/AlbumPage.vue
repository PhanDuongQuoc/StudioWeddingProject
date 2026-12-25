<template>
  <div class="album-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở kho lưu trữ album ảnh..." />

    <!-- 2. Error State -->
    <div v-else-if="error" class="album-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải danh sách Album</h2>
        <p class="error-desc">{{ error }}</p>
        <button type="button" @click="fetchAlbums" class="btn-vintage">
          <i class="fa-solid fa-rotate-right"></i>
          <span>Thử lại</span>
        </button>
      </div>
    </div>

    <!-- 3. Main Album Archive -->
    <main v-else class="album-main">
      <!-- Breadcrumb Bar -->
      <section class="page-breadcrumb-bar">
        <div class="studio-container">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <span class="current-crumb">Album</span>
          </nav>
        </div>
      </section>

      <div class="studio-container page-body">
        <!-- Editorial Masthead -->
        <header v-reveal="'fade-up'" class="page-masthead">
          <div class="masthead-left">
            <span class="masthead-kicker">KHO LƯU TRỮ · 攝影集</span>
            <h1 class="masthead-title font-serif">Album Ảnh Cưới</h1>
          </div>
          <p class="masthead-lead">
            Mỗi bộ ảnh là một thước phim kỷ niệm được tráng màu thủ công — từ nét thanh lịch Sài Gòn xưa đến chiều sâu lãng mạn điện ảnh Hong Kong thập niên 90.
          </p>
        </header>

        <!-- Two-Column Editorial Layout -->
        <div class="album-layout-grid">
          <!-- Left Sticky Archive Index -->
          <aside class="album-sidebar" aria-label="Danh mục Album">
            <div class="sidebar-label">CHỦ ĐỀ LƯU TRỮ</div>
            <div class="category-index-list">
              <button
                type="button"
                class="cat-index-item"
                :class="{ active: selectedCategory === 'all' }"
                @click="onCategoryChange('all')"
              >
                <span class="cat-name">Tất cả bộ ảnh</span>
                <span class="cat-count">{{ String(totalAllAlbumsCount).padStart(2, '0') }}</span>
              </button>

              <button
                v-for="cat in categories"
                :key="cat.categoryId"
                type="button"
                class="cat-index-item"
                :class="{ active: selectedCategory === cat.slug }"
                @click="onCategoryChange(cat.slug)"
              >
                <span class="cat-name">{{ cat.name }}</span>
                <span class="cat-count">{{ String(cat.albumCount || 0).padStart(2, '0') }}</span>
              </button>
            </div>
          </aside>

          <!-- Right Gallery Grid -->
          <section class="album-gallery-col">
            <div v-if="albums.length === 0" class="empty-gallery-box">
              <h3 class="empty-title font-serif">Chưa có bộ ảnh nào trong chủ đề này</h3>
              <p class="empty-desc">
                Mời bạn khám phá toàn bộ kho lưu trữ ảnh cưới của Hỷ Sự Studio.
              </p>
              <button type="button" @click="onCategoryChange('all')" class="btn-vintage">
                Xem tất cả Album
              </button>
            </div>

            <div v-else v-reveal="'stagger'" class="albums-grid">
              <article
                v-for="(album, idx) in albums"
                :key="album.albumId"
                class="album-card"
              >
                <router-link :to="`/album/${album.slug}`" class="card-inner">
                  <div class="card-image-wrap">
                    <img
                      :src="album.coverImageUrl || defaultAlbumCover"
                      :alt="album.title"
                      class="card-img film-photo"
                      loading="lazy"
                    />
                    <span class="frame-index">{{ String((page - 1) * 9 + idx + 1).padStart(2, '0') }}</span>
                  </div>

                  <div class="card-info">
                    <div class="card-meta">
                      <span class="card-count">{{ album.totalPhotos || 0 }} khung hình</span>
                      <span class="card-cta">Xem bộ ảnh <i class="fa-solid fa-arrow-right-long"></i></span>
                    </div>
                    <h2 class="card-title font-serif">{{ album.title }}</h2>
                  </div>
                </router-link>
              </article>
            </div>

            <!-- Pagination -->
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
                {{ String(page).padStart(2, '0') }} / {{ String(totalPages).padStart(2, '0') }}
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
          </section>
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

const defaultAlbumCover = 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80'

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
  background-color: var(--color-paper);
  color: var(--color-ink);
  padding-bottom: 88px;
}

.page-breadcrumb-bar {
  background-color: var(--color-paper-light);
  border-bottom: 1px solid var(--color-border-light);
  padding: 13px 0;
}

.page-body {
  padding-top: clamp(32px, 5vw, 56px);
}

// Masthead
.page-masthead {
  display: grid;
  grid-template-columns: minmax(0, 1.1fr) minmax(0, 0.9fr);
  gap: 24px 48px;
  align-items: end;
  padding-bottom: 32px;
  margin-bottom: 42px;
  border-bottom: 1px solid var(--color-border);

  @media (max-width: 840px) {
    grid-template-columns: 1fr;
    gap: 14px;
  }

  .masthead-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 10px;
  }

  .masthead-title {
    font-size: clamp(2.1rem, 4.2vw, 3.2rem);
    font-weight: 500;
    line-height: 1.08;
    margin: 0;
    color: var(--color-ink);
  }

  .masthead-lead {
    font-size: 0.92rem;
    line-height: 1.75;
    color: var(--color-ink-soft);
    margin: 0;
  }
}

// Two-Column Editorial Layout
.album-layout-grid {
  display: grid;
  grid-template-columns: 240px minmax(0, 1fr);
  gap: clamp(28px, 4vw, 52px);
  align-items: start;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
    gap: 28px;
  }
}

// Left Sticky Archive Index
.album-sidebar {
  position: sticky;
  top: calc(var(--header-height) + 28px);

  @media (max-width: 960px) {
    position: static;
  }

  .sidebar-label {
    font-size: 0.7rem;
    letter-spacing: 0.18em;
    color: var(--color-muted);
    font-weight: 600;
    margin-bottom: 14px;
  }

  .category-index-list {
    display: flex;
    flex-direction: column;
    border-top: 1px solid var(--color-border);

    @media (max-width: 960px) {
      flex-direction: row;
      flex-wrap: wrap;
      gap: 8px;
      border-top: none;
    }
  }

  .cat-index-item {
    width: 100%;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    padding: 13px 10px 13px 0;
    background: transparent;
    border: none;
    border-bottom: 1px solid var(--color-border-light);
    font-family: var(--font-sans);
    font-size: 0.88rem;
    color: var(--color-ink-soft);
    cursor: pointer;
    text-align: left;
    position: relative;
    transition: color 0.2s ease, padding-left 0.2s ease;

    .cat-count {
      font-size: 0.76rem;
      letter-spacing: 0.08em;
      color: var(--color-muted);
    }

    &:hover {
      color: var(--color-burgundy);
      padding-left: 6px;
    }

    &.active {
      color: var(--color-burgundy);
      font-weight: 600;
      padding-left: 12px;

      &::before {
        content: '';
        position: absolute;
        left: 0;
        top: 50%;
        transform: translateY(-50%);
        width: 3px;
        height: 18px;
        background-color: var(--color-burgundy);
      }

      .cat-count {
        color: var(--color-burgundy);
      }
    }

    @media (max-width: 960px) {
      width: auto;
      padding: 8px 14px;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      background-color: var(--color-paper-light);

      &:hover {
        padding-left: 14px;
        border-color: var(--color-burgundy);
      }

      &.active {
        padding-left: 14px;
        background-color: var(--color-burgundy);
        border-color: var(--color-burgundy);
        color: var(--color-ivory-on-dark);

        &::before {
          display: none;
        }

        .cat-count {
          color: rgba(244, 239, 229, 0.8);
        }
      }
    }
  }
}

// Gallery Grid
.album-gallery-col {
  .albums-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 32px 24px;

    @media (max-width: 1120px) {
      grid-template-columns: repeat(2, 1fr);
    }

    @media (max-width: 600px) {
      grid-template-columns: 1fr;
    }
  }

  .album-card {
    .card-inner {
      display: flex;
      flex-direction: column;
      gap: 12px;
      text-decoration: none;
    }

    .card-image-wrap {
      position: relative;
      width: 100%;
      aspect-ratio: 4 / 5;
      overflow: hidden;
      background-color: var(--color-paper-dark);
      border: 1px solid var(--color-border);
      padding: 8px;
      background-color: var(--color-paper-light);

      .card-img {
        width: 100%;
        height: 100%;
        object-fit: cover;
        display: block;
      }

      .frame-index {
        position: absolute;
        top: 16px;
        left: 16px;
        padding: 3px 8px;
        background-color: rgba(17, 34, 32, 0.78);
        color: var(--color-ivory-on-dark);
        font-size: 0.7rem;
        letter-spacing: 0.14em;
      }
    }

    .card-info {
      display: flex;
      flex-direction: column;
      gap: 5px;
      padding: 0 2px;

      .card-meta {
        display: flex;
        align-items: center;
        justify-content: space-between;
        font-size: 0.76rem;
        color: var(--color-muted);
      }

      .card-cta {
        display: inline-flex;
        align-items: center;
        gap: 6px;
        color: var(--color-burgundy);
        opacity: 0;
        transform: translateX(-4px);
        transition: opacity 0.25s ease, transform 0.25s ease;
      }

      .card-title {
        font-size: 1.38rem;
        font-weight: 500;
        color: var(--color-ink);
        margin: 0;
        line-height: 1.24;
        transition: color 0.2s ease;
      }
    }

    &:hover {
      .card-image-wrap .card-img {
        transform: scale(1.04);
      }

      .card-info {
        .card-title {
          color: var(--color-burgundy);
        }

        .card-cta {
          opacity: 1;
          transform: translateX(0);
        }
      }
    }
  }

  .empty-gallery-box {
    padding: 72px 24px;
    text-align: center;
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);

    .empty-title {
      font-size: 1.6rem;
      font-weight: 500;
      margin: 0 0 10px;
    }

    .empty-desc {
      color: var(--color-ink-soft);
      font-size: 0.9rem;
      margin: 0 0 24px;
    }
  }

  .pagination-row {
    margin-top: 48px;
    padding-top: 28px;
    border-top: 1px solid var(--color-border-light);
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 18px;

    .page-arrow-btn {
      background: var(--color-paper-light);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      width: 38px;
      height: 38px;
      display: inline-flex;
      align-items: center;
      justify-content: center;
      color: var(--color-ink);
      cursor: pointer;
      transition: all 0.2s ease;

      &:hover:not(:disabled) {
        border-color: var(--color-burgundy);
        color: var(--color-burgundy);
      }

      &:disabled {
        opacity: 0.35;
        cursor: not-allowed;
      }
    }

    .page-indicator {
      font-size: 0.84rem;
      letter-spacing: 0.14em;
      color: var(--color-ink-soft);
      font-weight: 500;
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
