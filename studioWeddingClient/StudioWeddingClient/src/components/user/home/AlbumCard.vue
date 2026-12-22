<template>
  <router-link :to="`/album/${album.slug}`" class="album-entry" :class="`variant-${variant}`">
    <div class="album-frame">
      <img
        :src="album?.coverImageUrl || defaultCover"
        :alt="album?.title || 'Album ảnh cưới'"
        class="album-cover film-photo"
        loading="lazy"
      />
    </div>

    <div class="album-caption">
      <div class="album-meta">
        <span v-if="album?.categoryName" class="album-category">{{ album.categoryName }}</span>
        <span v-if="album?.totalPhotos" class="album-count">{{ album.totalPhotos }} khung hình</span>
      </div>
      <h3 class="album-title font-serif">{{ album?.title }}</h3>
      <p v-if="album?.description" class="album-desc">{{ album.description }}</p>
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
.album-entry {
  display: flex;
  flex-direction: column;
  text-decoration: none;
  color: inherit;

  &:hover {
    .album-cover {
      transform: scale(1.035);
    }

    .album-title {
      color: var(--color-burgundy);
    }
  }
}

.album-frame {
  width: 100%;
  overflow: hidden;
  background-color: var(--color-paper-dark);
  border: 1px solid var(--color-border-light);
}

.variant-lead .album-frame {
  aspect-ratio: 16 / 10;
}

.variant-portrait .album-frame {
  aspect-ratio: 4 / 5;

  @media (max-width: 900px) {
    aspect-ratio: 4 / 3;
  }
}

.variant-editorial .album-frame {
  aspect-ratio: 4 / 3;
}

.album-cover {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.album-caption {
  padding-top: 16px;
}

.album-meta {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 6px;
  font-size: 0.8rem;
}

.album-category {
  color: var(--color-burgundy);
  font-weight: 500;
}

.album-count {
  color: var(--color-muted);
  font-weight: 300;
}

.album-title {
  margin: 0 0 6px;
  font-size: clamp(1.35rem, 1.8vw, 1.65rem);
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.22;
  transition: color 0.25s ease;
}

.variant-lead .album-title {
  font-size: clamp(1.65rem, 2.4vw, 2.2rem);
}

.album-desc {
  margin: 0;
  font-size: 0.9rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
  font-weight: 300;
  max-width: 56ch;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
</style>
