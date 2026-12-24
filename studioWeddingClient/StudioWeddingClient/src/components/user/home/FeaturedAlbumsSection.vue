<template>
  <section id="albums" class="featured-albums-section" v-reveal>
    <div class="studio-container">
      <SectionTitle
        title="Thư viện ảnh cưới tiêu biểu"
        subtitle="Những cuộn phim lưu giữ khoảnh khắc chân thật của các cặp đôi qua từng mùa cưới."
      >
        <template #action>
          <router-link to="/album" class="view-all-link">
            Xem tất cả album
          </router-link>
        </template>
      </SectionTitle>

      <!-- Lead Asymmetric Photobook Spread (First 2 Albums) -->
      <div v-if="leadAlbums.length > 0" class="lookbook-lead-spread">
        <AlbumCard
          v-if="leadAlbums[0]"
          :album="leadAlbums[0]"
          variant="lead"
          class="lead-wide"
        />
        <AlbumCard
          v-if="leadAlbums[1]"
          :album="leadAlbums[1]"
          variant="portrait"
          class="lead-tall"
        />
      </div>

      <!-- Remaining Curated Albums -->
      <div v-if="secondaryAlbums.length > 0" class="lookbook-secondary-grid">
        <AlbumCard
          v-for="album in secondaryAlbums"
          :key="album.albumId"
          :album="album"
          variant="editorial"
        />
      </div>

      <div class="mobile-all-wrap">
        <router-link to="/album" class="view-all-link">
          Xem tất cả album
        </router-link>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { HomeAlbum } from '@/types/home'
import SectionTitle from '@/components/common/SectionTitle.vue'
import AlbumCard from '@/components/user/home/AlbumCard.vue'

const props = defineProps<{
  albums?: HomeAlbum[]
}>()

const leadAlbums = computed(() => (props.albums || []).slice(0, 2))
const secondaryAlbums = computed(() => (props.albums || []).slice(2))
</script>

<style lang="scss" scoped>
.featured-albums-section {
  padding: clamp(68px, 8.5vw, 116px) 0;
  background-color: var(--color-paper);
}

.view-all-link {
  display: inline-block;
  font-size: 0.9rem;
  font-weight: 500;
  color: var(--color-burgundy);
  padding-bottom: 4px;
  border-bottom: 1px solid var(--color-burgundy);
  white-space: nowrap;

  &:hover {
    color: var(--color-burgundy-dark);
    border-bottom-color: var(--color-burgundy-dark);
  }
}

.lookbook-lead-spread {
  display: grid;
  grid-template-columns: 1.45fr 0.95fr;
  gap: clamp(24px, 3.5vw, 48px);
  align-items: start;
  margin-bottom: clamp(40px, 5vw, 64px);

  @media (max-width: 900px) {
    grid-template-columns: 1fr;
    gap: 36px;
  }
}

.lookbook-secondary-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: clamp(24px, 3vw, 40px);

  @media (max-width: 960px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
    gap: 32px;
  }
}

.mobile-all-wrap {
  display: none;
  margin-top: 36px;

  @media (max-width: 720px) {
    display: block;
  }
}
</style>
