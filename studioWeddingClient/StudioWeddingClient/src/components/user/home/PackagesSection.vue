<template>
  <section id="goi-cuoi" class="packages-section" v-reveal>
    <div class="studio-container">
      <SectionTitle
        tag="Minh bạch & trọn vẹn..."
        title="Các gói cưới trọn gói"
        subtitle="Thiết kế đồng bộ từ trang phục, trang điểm đến album in ấn mỹ thuật."
        align="center"
      />

      <div class="folios-grid">
        <PackageCard
          v-for="(pkg, idx) in (packages || [])"
          :key="pkg.packageId"
          :pkg="pkg"
          :is-featured="idx === 1 || pkg.slug?.includes('cao-cap')"
        />
      </div>

      <div class="packages-footer-link">
        <router-link to="/goi-cuoi" class="btn-vintage-outline see-all-packages">
          So sánh chi tiết tất cả gói cưới
        </router-link>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import type { HomePackage } from '@/types/home'
import SectionTitle from '@/components/common/SectionTitle.vue'
import PackageCard from '@/components/user/home/PackageCard.vue'

defineProps<{
  packages?: HomePackage[]
}>()
</script>

<style lang="scss" scoped>
.packages-section {
  padding: clamp(44px, 6vw, 76px) 0;
  background: transparent;
}

.folios-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 22px;
  align-items: stretch;

  @media (max-width: 1024px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 18px;
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
    gap: 18px;
  }
}

.packages-footer-link {
  text-align: center;
  margin-top: 32px;

  .see-all-packages {
    padding: 10px 24px;
    font-size: 0.88rem;
  }
}
</style>
