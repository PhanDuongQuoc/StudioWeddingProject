<template>
  <div class="service-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở danh mục dịch vụ phòng ảnh..." />

    <!-- 2. Error State -->
    <div v-else-if="error" class="service-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải danh sách Dịch Vụ</h2>
        <p class="error-desc">{{ error }}</p>
        <button type="button" @click="fetchServices" class="btn-vintage">
          <i class="fa-solid fa-rotate-right"></i>
          <span>Thử lại</span>
        </button>
      </div>
    </div>

    <!-- 3. Main Services Directory -->
    <main v-else class="service-main">
      <!-- Breadcrumb Bar -->
      <section class="page-breadcrumb-bar">
        <div class="studio-container">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <span class="current-crumb">Dịch vụ</span>
          </nav>
        </div>
      </section>

      <div class="studio-container page-body">
        <!-- Editorial Masthead -->
        <header v-reveal="'fade-up'" class="page-masthead">
          <div class="masthead-left">
            <span class="masthead-kicker">DỊCH VỤ PHÒNG ẢNH · 服務項目</span>
            <h1 class="masthead-title font-serif">Dịch Vụ Cưới Nghệ Thuật</h1>
          </div>
          <p class="masthead-lead">
            Từ chụp ảnh phóng sự cưới, trang điểm cô dâu cổ điển đến cho thuê áo dài – váy cưới tuyển chọn, mỗi hạng mục đều được thực hiện tỉ mỉ theo dấu ấn điện ảnh thập niên 90.
          </p>
        </header>

        <!-- Empty State -->
        <div v-if="services.length === 0" class="empty-service-box">
          <h3 class="empty-title font-serif">Chưa có dịch vụ nào được cập nhật</h3>
          <p class="empty-desc">Quý khách vui lòng liên hệ trực tiếp để nhận tư vấn theo nhu cầu riêng.</p>
        </div>

        <!-- 3-Column Editorial Directory Grid -->
        <div v-else v-reveal="'stagger'" class="services-catalog-grid">
          <article
            v-for="(service, idx) in services"
            :key="service.serviceId"
            class="service-editorial-card"
          >
            <router-link :to="`/dich-vu/${service.slug}`" class="card-inner-link">
              <div class="card-image-box">
                <img
                  :src="service.imageUrl || defaultServiceCover"
                  :alt="service.name"
                  class="service-img film-photo"
                  loading="lazy"
                />
                <span class="service-index">{{ String((page - 1) * 9 + idx + 1).padStart(2, '0') }}</span>
              </div>

              <div class="card-content-box">
                <h2 class="service-title font-serif">{{ service.name }}</h2>

                <p v-if="service.description" class="service-desc">
                  {{ truncateText(service.description, 105) }}
                </p>

                <div class="card-foot">
                  <span class="explore-label">Xem chi tiết dịch vụ</span>
                  <i class="fa-solid fa-arrow-right-long arrow-icon"></i>
                </div>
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
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useService } from '@/composables/useService'
import VintageLoading from '@/components/common/VintageLoading.vue'

const {
  services,
  page,
  totalPages,
  isLoading,
  error,
  fetchServices,
  setPage,
} = useService()

const defaultServiceCover = 'https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1200&q=80'

function truncateText(text?: string | null, maxLen = 105): string {
  if (!text) return ''
  if (text.length <= maxLen) return text
  return text.slice(0, maxLen).trim() + '...'
}

onMounted(async () => {
  await fetchServices()
})
</script>

<style lang="scss" scoped>
.service-page {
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

// 3-Column Editorial Directory Grid
.services-catalog-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 28px;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, 1fr);
    gap: 24px;
  }

  @media (max-width: 640px) {
    grid-template-columns: 1fr;
    gap: 22px;
  }
}

.service-editorial-card {
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  transition: border-color 0.25s ease, transform 0.25s ease;

  .card-inner-link {
    display: flex;
    flex-direction: column;
    text-decoration: none;
    height: 100%;
  }

  .card-image-box {
    position: relative;
    width: 100%;
    aspect-ratio: 16 / 10;
    overflow: hidden;
    background-color: var(--color-paper-dark);
    border-bottom: 1px solid var(--color-border-light);

    .service-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .service-index {
      position: absolute;
      bottom: 12px;
      left: 12px;
      padding: 3px 9px;
      background-color: rgba(17, 34, 32, 0.82);
      color: var(--color-amber);
      font-size: 0.7rem;
      letter-spacing: 0.16em;
      font-weight: 500;
    }
  }

  .card-content-box {
    padding: 22px 24px 20px;
    display: flex;
    flex-direction: column;
    gap: 10px;
    flex-grow: 1;

    .service-title {
      font-size: 1.5rem;
      font-weight: 500;
      color: var(--color-ink);
      margin: 0;
      line-height: 1.24;
      transition: color 0.2s ease;
    }

    .service-desc {
      font-size: 0.87rem;
      line-height: 1.68;
      color: var(--color-ink-soft);
      margin: 0;
      flex-grow: 1;
    }

    .card-foot {
      margin-top: 10px;
      padding-top: 14px;
      border-top: 1px solid var(--color-border-light);
      display: flex;
      align-items: center;
      justify-content: space-between;
      font-size: 0.8rem;
      font-weight: 500;
      color: var(--color-ink-soft);
      transition: color 0.2s ease;

      .arrow-icon {
        font-size: 0.85rem;
        transition: transform 0.25s ease;
      }
    }
  }

  &:hover {
    border-color: var(--color-burgundy);
    transform: translateY(-2px);

    .card-image-box .service-img {
      transform: scale(1.04);
    }

    .service-title,
    .card-foot {
      color: var(--color-burgundy);
    }

    .card-foot .arrow-icon {
      transform: translateX(4px);
    }
  }
}

.empty-service-box {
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

.service-error-state {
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
