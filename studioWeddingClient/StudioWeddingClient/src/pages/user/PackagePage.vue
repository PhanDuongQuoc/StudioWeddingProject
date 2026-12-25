<template>
  <div class="package-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở thiệp báo giá gói cưới..." />

    <!-- 2. Error State -->
    <div v-else-if="error" class="package-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải danh sách Gói Cưới</h2>
        <p class="error-desc">{{ error }}</p>
        <button type="button" @click="fetchPackages" class="btn-vintage">
          <i class="fa-solid fa-rotate-right"></i>
          <span>Thử lại</span>
        </button>
      </div>
    </div>

    <!-- 3. Main Packages Folio -->
    <main v-else class="package-main">
      <!-- Breadcrumb Bar -->
      <section class="page-breadcrumb-bar">
        <div class="studio-container">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <span class="current-crumb">Gói cưới</span>
          </nav>
        </div>
      </section>

      <div class="studio-container page-body">
        <!-- Editorial Masthead -->
        <header v-reveal="'fade-up'" class="page-masthead">
          <div class="masthead-left">
            <span class="masthead-kicker">THIỆP BÁO GIÁ · 婚紗套系</span>
            <h1 class="masthead-title font-serif">Gói Cưới Trọn Gói</h1>
          </div>
          <p class="masthead-lead">
            Các ấn bản gói chụp cưới được thiết kế minh bạch trọn vẹn từ trang phục, trang điểm đến in ấn album mỹ thuật — không phát sinh phụ phí ẩn.
          </p>
        </header>

        <!-- Empty State -->
        <div v-if="packages.length === 0" class="empty-package-box">
          <h3 class="empty-title font-serif">Chưa có gói cưới nào được cập nhật</h3>
          <p class="empty-desc">Vui lòng liên hệ trực tiếp với Hỷ Sự Studio để nhận báo giá theo yêu cầu.</p>
        </div>

        <!-- 3-Column Invitation Folio Cards -->
        <div v-else v-reveal="'stagger'" class="packages-catalog-grid">
          <article
            v-for="(pkg, idx) in packages"
            :key="pkg.packageId"
            class="folio-card"
            :class="{ 'is-featured': pkg.isPopular }"
          >
            <div class="folio-top-bar">
              <span class="folio-edition">ẤN BẢN {{ String((page - 1) * 9 + idx + 1).padStart(2, '0') }}</span>
              <span v-if="pkg.isPopular" class="folio-popular-tag">ĐƯỢC CHỌN NHIỀU NHẤT</span>
            </div>

            <router-link :to="`/goi-cuoi/${pkg.slug}`" class="folio-image-wrap">
              <img
                :src="pkg.imageUrl || defaultPackageCover"
                :alt="pkg.name"
                class="pkg-img film-photo"
                loading="lazy"
              />
            </router-link>

            <div class="folio-body">
              <h2 class="pkg-title font-serif">
                <router-link :to="`/goi-cuoi/${pkg.slug}`">
                  {{ pkg.name }}
                </router-link>
              </h2>

              <div class="pkg-price-row">
                <span class="pkg-price font-serif">{{ formatCurrency(pkg.price) }}</span>
                <span class="price-note">Trọn gói</span>
              </div>

              <ul class="pkg-checklist">
                <li
                  v-for="(service, sIdx) in (pkg.includedServices && pkg.includedServices.length > 0 ? pkg.includedServices : pkg.includedServiceNames)"
                  :key="sIdx"
                  class="checklist-item"
                >
                  <i class="fa-solid fa-check check-mark"></i>
                  <span>
                    {{ typeof service === 'string' ? service : service.name }}
                    <em v-if="typeof service !== 'string' && service.quantity > 1" class="qty">(×{{ service.quantity }})</em>
                  </span>
                </li>

                <template v-if="!pkg.includedServices?.length && !pkg.includedServiceNames?.length">
                  <li class="checklist-item"><i class="fa-solid fa-check check-mark"></i><span>Chụp ảnh cưới nghệ thuật</span></li>
                  <li class="checklist-item"><i class="fa-solid fa-check check-mark"></i><span>Makeup cô dâu &amp; chú rể</span></li>
                  <li class="checklist-item"><i class="fa-solid fa-check check-mark"></i><span>Váy cưới &amp; Âu phục cao cấp</span></li>
                  <li class="checklist-item"><i class="fa-solid fa-check check-mark"></i><span>Album photobook mở phẳng</span></li>
                  <li class="checklist-item"><i class="fa-solid fa-check check-mark"></i><span>Bàn giao toàn bộ file gốc</span></li>
                </template>
              </ul>

              <div class="folio-btn-wrap">
                <router-link
                  :to="`/goi-cuoi/${pkg.slug}`"
                  class="btn-order"
                  :class="pkg.isPopular ? 'btn-featured' : 'btn-regular'"
                >
                  <span>Xem chi tiết &amp; Đặt lịch</span>
                  <i class="fa-solid fa-arrow-right-long"></i>
                </router-link>
              </div>
            </div>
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
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { usePackage } from '@/composables/usePackage'
import VintageLoading from '@/components/common/VintageLoading.vue'

const {
  packages,
  page,
  totalPages,
  isLoading,
  error,
  fetchPackages,
  setPage,
} = usePackage()

const defaultPackageCover = 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80'

function formatCurrency(amount?: number | null): string {
  if (amount == null) return '0đ'
  return new Intl.NumberFormat('vi-VN').format(amount) + 'đ'
}

onMounted(async () => {
  await fetchPackages()
})
</script>

<style lang="scss" scoped>
.package-page {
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
  margin-bottom: 44px;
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

// 3-Column Folio Grid
.packages-catalog-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 28px;
  align-items: stretch;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, 1fr);
    gap: 24px;
  }

  @media (max-width: 640px) {
    grid-template-columns: 1fr;
    gap: 24px;
  }
}

.folio-card {
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  padding: 22px;
  display: flex;
  flex-direction: column;
  transition: transform 0.25s ease, border-color 0.25s ease;

  &:hover {
    transform: translateY(-2px);
    border-color: var(--color-burgundy);

    .folio-image-wrap .pkg-img {
      transform: scale(1.04);
    }
  }

  .folio-top-bar {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 10px;
    margin-bottom: 14px;

    .folio-edition {
      font-size: 0.68rem;
      letter-spacing: 0.18em;
      color: var(--color-muted);
      font-weight: 600;
    }

    .folio-popular-tag {
      font-size: 0.65rem;
      letter-spacing: 0.14em;
      font-weight: 600;
      color: var(--color-amber);
      border: 1px solid rgba(201, 138, 58, 0.55);
      padding: 2px 8px;
    }
  }

  .folio-image-wrap {
    width: 100%;
    aspect-ratio: 16 / 10;
    overflow: hidden;
    background-color: var(--color-paper-dark);
    border: 1px solid var(--color-border-light);
    display: block;
    margin-bottom: 20px;

    .pkg-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }
  }

  .folio-body {
    display: flex;
    flex-direction: column;
    flex-grow: 1;
  }

  .pkg-title {
    font-size: 1.55rem;
    font-weight: 500;
    color: var(--color-ink);
    margin: 0 0 10px;
    line-height: 1.22;

    a {
      color: inherit;
      transition: color 0.2s ease;

      &:hover {
        color: var(--color-burgundy);
      }
    }
  }

  .pkg-price-row {
    display: flex;
    align-items: baseline;
    justify-content: space-between;
    gap: 12px;
    padding-bottom: 16px;
    margin-bottom: 18px;
    border-bottom: 1px solid var(--color-border-light);

    .pkg-price {
      font-size: 1.85rem;
      font-weight: 600;
      color: var(--color-burgundy);
      line-height: 1;
    }

    .price-note {
      font-size: 0.76rem;
      color: var(--color-muted);
      letter-spacing: 0.06em;
    }
  }

  .pkg-checklist {
    list-style: none;
    padding: 0;
    margin: 0 0 26px;
    display: flex;
    flex-direction: column;
    gap: 10px;
    flex-grow: 1;

    .checklist-item {
      display: flex;
      align-items: flex-start;
      gap: 10px;
      font-size: 0.86rem;
      color: var(--color-ink-soft);
      line-height: 1.5;

      .check-mark {
        font-size: 0.72rem;
        color: var(--color-burgundy);
        margin-top: 5px;
        flex-shrink: 0;
      }

      .qty {
        color: var(--color-burgundy);
        font-style: normal;
        font-weight: 600;
        font-size: 0.8rem;
      }
    }
  }

  .folio-btn-wrap {
    margin-top: auto;

    .btn-order {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 10px;
      width: 100%;
      padding: 12px 18px;
      border-radius: var(--radius-xs);
      font-size: 0.86rem;
      font-weight: 500;
      text-decoration: none;
      transition: background-color 0.25s ease, border-color 0.25s ease, color 0.25s ease;

      &.btn-regular {
        background-color: transparent;
        color: var(--color-ink);
        border: 1px solid var(--color-ink);

        &:hover {
          background-color: var(--color-ink);
          color: var(--color-ivory-on-dark);
        }
      }

      &.btn-featured {
        background-color: var(--color-burgundy);
        color: var(--color-ivory-on-dark);
        border: 1px solid var(--color-burgundy);

        &:hover {
          background-color: var(--color-burgundy-dark);
          border-color: var(--color-burgundy-dark);
        }
      }
    }
  }

  // Featured Midnight Jade Folio Edition
  &.is-featured {
    background-color: var(--color-film-dark);
    border-color: var(--color-film-dark);
    color: var(--color-ivory-on-dark);

    &:hover {
      border-color: var(--color-amber);
    }

    .folio-edition {
      color: var(--color-muted-on-dark);
    }

    .folio-image-wrap {
      border-color: rgba(244, 239, 229, 0.16);
    }

    .pkg-title {
      color: var(--color-ivory-on-dark);

      a:hover {
        color: var(--color-amber);
      }
    }

    .pkg-price-row {
      border-bottom-color: rgba(244, 239, 229, 0.14);

      .pkg-price {
        color: var(--color-amber);
      }

      .price-note {
        color: var(--color-muted-on-dark);
      }
    }

    .pkg-checklist .checklist-item {
      color: rgba(244, 239, 229, 0.86);

      .check-mark,
      .qty {
        color: var(--color-amber);
      }
    }
  }
}

.empty-package-box {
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
    margin: 0;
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

.package-error-state {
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
