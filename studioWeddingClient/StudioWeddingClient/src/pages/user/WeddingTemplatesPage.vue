<template>
  <div class="templates-page">
    <!-- Editorial Hero -->
    <section v-reveal="'fade-up'" class="page-hero">
      <div class="studio-container hero-inner">
        <div class="hero-copy">
          <span class="script-kicker">Gửi trao tin vui...</span>
          <h1 class="hero-title font-serif">
            Thiệp cưới điện tử
            <svg class="title-heart-svg" viewBox="0 0 36 28" fill="none" aria-hidden="true">
              <path
                d="M2 22C8 21 15 16 19 10C21.5 6.5 25.5 5 28 7.5C30.5 10 29 15 24 18C19 21 13.5 17 14 12.5C14.5 8.5 18.5 6 21.5 8.5"
                stroke="currentColor"
                stroke-width="1.35"
                stroke-linecap="round"
              />
            </svg>
          </h1>
          <p class="hero-desc">
            Chọn mẫu thiệp cưới online, ghép ảnh cưới và nhận RSVP, lời chúc phúc, mừng cưới VietQR trong một đường dẫn duy nhất.
          </p>
        </div>
        <div class="hero-actions">
          <router-link to="/thiep-cuoi-cua-toi" class="btn-primary-link">
            Quản lý thiệp của tôi
          </router-link>
        </div>
      </div>
    </section>

    <!-- Templates Catalog Grid -->
    <section class="catalog-section">
      <div class="studio-container">
        <div v-if="isLoading" class="state-box">Đang tải kho mẫu thiệp cưới...</div>

        <div v-else-if="templates.length === 0" class="state-box">
          Hiện chưa có mẫu thiệp cưới nào đang mở.
        </div>

        <div v-else v-reveal="'stagger'" class="templates-grid">
          <article
            v-for="tpl in templates"
            :key="tpl.templateId"
            class="template-card"
          >
            <div class="tpl-visual" :class="`preview-${tpl.templateKey}`">
              <img
                :src="resolveThemeCoverImage(tpl.templateKey, tpl.previewImageUrl)"
                :alt="tpl.name"
                class="tpl-img"
              />
              <div class="tpl-visual-overlay">
                <span class="tpl-category">{{ tpl.category }}</span>
                <div class="tpl-sample-lockup">
                  <span v-if="tpl.templateKey === 'classic-red'" class="tpl-mini-seal font-chinese">囍</span>
                  <span class="tpl-sample-names font-serif">Quốc Bảo &amp; Minh Anh</span>
                  <span class="tpl-sample-sub">
                    {{
                      tpl.templateKey === 'hk-cinema'
                        ? 'Khung hình điện ảnh 35mm'
                        : tpl.templateKey === 'classic-red'
                          ? 'Thiệp hồng truyền thống gia tộc'
                          : 'Ấn phẩm giấy lưu trữ Sài Gòn'
                    }}
                  </span>
                </div>
              </div>
            </div>

            <div class="tpl-body">
              <div class="tpl-head-row">
                <h2 class="tpl-name font-serif">{{ tpl.name }}</h2>
                <span class="tpl-price">
                  {{ tpl.price <= 0 ? 'Miễn phí' : formatVnd(tpl.price) }}
                </span>
              </div>

              <p class="tpl-desc">{{ tpl.description }}</p>

              <p v-if="tpl.isFreeWithVip && tpl.price > 0" class="tpl-perk">
                Tặng miễn phí khi đặt Gói Cao Cấp hoặc VIP tại Hỷ Sự Studio
              </p>

              <div class="tpl-actions">
                <button
                  type="button"
                  class="btn-outline-action"
                  @click="openLiveDemo(tpl)"
                >
                  Xem thử giao diện
                </button>
                <button
                  type="button"
                  class="btn-solid-action"
                  @click="useTemplate(tpl)"
                >
                  Dùng mẫu này
                </button>
              </div>
            </div>
          </article>
        </div>
      </div>
    </section>

    <!-- Modern Floating Interactive Demo Popup -->
    <q-dialog v-model="demoOpen" transition-show="scale" transition-hide="fade">
      <div class="demo-modal-shell">
        <header class="demo-topbar">
          <div class="demo-meta">
            <strong class="font-serif">{{ activeDemoTemplate?.name }}</strong>
            <span>Bản xem trước tương tác trực tiếp</span>
          </div>

          <div class="demo-viewport-switch">
            <button
              type="button"
              :class="{ active: demoViewport === 'mobile' }"
              @click="demoViewport = 'mobile'"
            >
              <i class="fa-solid fa-mobile-screen"></i>
              <span>Điện thoại</span>
            </button>
            <button
              type="button"
              :class="{ active: demoViewport === 'desktop' }"
              @click="demoViewport = 'desktop'"
            >
              <i class="fa-solid fa-display"></i>
              <span>Máy tính</span>
            </button>
          </div>

          <div class="demo-right-actions">
            <button
              v-if="activeDemoTemplate"
              type="button"
              class="btn-solid-action compact"
              @click="useTemplate(activeDemoTemplate)"
            >
              Dùng mẫu này
            </button>
            <button type="button" class="demo-close-btn" aria-label="Đóng xem trước" @click="demoOpen = false">
              <i class="fa-solid fa-xmark"></i>
            </button>
          </div>
        </header>

        <div class="demo-stage" :class="`mode-${demoViewport}`">
          <div class="demo-frame">
            <WeddingTemplateRenderer
              v-if="activeDemoTemplate"
              :key="activeDemoTemplate.templateId"
              :template-key="activeDemoTemplate.templateKey"
              groom-name="Quốc Bảo"
              bride-name="Minh Anh"
              event-date="2027-02-20"
              venue-name="Hỷ Sự Palace — Quận 1, TP. HCM"
              :cover-image-url="activeDemoTemplate.previewImageUrl"
              :content="demoContent"
              :wishes="demoWishes"
              :is-preview="true"
              :show-envelope="true"
              guest-name="Gia đình anh Minh"
            />
          </div>
        </div>
      </div>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { getPublicWeddingTemplates } from '@/services/weddingTemplateService'
import WeddingTemplateRenderer from '@/components/user/wedding-templates/WeddingTemplateRenderer.vue'
import { resolveThemeCoverImage } from '@/components/user/wedding-templates/useWeddingInvitation'
import {
  createDefaultWeddingContent,
  type WeddingTemplateItem,
  type WeddingWishItem
} from '@/types/weddingTemplate'

const router = useRouter()
const authStore = useAuthStore()

const templates = ref<WeddingTemplateItem[]>([])
const isLoading = ref(true)

const demoOpen = ref(false)
const demoViewport = ref<'desktop' | 'mobile'>('desktop')
const activeDemoTemplate = ref<WeddingTemplateItem | null>(null)
const demoContent = createDefaultWeddingContent()

const demoWishes: WeddingWishItem[] = [
  {
    wishId: 1,
    guestName: 'Nguyễn Hải Đăng',
    relationship: 'Bạn đại học chú rể',
    message: 'Chúc Quốc Bảo & Minh Anh trăm năm hạnh phúc, mãi giữ nụ cười thật rạng rỡ nhé!',
    isVisible: true,
    createdAt: new Date().toISOString()
  },
  {
    wishId: 2,
    guestName: 'Lê Ngọc Hân',
    relationship: 'Đồng nghiệp cô dâu',
    message: 'Thiệp đẹp quá trời luôn! Hẹn gặp hai bạn tối tiệc cưới nhé.',
    isVisible: true,
    createdAt: new Date().toISOString()
  }
]

function formatVnd(amount: number): string {
  return `${new Intl.NumberFormat('vi-VN').format(amount)} đ`
}

function openLiveDemo(tpl: WeddingTemplateItem) {
  activeDemoTemplate.value = tpl
  demoViewport.value = 'desktop'
  demoOpen.value = true
}

function useTemplate(tpl: WeddingTemplateItem) {
  demoOpen.value = false
  if (!authStore.isAuthenticated) {
    void router.push({
      path: '/dang-nhap',
      query: { redirect: `/thiep-cuoi-cua-toi?templateId=${tpl.templateId}` }
    })
    return
  }
  void router.push({
    path: '/thiep-cuoi-cua-toi',
    query: { templateId: String(tpl.templateId) }
  })
}

onMounted(async () => {
  try {
    templates.value = await getPublicWeddingTemplates()
  } finally {
    isLoading.value = false
  }
})
</script>

<style lang="scss" scoped>
.templates-page {
  min-height: 75vh;
  background: transparent;
}

.page-hero {
  padding: 20px 0 26px;
}

.hero-inner {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24px;
  flex-wrap: wrap;
}

.hero-title {
  margin: 0 0 8px;
  font-size: clamp(2.15rem, 3.6vw, 3.05rem);
  font-weight: 500;
  line-height: 1.08;
  color: var(--color-ink);
}

.hero-desc {
  margin: 0;
  max-width: 56ch;
  font-size: 0.92rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

.btn-primary-link {
  display: inline-flex;
  align-items: center;
  padding: 11px 24px;
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  border-radius: 999px;
  box-shadow: 0 8px 20px rgba(184, 41, 72, 0.22);
  font-size: 0.86rem;
  font-weight: 500;
  transition: background-color 0.2s ease, transform 0.18s ease;

  &:hover {
    background-color: var(--color-burgundy-dark);
    color: #FFFFFF;
    transform: translateY(-1px);
  }
}

.catalog-section {
  padding: 10px 0 64px;
}

.state-box {
  padding: 48px 20px;
  text-align: center;
  color: var(--color-ink-soft);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  background: rgba(255, 255, 255, 0.92);
  box-shadow: var(--shadow-card);
}

.templates-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 22px;

  @media (max-width: 960px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 640px) {
    grid-template-columns: 1fr;
  }
}

.template-card {
  display: flex;
  flex-direction: column;
  background: rgba(255, 255, 255, 0.94);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 22px;
  box-shadow: var(--shadow-card);
  overflow: hidden;
  transition: transform 0.26s ease, box-shadow 0.26s ease;

  &:hover {
    transform: translateY(-4px);
    box-shadow: var(--shadow-card-hover);
  }
}

.tpl-visual {
  position: relative;
  aspect-ratio: 4 / 3;
  background-color: #182320;
  overflow: hidden;

  &.preview-hk-cinema {
    background-color: #0D1B1A;

    .tpl-visual-overlay {
      background: linear-gradient(180deg, rgba(13, 27, 26, 0.22) 0%, rgba(13, 27, 26, 0.86) 100%);
    }

    .tpl-sample-sub {
      color: #F6CF88;
    }
  }

  &.preview-classic-red {
    background-color: #7D1316;

    .tpl-visual-overlay {
      background: linear-gradient(180deg, rgba(125, 19, 22, 0.35) 0%, rgba(92, 12, 15, 0.86) 100%);
      border: 3px double rgba(214, 173, 102, 0.65);
      margin: 10px;
    }

    .tpl-sample-sub {
      color: #F4D89E;
    }
  }

  &.preview-saigon-90s {
    padding: 12px;
    background-color: #EFE9DD;

    .tpl-img {
      border: 1px solid #D5CCBD;
      filter: saturate(0.84) sepia(0.08);
    }

    .tpl-visual-overlay {
      inset: 12px;
      background: linear-gradient(180deg, rgba(25, 23, 20, 0.16) 0%, rgba(25, 23, 20, 0.72) 100%);
    }
  }

  .tpl-img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    display: block;
    filter: saturate(0.88);
  }
}

.tpl-visual-overlay {
  position: absolute;
  inset: 0;
  padding: 16px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  background: linear-gradient(180deg, rgba(17, 34, 32, 0.28) 0%, rgba(17, 34, 32, 0.72) 100%);
  color: #F7F3EB;
}

.tpl-sample-lockup {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.tpl-mini-seal {
  width: 26px;
  height: 26px;
  border-radius: 50%;
  border: 1px solid #E2BE7A;
  color: #F4D89E;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.8rem;
  margin-bottom: 4px;
}

.tpl-sample-sub {
  font-size: 0.78rem;
  opacity: 0.9;
}

.tpl-category {
  align-self: flex-start;
  padding: 3px 10px;
  font-size: 0.75rem;
  background-color: rgba(17, 34, 32, 0.72);
  border: 1px solid rgba(247, 243, 235, 0.28);
  border-radius: 2px;
}

.tpl-sample-names {
  font-size: 1.55rem;
  font-weight: 500;
}

.tpl-body {
  flex: 1;
  padding: 20px;
  display: flex;
  flex-direction: column;
}

.tpl-head-row {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 10px;
}

.tpl-name {
  margin: 0;
  font-size: 1.45rem;
  font-weight: 500;
  color: var(--color-ink);
}

.tpl-price {
  flex-shrink: 0;
  font-size: 0.92rem;
  font-weight: 600;
  color: var(--color-burgundy);
}

.tpl-desc {
  margin: 0 0 12px;
  font-size: 0.88rem;
  line-height: 1.58;
  color: var(--color-ink-soft);
  flex: 1;
}

.tpl-perk {
  margin: 0 0 16px;
  padding: 7px 10px;
  font-size: 0.79rem;
  color: var(--color-burgundy);
  background-color: var(--color-paper);
  border-left: 2px solid var(--color-burgundy);
}

.tpl-actions {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 10px;
}

.btn-outline-action,
.btn-solid-action {
  padding: 10px 14px;
  font-family: var(--font-sans);
  font-size: 0.83rem;
  font-weight: 500;
  border-radius: 999px;
  cursor: pointer;
  transition: background-color 0.18s ease, color 0.18s ease, border-color 0.18s ease;
}

.btn-outline-action {
  background: transparent;
  color: var(--color-ink);
  border: 1px solid var(--color-border-dark);

  &:hover {
    border-color: var(--color-burgundy);
    color: var(--color-burgundy);
  }
}

.btn-solid-action {
  background-color: var(--color-burgundy);
  color: #F7F3EB;
  border: 1px solid var(--color-burgundy);

  &:hover {
    background-color: var(--color-burgundy-dark);
    border-color: var(--color-burgundy-dark);
  }

  &.compact {
    padding: 7px 14px;
  }
}

/* --- Modern Floating Demo Popup --- */
.demo-modal-shell {
  width: min(1320px, 95vw);
  max-width: 95vw !important;
  height: 92vh;
  max-height: 92vh !important;
  display: flex;
  flex-direction: column;
  background-color: #ECE6DB;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 30px 80px rgba(17, 17, 17, 0.35);
}

.demo-topbar {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding: 12px 20px;
  background-color: #FFFFFF;
  color: #1B1917;
  border-bottom: 1px solid #E6DFD3;
}

.demo-meta {
  display: flex;
  flex-direction: column;

  strong {
    font-size: 1.28rem;
    font-weight: 500;
    color: #1B1917;
  }

  span {
    font-size: 0.76rem;
    color: #686259;
  }
}

.demo-viewport-switch {
  display: inline-flex;
  padding: 3px;
  background-color: #F4EFE6;
  border: 1px solid #E2D9CB;
  border-radius: 8px;
  gap: 2px;

  button {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 6px 13px;
    background: transparent;
    color: #686259;
    border: none;
    border-radius: 6px;
    cursor: pointer;
    font-size: 0.8rem;
    font-weight: 500;

    &.active {
      background-color: #1B1917;
      color: #FFFFFF;
    }
  }
}

.demo-right-actions {
  display: flex;
  align-items: center;
  gap: 10px;
}

.demo-close-btn {
  width: 34px;
  height: 34px;
  background-color: #FFFFFF;
  color: #4F4A43;
  border: 1px solid #DDD5C7;
  border-radius: 50%;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;

  &:hover {
    border-color: #9B1D20;
    color: #9B1D20;
  }
}

.demo-stage {
  flex: 1;
  overflow-y: auto;
  display: flex;
  justify-content: center;
  padding: 20px;

  .demo-frame {
    width: 100%;
    height: fit-content;
    border-radius: 8px;
    overflow: hidden;
    box-shadow: 0 20px 56px rgba(27, 25, 23, 0.18);
  }

  &.mode-mobile {
    .demo-frame {
      width: 390px;
      max-width: 100%;
      border: 10px solid #1C1B18;
      border-radius: 36px;
    }
  }
}
</style>
