<template>
  <div class="service-page">
    <VintageLoading v-if="isLoading" text="Đang mở danh mục dịch vụ..." />

    <div v-else-if="error" class="service-error-state studio-container">
      <div class="error-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải danh sách Dịch Vụ</h2>
        <p class="error-desc">{{ error }}</p>
        <button type="button" class="btn-vintage retry-btn" @click="fetchServices">Thử lại</button>
      </div>
    </div>

    <main v-else class="service-main">
      <div class="studio-container page-body">
        <header class="page-head">
          <span class="script-kicker">Chăm chút từng chi tiết...</span>
          <h1 class="page-title font-serif">
            Dịch Vụ Cưới Nghệ Thuật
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
            Chụp phóng sự cưới, trang điểm cô dâu, trang phục váy cưới & áo dài tinh tuyển cho ngày trọng đại.
          </p>
        </header>

        <div v-if="services.length === 0" class="empty-card">
          <h3 class="empty-title font-serif">Chưa có dịch vụ nào được cập nhật</h3>
          <p class="empty-desc">Vui lòng liên hệ trực tiếp với Hỷ Sự Studio để nhận tư vấn riêng.</p>
        </div>

        <!-- Minimal-Text Full-Bleed Image-First Service Cards -->
        <section v-else class="services-grid" aria-label="Danh sách dịch vụ cưới">
          <router-link
            v-for="service in services"
            :key="service.serviceId"
            :to="`/dich-vu/${service.slug}`"
            class="visual-service-card"
          >
            <img
              :src="service.imageUrl || defaultServiceCover"
              :alt="service.name"
              class="service-img"
              loading="lazy"
            />
            <div class="service-scrim"></div>

            <div class="service-top">
              <span v-if="service.price" class="price-glass-pill">
                Từ {{ formatCurrency(service.price) }}
              </span>
              <span class="arrow-circle" aria-hidden="true">
                <i class="fa-solid fa-arrow-up-right-from-square"></i>
              </span>
            </div>

            <div class="service-bottom">
              <h2 class="service-title font-serif">{{ service.name }}</h2>
            </div>
          </router-link>
        </section>

        <!-- Clean Pagination -->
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

          <span class="page-indicator">{{ page }} / {{ totalPages }}</span>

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

const defaultServiceCover =
  'https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1200&q=80'

function formatCurrency(val?: number | null): string {
  if (!val) return ''
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val)
}

onMounted(async () => {
  await fetchServices()
})
</script>

<style lang="scss" scoped>
.service-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

.page-body {
  padding-top: 16px;
  padding-bottom: 56px;
}

.service-error-state {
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

.page-head {
  margin-bottom: 28px;
}

.page-title {
  margin: 0 0 8px;
  font-size: clamp(2.15rem, 3.6vw, 3.05rem);
  font-weight: 500;
  line-height: 1.08;
}

.page-subtitle {
  margin: 0;
  max-width: 56ch;
  font-size: 0.92rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

.services-grid {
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

.visual-service-card {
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

    .service-img {
      transform: scale(1.05);
    }

    .arrow-circle {
      background-color: var(--color-burgundy);
      border-color: var(--color-burgundy);
    }
  }
}

.service-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.65s cubic-bezier(0.22, 1, 0.36, 1);
}

.service-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(24, 16, 19, 0.78) 0%,
    rgba(24, 16, 19, 0.14) 48%,
    rgba(24, 16, 19, 0.14) 100%
  );
}

.service-top {
  position: absolute;
  top: 14px;
  left: 14px;
  right: 14px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}

.price-glass-pill {
  padding: 5px 12px;
  border-radius: 999px;
  background-color: rgba(24, 18, 20, 0.58);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  font-size: 0.76rem;
  font-weight: 500;
}

.arrow-circle {
  margin-left: auto;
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

.service-bottom {
  position: absolute;
  left: 18px;
  right: 18px;
  bottom: 16px;
}

.service-title {
  margin: 0;
  font-size: clamp(1.35rem, 1.8vw, 1.68rem);
  font-weight: 500;
  line-height: 1.22;
  color: #FFFFFF;
}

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
    margin: 0;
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
