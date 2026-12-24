<template>
  <q-dialog :model-value="modelValue" @update:model-value="emit('update:modelValue', $event)">
    <q-card class="review-modal-card paper-card">
      <div class="modal-header">
        <div>
          <span class="sub-tag font-chinese">喜事・顧客評價</span>
          <h3 class="modal-title font-serif">Đánh Giá Trải Nghiệm Cưới</h3>
          <p class="modal-sub font-serif">Mã đơn: {{ bookingCode }}</p>
        </div>
        <q-btn flat round dense icon="fa-solid fa-xmark" @click="closeModal" />
      </div>

      <q-form @submit.prevent="handleSubmit" class="review-form">
        <div class="rating-picker-box">
          <span class="rating-label font-serif">Mức độ hài lòng của hai bạn *</span>
          <div class="stars-row">
            <button
              v-for="star in 5"
              :key="star"
              type="button"
              class="star-btn"
              :class="{ active: star <= form.rating }"
              @click="form.rating = star"
            >
              <i class="fa-solid fa-star"></i>
            </button>
          </div>
          <span class="rating-hint font-serif">{{ ratingLabel }}</span>
        </div>

        <div class="field-group">
          <label class="field-label font-serif">Tiêu đề đánh giá</label>
          <input
            v-model="form.title"
            type="text"
            maxlength="200"
            class="vintage-input font-serif"
            placeholder="Ví dụ: Nước ảnh film đẹp xuất sắc, ekip siêu tận tâm!"
          />
        </div>

        <div class="field-group">
          <label class="field-label font-serif">Chia sẻ trải nghiệm chi tiết *</label>
          <textarea
            v-model="form.comment"
            rows="4"
            required
            class="vintage-textarea font-serif"
            placeholder="Hãy chia sẻ cảm nhận về ekip chụp ảnh, váy cưới, màu ảnh hoặc sự hỗ trợ từ Hỷ Sự Studio..."
          ></textarea>
        </div>

        <div class="modal-actions">
          <button type="button" class="btn-vintage-outline cancel-btn font-serif" @click="closeModal">
            Để sau
          </button>
          <button type="submit" class="btn-vintage submit-btn font-serif" :disabled="isSubmitting">
            {{ isSubmitting ? 'Đang gửi...' : 'Gửi Đánh Giá' }}
          </button>
        </div>
      </q-form>
    </q-card>
  </q-dialog>
</template>

<script setup lang="ts">
import { reactive, ref, computed } from 'vue'
import { useQuasar } from 'quasar'
import reviewService from '@/services/reviewService'

const props = defineProps<{
  modelValue: boolean
  bookingId: number
  bookingCode: string
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', val: boolean): void
  (e: 'submitted'): void
}>()

const $q = useQuasar()
const isSubmitting = ref(false)
const form = reactive({
  rating: 5,
  title: '',
  comment: ''
})

const ratingLabel = computed(() => {
  const map: Record<number, string> = {
    1: 'Chưa hài lòng (1/5)',
    2: 'Cần cải thiện (2/5)',
    3: 'Tạm ổn (3/5)',
    4: 'Rất hài lòng (4/5)',
    5: 'Tuyệt vời ngoài mong đợi (5/5)'
  }
  return map[form.rating] || ''
})

function closeModal() {
  emit('update:modelValue', false)
}

async function handleSubmit() {
  if (form.comment.trim().length < 10) {
    $q.notify({
      type: 'warning',
      message: 'Vui lòng viết nhận xét tối thiểu 10 ký tự.',
      position: 'top'
    })
    return
  }

  isSubmitting.value = true
  try {
    const res = await reviewService.createReview({
      bookingId: props.bookingId,
      rating: form.rating,
      title: form.title.trim() || null,
      comment: form.comment.trim()
    })

    if (res.success) {
      $q.notify({
        type: 'positive',
        message: res.message,
        position: 'top',
        timeout: 4500
      })
      form.rating = 5
      form.title = ''
      form.comment = ''
      emit('submitted')
      closeModal()
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Không thể gửi đánh giá lúc này.',
      position: 'top'
    })
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style scoped lang="scss">
.review-modal-card {
  width: 540px;
  max-width: 94vw;
  padding: 28px;
  &:hover {
    transform: none;
  }
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 20px;
  padding-bottom: 14px;
  border-bottom: 1px solid var(--color-border-light);

  .sub-tag {
    font-size: 0.78rem;
    color: var(--color-burgundy);
    letter-spacing: 1.5px;
  }

  .modal-title {
    margin: 4px 0 2px;
    font-size: 1.45rem;
    color: var(--color-ink);
  }

  .modal-sub {
    margin: 0;
    font-size: 0.88rem;
    color: var(--color-muted);
  }
}

.rating-picker-box {
  text-align: center;
  padding: 16px;
  background: #faf8f5;
  border: 1px solid var(--color-border-light);
  border-radius: var(--radius-xs);
  margin-bottom: 18px;

  .rating-label {
    display: block;
    font-size: 0.92rem;
    color: var(--color-ink);
    margin-bottom: 10px;
  }

  .stars-row {
    display: flex;
    justify-content: center;
    gap: 10px;
    margin-bottom: 8px;
  }

  .star-btn {
    border: none;
    background: none;
    cursor: pointer;
    font-size: 1.7rem;
    color: #d8d1c5;
    transition: transform 0.15s ease, color 0.15s ease;

    &.active {
      color: #d49428;
    }

    &:hover {
      transform: scale(1.18);
    }
  }

  .rating-hint {
    font-size: 0.88rem;
    color: var(--color-burgundy);
    font-weight: 600;
  }
}

.field-group {
  margin-bottom: 14px;

  .field-label {
    display: block;
    font-size: 0.9rem;
    font-weight: 500;
    margin-bottom: 6px;
    color: var(--color-ink);
  }

  .vintage-input,
  .vintage-textarea {
    width: 100%;
    padding: 10px 12px;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    background: #fff;
    font-size: 0.94rem;
    outline: none;

    &:focus {
      border-color: var(--color-burgundy);
    }
  }
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 18px;

  .cancel-btn,
  .submit-btn {
    padding: 9px 20px;
    cursor: pointer;
    font-size: 0.95rem;
  }
}
</style>
