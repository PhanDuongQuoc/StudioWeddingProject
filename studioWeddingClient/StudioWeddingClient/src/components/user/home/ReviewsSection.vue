<template>
  <section v-if="reviewList.length > 0" class="reviews-section">
    <div class="studio-container">
      <SectionTitle
        tag="Yêu thương gửi lại..."
        title="Lời nhắn từ những cặp đôi"
        subtitle="Những chia sẻ chân thành sau ngày nhận cuốn album đầu tiên của gia đình nhỏ."
        align="center"
      />

      <!-- Lead Highlighted Love Letter -->
      <figure v-if="leadReview" class="lead-letter">
        <div class="lead-stars" :aria-label="`Đánh giá ${leadReview.rating} trên 5 sao`">
          <i
            v-for="star in 5"
            :key="star"
            class="star"
            :class="star <= (leadReview.rating || 5) ? 'fa-solid fa-star active' : 'fa-regular fa-star'"
          ></i>
        </div>

        <blockquote class="lead-quote font-serif">
          “{{ leadReview.comment }}”
        </blockquote>

        <figcaption class="lead-attribution">
          <span class="lead-author font-serif">{{ leadReview.customerName }}</span>
          <span v-if="leadReview.title" class="lead-title">{{ leadReview.title }}</span>
        </figcaption>
      </figure>

      <!-- Secondary Hairline-Divided Couple Notes -->
      <div v-if="secondaryReviews.length > 0" class="secondary-letters">
        <ReviewCard
          v-for="review in secondaryReviews"
          :key="review.reviewId"
          :review="review"
        />
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import type { HomeReview } from '@/types/home'
import SectionTitle from '@/components/common/SectionTitle.vue'
import ReviewCard from '@/components/user/home/ReviewCard.vue'

const props = defineProps<{
  reviews?: HomeReview[]
}>()

const reviewList = computed(() => props.reviews || [])
const leadReview = computed(() => reviewList.value[0] || null)
const secondaryReviews = computed(() => reviewList.value.slice(1))
</script>

<style lang="scss" scoped>
.reviews-section {
  padding: clamp(44px, 6vw, 76px) 0;
  background: transparent;
}

.lead-letter {
  max-width: 820px;
  margin: 0 auto 32px;
  padding: clamp(28px, 4vw, 44px);
  background: rgba(255, 255, 255, 0.9);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 24px;
  box-shadow: var(--shadow-card);
  text-align: center;
}

.lead-stars {
  display: inline-flex;
  gap: 6px;
  margin-bottom: 20px;

  .star {
    font-size: 0.9rem;
    color: var(--color-border);

    &.active {
      color: var(--color-amber);
    }
  }
}

.lead-quote {
  margin: 0 0 22px;
  font-size: clamp(1.5rem, 2.6vw, 2.2rem);
  font-style: italic;
  font-weight: 400;
  line-height: 1.4;
  color: var(--color-ink);
}

.lead-attribution {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;

  .lead-author {
    font-size: 1.25rem;
    font-weight: 600;
    color: var(--color-burgundy);
  }

  .lead-title {
    font-size: 0.85rem;
    color: var(--color-muted);
    font-weight: 300;
  }
}

.secondary-letters {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: clamp(28px, 4vw, 56px);

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
    gap: 28px;
  }
}
</style>
