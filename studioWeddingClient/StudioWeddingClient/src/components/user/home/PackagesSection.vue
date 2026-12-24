<template>
  <section id="goi-cuoi" class="packages-section" v-reveal>
    <div class="studio-container">
      <SectionTitle
        title="Các gói cưới trọn gói"
        subtitle="Thiết kế đồng bộ từ trang phục, trang điểm đến album in ấn mỹ thuật — rõ ràng ngay từ buổi tư vấn đầu tiên."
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
        <router-link to="/goi-cuoi" class="see-all-packages">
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
  padding: clamp(72px, 9vw, 120px) 0;
  background-color: var(--color-paper-silk);
  border-top: 1px solid var(--color-border-light);
  border-bottom: 1px solid var(--color-border-light);
}

.folios-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: clamp(20px, 2.5vw, 32px);
  align-items: stretch;

  @media (max-width: 980px) {
    grid-template-columns: 1fr;
    max-width: 520px;
    margin: 0 auto;
    gap: 28px;
  }
}

.packages-footer-link {
  text-align: center;
  margin-top: 40px;

  .see-all-packages {
    display: inline-block;
    font-size: 0.92rem;
    font-weight: 500;
    color: var(--color-burgundy);
    padding-bottom: 4px;
    border-bottom: 1px solid var(--color-burgundy);

    &:hover {
      color: var(--color-burgundy-dark);
      border-bottom-color: var(--color-burgundy-dark);
    }
  }
}
</style>
