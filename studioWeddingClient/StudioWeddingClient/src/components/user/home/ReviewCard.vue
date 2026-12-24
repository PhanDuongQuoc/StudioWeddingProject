<template>
  <article class="letter-entry">
    <div class="letter-top">
      <div class="letter-stars" :aria-label="`Đánh giá ${review?.rating || 5} trên 5 sao`">
        <i
          v-for="star in 5"
          :key="star"
          class="star"
          :class="star <= (review?.rating || 5) ? 'fa-solid fa-star active' : 'fa-regular fa-star'"
        ></i>
      </div>
      <span v-if="review?.createdAt" class="letter-date">{{ formatDate(review.createdAt) }}</span>
    </div>

    <h4 v-if="review?.title" class="letter-title font-serif">{{ review.title }}</h4>
    <p class="letter-comment">“{{ review?.comment }}”</p>
    <div class="letter-author font-serif">{{ review?.customerName }}</div>
  </article>
</template>

<script setup lang="ts">
import type { HomeReview } from '@/types/home'

defineProps<{
  review: HomeReview
}>()

const formatDate = (dateStr?: string | null) => {
  if (!dateStr) return ''
  const date = new Date(dateStr)
  return new Intl.DateTimeFormat('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' }).format(date)
}
</script>

<style lang="scss" scoped>
.letter-entry {
  padding-top: 20px;
  border-top: 1px solid var(--color-border-light);
  display: flex;
  flex-direction: column;
  height: 100%;
}

.letter-top {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
}

.letter-stars {
  display: inline-flex;
  gap: 4px;

  .star {
    font-size: 0.82rem;
    color: var(--color-border);

    &.active {
      color: var(--color-amber);
    }
  }
}

.letter-date {
  font-size: 0.78rem;
  color: var(--color-muted);
}

.letter-title {
  margin: 0 0 8px;
  font-size: 1.32rem;
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.25;
}

.letter-comment {
  margin: 0 0 16px;
  font-size: 0.92rem;
  line-height: 1.7;
  color: var(--color-ink-soft);
  font-weight: 300;
  flex: 1;
}

.letter-author {
  font-size: 1.08rem;
  font-weight: 600;
  color: var(--color-burgundy);
}
</style>
