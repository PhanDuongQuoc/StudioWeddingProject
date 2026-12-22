<template>
  <section class="item-reviews-section">
    <div class="studio-container">
      <div class="section-header">
        <span class="sub-tag font-chinese">喜事・真實評價</span>
        <h2 class="section-title font-serif">{{ heading || 'Đánh Giá Từ Các Cặp Đôi Đã Trải Nghiệm' }}</h2>
        <div class="title-divider"><span class="diamond">✦</span></div>
      </div>

      <!-- Summary & Filter Bar -->
      <div class="summary-bar paper-card">
        <div class="avg-box">
          <span class="avg-number font-serif">{{ data.averageRating.toFixed(1) }}</span>
          <div class="avg-stars">
            <i
              v-for="s in 5"
              :key="s"
              class="fa-solid fa-star"
              :class="{ filled: s <= Math.round(data.averageRating) }"
            ></i>
          </div>
          <span class="avg-count font-serif">{{ data.totalApprovedReviews }} đánh giá xác thực</span>
        </div>

        <div class="breakdown-bars">
          <div v-for="b in data.ratingBreakdown" :key="b.star" class="bar-row">
            <span class="star-label">{{ b.star }} ★</span>
            <div class="bar-track">
              <div
                class="bar-fill"
                :style="{ width: data.totalApprovedReviews > 0 ? `${(b.count / data.totalApprovedReviews) * 100}%` : '0%' }"
              ></div>
            </div>
            <span class="bar-count">{{ b.count }}</span>
          </div>
        </div>

        <div class="filter-pills">
          <button
            type="button"
            class="filter-pill"
            :class="{ active: selectedRating === null }"
            @click="selectRating(null)"
          >
            Tất cả
          </button>
          <button
            v-for="s in [5, 4, 3, 2, 1]"
            :key="s"
            type="button"
            class="filter-pill"
            :class="{ active: selectedRating === s }"
            @click="selectRating(s)"
          >
            {{ s }} sao
          </button>
        </div>
      </div>

      <!-- Review Cards -->
      <div v-if="isLoading" class="reviews-loading font-serif">
        <q-spinner-dots color="primary" size="26px" />
        <span>Đang tải đánh giá...</span>
      </div>

      <div v-else-if="data.items.length === 0" class="reviews-empty paper-card font-serif">
        <i class="fa-regular fa-comment-dots empty-icon"></i>
        <p>Chưa có đánh giá nào phù hợp bộ lọc. Hãy là cặp đôi đầu tiên trải nghiệm và chia sẻ cảm nhận!</p>
      </div>

      <div v-else class="reviews-grid">
        <article v-for="rev in data.items" :key="rev.reviewId" class="review-item-card paper-card">
          <div class="rev-top">
            <div class="rev-author">
              <span class="avatar-circle">{{ rev.customerName.charAt(0).toUpperCase() }}</span>
              <div>
                <h4 class="author-name font-serif">{{ rev.customerName }}</h4>
                <span class="verified-tag">
                  <i class="fa-solid fa-circle-check"></i> Đã sử dụng dịch vụ
                </span>
              </div>
            </div>
            <div class="rev-stars">
              <i
                v-for="s in 5"
                :key="s"
                class="fa-solid fa-star"
                :class="{ filled: s <= rev.rating }"
              ></i>
            </div>
          </div>

          <h5 v-if="rev.title" class="rev-title font-serif">“{{ rev.title }}”</h5>
          <p class="rev-comment">{{ rev.comment }}</p>

          <div class="rev-footer">
            <span v-if="rev.bookedItemNames.length > 0" class="rev-booked">
              Dịch vụ: {{ rev.bookedItemNames.join(', ') }}
            </span>
            <span class="rev-date">{{ formatDate(rev.createdAt) }}</span>
          </div>
        </article>
      </div>

      <!-- Pagination -->
      <div v-if="data.totalPages > 1" class="reviews-pagination">
        <button
          type="button"
          class="page-btn"
          :disabled="page <= 1"
          @click="changePage(page - 1)"
        >
          <i class="fa-solid fa-chevron-left"></i>
        </button>
        <span class="page-indicator font-serif">Trang {{ page }} / {{ data.totalPages }}</span>
        <button
          type="button"
          class="page-btn"
          :disabled="page >= data.totalPages"
          @click="changePage(page + 1)"
        >
          <i class="fa-solid fa-chevron-right"></i>
        </button>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import reviewService from '@/services/reviewService'
import type { ReviewListResponse } from '@/types/review'

const props = defineProps<{
  packageId?: number | null
  serviceId?: number | null
  heading?: string
}>()

const isLoading = ref(false)
const selectedRating = ref<number | null>(null)
const page = ref(1)
const data = ref<ReviewListResponse>({
  success: true,
  message: '',
  averageRating: 0,
  totalApprovedReviews: 0,
  ratingBreakdown: [5, 4, 3, 2, 1].map((star) => ({ star, count: 0 })),
  items: [],
  totalItems: 0,
  page: 1,
  pageSize: 6,
  totalPages: 0
})

const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  })

async function fetchReviews() {
  isLoading.value = true
  try {
    const res = await reviewService.getPublicReviews({
      packageId: props.packageId ?? null,
      serviceId: props.serviceId ?? null,
      rating: selectedRating.value,
      page: page.value,
      pageSize: 6
    })
    if (res.success) {
      data.value = res
    }
  } catch (err) {
    console.error('Lỗi khi tải đánh giá:', err)
  } finally {
    isLoading.value = false
  }
}

function selectRating(star: number | null) {
  selectedRating.value = star
  page.value = 1
  void fetchReviews()
}

function changePage(next: number) {
  page.value = next
  void fetchReviews()
}

onMounted(() => {
  void fetchReviews()
})

watch(
  () => [props.packageId, props.serviceId],
  () => {
    page.value = 1
    selectedRating.value = null
    void fetchReviews()
  }
)
</script>

<style scoped lang="scss">
.item-reviews-section {
  padding: 56px 0;
  border-top: 1px solid var(--color-border-light);
}

.section-header {
  text-align: center;
  margin-bottom: 28px;

  .sub-tag {
    color: var(--color-burgundy);
    font-size: 0.85rem;
    letter-spacing: 2px;
  }

  .section-title {
    font-size: clamp(1.6rem, 3vw, 2.1rem);
    margin: 6px 0 10px;
    color: var(--color-ink);
  }

  .title-divider {
    color: var(--color-burgundy);
  }
}

.summary-bar {
  display: grid;
  grid-template-columns: 200px 1fr 220px;
  gap: 24px;
  align-items: center;
  padding: 22px 26px;
  margin-bottom: 24px;

  &:hover {
    transform: none;
  }

  @media (max-width: 860px) {
    grid-template-columns: 1fr;
    text-align: center;
  }
}

.avg-box {
  display: flex;
  flex-direction: column;
  align-items: center;
  border-right: 1px solid var(--color-border-light);
  padding-right: 16px;

  @media (max-width: 860px) {
    border-right: none;
    border-bottom: 1px solid var(--color-border-light);
    padding-right: 0;
    padding-bottom: 16px;
  }

  .avg-number {
    font-size: 2.6rem;
    font-weight: 700;
    color: var(--color-burgundy);
    line-height: 1;
  }

  .avg-stars {
    margin: 6px 0;
    color: #ded6c9;

    .filled {
      color: #d49428;
    }
  }

  .avg-count {
    font-size: 0.86rem;
    color: var(--color-muted);
  }
}

.breakdown-bars {
  display: flex;
  flex-direction: column;
  gap: 6px;

  .bar-row {
    display: flex;
    align-items: center;
    gap: 10px;
    font-size: 0.82rem;

    .star-label {
      width: 34px;
      color: var(--color-ink-soft);
    }

    .bar-track {
      flex: 1;
      height: 7px;
      background: #eee9e1;
      border-radius: 99px;
      overflow: hidden;

      .bar-fill {
        height: 100%;
        background: #d49428;
      }
    }

    .bar-count {
      width: 24px;
      text-align: right;
      color: var(--color-muted);
    }
  }
}

.filter-pills {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  justify-content: flex-end;

  @media (max-width: 860px) {
    justify-content: center;
  }

  .filter-pill {
    padding: 5px 11px;
    font-size: 0.8rem;
    border: 1px solid var(--color-border);
    border-radius: 20px;
    background: #fff;
    color: var(--color-ink-soft);
    cursor: pointer;

    &.active,
    &:hover {
      background: var(--color-burgundy);
      border-color: var(--color-burgundy);
      color: #faf7f0;
    }
  }
}

.reviews-loading {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 10px;
  padding: 36px 0;
  color: var(--color-muted);
}

.reviews-empty {
  text-align: center;
  padding: 34px 20px;
  color: var(--color-muted);

  &:hover {
    transform: none;
  }

  .empty-icon {
    font-size: 2rem;
    color: var(--color-border-dark);
    margin-bottom: 10px;
  }

  p {
    margin: 0;
  }
}

.reviews-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 20px;

  @media (max-width: 768px) {
    grid-template-columns: 1fr;
  }
}

.review-item-card {
  padding: 20px 22px;
  display: flex;
  flex-direction: column;
  gap: 10px;

  &:hover {
    transform: translateY(-2px);
  }

  .rev-top {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    gap: 10px;
  }

  .rev-author {
    display: flex;
    align-items: center;
    gap: 10px;

    .avatar-circle {
      width: 36px;
      height: 36px;
      border-radius: 50%;
      background: var(--color-burgundy);
      color: #faf7f0;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 600;
    }

    .author-name {
      margin: 0;
      font-size: 1rem;
      font-weight: 600;
      color: var(--color-ink);
    }

    .verified-tag {
      font-size: 0.74rem;
      color: #1f6d3b;
    }
  }

  .rev-stars {
    color: #ded6c9;
    font-size: 0.85rem;

    .filled {
      color: #d49428;
    }
  }

  .rev-title {
    margin: 0;
    font-size: 1.05rem;
    color: var(--color-ink);
  }

  .rev-comment {
    margin: 0;
    font-size: 0.92rem;
    color: var(--color-ink-soft);
    line-height: 1.6;
  }

  .rev-footer {
    margin-top: auto;
    padding-top: 10px;
    border-top: 1px solid var(--color-border-light);
    display: flex;
    justify-content: space-between;
    flex-wrap: wrap;
    gap: 8px;
    font-size: 0.78rem;
    color: var(--color-muted);
  }
}

.reviews-pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 14px;
  margin-top: 24px;

  .page-btn {
    width: 34px;
    height: 34px;
    border: 1px solid var(--color-border);
    background: #fff;
    border-radius: var(--radius-xs);
    cursor: pointer;

    &:disabled {
      opacity: 0.45;
      cursor: not-allowed;
    }
  }
}
</style>
