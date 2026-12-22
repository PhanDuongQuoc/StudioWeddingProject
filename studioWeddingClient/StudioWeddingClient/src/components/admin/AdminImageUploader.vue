<template>
  <div class="image-uploader">
    <div class="uploader-row">
      <div class="preview-box" :class="{ empty: !modelValue }">
        <img v-if="modelValue" :src="modelValue" alt="Xem trước ảnh" class="preview-img" />
        <div v-else class="preview-placeholder">
          <i class="fa-regular fa-image"></i>
          <span>Chưa có ảnh</span>
        </div>
      </div>

      <div class="controls-col">
        <div class="upload-btn-row">
          <button
            type="button"
            class="upload-file-btn"
            :disabled="isUploading"
            @click="triggerFilePicker"
          >
            <i class="fa-solid" :class="isUploading ? 'fa-spinner fa-spin' : 'fa-cloud-arrow-up'"></i>
            <span>{{ isUploading ? 'Đang tải ảnh lên...' : 'Chọn ảnh từ máy' }}</span>
          </button>

          <button
            v-if="modelValue"
            type="button"
            class="clear-img-btn"
            @click="emit('update:modelValue', '')"
          >
            Gỡ ảnh
          </button>

          <input
            ref="fileInputRef"
            type="file"
            accept="image/jpeg,image/png,image/webp,image/gif"
            class="hidden-file-input"
            @change="onFileSelected"
          />
        </div>

        <input
          :value="modelValue"
          type="text"
          class="url-input"
          :placeholder="placeholder || 'Hoặc dán đường dẫn ảnh (https://...)'"
          @input="emit('update:modelValue', ($event.target as HTMLInputElement).value)"
        />
        <span class="upload-hint">Hỗ trợ JPG, PNG, WEBP tối đa 10MB hoặc nhập URL ảnh trực tiếp.</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useQuasar } from 'quasar'
import adminCmsService from '@/services/adminCmsService'

const props = defineProps<{
  modelValue: string
  folder?: 'albums' | 'photos' | 'banners' | 'services' | 'packages' | 'general'
  placeholder?: string
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: string): void
}>()

const $q = useQuasar()
const fileInputRef = ref<HTMLInputElement | null>(null)
const isUploading = ref(false)

function triggerFilePicker() {
  fileInputRef.value?.click()
}

async function onFileSelected(event: Event) {
  const input = event.target as HTMLInputElement
  const file = input.files?.[0]
  if (!file) return

  isUploading.value = true
  try {
    const res = await adminCmsService.uploadSingleImage(file, props.folder || 'general')
    if (res.success && res.url) {
      emit('update:modelValue', res.url)
      $q.notify({ type: 'positive', message: 'Đã tải ảnh lên thành công.', position: 'top', timeout: 2200 })
    } else {
      $q.notify({ type: 'negative', message: res.message || 'Tải ảnh thất bại.', position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Không thể tải ảnh lên máy chủ.',
      position: 'top'
    })
  } finally {
    isUploading.value = false
    input.value = ''
  }
}
</script>

<style scoped lang="scss">
.image-uploader {
  width: 100%;
}

.uploader-row {
  display: grid;
  grid-template-columns: 112px minmax(0, 1fr);
  gap: 14px;
  align-items: start;

  @media (max-width: 520px) {
    grid-template-columns: 1fr;
  }
}

.preview-box {
  width: 112px;
  height: 84px;
  border: 1px solid #d9dce3;
  border-radius: 6px;
  overflow: hidden;
  background-color: #f8f9fb;
  display: flex;
  align-items: center;
  justify-content: center;

  .preview-img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
  }

  .preview-placeholder {
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 4px;
    color: #9aa0aa;
    font-size: 0.72rem;

    i {
      font-size: 1.2rem;
    }
  }
}

.controls-col {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.upload-btn-row {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: wrap;

  .hidden-file-input {
    display: none;
  }

  .upload-file-btn {
    display: inline-flex;
    align-items: center;
    gap: 7px;
    padding: 7px 14px;
    background-color: #9b1d20;
    color: #ffffff;
    border: 1px solid #9b1d20;
    border-radius: 6px;
    font-size: 0.8rem;
    font-weight: 600;
    cursor: pointer;
    transition: background-color 0.2s ease;

    &:hover:not(:disabled) {
      background-color: #7a1417;
    }

    &:disabled {
      opacity: 0.65;
      cursor: not-allowed;
    }
  }

  .clear-img-btn {
    padding: 7px 12px;
    background: #ffffff;
    border: 1px solid #d9dce3;
    border-radius: 6px;
    color: #6b7280;
    font-size: 0.78rem;
    cursor: pointer;

    &:hover {
      border-color: #9b1d20;
      color: #9b1d20;
    }
  }
}

.url-input {
  width: 100%;
  padding: 8px 11px;
  border: 1px solid #d9dce3;
  border-radius: 6px;
  font-size: 0.82rem;
  color: #1c1b18;
  background-color: #ffffff;

  &:focus {
    outline: none;
    border-color: #9b1d20;
  }
}

.upload-hint {
  font-size: 0.72rem;
  color: #7c766b;
}
</style>
