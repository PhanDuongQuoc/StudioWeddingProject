<template>
  <section id="albums" class="featured-albums-section" v-reveal>
    <div class="studio-container">
      <SectionTitle
        tag="Bộ sưu tập nổi bật..."
        title="Thư viện ảnh cưới tiêu biểu"
        subtitle="Những bộ ảnh lưu giữ khoảnh khắc chân thật của các cặp đôi qua từng mùa cưới."
      >
        <template #action>
          <router-link to="/album" class="btn-vintage-outline view-all-pill">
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
  padding: clamp(44px, 6vw, 76px) 0;
  background: transparent;
}

.view-all-pill {
  padding: 9px 20px;
  font-size: 0.85rem;
}

.lookbook-lead-spread {
  display: grid;
  grid-template-columns: 1.4fr 1fr;
  gap: 20px;
  align-items: stretch;
  margin-bottom: 20px;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.lookbook-secondary-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 20px;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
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
