<template>
  <section id="dich-vu" class="services-atelier-section">
    <div class="studio-container">
      <div class="atelier-shell">
        <SectionTitle
          tag="Trọn vẹn ngày chung đôi..."
          title="Dịch vụ tại Hỷ Sự Studio"
          subtitle="Từ trang phục áo dài truyền thống, trang điểm cô dâu đến quay chụp phóng sự nghệ thuật."
        >
          <template #action>
            <router-link to="/dich-vu" class="btn-vintage-outline all-svc-pill">
              Xem tất cả dịch vụ
            </router-link>
          </template>
        </SectionTitle>

        <div v-if="serviceList.length > 0" class="atelier-split">
          <!-- Left: Interactive Clean Directory -->
          <div class="atelier-list" role="list">
            <router-link
              v-for="(svc, idx) in serviceList"
              :key="svc.serviceId"
              :to="`/dich-vu/${svc.slug}`"
              class="atelier-row"
              :class="{ active: activeIdx === idx }"
              role="listitem"
              @mouseenter="activeIdx = idx"
              @focus="activeIdx = idx"
            >
              <div class="row-mobile-thumb">
                <img :src="svc.imageUrl || fallbackImg" :alt="svc.name" loading="lazy" />
              </div>

              <div class="row-content">
                <div class="row-top">
                  <h3 class="row-name font-serif">{{ svc.name }}</h3>
                  <span v-if="svc.price" class="row-price">
                    Từ {{ formatCurrency(svc.price) }}
                  </span>
                </div>
                <p v-if="svc.description" class="row-desc">{{ svc.description }}</p>
              </div>
            </router-link>
          </div>

          <!-- Right: Rounded Editorial Preview Frame -->
          <aside class="atelier-preview" aria-live="polite">
            <div class="preview-frame">
              <transition name="preview-fade" mode="out-in">
                <img
                  :key="activeService?.serviceId || 'fallback'"
                  :src="activeService?.imageUrl || fallbackImg"
                  :alt="activeService?.name || 'Dịch vụ Hỷ Sự Studio'"
                  class="preview-img"
                />
              </transition>
              <div v-if="activeService" class="preview-overlay">
                <span class="preview-title font-serif">{{ activeService.name }}</span>
                <span v-if="activeService.durationMinutes" class="preview-duration">
                  {{ formatDuration(activeService.durationMinutes) }}
                </span>
              </div>
            </div>
          </aside>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import type { HomeService } from '@/types/home'
import SectionTitle from '@/components/common/SectionTitle.vue'

const props = defineProps<{
  services?: HomeService[]
}>()

const activeIdx = ref(0)
const fallbackImg =
  'https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=900&auto=format&fit=crop'

const serviceList = computed(() => props.services || [])
const activeService = computed(() => serviceList.value[activeIdx.value] || serviceList.value[0] || null)

function formatCurrency(val: number | string | undefined) {
  if (!val) return '0 ₫'
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(Number(val))
}

function formatDuration(minutes: number) {
  const hours = Math.floor(minutes / 60)
  const mins = minutes % 60
  if (hours > 0 && mins > 0) return `${hours} giờ ${mins} phút`
  if (hours > 0) return `${hours} giờ`
  return `${mins} phút`
}
</script>

<style lang="scss" scoped>
.services-atelier-section {
  padding: clamp(32px, 5vw, 60px) 0;
}

.atelier-shell {
  background: rgba(255, 255, 255, 0.9);
  backdrop-filter: blur(14px);
  border: 1px solid var(--color-border-light);
  border-radius: 28px;
  box-shadow: var(--shadow-card);
  padding: clamp(28px, 4.5vw, 52px);
}

.all-svc-pill {
  padding: 9px 20px;
  font-size: 0.85rem;
}

.atelier-split {
  display: grid;
  grid-template-columns: 1.2fr 0.85fr;
  gap: clamp(24px, 4.5vw, 56px);
  align-items: start;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.atelier-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.atelier-row {
  display: flex;
  align-items: center;
  gap: 16px;
  padding: 16px 18px;
  border-radius: 16px;
  border: 1px solid transparent;
  color: var(--color-ink);
  transition: background-color 0.2s ease, border-color 0.2s ease, transform 0.2s ease;

  &:hover,
  &.active {
    background-color: var(--color-blush-soft);
    border-color: var(--color-blush-border);

    .row-name {
      color: var(--color-burgundy);
    }
  }
}

.row-mobile-thumb {
  display: none;
  width: 68px;
  height: 68px;
  border-radius: 12px;
  flex-shrink: 0;
  overflow: hidden;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }

  @media (max-width: 960px) {
    display: block;
  }
}

.row-content {
  flex: 1;
  min-width: 0;
}

.row-top {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 4px;
  flex-wrap: wrap;
}

.row-name {
  margin: 0;
  font-size: clamp(1.25rem, 1.8vw, 1.5rem);
  font-weight: 600;
  transition: color 0.2s ease;
}

.row-price {
  font-size: 0.84rem;
  font-weight: 600;
  color: var(--color-burgundy);
}

.row-desc {
  margin: 0;
  font-size: 0.85rem;
  line-height: 1.5;
  color: var(--color-ink-soft);
  display: -webkit-box;
  -webkit-line-clamp: 1;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.atelier-preview {
  position: sticky;
  top: 100px;

  @media (max-width: 960px) {
    display: none;
  }
}

.preview-frame {
  position: relative;
  aspect-ratio: 4 / 4.4;
  border-radius: 22px;
  overflow: hidden;
  background-color: #1F181B;
  box-shadow: var(--shadow-card);
}

.preview-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.preview-overlay {
  position: absolute;
  inset: auto 0 0 0;
  padding: 20px;
  background: linear-gradient(to top, rgba(22, 15, 18, 0.78), rgba(22, 15, 18, 0));
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 10px;
  color: #FFFFFF;
}

.preview-title {
  font-size: 1.3rem;
  font-weight: 500;
}

.preview-duration {
  font-size: 0.78rem;
  padding: 3px 10px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.2);
  backdrop-filter: blur(6px);
}

.preview-fade-enter-active,
.preview-fade-leave-active {
  transition: opacity 0.26s ease;
}

.preview-fade-enter-from,
.preview-fade-leave-to {
  opacity: 0;
}
</style>
