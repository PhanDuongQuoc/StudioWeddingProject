<template>
  <div class="package-detail-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở chi tiết gói cưới..." />

    <!-- 2. Error State -->
    <div v-else-if="error || !pkg" class="package-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không tìm thấy Gói Cưới</h2>
        <p class="error-desc">{{ error || 'Gói cưới bạn đang tìm kiếm không tồn tại hoặc đã ngừng áp dụng.' }}</p>
        <router-link to="/goi-cuoi" class="btn-vintage">
          <i class="fa-solid fa-arrow-left"></i>
          <span>Quay lại trang Gói cưới</span>
        </router-link>
      </div>
    </div>

    <!-- 3. Main Content -->
    <main v-else class="package-main-content">
      <!-- Breadcrumb Bar -->
      <section class="page-breadcrumb-bar">
        <div class="studio-container breadcrumb-inner">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <router-link to="/goi-cuoi">Gói cưới</router-link>
            <span class="sep">/</span>
            <span class="current-crumb">{{ pkg.name }}</span>
          </nav>

          <button type="button" @click="copyShareLink" class="share-link-btn" title="Sao chép liên kết">
            <i class="fa-solid" :class="isCopied ? 'fa-check' : 'fa-arrow-up-right-from-square'"></i>
            <span>{{ isCopied ? 'Đã sao chép liên kết' : 'Chia sẻ' }}</span>
          </button>
        </div>
      </section>

      <!-- Hero Editorial Split -->
      <section class="package-hero-section">
        <div class="studio-container">
          <div class="package-hero-grid">
            <!-- Left: Matted Gallery Poster -->
            <figure class="hero-poster">
              <div class="poster-image-box">
                <img
                  :src="pkg.imageUrl || defaultPkgImg"
                  :alt="pkg.name"
                  class="poster-img film-photo"
                />
                <span
                  v-if="pkg.countBooking >= 10 || pkg.slug.includes('cao-cap') || pkg.slug.includes('vip')"
                  class="popular-ribbon"
                >
                  ĐƯỢC CHỌN NHIỀU NHẤT
                </span>
                <span class="poster-seal font-chinese" aria-hidden="true">囍</span>
              </div>
              <figcaption class="poster-caption">
                <span>HỶ SỰ FULL WEDDING FOLIO</span>
                <span class="cap-hanzi font-chinese">套餐特選</span>
              </figcaption>
            </figure>

            <!-- Right: Package Specification & Booking Actions -->
            <div class="hero-info">
              <span class="package-kicker">GÓI CƯỚI TRỌN GÓI · 婚紗套系</span>
              <h1 class="package-main-title font-serif">{{ pkg.name }}</h1>

              <!-- Spec Hairline Strip -->
              <div class="spec-strip">
                <div class="spec-cell">
                  <span class="spec-label">Giá trọn gói ưu đãi</span>
                  <div class="price-group">
                    <span class="spec-price font-serif">{{ formatCurrency(pkg.price) }}</span>
                    <span
                      v-if="pkg.originalTotalPrice && pkg.originalTotalPrice > pkg.price"
                      class="original-price"
                    >
                      {{ formatCurrency(pkg.originalTotalPrice) }}
                    </span>
                  </div>
                </div>

                <div v-if="savingsPercent > 0" class="spec-cell">
                  <span class="spec-label">Ưu đãi combo</span>
                  <span class="spec-savings">Tiết kiệm {{ savingsPercent }}%</span>
                </div>

                <div class="spec-cell">
                  <span class="spec-label">Mức độ tin chọn</span>
                  <span class="spec-val">
                    {{ pkg.countBooking > 0 ? `${pkg.countBooking}+ cặp đôi` : 'Được tin chọn nhiều' }}
                  </span>
                </div>
              </div>

              <!-- Editorial Description -->
              <p class="package-desc-text">
                {{ pkg.description || 'Gói dịch vụ cưới trọn gói tại Hỷ Sự Studio mang đến giải pháp đồng bộ từ trang phục, trang điểm cô dâu, chụp ảnh nghệ thuật đến toàn bộ album photobook in ấn mỹ thuật lưu giữ trọn đời.' }}
              </p>

              <!-- Actions -->
              <div class="hero-actions-row">
                <q-btn
                  @click="bookPackageNow"
                  class="btn-vintage btn-booking-cta"
                  unelevated
                  no-caps
                >
                  <i class="fa-regular fa-calendar-check q-mr-sm"></i>
                  <span>Đặt Lịch Gói Này Ngay</span>
                </q-btn>

                <q-btn
                  @click="addPackageToCart"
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
                <span>Cam kết không phát sinh chi phí ẩn · Tặng kèm tư vấn concept và thử trang phục tại Studio.</span>
              </p>
            </div>
          </div>
        </div>
      </section>

      <!-- Included Services Breakdown -->
      <section class="included-services-section">
        <div class="studio-container">
          <div class="section-head">
            <span class="section-kicker">QUYỀN LỢI TRONG GÓI · 套餐權益</span>
            <h2 class="section-title font-serif">
              Bao Gồm {{ pkg.includedServices?.length || 0 }} Hạng Mục Dịch Vụ Đồng Bộ
            </h2>
          </div>

          <div v-if="pkg.includedServices && pkg.includedServices.length > 0" class="included-services-grid">
            <article
              v-for="(service, idx) in pkg.includedServices"
              :key="service.serviceId || idx"
              class="included-card"
            >
              <div class="service-img-wrapper">
                <img
                  :src="service.imageUrl || defaultServiceImg"
                  :alt="service.name"
                  class="service-thumb film-photo"
                  loading="lazy"
                />
                <span class="quantity-badge">×{{ service.quantity }}</span>
              </div>

              <div class="service-content">
                <div class="service-header-row">
                  <h3 class="service-title font-serif">{{ service.name }}</h3>
                  <span v-if="service.unitPrice" class="service-single-price font-serif">
                    {{ formatCurrency(service.unitPrice * service.quantity) }}
                  </span>
                </div>

                <p class="service-desc">
                  {{ service.description || 'Thực hiện bởi đội ngũ chuyên viên nhiều năm kinh nghiệm tại Hỷ Sự Studio.' }}
                </p>

                <div class="service-footer-row">
                  <span v-if="service.durationMinutes" class="service-duration">
                    <i class="fa-regular fa-clock"></i>
                    <span>{{ formatDuration(service.durationMinutes) }}</span>
                  </span>
                  <router-link :to="`/dich-vu/${service.slug}`" class="service-detail-link">
                    <span>Xem chi tiết</span>
                    <i class="fa-solid fa-arrow-right-long"></i>
                  </router-link>
                </div>
              </div>
            </article>
          </div>

          <div v-else class="empty-services-box">
            <p>Các dịch vụ chi tiết trong gói đang được cập nhật thêm.</p>
          </div>
        </div>
      </section>

      <!-- Darkroom 4-Step Workflow -->
      <section class="workflow-dark-section">
        <div class="studio-container">
          <div class="section-head dark">
            <span class="section-kicker dark">QUY TRÌNH TRẢI NGHIỆM · 服務流程</span>
            <h2 class="section-title dark font-serif">Bốn Bước Đồng Hành Cùng Đôi Bạn</h2>
          </div>

          <div class="workflow-grid">
            <div class="workflow-step">
              <span class="step-num font-serif">01</span>
              <h3 class="step-title font-serif">Tư Vấn &amp; Thử Đồ</h3>
              <p class="step-desc">Định hình concept riêng, chọn bối cảnh chụp và thử váy cưới / âu phục tại studio.</p>
            </div>
            <div class="workflow-step">
              <span class="step-num font-serif">02</span>
              <h3 class="step-title font-serif">Ngày Chụp Nghệ Thuật</h3>
              <p class="step-desc">Ekip nhiếp ảnh và stylist theo sát chăm chút ánh sáng, dẫn dắt cảm xúc tự nhiên.</p>
            </div>
            <div class="workflow-step">
              <span class="step-num font-serif">03</span>
              <h3 class="step-title font-serif">Duyệt &amp; Hậu Kỳ Film</h3>
              <p class="step-desc">Hai bạn tự chọn khung hình yêu thích để chuyên viên tráng màu film 90s thủ công.</p>
            </div>
            <div class="workflow-step">
              <span class="step-num font-serif">04</span>
              <h3 class="step-title font-serif">Bàn Giao Ấn Phẩm</h3>
              <p class="step-desc">Đóng gói trang trọng album photobook, ảnh cổng ép gỗ và bàn giao 100% file gốc.</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Verified Customer Reviews -->
      <ItemReviewsSection
        :package-id="pkg.packageId"
        heading="Đánh Giá Từ Cặp Đôi Đã Chọn Gói Này"
      />

      <!-- Other Packages -->
      <section v-if="pkg.otherPackages && pkg.otherPackages.length > 0" class="other-packages-section">
        <div class="studio-container">
          <div class="other-head-row">
            <div>
              <span class="section-kicker">GỢI Ý THÊM · 其他套餐</span>
              <h2 class="section-title font-serif">Các Gói Cưới Khác</h2>
            </div>

            <div v-if="totalOtherPages > 1" class="other-pagination-controls">
              <button
                type="button"
                @click="changeOtherPage(pkg.otherPage - 1)"
                :disabled="pkg.otherPage <= 1 || isOtherLoading"
                class="btn-nav-arrow"
                title="Trang trước"
              >
                <i class="fa-solid fa-chevron-left"></i>
              </button>
              <span class="pagination-indicator">
                {{ String(pkg.otherPage).padStart(2, '0') }} / {{ String(totalOtherPages).padStart(2, '0') }}
              </span>
              <button
                type="button"
                @click="changeOtherPage(pkg.otherPage + 1)"
                :disabled="pkg.otherPage >= totalOtherPages || isOtherLoading"
                class="btn-nav-arrow"
                title="Trang sau"
              >
                <i class="fa-solid fa-chevron-right"></i>
              </button>
            </div>
          </div>

          <div class="other-packages-grid" :class="{ 'loading-dim': isOtherLoading }">
            <article
              v-for="other in pkg.otherPackages"
              :key="other.packageId"
              class="other-card"
              @click="navigateToPackage(other.slug)"
            >
              <div class="other-img-box">
                <img
                  :src="other.imageUrl || defaultPkgImg"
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
import packageService from '@/services/packageService'
import type { PackageDetailResponse } from '@/types/package'

const route = useRoute()
const router = useRouter()
const $q = useQuasar()
const cartStore = useBookingCartStore()

const pkg = ref<PackageDetailResponse | null>(null)
const isLoading = ref(true)
const isOtherLoading = ref(false)
const error = ref('')
const isCopied = ref(false)

const defaultPkgImg = 'https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=1200&auto=format&fit=crop'
const defaultServiceImg = 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=800&auto=format&fit=crop'

const savingsPercent = computed(() => {
  if (!pkg.value || !pkg.value.originalTotalPrice || pkg.value.originalTotalPrice <= pkg.value.price) return 0
  const diff = pkg.value.originalTotalPrice - pkg.value.price
  return Math.round((diff / pkg.value.originalTotalPrice) * 100)
})

const totalOtherPages = computed(() => {
  if (!pkg.value || !pkg.value.otherPageSize) return 1
  return Math.ceil(pkg.value.otherTotal / pkg.value.otherPageSize) || 1
})

const formatCurrency = (val: number | undefined | null) => {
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

const fetchPackage = async (slug: string, page = 1) => {
  isLoading.value = true
  error.value = ''
  try {
    const res = await packageService.getPackageDetail(slug, page, 3)
    if (res.success) {
      pkg.value = res
    } else {
      error.value = res.message || 'Không tìm thấy gói cưới này.'
    }
  } catch (err: unknown) {
    const errObj = err as { response?: { data?: { message?: string } }; message?: string }
    error.value = errObj.response?.data?.message || errObj.message || 'Lỗi khi tải thông tin gói cưới.'
  } finally {
    isLoading.value = false
  }
}

const changeOtherPage = async (page: number) => {
  if (!pkg.value || isOtherLoading.value) return
  if (page < 1 || page > totalOtherPages.value) return

  isOtherLoading.value = true
  try {
    const res = await packageService.getPackageDetail(pkg.value.slug, page, 3)
    if (res.success) {
      pkg.value.otherPackages = res.otherPackages
      pkg.value.otherPage = res.otherPage
      pkg.value.otherTotal = res.otherTotal
    }
  } catch (err) {
    console.error('Lỗi khi tải gói cưới khác:', err)
  } finally {
    isOtherLoading.value = false
  }
}

const navigateToPackage = async (targetSlug: string) => {
  await router.push(`/goi-cuoi/${targetSlug}`)
}

const copyShareLink = async () => {
  try {
    await navigator.clipboard.writeText(window.location.href)
    isCopied.value = true
    $q.notify({
      type: 'positive',
      message: 'Đã sao chép liên kết gói cưới vào bộ nhớ tạm!',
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

const addPackageToCart = () => {
  if (!pkg.value) return
  cartStore.addPackage({
    packageId: pkg.value.packageId,
    name: pkg.value.name,
    slug: pkg.value.slug,
    price: pkg.value.price,
    imageUrl: pkg.value.imageUrl
  })
  $q.notify({
    type: 'positive',
    message: `Đã thêm "${pkg.value.name}" vào giỏ đặt lịch!`,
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

const bookPackageNow = async () => {
  if (!pkg.value) return
  cartStore.addPackage({
    packageId: pkg.value.packageId,
    name: pkg.value.name,
    slug: pkg.value.slug,
    price: pkg.value.price,
    imageUrl: pkg.value.imageUrl
  })
  await router.push('/dat-lich')
}

onMounted(() => {
  const slug = route.params.slug as string
  if (slug) {
    void fetchPackage(slug)
  }
})

watch(
  () => route.params.slug,
  (newSlug) => {
    if (newSlug && typeof newSlug === 'string') {
      window.scrollTo({ top: 0, behavior: 'smooth' })
      void fetchPackage(newSlug)
    }
  }
)
</script>

<style scoped lang="scss">
.package-detail-page {
  min-height: 80vh;
  background-color: var(--color-paper);
  color: var(--color-ink);
}

.page-breadcrumb-bar {
  background-color: var(--color-paper-light);
  border-bottom: 1px solid var(--color-border-light);
  padding: 13px 0;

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
.package-hero-section {
  padding: clamp(36px, 5vw, 68px) 0;
  border-bottom: 1px solid var(--color-border-light);

  .package-hero-grid {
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
  padding: 14px;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);

  .poster-image-box {
    position: relative;
    width: 100%;
    aspect-ratio: 4 / 3.4;
    overflow: hidden;
    background-color: var(--color-paper-dark);

    .poster-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .popular-ribbon {
      position: absolute;
      top: 14px;
      left: 14px;
      padding: 5px 12px;
      background-color: rgba(17, 34, 32, 0.88);
      border: 1px solid rgba(201, 138, 58, 0.65);
      color: var(--color-amber);
      font-size: 0.66rem;
      letter-spacing: 0.16em;
      font-weight: 600;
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
  .package-kicker {
    display: block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 12px;
  }

  .package-main-title {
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

      .price-group {
        display: flex;
        align-items: baseline;
        gap: 10px;
        flex-wrap: wrap;
      }

      .spec-price {
        font-size: 1.8rem;
        font-weight: 600;
        color: var(--color-burgundy);
        line-height: 1.1;
      }

      .original-price {
        font-size: 0.86rem;
        color: var(--color-muted);
        text-decoration: line-through;
      }

      .spec-savings {
        display: inline-block;
        width: fit-content;
        padding: 2px 9px;
        background-color: rgba(201, 138, 58, 0.14);
        border: 1px solid rgba(201, 138, 58, 0.5);
        color: #8C5B1A;
        font-size: 0.82rem;
        font-weight: 600;
      }

      .spec-val {
        font-size: 0.94rem;
        font-weight: 500;
        color: var(--color-ink);
      }
    }
  }

  .package-desc-text {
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

// Included Services Grid
.included-services-section {
  padding: clamp(56px, 7vw, 88px) 0;
  background-color: var(--color-paper-silk);
  border-bottom: 1px solid var(--color-border-light);

  .included-services-grid {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    gap: 24px;

    @media (max-width: 820px) {
      grid-template-columns: 1fr;
    }
  }

  .included-card {
    display: grid;
    grid-template-columns: 170px minmax(0, 1fr);
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);
    transition: border-color 0.25s ease;

    @media (max-width: 540px) {
      grid-template-columns: 1fr;
    }

    &:hover {
      border-color: var(--color-burgundy);

      .service-thumb {
        transform: scale(1.04);
      }
    }

    .service-img-wrapper {
      position: relative;
      overflow: hidden;
      background-color: var(--color-paper-dark);
      min-height: 165px;

      .service-thumb {
        width: 100%;
        height: 100%;
        object-fit: cover;
        display: block;
      }

      .quantity-badge {
        position: absolute;
        top: 10px;
        left: 10px;
        padding: 2px 8px;
        background-color: var(--color-burgundy);
        color: var(--color-ivory-on-dark);
        font-size: 0.74rem;
        font-weight: 600;
      }
    }

    .service-content {
      padding: 20px 22px;
      display: flex;
      flex-direction: column;
      gap: 10px;

      .service-header-row {
        display: flex;
        align-items: baseline;
        justify-content: space-between;
        gap: 12px;
        flex-wrap: wrap;

        .service-title {
          font-size: 1.35rem;
          font-weight: 500;
          color: var(--color-ink);
          margin: 0;
        }

        .service-single-price {
          font-size: 1.15rem;
          font-weight: 600;
          color: var(--color-burgundy);
        }
      }

      .service-desc {
        font-size: 0.85rem;
        line-height: 1.65;
        color: var(--color-ink-soft);
        margin: 0;
        flex-grow: 1;
      }

      .service-footer-row {
        display: flex;
        align-items: center;
        justify-content: space-between;
        gap: 12px;
        padding-top: 12px;
        border-top: 1px solid var(--color-border-light);
        font-size: 0.78rem;

        .service-duration {
          display: inline-flex;
          align-items: center;
          gap: 6px;
          color: var(--color-muted);
        }

        .service-detail-link {
          display: inline-flex;
          align-items: center;
          gap: 6px;
          color: var(--color-burgundy);
          font-weight: 500;
          margin-left: auto;

          &:hover {
            text-decoration: underline;
          }
        }
      }
    }
  }

  .empty-services-box {
    padding: 40px;
    text-align: center;
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);
    color: var(--color-muted);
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

// Other Packages
.other-packages-section {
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

  .other-packages-grid {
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

.package-error-state {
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
