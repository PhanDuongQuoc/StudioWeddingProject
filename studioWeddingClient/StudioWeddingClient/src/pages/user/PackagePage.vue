<template>
  <div class="package-page">
    <VintageLoading v-if="isLoading" text="Đang mở bảng gói cưới..." />

    <div v-else-if="error" class="package-error-state studio-container">
      <div class="error-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải danh sách Gói Cưới</h2>
        <p class="error-desc">{{ error }}</p>
        <button type="button" class="btn-vintage retry-btn" @click="fetchPackages">Thử lại</button>
      </div>
    </div>

    <main v-else class="package-main">
      <div class="studio-container page-body">
        <header class="page-head">
          <span class="script-kicker">Trọn vẹn & minh bạch...</span>
          <h1 class="page-title font-serif">
            Gói Cưới Trọn Gói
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
            Các gói chụp cưới trọn gói từ trang phục, trang điểm đến album in ấn — không phát sinh phụ phí ẩn.
          </p>
        </header>

        <div v-if="packages.length === 0" class="empty-card">
          <h3 class="empty-title font-serif">Chưa có gói cưới nào được cập nhật</h3>
          <p class="empty-desc">Vui lòng liên hệ trực tiếp với Hỷ Sự Studio để nhận báo giá theo yêu cầu.</p>
        </div>

        <!-- Luxury Compact Package Cards Grid -->
        <section v-else class="packages-grid" aria-label="Danh sách gói cưới">
          <article
            v-for="pkg in packages"
            :key="pkg.packageId"
            class="luxury-pkg-card"
            :class="{ 'is-featured': pkg.isPopular }"
          >
            <router-link :to="`/goi-cuoi/${pkg.slug}`" class="pkg-cover-wrap">
              <img
                :src="pkg.imageUrl || defaultPackageCover"
                :alt="pkg.name"
                class="pkg-cover"
                loading="lazy"
              />
              <div class="pkg-cover-scrim"></div>
              <span v-if="pkg.isPopular" class="pkg-pill solid">
                <i class="fa-solid fa-star"></i> Phổ biến nhất
              </span>
              <span v-else class="pkg-pill glass">Trọn gói</span>

              <div class="pkg-cover-bottom">
                <h2 class="pkg-name font-serif">{{ pkg.name }}</h2>
                <div class="pkg-price font-serif">{{ formatCurrency(pkg.price) }}</div>
              </div>
            </router-link>

            <div class="pkg-body">
              <ul class="pkg-checklist">
                <li
                  v-for="(service, sIdx) in getTopServices(pkg)"
                  :key="sIdx"
                  class="checklist-item"
                >
                  <i class="fa-solid fa-check check-mark"></i>
                  <span>{{ service }}</span>
                </li>
              </ul>

              <router-link
                :to="`/goi-cuoi/${pkg.slug}`"
                class="pkg-cta"
                :class="pkg.isPopular ? 'btn-vintage' : 'btn-vintage-outline'"
              >
                Xem chi tiết &amp; Đặt lịch
              </router-link>
            </div>
          </article>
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
import { usePackage } from '@/composables/usePackage'
import VintageLoading from '@/components/common/VintageLoading.vue'
import type { PackageItemDto } from '@/types/package'

const {
  packages,
  page,
  totalPages,
  isLoading,
  error,
  fetchPackages,
  setPage,
} = usePackage()

const defaultPackageCover =
  'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80'

function formatCurrency(val?: number | null): string {
  if (!val) return 'Liên hệ'
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val)
}

function getTopServices(pkg: PackageItemDto): string[] {
  if (pkg.includedServices && pkg.includedServices.length > 0) {
    return pkg.includedServices.slice(0, 4).map((s) =>
      s.quantity > 1 ? `${s.name} (×${s.quantity})` : s.name
    )
  }
  if (pkg.includedServiceNames && pkg.includedServiceNames.length > 0) {
    return pkg.includedServiceNames.slice(0, 4)
  }
  return [
    'Chụp ảnh cưới nghệ thuật trọn buổi',
    'Trang điểm cô dâu & làm tóc',
    'Váy cưới & vest chú rể cao cấp',
    'Album photobook mở phẳng cao cấp'
  ]
}

onMounted(async () => {
  await fetchPackages()
})
</script>

<style lang="scss" scoped>
.package-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

.page-body {
  padding-top: 16px;
  padding-bottom: 56px;
}

.package-error-state {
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

.packages-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 22px;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.luxury-pkg-card {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  overflow: hidden;
  display: flex;
  flex-direction: column;
  transition: transform 0.26s ease, box-shadow 0.26s ease;

  &:hover {
    transform: translateY(-4px);
    box-shadow: var(--shadow-card-hover);

    .pkg-cover {
      transform: scale(1.045);
    }
  }

  &.is-featured {
    border-color: var(--color-blush-border);
    box-shadow: 0 16px 40px rgba(184, 41, 72, 0.12);
  }
}

.pkg-cover-wrap {
  position: relative;
  display: block;
  aspect-ratio: 16 / 10;
  overflow: hidden;
  background-color: #1F181B;
  text-decoration: none;
}

.pkg-cover {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.6s cubic-bezier(0.22, 1, 0.36, 1);
}

.pkg-cover-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(24, 16, 19, 0.8) 0%,
    rgba(24, 16, 19, 0.14) 52%,
    rgba(24, 16, 19, 0.14) 100%
  );
}

.pkg-pill {
  position: absolute;
  top: 14px;
  left: 14px;
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 5px 12px;
  border-radius: 999px;
  font-size: 0.74rem;
  font-weight: 500;

  &.solid {
    background-color: var(--color-burgundy);
    color: #FFFFFF;
  }

  &.glass {
    background-color: rgba(24, 18, 20, 0.56);
    backdrop-filter: blur(8px);
    color: #FFFFFF;
  }
}

.pkg-cover-bottom {
  position: absolute;
  left: 18px;
  right: 18px;
  bottom: 14px;
  color: #FFFFFF;
}

.pkg-name {
  margin: 0 0 2px;
  font-size: 1.55rem;
  font-weight: 500;
  line-height: 1.15;
}

.pkg-price {
  font-size: 1.28rem;
  font-weight: 600;
  color: #FAD3DC;
}

.pkg-body {
  padding: 20px 22px 22px;
  display: flex;
  flex-direction: column;
  flex: 1;
}

.pkg-checklist {
  list-style: none;
  padding: 0;
  margin: 0 0 22px;
  display: flex;
  flex-direction: column;
  gap: 9px;
}

.checklist-item {
  display: flex;
  align-items: baseline;
  gap: 9px;
  font-size: 0.86rem;
  line-height: 1.48;
  color: var(--color-ink-soft);

  .check-mark {
    color: var(--color-burgundy);
    font-size: 0.76rem;
    flex-shrink: 0;
  }
}

.pkg-cta {
  margin-top: auto;
  width: 100%;
  padding: 10px 18px;
  font-size: 0.86rem;
  text-align: center;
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
