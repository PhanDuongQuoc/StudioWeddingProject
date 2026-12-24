<template>
  <section id="dich-vu" class="darkroom-services">
    <div class="studio-container">
      <SectionTitle
        title="Dịch vụ tại Hỷ Sự Studio"
        subtitle="Từ trang phục áo dài truyền thống, trang điểm cổ điển đến phóng sự ảnh phim cho ngày trọng đại."
        :dark="true"
      >
        <template #action>
          <router-link to="/dich-vu" class="dark-all-link">
            Xem tất cả dịch vụ
          </router-link>
        </template>
      </SectionTitle>

      <div v-if="serviceList.length > 0" class="atelier-split">
        <!-- Left: Interactive Hairline Service Directory -->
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

        <!-- Right: Sticky 35mm Cinema Preview Frame (Desktop) -->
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
          </div>
          <div v-if="activeService" class="preview-meta">
            <span class="preview-title font-serif">{{ activeService.name }}</span>
            <span v-if="activeService.durationMinutes" class="preview-duration">
              Thời lượng khoảng {{ formatDuration(activeService.durationMinutes) }}
            </span>
          </div>
        </aside>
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
.darkroom-services {
  padding: clamp(72px, 9vw, 120px) 0;
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
}

.dark-all-link {
  display: inline-block;
  font-size: 0.9rem;
  font-weight: 400;
  color: var(--color-amber);
  padding-bottom: 4px;
  border-bottom: 1px solid rgba(201, 138, 58, 0.6);

  &:hover {
    color: var(--color-ivory-on-dark);
    border-bottom-color: var(--color-ivory-on-dark);
  }
}

.atelier-split {
  display: grid;
  grid-template-columns: 1.25fr 0.85fr;
  gap: clamp(36px, 5vw, 76px);
  align-items: start;

  @media (max-width: 960px) {
    grid-template-columns: 1fr;
  }
}

.atelier-list {
  border-top: 1px solid rgba(244, 239, 229, 0.14);
}

.atelier-row {
  display: flex;
  align-items: center;
  gap: 18px;
  padding: 22px 12px 22px 0;
  border-bottom: 1px solid rgba(244, 239, 229, 0.14);
  color: var(--color-ivory-on-dark);
  transition: padding-left 0.25s ease, border-color 0.25s ease;

  &:hover,
  &.active {
    border-bottom-color: rgba(201, 138, 58, 0.55);
    padding-left: 12px;

    .row-name {
      color: var(--color-amber);
    }
  }
}

.row-mobile-thumb {
  display: none;
  width: 74px;
  height: 74px;
  flex-shrink: 0;
  overflow: hidden;
  border: 1px solid rgba(244, 239, 229, 0.2);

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
  gap: 16px;
  flex-wrap: wrap;
  margin-bottom: 6px;
}

.row-name {
  margin: 0;
  font-size: clamp(1.4rem, 2.1vw, 1.85rem);
  font-weight: 500;
  line-height: 1.2;
  color: var(--color-ivory-on-dark);
  transition: color 0.25s ease;
}

.row-price {
  font-size: 0.9rem;
  color: var(--color-amber);
  font-weight: 500;
  white-space: nowrap;
}

.row-desc {
  margin: 0;
  font-size: 0.88rem;
  line-height: 1.6;
  color: var(--color-muted-on-dark);
  font-weight: 300;
  max-width: 58ch;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

// Sticky Right Cinema Preview Frame
.atelier-preview {
  position: sticky;
  top: calc(var(--header-height) + 28px);

  @media (max-width: 960px) {
    display: none;
  }
}

.preview-frame {
  padding: 12px;
  background-color: rgba(244, 239, 229, 0.04);
  border: 1px solid rgba(244, 239, 229, 0.16);
  aspect-ratio: 4 / 5;
  overflow: hidden;
}

.preview-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  filter: saturate(0.86) contrast(1.04) sepia(0.06);
}

.preview-meta {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
  gap: 12px;
  margin-top: 14px;

  .preview-title {
    font-size: 1.15rem;
    font-style: italic;
    color: var(--color-ivory-on-dark);
  }

  .preview-duration {
    font-size: 0.82rem;
    color: var(--color-muted-on-dark);
  }
}

.preview-fade-enter-active,
.preview-fade-leave-active {
  transition: opacity 0.3s ease;
}

.preview-fade-enter-from,
.preview-fade-leave-to {
  opacity: 0;
}
</style>
