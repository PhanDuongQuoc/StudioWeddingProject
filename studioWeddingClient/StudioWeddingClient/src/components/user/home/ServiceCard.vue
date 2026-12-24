<template>
  <router-link :to="`/dich-vu/${service.slug}`" class="service-entry">
    <div class="service-image-wrapper">
      <img
        :src="service?.imageUrl || defaultServiceImg"
        :alt="service?.name || 'Dịch vụ'"
        class="service-img film-photo"
        loading="lazy"
      />
    </div>

    <div class="service-body">
      <div class="service-header">
        <h3 class="service-title font-serif">{{ service?.name }}</h3>
        <span v-if="service?.price" class="service-price">
          Từ {{ formatCurrency(service.price) }}
        </span>
      </div>
      <p class="service-desc">{{ service?.description || 'Dịch vụ nghệ thuật tại Hỷ Sự Studio' }}</p>
    </div>
  </router-link>
</template>

<script setup lang="ts">
import type { HomeService } from '@/types/home'

defineProps<{
  service: HomeService
}>()

const defaultServiceImg =
  'https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=800&auto=format&fit=crop'

const formatCurrency = (val: number | string | undefined) => {
  if (!val) return '0 ₫'
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(Number(val))
}
</script>

<style lang="scss" scoped>
.service-entry {
  display: flex;
  flex-direction: column;
  height: 100%;
  background: var(--color-paper-light);
  border: 1px solid var(--color-border-light);
  transition: border-color 0.25s ease;

  &:hover {
    border-color: var(--color-border-dark);

    .service-img {
      transform: scale(1.03);
    }

    .service-title {
      color: var(--color-burgundy);
    }
  }
}

.service-image-wrapper {
  width: 100%;
  aspect-ratio: 16 / 10;
  overflow: hidden;
  background-color: var(--color-paper-dark);
}

.service-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.service-body {
  padding: 20px;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.service-header {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 12px;
}

.service-title {
  font-size: 1.38rem;
  font-weight: 500;
  color: var(--color-ink);
  margin: 0;
  transition: color 0.25s ease;
}

.service-price {
  font-size: 0.86rem;
  color: var(--color-burgundy);
  font-weight: 500;
  white-space: nowrap;
}

.service-desc {
  font-size: 0.88rem;
  color: var(--color-ink-soft);
  line-height: 1.55;
  margin: 0;
  font-weight: 300;
}
</style>
