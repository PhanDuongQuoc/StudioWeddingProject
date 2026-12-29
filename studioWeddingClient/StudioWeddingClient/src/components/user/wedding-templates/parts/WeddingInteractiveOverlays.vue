<template>
  <!-- 1. PHOTO LIGHTBOX -->
  <Teleport to="body">
    <transition name="fade-overlay">
      <div
        v-if="lightboxIndex !== null && gallery[lightboxIndex]"
        class="inv-lightbox"
        role="dialog"
        aria-modal="true"
        aria-label="Xem ảnh cưới"
        @click.self="emit('close-lightbox')"
      >
        <button type="button" class="lb-close" aria-label="Đóng" @click="emit('close-lightbox')">
          <i class="fa-solid fa-xmark"></i>
        </button>

        <button
          v-if="gallery.length > 1"
          type="button"
          class="lb-nav lb-prev"
          aria-label="Ảnh trước"
          @click="emit('prev-lightbox')"
        >
          <i class="fa-solid fa-chevron-left"></i>
        </button>

        <figure class="lb-figure">
          <img :src="gallery[lightboxIndex]" :alt="`Ảnh cưới ${lightboxIndex + 1}`" />
          <figcaption>{{ lightboxIndex + 1 }} / {{ gallery.length }}</figcaption>
        </figure>

        <button
          v-if="gallery.length > 1"
          type="button"
          class="lb-nav lb-next"
          aria-label="Ảnh sau"
          @click="emit('next-lightbox')"
        >
          <i class="fa-solid fa-chevron-right"></i>
        </button>
      </div>
    </transition>

    <!-- 2. DISCREET VIETQR GIFT POPUP -->
    <transition name="fade-overlay">
      <div
        v-if="giftOpen"
        class="inv-gift-backdrop"
        role="dialog"
        aria-modal="true"
        aria-label="Hộp mừng cưới VietQR"
        @click.self="emit('close-gift')"
      >
        <div class="inv-gift-modal">
          <header class="gift-modal-head">
            <div>
              <h3 class="font-serif">Hộp mừng cưới</h3>
              <p>Cảm ơn tình cảm quý báu của bạn gửi tới {{ groomName }} &amp; {{ brideName }}.</p>
            </div>
            <button type="button" class="gift-close" aria-label="Đóng" @click="emit('close-gift')">
              <i class="fa-solid fa-xmark"></i>
            </button>
          </header>

          <div class="gift-modal-body">
            <div v-if="groomQrUrl && brideQrUrl" class="gift-side-tabs">
              <button
                type="button"
                :class="{ active: activeSide === 'groom' }"
                @click="activeSide = 'groom'"
              >
                Mừng cưới Nhà Trai
              </button>
              <button
                type="button"
                :class="{ active: activeSide === 'bride' }"
                @click="activeSide = 'bride'"
              >
                Mừng cưới Nhà Gái
              </button>
            </div>

            <div v-if="displayedBank" class="gift-qr-panel">
              <img :src="displayedBank.qrUrl" :alt="displayedBank.label" class="gift-qr-img" />
              <div class="gift-bank-info">
                <strong>{{ displayedBank.bank.bankName }}</strong>
                <div class="gift-acc-row">
                  <span>{{ displayedBank.bank.accountNumber }}</span>
                  <button type="button" class="copy-stk-btn" @click="copyAccount(displayedBank.bank.accountNumber)">
                    {{ copiedAcc === displayedBank.bank.accountNumber ? 'Đã chép' : 'Sao chép STK' }}
                  </button>
                </div>
                <small>{{ displayedBank.bank.accountHolder || displayedBank.fallbackName }}</small>
              </div>
            </div>
          </div>
        </div>
      </div>
    </transition>
  </Teleport>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onBeforeUnmount } from 'vue'
import type { WeddingBankAccount } from '@/types/weddingTemplate'

const props = defineProps<{
  gallery: string[]
  lightboxIndex: number | null
  giftOpen: boolean
  groomName: string
  brideName: string
  groomBank: WeddingBankAccount
  brideBank: WeddingBankAccount
  groomQrUrl: string
  brideQrUrl: string
}>()

const emit = defineEmits<{
  (e: 'close-lightbox'): void
  (e: 'prev-lightbox'): void
  (e: 'next-lightbox'): void
  (e: 'close-gift'): void
}>()

const activeSide = ref<'groom' | 'bride'>('groom')
const copiedAcc = ref('')

watch(
  () => props.giftOpen,
  (open) => {
    if (open) {
      activeSide.value = props.groomQrUrl ? 'groom' : 'bride'
      copiedAcc.value = ''
    }
  }
)

const displayedBank = computed(() => {
  if (activeSide.value === 'groom' && props.groomQrUrl) {
    return {
      label: 'Mừng cưới Nhà Trai',
      qrUrl: props.groomQrUrl,
      bank: props.groomBank,
      fallbackName: props.groomName
    }
  }
  if (props.brideQrUrl) {
    return {
      label: 'Mừng cưới Nhà Gái',
      qrUrl: props.brideQrUrl,
      bank: props.brideBank,
      fallbackName: props.brideName
    }
  }
  if (props.groomQrUrl) {
    return {
      label: 'Mừng cưới Nhà Trai',
      qrUrl: props.groomQrUrl,
      bank: props.groomBank,
      fallbackName: props.groomName
    }
  }
  return null
})

async function copyAccount(acc: string) {
  try {
    await navigator.clipboard.writeText(acc)
    copiedAcc.value = acc
    setTimeout(() => {
      copiedAcc.value = ''
    }, 2000)
  } catch {
    // Ignore clipboard failure
  }
}

function handleKey(e: KeyboardEvent) {
  if (props.lightboxIndex !== null) {
    if (e.key === 'Escape') emit('close-lightbox')
    if (e.key === 'ArrowLeft') emit('prev-lightbox')
    if (e.key === 'ArrowRight') emit('next-lightbox')
  } else if (props.giftOpen && e.key === 'Escape') {
    emit('close-gift')
  }
}

onMounted(() => window.addEventListener('keydown', handleKey))
onBeforeUnmount(() => window.removeEventListener('keydown', handleKey))
</script>

<style lang="scss" scoped>
.inv-lightbox {
  position: fixed;
  inset: 0;
  z-index: 6000;
  background-color: rgba(14, 16, 15, 0.94);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
}

.lb-figure {
  margin: 0;
  max-width: min(92vw, 960px);
  max-height: 86vh;
  display: flex;
  flex-direction: column;
  align-items: center;

  img {
    max-width: 100%;
    max-height: 80vh;
    object-fit: contain;
    display: block;
  }

  figcaption {
    margin-top: 12px;
    font-size: 0.82rem;
    color: rgba(255, 255, 255, 0.72);
  }
}

.lb-close,
.lb-nav {
  position: fixed;
  width: 42px;
  height: 42px;
  border-radius: 50%;
  border: 1px solid rgba(255, 255, 255, 0.25);
  background-color: rgba(20, 20, 20, 0.65);
  color: #FFFFFF;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.lb-close {
  top: 20px;
  right: 20px;
}

.lb-prev {
  left: 20px;
  top: 50%;
  transform: translateY(-50%);
}

.lb-next {
  right: 20px;
  top: 50%;
  transform: translateY(-50%);
}

.inv-gift-backdrop {
  position: fixed;
  inset: 0;
  z-index: 6000;
  background-color: rgba(17, 22, 21, 0.62);
  backdrop-filter: blur(3px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
}

.inv-gift-modal {
  width: min(420px, 94vw);
  background-color: #FFFFFF;
  color: #1B1917;
  border-radius: 10px;
  overflow: hidden;
  box-shadow: 0 28px 64px rgba(0, 0, 0, 0.3);
}

.gift-modal-head {
  padding: 16px 20px;
  border-bottom: 1px solid #EFEAE1;
  display: flex;
  justify-content: space-between;
  gap: 12px;

  h3 {
    margin: 0 0 3px;
    font-size: 1.45rem;
    font-weight: 500;
  }

  p {
    margin: 0;
    font-size: 0.8rem;
    color: #6E675E;
  }
}

.gift-close {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  border: 1px solid #E2D9CB;
  background: #FFFFFF;
  color: #4F4A43;
  cursor: pointer;
  flex-shrink: 0;
}

.gift-modal-body {
  padding: 18px 20px 22px;
}

.gift-side-tabs {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 6px;
  margin-bottom: 16px;

  button {
    padding: 8px 10px;
    border-radius: 6px;
    border: 1px solid #DDD5C7;
    background-color: #FAF8F4;
    font-size: 0.8rem;
    font-weight: 500;
    color: #4F4A43;
    cursor: pointer;

    &.active {
      background-color: #9B1D20;
      border-color: #9B1D20;
      color: #FFFFFF;
    }
  }
}

.gift-qr-panel {
  text-align: center;
}

.gift-qr-img {
  width: 210px;
  max-width: 100%;
  margin: 0 auto 14px;
  display: block;
  border: 1px solid #EFEAE1;
  border-radius: 6px;
  padding: 6px;
}

.gift-bank-info {
  strong {
    display: block;
    font-size: 0.92rem;
    margin-bottom: 6px;
  }

  small {
    display: block;
    margin-top: 6px;
    font-size: 0.8rem;
    color: #6E675E;
  }
}

.gift-acc-row {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  padding: 6px 10px;
  background-color: #FAF8F4;
  border: 1px solid #E2D9CB;
  border-radius: 6px;
  font-size: 0.9rem;
  font-weight: 600;
}

.copy-stk-btn {
  padding: 4px 10px;
  border-radius: 4px;
  border: none;
  background-color: #9B1D20;
  color: #FFFFFF;
  font-size: 0.74rem;
  cursor: pointer;
}

.fade-overlay-enter-active,
.fade-overlay-leave-active {
  transition: opacity 0.22s ease;
}

.fade-overlay-enter-from,
.fade-overlay-leave-to {
  opacity: 0;
}
</style>
