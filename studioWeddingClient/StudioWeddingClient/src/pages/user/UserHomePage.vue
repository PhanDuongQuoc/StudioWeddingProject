<template>
  <div class="user-home-page">
    <!-- Unified Loading State -->
    <VintageLoading v-if="isLoading" text="Đang tải dữ liệu Hỷ Sự Studio..." />

    <!-- Error State -->
    <div v-else-if="error" class="home-error studio-container">
      <h3 class="font-serif">Không thể kết nối đến máy chủ</h3>
      <p>{{ error }}</p>
      <button type="button" class="btn-vintage retry-btn" @click="fetchHomeData">Thử lại</button>
    </div>

    <!-- Main Content State -->
    <main v-else class="home-main">
      <!-- 1. Widescreen 35mm Cinemascope Opening Reel -->
      <HeroSection :banners="homeData?.banners || []" />

      <!-- 2. Editorial Story Interlude -->
      <div v-reveal="'fade-up'">
        <EditorialInterludeSection />
      </div>

      <!-- 3. Asymmetric Editorial Lookbook Albums -->
      <div v-reveal="'fade-up'">
        <FeaturedAlbumsSection :albums="homeData?.featuredAlbums || []" />
      </div>

      <!-- 4. Midnight Jade Darkroom Services Directory -->
      <div v-reveal="'fade-up'">
        <ServicesSection :services="homeData?.services || []" />
      </div>

      <!-- 5. 1990s Wedding Invitation Package Folios -->
      <div v-reveal="'fade-up'">
        <PackagesSection :packages="homeData?.packages || []" />
      </div>

      <!-- 6. Couple Love Letters & Screening Notes -->
      <div v-reveal="'fade-up'">
        <ReviewsSection :reviews="homeData?.reviews || []" />
      </div>

      <!-- 7. Tea Appointment & Stationery Consultation Split -->
      <div v-reveal="'fade-up'">
        <ContactCtaSection />
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useHome } from '@/composables/useHome'

import VintageLoading from '@/components/common/VintageLoading.vue'
import HeroSection from '@/components/user/home/HeroSection.vue'
import EditorialInterludeSection from '@/components/user/home/EditorialInterludeSection.vue'
import FeaturedAlbumsSection from '@/components/user/home/FeaturedAlbumsSection.vue'
import ServicesSection from '@/components/user/home/ServicesSection.vue'
import PackagesSection from '@/components/user/home/PackagesSection.vue'
import ReviewsSection from '@/components/user/home/ReviewsSection.vue'
import ContactCtaSection from '@/components/user/home/ContactCtaSection.vue'

const { homeData, isLoading, error, fetchHomeData } = useHome()

onMounted(async () => {
  await fetchHomeData()
})
</script>

<style lang="scss" scoped>
.user-home-page {
  min-height: 100vh;
  background-color: var(--color-paper);
}

.wedding-interlude-strip {
  padding: 60px 0;
  background-color: var(--color-paper-light);
  border-top: 1px dashed var(--color-border);
  border-bottom: 1px dashed var(--color-border);
  position: relative;
  overflow: hidden;

  .interlude-quote {
    font-size: clamp(1.2rem, 2.5vw, 1.55rem);
    line-height: 1.6;
    color: var(--color-ink);
    max-width: 820px;
    margin: 0 auto 16px;
    font-style: italic;
    font-weight: 500;
  }

  .interlude-sub {
    font-size: 0.85rem;
    color: var(--color-burgundy);
    letter-spacing: 2px;
    display: inline-flex;
    align-items: center;
    gap: 10px;

    .dot {
      color: var(--color-border-dark);
    }
  }
}

.home-error {
  min-height: 60vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  gap: 14px;

  p {
    font-size: 0.96rem;
    color: var(--color-muted);
    max-width: 48ch;
  }

  .retry-btn {
    padding: 10px 24px;
    cursor: pointer;
  }
}
</style>
