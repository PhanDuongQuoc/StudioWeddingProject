<template>
  <article
    class="invitation-folio"
    :class="{ 'is-lacquer': isFeatured }"
    @click="goToDetail"
  >
    <div class="folio-inner">
      <div class="folio-head">
        <span v-if="isFeatured" class="folio-note font-serif">Được nhiều cặp đôi chọn</span>
        <span v-else class="folio-note font-serif">Trọn gói Hỷ Sự</span>
        <h3 class="folio-name font-serif">{{ pkg?.name }}</h3>
        <div class="folio-price font-serif">{{ formatCurrency(pkg?.price) }}</div>
      </div>

      <div class="folio-photo-wrap">
        <img
          :src="pkg?.imageUrl || defaultPkgImg"
          :alt="pkg?.name || 'Gói cưới'"
          class="folio-photo film-photo"
          loading="lazy"
        />
      </div>

      <ul class="folio-inclusions">
        <li v-for="(feature, idx) in featuresList" :key="idx">
          <span class="dash" aria-hidden="true">—</span>
          <span>{{ feature }}</span>
        </li>
      </ul>

      <div class="folio-action">
        <button
          type="button"
          class="folio-btn"
          :class="isFeatured ? 'btn-on-lacquer' : 'btn-vintage-outline'"
          @click.stop="goToDetail"
        >
          Xem chi tiết gói cưới
        </button>
      </div>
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

const featuresList = computed<string[]>(() => {
  if (props.pkg?.description) {
    return props.pkg.description
      .split('\n')
      .map((s: string) => s.replace(/^[•\-*]\s*/, '').trim())
      .filter(Boolean)
  }
  if (props.pkg?.includedServices && props.pkg.includedServices.length > 0) {
    return props.pkg.includedServices
  }
  return [
    'Chụp ảnh nghệ thuật phong cách phim 35mm',
    'Trang điểm & làm tóc cô dâu xuyên suốt buổi chụp',
    'Trang phục áo dài cưới, váy cưới và vest chú rể',
    'Album photobook in ấn mỹ thuật lưu giữ trọn đời'
  ]
})
</script>

<style lang="scss" scoped>
.invitation-folio {
  position: relative;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  padding: 10px;
  cursor: pointer;
  display: flex;
  flex-direction: column;
  height: 100%;
  transition: border-color 0.25s ease;

  &:hover {
    border-color: var(--color-burgundy);

    .folio-photo {
      transform: scale(1.03);
    }
  }

  &.is-lacquer {
    background-color: var(--color-burgundy);
    border-color: var(--color-burgundy-dark);
    color: #F7F3EB;

    .folio-inner {
      border-color: rgba(247, 243, 235, 0.28);
    }

    .folio-note {
      color: #E7C38D;
    }

    .folio-name,
    .folio-price {
      color: #F7F3EB;
    }

    .folio-photo-wrap {
      border-color: rgba(247, 243, 235, 0.22);
    }

    .folio-inclusions li {
      color: rgba(247, 243, 235, 0.88);
    }

    .dash {
      color: #E7C38D;
    }
  }
}

.folio-inner {
  border: 1px solid var(--color-border-light);
  padding: clamp(22px, 2.5vw, 30px);
  display: flex;
  flex-direction: column;
  flex: 1;
}

.folio-head {
  text-align: center;
  margin-bottom: 20px;
}

.folio-note {
  display: block;
  font-size: 0.9rem;
  font-style: italic;
  color: var(--color-burgundy);
  margin-bottom: 6px;
}

.folio-name {
  margin: 0 0 8px;
  font-size: clamp(1.55rem, 2.2vw, 1.9rem);
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.18;
}

.folio-price {
  font-size: 1.5rem;
  font-weight: 600;
  color: var(--color-burgundy);
}

.folio-photo-wrap {
  width: 100%;
  aspect-ratio: 16 / 10;
  overflow: hidden;
  border: 1px solid var(--color-border-light);
  margin-bottom: 22px;
}

.folio-photo {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.folio-inclusions {
  list-style: none;
  padding: 0;
  margin: 0 0 26px;
  display: flex;
  flex-direction: column;
  gap: 10px;

  li {
    display: flex;
    align-items: baseline;
    gap: 10px;
    font-size: 0.89rem;
    line-height: 1.55;
    color: var(--color-ink-soft);
    font-weight: 300;
  }

  .dash {
    color: var(--color-burgundy);
    flex-shrink: 0;
  }
}

.folio-action {
  margin-top: auto;
}

.folio-btn {
  width: 100%;
  padding: 12px 16px;
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;
}

.btn-on-lacquer {
  background-color: #F7F3EB;
  color: var(--color-burgundy);
  border: 1px solid #F7F3EB;
  border-radius: var(--radius-xs);
  transition: background-color 0.2s ease, color 0.2s ease;

  &:hover {
    background-color: #EFE9DD;
    color: var(--color-burgundy-dark);
  }
}
</style>
