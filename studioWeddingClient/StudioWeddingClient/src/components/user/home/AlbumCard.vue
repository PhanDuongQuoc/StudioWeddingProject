<template>
  <router-link :to="`/album/${album.slug}`" class="visual-album-card" :class="`variant-${variant}`">
    <img
      :src="album?.coverImageUrl || defaultCover"
      :alt="album?.title || 'Album ảnh cưới'"
      class="album-cover"
      loading="lazy"
    />
    <div class="album-scrim"></div>

    <div class="album-top">
      <span v-if="album?.categoryName" class="glass-pill">{{ album.categoryName }}</span>
      <span v-if="album?.totalPhotos" class="glass-count">
        <i class="fa-regular fa-images"></i> {{ album.totalPhotos }}
      </span>
    </div>

    <div class="album-bottom">
      <h3 class="album-title font-serif">{{ album?.title }}</h3>
    </div>
  </router-link>
</template>

<script setup lang="ts">
import type { HomeAlbum } from '@/types/home'

withDefaults(
  defineProps<{
    album: HomeAlbum
    variant?: 'lead' | 'portrait' | 'editorial'
  }>(),
  {
    variant: 'editorial'
  }
)

const defaultCover =
  'https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=1000&auto=format&fit=crop'
</script>

<style lang="scss" scoped>
.visual-album-card {
  position: relative;
  display: block;
  width: 100%;
  border-radius: 20px;
  overflow: hidden;
  background-color: #1F181B;
  box-shadow: var(--shadow-card);
  text-decoration: none;
  color: #FFFFFF;
  transition: transform 0.28s ease, box-shadow 0.28s ease;

  &.variant-lead {
    aspect-ratio: 16 / 10;
  }

  &.variant-portrait {
    aspect-ratio: 4 / 4.25;

    @media (max-width: 900px) {
      aspect-ratio: 16 / 10;
    }
  }

  &.variant-editorial {
    aspect-ratio: 16 / 11;
  }

  &:hover {
    transform: translateY(-4px);
    box-shadow: var(--shadow-card-hover);

    .album-cover {
      transform: scale(1.045);
    }
  }
}

.album-cover {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
  transition: transform 0.65s cubic-bezier(0.22, 1, 0.36, 1);
}

.album-scrim {
  position: absolute;
  inset: 0;
  background: linear-gradient(
    to top,
    rgba(22, 15, 18, 0.72) 0%,
    rgba(22, 15, 18, 0.1) 46%,
    rgba(22, 15, 18, 0.14) 100%
  );
}

.album-top {
  position: absolute;
  top: 14px;
  left: 14px;
  right: 14px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}

.glass-pill,
.glass-count {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 12px;
  border-radius: 999px;
  background-color: rgba(24, 18, 20, 0.56);
  backdrop-filter: blur(8px);
  color: #FFFFFF;
  font-size: 0.74rem;
  font-weight: 500;
}

.album-bottom {
  position: absolute;
  left: 18px;
  right: 18px;
  bottom: 16px;
}

.album-title {
  margin: 0;
  font-size: clamp(1.3rem, 1.9vw, 1.75rem);
  font-weight: 500;
  line-height: 1.2;
  color: #FFFFFF;
}
</style>
