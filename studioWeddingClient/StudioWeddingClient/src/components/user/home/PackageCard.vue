<template>
  <article
    class="luxury-package-card"
    :class="{ 'is-featured': isFeatured }"
    @click="goToDetail"
  >
    <div class="pkg-media">
      <img
        :src="pkg?.imageUrl || defaultPkgImg"
        :alt="pkg?.name || 'Gói cưới'"
        class="pkg-photo"
        loading="lazy"
      />
      <div class="pkg-media-scrim"></div>
      <span v-if="isFeatured" class="pkg-badge solid">
        <i class="fa-solid fa-star"></i> Được chọn nhiều
      </span>
      <span v-else class="pkg-badge glass">Trọn gói</span>

      <div class="pkg-media-bottom">
        <h3 class="pkg-name font-serif">{{ pkg?.name }}</h3>
        <div class="pkg-price font-serif">{{ formatCurrency(pkg?.price) }}</div>
      </div>
    </div>

    <div class="pkg-body">
      <ul class="pkg-inclusions">
        <li v-for="(feature, idx) in compactFeatures" :key="idx">
          <i class="fa-solid fa-check check-ico"></i>
          <span>{{ feature }}</span>
        </li>
      </ul>

      <button
        type="button"
        class="pkg-btn"
        :class="isFeatured ? 'btn-vintage' : 'btn-vintage-outline'"
        @click.stop="goToDetail"
      >
        Xem chi tiết gói cưới
      </button>
    </div>
  </article>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import type { HomePackage } from '@/types/home'

const props = defineProps<{
  pkg: HomePackage
  isFeatured?: boolean
}>()

const router = useRouter()
const defaultPkgImg =
  'https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=800&auto=format&fit=crop'

const goToDetail = () => {
  if (props.pkg?.slug) {
    void router.push(`/goi-cuoi/${props.pkg.slug}`)
  }
}

const formatCurrency = (val: number | string | undefined) => {
  if (!val) return '0 ₫'
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(Number(val))
}

const compactFeatures = computed<string[]>(() => {
  if (props.pkg?.description) {
    return props.pkg.description
      .split(/\\n|\r?\n/)
      .map((s: string) => s.replace(/^[•\-*]\s*/, '').trim())
      .filter(Boolean)
      .slice(0, 4)
  }
  if (props.pkg?.includedServices && props.pkg.includedServices.length > 0) {
    return props.pkg.includedServices.slice(0, 4)
  }
  return [
    'Chụp ảnh nghệ thuật trọn buổi',
    'Trang điểm & làm tóc cô dâu',
    'Váy cưới & vest chú rể cao cấp',
    'Album photobook in ấn mỹ thuật'
  ]
})
</script>

<style lang="scss" scoped>
.luxury-package-card {
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  overflow: hidden;
  display: flex;
  flex-direction: column;
  height: 100%;
  cursor: pointer;
  transition: transform 0.26s ease, box-shadow 0.26s ease, border-color 0.26s ease;

  &:hover {
    transform: translateY(-4px);
    box-shadow: var(--shadow-card-hover);

    .pkg-photo {
      transform: scale(1.045);
    }
  }

  &.is-featured {
    border-color: var(--color-blush-border);
    box-shadow: 0 16px 40px rgba(184, 41, 72, 0.12);
  }
}

.pkg-media {
  position: relative;
  aspect-ratio: 16 / 10;
  overflow: hidden;
  background-color: #1F181B;
}

.pkg-photo {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.6s cubic-bezier(0.22, 1, 0.36, 1);
}

.pkg-media-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(24, 16, 19, 0.8) 0%,
    rgba(24, 16, 19, 0.15) 52%,
    rgba(24, 16, 19, 0.15) 100%
  );
}

.pkg-badge {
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

.pkg-media-bottom {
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

.pkg-inclusions {
  list-style: none;
  padding: 0;
  margin: 0 0 22px;
  display: flex;
  flex-direction: column;
  gap: 9px;

  li {
    display: flex;
    align-items: baseline;
    gap: 9px;
    font-size: 0.86rem;
    line-height: 1.48;
    color: var(--color-ink-soft);
  }

  .check-ico {
    color: var(--color-burgundy);
    font-size: 0.76rem;
    flex-shrink: 0;
  }
}

.pkg-btn {
  margin-top: auto;
  width: 100%;
  padding: 10px 18px;
  font-size: 0.86rem;
  cursor: pointer;
}
</style>
