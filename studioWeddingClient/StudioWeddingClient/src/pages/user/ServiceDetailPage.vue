<template>
  <div class="service-detail-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang tải thông tin dịch vụ..." />

    <!-- 2. Error State -->
    <div v-else-if="error || !service" class="service-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không tìm thấy Dịch Vụ</h2>
        <p class="error-desc">{{ error || 'Dịch vụ bạn đang tìm kiếm không tồn tại hoặc đã ngừng hoạt động.' }}</p>
        <router-link to="/dich-vu" class="btn-vintage">
          <i class="fa-solid fa-arrow-left"></i>
          <span>Quay lại trang Dịch vụ</span>
        </router-link>
      </div>
    </div>

    <!-- 3. Main Content -->
    <main v-else class="service-main-content">
      <!-- Breadcrumb Bar -->
      <section class="page-breadcrumb-bar">
        <div class="studio-container breadcrumb-inner">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <router-link to="/dich-vu">Dịch vụ</router-link>
            <span class="sep">/</span>
            <span class="current-crumb">{{ service.name }}</span>
          </nav>

          <button type="button" @click="copyShareLink" class="share-link-btn" title="Sao chép liên kết">
            <i class="fa-solid" :class="isCopied ? 'fa-check' : 'fa-arrow-up-right-from-square'"></i>
            <span>{{ isCopied ? 'Đã sao chép liên kết' : 'Chia sẻ' }}</span>
          </button>
        </div>
      </section>

      <!-- Hero Editorial Split -->
      <section class="service-hero-section">
        <div class="studio-container">
          <div class="service-hero-grid">
            <!-- Left: Matted Gallery Poster -->
            <figure class="hero-poster">
              <div class="poster-image-box">
                <img
                  :src="service.imageUrl || defaultServiceImg"
                  :alt="service.name"
                  class="poster-img film-photo"
                />
                <span class="poster-seal font-chinese" aria-hidden="true">囍</span>
              </div>
              <figcaption class="poster-caption">
                <span>HỶ SỰ STUDIO ARCHIVE</span>
                <span class="cap-hanzi font-chinese">特選服務</span>
              </figcaption>
            </figure>

            <!-- Right: Service Specification & Booking Actions -->
            <div class="hero-info">
              <span class="service-kicker">DỊCH VỤ PHÒNG ẢNH · 服務項目</span>
              <h1 class="service-main-title font-serif">{{ service.name }}</h1>

              <!-- Spec Hairline Strip -->
              <div class="spec-strip">
                <div class="spec-cell">
                  <span class="spec-label">Mức giá niêm yết</span>
                  <span class="spec-val spec-price font-serif">{{ formatCurrency(service.price) }}</span>
                </div>
                <div v-if="service.durationMinutes" class="spec-cell">
                  <span class="spec-label">Thời lượng</span>
                  <span class="spec-val">{{ formatDuration(service.durationMinutes) }}</span>
                </div>
                <div class="spec-cell">
                  <span class="spec-label">Mức độ tin chọn</span>
                  <span class="spec-val">
                    {{ service.countBooking > 0 ? `${service.countBooking}+ cặp đôi` : 'Dịch vụ nổi bật' }}
                  </span>
                </div>
              </div>

              <!-- Editorial Description -->
              <p class="service-desc-text">
                {{ service.description || 'Gói dịch vụ được thiết kế tỉ mỉ mang phong cách ảnh film Sài Gòn và điện ảnh Hong Kong thập niên 90, lưu giữ trọn vẹn cảm xúc ngày trọng đại của đôi bạn.' }}
              </p>

              <!-- Primary & Cart Actions -->
              <div class="hero-actions-row">
                <q-btn
                  @click="bookServiceNow"
                  class="btn-vintage btn-booking-cta"
                  unelevated
                  no-caps
                >
                  <i class="fa-regular fa-calendar-check q-mr-sm"></i>
                  <span>Đặt Lịch Dịch Vụ Này</span>
                </q-btn>

                <q-btn
                  @click="addServiceToCart"
                  class="btn-vintage-outline btn-cart-cta"
                  unelevated
                  no-caps
                >
                  <i class="fa-solid fa-bag-shopping q-mr-sm"></i>
                  <span>Thêm Vào Giỏ Đặt Lịch</span>
                </q-btn>
              </div>

              <p class="consultation-note">
                <i class="fa-solid fa-sparkles note-icon"></i>
                <span>Tư vấn concept và thử trang phục miễn phí tại Studio trước khi ký hợp đồng.</span>
              </p>
            </div>
          </div>
        </div>
      </section>

      <!-- 4 Commitments Ledger -->
      <section class="commitments-section">
        <div class="studio-container">
          <div class="section-head">
            <span class="section-kicker">CAM KẾT CHẤT LƯỢNG · 喜事承諾</span>
            <h2 class="section-title font-serif">Đặc Quyền Dành Riêng Cho Đôi Bạn</h2>
          </div>

          <div class="commitments-grid">
            <article class="commitment-cell">
              <span class="cell-hanzi font-chinese">衣</span>
              <h3 class="cell-title font-serif">Trang Phục Cao Cấp</h3>
              <p class="cell-desc">
                Áo dài cưới truyền thống, váy cưới cổ điển và âu phục chú rể được tuyển chọn tỉ mỉ.
              </p>
            </article>

            <article class="commitment-cell">
              <span class="cell-hanzi font-chinese">美</span>
              <h3 class="cell-title font-serif">Stylist &amp; Trang Điểm</h3>
              <p class="cell-desc">
                Chuyên viên trang điểm và làm tóc đồng hành suốt buổi chụp, linh hoạt theo từng bối cảnh.
              </p>
            </article>

            <article class="commitment-cell">
              <span class="cell-hanzi font-chinese">影</span>
              <h3 class="cell-title font-serif">Nước Màu Film Độc Quyền</h3>
              <p class="cell-desc">
                Hậu kỳ thủ công mang sắc màu hoài niệm điện ảnh Hong Kong, giữ trọn cảm xúc tự nhiên.
              </p>
            </article>

            <article class="commitment-cell">
              <span class="cell-hanzi font-chinese">冊</span>
              <h3 class="cell-title font-serif">Ấn Phẩm Mỹ Thuật</h3>
              <p class="cell-desc">
                Photobook giấy mỹ thuật nhập khẩu và ảnh cổng sắc nét, bền màu lưu giữ nhiều thế hệ.
              </p>
            </article>
          </div>
        </div>
      </section>

      <!-- Darkroom 4-Step Workflow -->
      <section class="workflow-dark-section">
        <div class="studio-container">
          <div class="section-head dark">
            <span class="section-kicker dark">QUY TRÌNH THỰC HIỆN · 服務流程</span>
            <h2 class="section-title dark font-serif">Hành Trình Trải Nghiệm Dịch Vụ</h2>
          </div>

          <div class="workflow-grid">
            <div class="workflow-step">
              <span class="step-num font-serif">01</span>
              <h3 class="step-title font-serif">Lên Ý Tưởng &amp; Thử Đồ</h3>
              <p class="step-desc">Gặp gỡ đạo diễn hình ảnh, định hình concept hoài niệm và thử trang phục trực tiếp.</p>
            </div>
            <div class="workflow-step">
              <span class="step-num font-serif">02</span>
              <h3 class="step-title font-serif">Buổi Chụp Thực Tế</h3>
              <p class="step-desc">Ekip hướng dẫn tạo dáng tự nhiên, nắm bắt trọn vẹn khoảnh khắc chân thành của hai bạn.</p>
            </div>
            <div class="workflow-step">
              <span class="step-num font-serif">03</span>
              <h3 class="step-title font-serif">Chọn Ảnh &amp; Hậu Kỳ</h3>
              <p class="step-desc">Tự tay duyệt những khung hình yêu thích để chuyên viên tráng màu film thủ công.</p>
            </div>
            <div class="workflow-step">
              <span class="step-num font-serif">04</span>
              <h3 class="step-title font-serif">Bàn Giao Tác Phẩm</h3>
              <p class="step-desc">Kiểm tra ấn phẩm in ấn, bàn giao toàn bộ file gốc và album đóng gói trang trọng.</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Verified Customer Reviews -->
      <ItemReviewsSection
        :service-id="service.serviceId"
        heading="Đánh Giá Từ Khách Hàng Đã Trải Nghiệm Dịch Vụ"
      />

      <!-- Related / Other Services -->
      <section v-if="service.otherServices && service.otherServices.length > 0" class="other-services-section">
        <div class="studio-container">
          <div class="other-head-row">
            <div>
              <span class="section-kicker">GỢI Ý THÊM · 其他服務</span>
              <h2 class="section-title font-serif">Dịch Vụ Khác Tại Phòng Ảnh</h2>
            </div>

            <div v-if="totalOtherPages > 1" class="other-pagination-controls">
              <button
                type="button"
                @click="changeOtherPage(service.otherPage - 1)"
                :disabled="service.otherPage <= 1 || isOtherLoading"
                class="btn-nav-arrow"
                title="Trang trước"
              >
                <i class="fa-solid fa-chevron-left"></i>
              </button>
              <span class="pagination-indicator">
                {{ String(service.otherPage).padStart(2, '0') }} / {{ String(totalOtherPages).padStart(2, '0') }}
              </span>
              <button
                type="button"
                @click="changeOtherPage(service.otherPage + 1)"
                :disabled="service.otherPage >= totalOtherPages || isOtherLoading"
                class="btn-nav-arrow"
                title="Trang sau"
              >
                <i class="fa-solid fa-chevron-right"></i>
              </button>
            </div>
          </div>

          <div class="other-services-grid" :class="{ 'loading-dim': isOtherLoading }">
            <article
              v-for="other in service.otherServices"
              :key="other.serviceId"
              class="other-card"
              @click="navigateToService(other.slug)"
            >
              <div class="other-img-box">
                <img
                  :src="other.imageUrl || defaultServiceImg"
                  :alt="other.name"
                  class="other-img film-photo"
                  loading="lazy"
                />
              </div>
              <div class="other-card-body">
                <h3 class="other-title font-serif">{{ other.name }}</h3>
                <div class="other-footer">
                  <span class="other-price font-serif">{{ formatCurrency(other.price) }}</span>
                  <span class="other-link">
                    Xem chi tiết <i class="fa-solid fa-arrow-right-long"></i>
                  </span>
                </div>
              </div>
            </article>
          </div>
        </div>
      </section>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useQuasar } from 'quasar'
import VintageLoading from '@/components/common/VintageLoading.vue'
import ItemReviewsSection from '@/components/user/common/ItemReviewsSection.vue'
import { useBookingCartStore } from '@/stores/bookingCartStore'
import serviceService from '@/services/serviceService'
import type { ServiceDetailResponse } from '@/types/service'

const route = useRoute()
const router = useRouter()
const $q = useQuasar()
const cartStore = useBookingCartStore()

const service = ref<ServiceDetailResponse | null>(null)
const isLoading = ref(true)
const isOtherLoading = ref(false)
const error = ref('')
const isCopied = ref(false)

const defaultServiceImg = 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=1200&auto=format&fit=crop'

const totalOtherPages = computed(() => {
  if (!service.value || !service.value.otherPageSize) return 1
  return Math.ceil(service.value.otherTotal / service.value.otherPageSize) || 1
})

const formatCurrency = (val: number | undefined) => {
  if (!val) return '0 ₫'
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val)
}

const formatDuration = (minutes: number | undefined | null) => {
  if (!minutes) return 'Khoảng 4 tiếng'
  const hours = Math.floor(minutes / 60)
  const remainingMinutes = minutes % 60
  if (hours > 0 && remainingMinutes > 0) {
    return `${hours} tiếng ${remainingMinutes} phút`
  } else if (hours > 0) {
    return `Khoảng ${hours} tiếng`
  }
  return `${minutes} phút`
}

const fetchService = async (slug: string, page = 1) => {
  isLoading.value = true
  error.value = ''
  try {
    const res = await serviceService.getServiceDetail(slug, page, 3)
    if (res.success) {
      service.value = res
    } else {
      error.value = res.message || 'Không tìm thấy dịch vụ.'
    }
  } catch (err: unknown) {
    const errObj = err as { response?: { data?: { message?: string } }; message?: string }
    error.value = errObj.response?.data?.message || errObj.message || 'Lỗi khi tải thông tin dịch vụ.'
  } finally {
    isLoading.value = false
  }
}

const changeOtherPage = async (page: number) => {
  if (!service.value || isOtherLoading.value) return
  if (page < 1 || page > totalOtherPages.value) return

  isOtherLoading.value = true
  try {
    const res = await serviceService.getServiceDetail(service.value.slug, page, 3)
    if (res.success) {
      service.value.otherServices = res.otherServices
      service.value.otherPage = res.otherPage
      service.value.otherTotal = res.otherTotal
    }
  } catch (err) {
    console.error('Lỗi khi tải dịch vụ khác:', err)
  } finally {
    isOtherLoading.value = false
  }
}

const navigateToService = async (targetSlug: string) => {
  await router.push(`/dich-vu/${targetSlug}`)
}

const copyShareLink = async () => {
  try {
    await navigator.clipboard.writeText(window.location.href)
    isCopied.value = true
    $q.notify({
      type: 'positive',
      message: 'Đã sao chép liên kết dịch vụ vào bộ nhớ tạm!',
      position: 'top',
      timeout: 2500,
      icon: 'fa-solid fa-check'
    })
    setTimeout(() => {
      isCopied.value = false
    }, 3000)
  } catch {
    $q.notify({
      type: 'negative',
      message: 'Không thể sao chép liên kết.',
      position: 'top',
      timeout: 2000
    })
  }
}

const addServiceToCart = () => {
  if (!service.value) return
  cartStore.addService({
    serviceId: service.value.serviceId,
    name: service.value.name,
    slug: service.value.slug,
    price: service.value.price,
    imageUrl: service.value.imageUrl
  })
  $q.notify({
    type: 'positive',
    message: `Đã thêm "${service.value.name}" vào giỏ đặt lịch!`,
    position: 'top',
    timeout: 3000,
    actions: [
      {
        label: 'Đặt lịch ngay',
        color: 'white',
        handler: () => {
          void router.push('/dat-lich')
        }
      }
    ]
  })
}

const bookServiceNow = async () => {
  if (!service.value) return
  cartStore.addService({
    serviceId: service.value.serviceId,
    name: service.value.name,
    slug: service.value.slug,
    price: service.value.price,
    imageUrl: service.value.imageUrl
  })
  await router.push('/dat-lich')
}

onMounted(() => {
  const slug = route.params.slug as string
  if (slug) {
    void fetchService(slug)
  }
})

watch(
  () => route.params.slug,
  (newSlug) => {
    if (newSlug && typeof newSlug === 'string') {
      window.scrollTo({ top: 0, behavior: 'smooth' })
      void fetchService(newSlug)
    }
  }
)
</script>

<style scoped lang="scss">
.service-detail-page {
  min-height: 80vh;
  background: transparent;
  color: var(--color-ink);
}

.page-breadcrumb-bar {
  background: transparent;
  padding: 14px 0 6px;

  .breadcrumb-inner {
    display: flex;
    align-items: center;
    justify-content: space-between;
    flex-wrap: wrap;
    gap: 12px;
  }

  .share-link-btn {
    display: inline-flex;
    align-items: center;
    gap: 7px;
    background: transparent;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    padding: 6px 14px;
    font-family: var(--font-sans);
    font-size: 0.8rem;
    color: var(--color-ink-soft);
    cursor: pointer;
    transition: all 0.2s ease;

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }
}

// Hero Split
.service-hero-section {
  padding: clamp(36px, 5vw, 68px) 0;
  border-bottom: 1px solid var(--color-border-light);

  .service-hero-grid {
    display: grid;
    grid-template-columns: minmax(0, 0.95fr) minmax(0, 1.05fr);
    gap: clamp(32px, 5vw, 68px);
    align-items: start;

    @media (max-width: 960px) {
      grid-template-columns: 1fr;
    }
  }
}

.hero-poster {
  margin: 0;
  padding: 10px;
  background: rgba(255, 255, 255, 0.94);
  border: 1px solid var(--color-border-light);
  border-radius: 24px;
  box-shadow: var(--shadow-card);

  .poster-image-box {
    position: relative;
    width: 100%;
    aspect-ratio: 4 / 3.4;
    border-radius: 16px;
    overflow: hidden;
    background-color: var(--color-paper-dark);

    .poster-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .poster-seal {
      position: absolute;
      bottom: 14px;
      right: 14px;
      width: 40px;
      height: 40px;
      background-color: var(--color-burgundy);
      color: var(--color-ivory-on-dark);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.1rem;
    }
  }

  .poster-caption {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 12px 2px 2px;
    font-size: 0.7rem;
    letter-spacing: 0.16em;
    color: var(--color-muted);

    .cap-hanzi {
      color: var(--color-burgundy);
      font-size: 0.8rem;
    }
  }
}

.hero-info {
  .service-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 12px;
  }

  .service-main-title {
    font-size: clamp(2rem, 4vw, 3.1rem);
    font-weight: 500;
    line-height: 1.1;
    color: var(--color-ink);
    margin: 0 0 24px;
  }

  .spec-strip {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
    border-top: 1px solid var(--color-border);
    border-bottom: 1px solid var(--color-border);
    margin-bottom: 24px;

    .spec-cell {
      padding: 16px 16px 16px 0;
      display: flex;
      flex-direction: column;
      gap: 4px;

      .spec-label {
        font-size: 0.72rem;
        letter-spacing: 0.1em;
        text-transform: uppercase;
        color: var(--color-muted);
      }

      .spec-val {
        font-size: 0.96rem;
        font-weight: 500;
        color: var(--color-ink);
      }

      .spec-price {
        font-size: 1.75rem;
        font-weight: 600;
        color: var(--color-burgundy);
        line-height: 1.1;
      }
    }
  }

  .service-desc-text {
    font-size: 0.94rem;
    line-height: 1.8;
    color: var(--color-ink-soft);
    margin: 0 0 28px;
    padding-left: 16px;
    border-left: 2px solid var(--color-amber);
  }

  .hero-actions-row {
    display: flex;
    gap: 12px;
    flex-wrap: wrap;
    margin-bottom: 20px;

    .btn-booking-cta,
    .btn-cart-cta {
      padding: 12px 24px;
      font-size: 0.88rem;
      font-weight: 500;
    }
  }

  .consultation-note {
    display: flex;
    align-items: center;
    gap: 9px;
    font-size: 0.82rem;
    color: var(--color-muted);
    margin: 0;

    .note-icon {
      color: var(--color-amber);
    }
  }
}

// Section Headings
.section-head {
  margin-bottom: 36px;

  .section-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 10px;

    &.dark {
      color: var(--color-amber);
    }
  }

  .section-title {
    font-size: clamp(1.8rem, 3.2vw, 2.55rem);
    font-weight: 500;
    color: var(--color-ink);
    margin: 0;
    line-height: 1.14;

    &.dark {
      color: var(--color-ivory-on-dark);
    }
  }
}

// 4 Commitments Ledger
.commitments-section {
  padding: clamp(56px, 7vw, 88px) 0;
  background-color: var(--color-paper-silk);
  border-bottom: 1px solid var(--color-border-light);

  .commitments-grid {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    border-top: 1px solid var(--color-border);
    border-left: 1px solid var(--color-border);

    @media (max-width: 1024px) {
      grid-template-columns: repeat(2, 1fr);
    }

    @media (max-width: 560px) {
      grid-template-columns: 1fr;
    }
  }

  .commitment-cell {
    padding: 30px 24px;
    background-color: var(--color-paper-light);
    border-right: 1px solid var(--color-border);
    border-bottom: 1px solid var(--color-border);

    .cell-hanzi {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 38px;
      height: 38px;
      border: 1px solid var(--color-burgundy);
      color: var(--color-burgundy);
      font-size: 1.1rem;
      margin-bottom: 18px;
    }

    .cell-title {
      font-size: 1.35rem;
      font-weight: 500;
      color: var(--color-ink);
      margin: 0 0 10px;
    }

    .cell-desc {
      font-size: 0.86rem;
      line-height: 1.68;
      color: var(--color-ink-soft);
      margin: 0;
    }
  }
}

// Darkroom Workflow
.workflow-dark-section {
  padding: clamp(56px, 7vw, 88px) 0;
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);

  .workflow-grid {
    display: grid;
    grid-template-columns: repeat(4, 1fr);
    gap: 28px;
    border-top: 1px solid rgba(244, 239, 229, 0.16);
    padding-top: 32px;

    @media (max-width: 960px) {
      grid-template-columns: repeat(2, 1fr);
    }

    @media (max-width: 560px) {
      grid-template-columns: 1fr;
    }
  }

  .workflow-step {
    .step-num {
      display: block;
      font-size: 2.3rem;
      font-weight: 500;
      color: var(--color-amber);
      line-height: 1;
      margin-bottom: 14px;
    }

    .step-title {
      font-size: 1.35rem;
      font-weight: 500;
      color: var(--color-ivory-on-dark);
      margin: 0 0 8px;
    }

    .step-desc {
      font-size: 0.86rem;
      line-height: 1.68;
      color: var(--color-muted-on-dark);
      margin: 0;
    }
  }
}

// Other Services
.other-services-section {
  padding: clamp(56px, 7vw, 88px) 0;
  background-color: var(--color-paper-silk);
  border-top: 1px solid var(--color-border-light);

  .other-head-row {
    display: flex;
    align-items: flex-end;
    justify-content: space-between;
    gap: 20px;
    flex-wrap: wrap;
    margin-bottom: 32px;

    .section-kicker {
      display: block;
      font-size: 0.72rem;
      letter-spacing: 0.18em;
      color: var(--color-burgundy);
      font-weight: 600;
      margin-bottom: 8px;
    }

    .section-title {
      font-size: clamp(1.7rem, 3vw, 2.35rem);
      font-weight: 500;
      margin: 0;
      color: var(--color-ink);
    }
  }

  .other-pagination-controls {
    display: flex;
    align-items: center;
    gap: 12px;

    .btn-nav-arrow {
      width: 36px;
      height: 36px;
      background-color: var(--color-paper-light);
      border: 1px solid var(--color-border);
      color: var(--color-ink);
      display: inline-flex;
      align-items: center;
      justify-content: center;
      cursor: pointer;
      transition: all 0.2s ease;

      &:hover:not(:disabled) {
        border-color: var(--color-burgundy);
        color: var(--color-burgundy);
      }

      &:disabled {
        opacity: 0.35;
        cursor: not-allowed;
      }
    }

    .pagination-indicator {
      font-size: 0.8rem;
      letter-spacing: 0.12em;
      color: var(--color-ink-soft);
    }
  }

  .other-services-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 24px;
    transition: opacity 0.25s ease;

    &.loading-dim {
      opacity: 0.55;
    }

    @media (max-width: 900px) {
      grid-template-columns: repeat(2, 1fr);
    }

    @media (max-width: 600px) {
      grid-template-columns: 1fr;
    }
  }

  .other-card {
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);
    cursor: pointer;
    transition: border-color 0.25s ease, transform 0.25s ease;

    .other-img-box {
      aspect-ratio: 16 / 10;
      overflow: hidden;
      border-bottom: 1px solid var(--color-border-light);

      .other-img {
        width: 100%;
        height: 100%;
        object-fit: cover;
        display: block;
      }
    }

    .other-card-body {
      padding: 18px 20px;

      .other-title {
        font-size: 1.35rem;
        font-weight: 500;
        color: var(--color-ink);
        margin: 0 0 12px;
        transition: color 0.2s ease;
      }

      .other-footer {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding-top: 12px;
        border-top: 1px solid var(--color-border-light);

        .other-price {
          font-size: 1.25rem;
          font-weight: 600;
          color: var(--color-burgundy);
        }

        .other-link {
          font-size: 0.78rem;
          color: var(--color-ink-soft);
          display: inline-flex;
          align-items: center;
          gap: 6px;
        }
      }
    }

    &:hover {
      border-color: var(--color-burgundy);
      transform: translateY(-2px);

      .other-img-box .other-img {
        transform: scale(1.04);
      }

      .other-title,
      .other-link {
        color: var(--color-burgundy);
      }
    }
  }
}

.service-error-state {
  min-height: 55vh;
  display: flex;
  align-items: center;
  justify-content: center;

  .error-box {
    max-width: 480px;
    padding: 44px 36px;
    text-align: center;
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);

    .error-icon {
      font-size: 2rem;
      color: var(--color-burgundy);
      margin-bottom: 14px;
    }

    .error-title {
      font-size: 1.55rem;
      margin: 0 0 8px;
    }

    .error-desc {
      color: var(--color-ink-soft);
      font-size: 0.9rem;
      margin: 0 0 24px;
    }
  }
}
</style>
