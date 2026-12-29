<template>
  <div class="about-page">
    <VintageLoading v-if="isLoading" text="Đang mở câu chuyện Hỷ Sự Studio..." />

    <div v-else-if="error || !aboutData" class="about-error-state studio-container">
      <div class="error-card">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải thông tin Giới thiệu</h2>
        <p class="error-desc">{{ error || 'Đã có lỗi xảy ra khi kết nối đến máy chủ.' }}</p>
        <div class="error-actions">
          <button type="button" class="btn-vintage act-pill" @click="fetchAboutData(1)">Thử lại</button>
          <router-link to="/trang-chu" class="btn-vintage-outline act-pill">Về trang chủ</router-link>
        </div>
      </div>
    </div>

    <main v-else class="about-main">
      <div class="studio-container page-shell">
        <!-- Section 1: Framed Editorial Heritage Hero -->
        <section class="about-hero-card">
          <img
            :src="aboutData.heroImageUrl || defaultHeroImg"
            alt="Hỷ Sự Studio"
            class="hero-img"
          />
          <div class="hero-scrim"></div>

          <div class="hero-foreground">
            <button type="button" class="share-glass-btn" @click="copyShareLink">
              <i class="fa-solid" :class="isCopied ? 'fa-check' : 'fa-share-nodes'"></i>
              <span>{{ isCopied ? 'Đã sao chép' : 'Chia sẻ' }}</span>
            </button>

            <div class="hero-copy">
              <span class="hero-script font-script">Câu chuyện của chúng tôi...</span>
              <h1 class="hero-title font-serif">
                {{ aboutData.heroTitle || 'Nơi Lưu Giữ Tình Yêu Bằng Sắc Màu Ký Ức' }}
              </h1>
              <p class="hero-subtitle">
                {{ aboutData.heroSubtitle || 'Hành trình đồng hành cùng hàng nghìn cặp đôi ghi lại khoảnh khắc tự nhiên, tinh tế và trọn vẹn nhất.' }}
              </p>

              <div class="hero-actions">
                <button type="button" class="pill-primary" @click="scrollToSection('brand-story')">
                  <span>Đọc câu chuyện</span>
                </button>
                <router-link to="/album" class="pill-glass">
                  <span>Xem bộ sưu tập Album</span>
                </router-link>
              </div>
            </div>
          </div>
        </section>

        <!-- Section 2: Compact Luminous Milestones Row -->
        <section class="milestones-grid">
          <div class="milestone-card">
            <div class="milestone-num font-serif">{{ aboutData.yearsExperience }}+</div>
            <div class="milestone-label">Năm đồng hành</div>
          </div>
          <div class="milestone-card">
            <div class="milestone-num font-serif">{{ formatNumber(aboutData.happyCouples) }}+</div>
            <div class="milestone-label">Cặp đôi tin chọn</div>
          </div>
          <div class="milestone-card">
            <div class="milestone-num font-serif">{{ aboutData.satisfactionRate || '99.8%' }}</div>
            <div class="milestone-label">Mức độ hài lòng</div>
          </div>
          <div class="milestone-card">
            <div class="milestone-num font-serif">100%</div>
            <div class="milestone-label">Màu ảnh tinh chỉnh thủ công</div>
          </div>
        </section>

        <!-- Section 3: Asymmetric Story Split -->
        <section id="brand-story" class="story-card">
          <figure class="story-visual">
            <img
              :src="aboutData.storyImageUrl || defaultStoryImg"
              alt="Câu chuyện thương hiệu Hỷ Sự"
              class="portrait-img"
              loading="lazy"
            />
          </figure>

          <div class="story-editorial">
            <span class="script-kicker">Khởi nguồn Hỷ Sự...</span>
            <h2 class="story-heading font-serif">
              {{ aboutData.storyTitle || 'Từ Tiệm Ảnh Nhỏ Đến Không Gian Nghệ Thuật Cưới' }}
            </h2>

            <div class="story-body" v-html="formattedStoryContent"></div>

            <div class="story-pillars">
              <div class="pillar-chip">
                <i class="fa-regular fa-heart"></i>
                <div>
                  <strong>Cảm xúc tự nhiên</strong>
                  <span>Không tạo dáng gượng gạo, giữ nguyên ánh nhìn chân thật.</span>
                </div>
              </div>
              <div class="pillar-chip">
                <i class="fa-solid fa-book-open"></i>
                <div>
                  <strong>In ấn mỹ thuật</strong>
                  <span>Photobook giấy nghệ thuật bền màu qua nhiều thế hệ.</span>
                </div>
              </div>
            </div>
          </div>
        </section>

        <!-- Section 4: Four Core Values -->
        <section class="values-section">
          <div class="section-head">
            <span class="script-kicker">Giá trị cốt lõi...</span>
            <h2 class="section-title font-serif">Bốn Điều Tạo Nên Hỷ Sự Studio</h2>
          </div>

          <div class="values-grid">
            <article class="value-card">
              <span class="value-icon"><i class="fa-regular fa-heart"></i></span>
              <h3 class="value-title font-serif">Chân thực trong cảm xúc</h3>
              <p class="value-desc">Trân trọng từng ánh nhìn dịu dàng và nụ cười rạng rỡ tự nhiên của dâu rể.</p>
            </article>

            <article class="value-card">
              <span class="value-icon"><i class="fa-solid fa-film"></i></span>
              <h3 class="value-title font-serif">Nước màu điện ảnh</h3>
              <p class="value-desc">Sắc màu ấm áp, ánh sáng mượt mà giữ nguyên chiều sâu nghệ thuật bền vững.</p>
            </article>

            <article class="value-card">
              <span class="value-icon"><i class="fa-solid fa-wand-magic-sparkles"></i></span>
              <h3 class="value-title font-serif">Trang phục tinh tuyển</h3>
              <p class="value-desc">Bộ sưu tập váy cưới, áo dài truyền thống và vest được chọn lọc tỉ mỉ.</p>
            </article>

            <article class="value-card">
              <span class="value-icon"><i class="fa-solid fa-award"></i></span>
              <h3 class="value-title font-serif">Kỷ vật truyền đời</h3>
              <p class="value-desc">Từng cuốn album được hoàn thiện thủ công để lưu giữ mãi cùng năm tháng.</p>
            </article>
          </div>
        </section>

        <!-- Section 5: Founder Quote -->
        <section v-if="aboutData.founderQuote" class="founder-card">
          <blockquote class="founder-quote font-serif">
            “{{ aboutData.founderQuote }}”
          </blockquote>
          <div class="founder-author">
            <strong class="font-serif">{{ aboutData.founderName || 'Nhiếp ảnh gia Trần Hỷ' }}</strong>
            <span>Người sáng lập Hỷ Sự Studio</span>
          </div>
        </section>

        <!-- Section 6: Clean Timeline -->
        <section v-if="aboutData.timelines && aboutData.timelines.length > 0" class="timeline-card">
          <div class="section-head">
            <span class="script-kicker">Chặng đường phát triển...</span>
            <h2 class="section-title font-serif">Những Dấu Mốc Đáng Nhớ</h2>
          </div>

          <ol class="timeline-list">
            <li
              v-for="(item, index) in aboutData.timelines"
              :key="item.timelineId || index"
              class="timeline-item"
            >
              <span class="timeline-year font-serif">{{ item.year }}</span>
              <div class="timeline-body">
                <h3 class="timeline-title font-serif">{{ item.title }}</h3>
                <p class="timeline-desc">{{ item.description }}</p>
              </div>
            </li>
          </ol>
        </section>

        <!-- Section 7: Visit Studio CTA -->
        <section class="visit-cta-card">
          <div class="visit-copy">
            <span class="script-kicker">Ghé thăm phòng ảnh...</span>
            <h2 class="visit-title font-serif">Cùng Kể Câu Chuyện Tình Của Hai Bạn</h2>
            <p class="visit-desc">
              123 Nguyễn Văn Cừ, Quận 5, TP. HCM · Mở cửa 08:30 – 21:00 tất cả các ngày trong tuần.
            </p>
          </div>

          <div class="visit-actions">
            <router-link to="/lien-he" class="btn-vintage act-pill">Đặt lịch tư vấn</router-link>
            <router-link to="/goi-cuoi" class="btn-vintage-outline act-pill">Xem các gói cưới</router-link>
          </div>
        </section>
      </div>
    </main>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import { useAbout } from '@/composables/useAbout'
import VintageLoading from '@/components/common/VintageLoading.vue'

const $q = useQuasar()
const { aboutData, isLoading, error, fetchAboutData } = useAbout()

const isCopied = ref(false)

const defaultHeroImg = 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=1600&q=80'
const defaultStoryImg = 'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80'

const formattedStoryContent = computed(() => {
  if (!aboutData.value?.storyContent) {
    return '<p>Hỷ Sự Studio ra đời từ niềm say mê với nghệ thuật nhiếp ảnh cưới lãng mạn và tự nhiên. Chúng tôi tin rằng tình yêu đích thực luôn mang vẻ đẹp dung dị và trường tồn cùng thời gian.</p>'
  }

  const raw = aboutData.value.storyContent
  if (!raw.includes('<p>')) {
    return raw
      .split('\n\n')
      .filter((p) => p.trim().length > 0)
      .map((p) => `<p>${p.trim()}</p>`)
      .join('')
  }
  return raw
})

function formatNumber(num?: number): string {
  if (!num) return '0'
  return new Intl.NumberFormat('vi-VN').format(num)
}

async function copyShareLink() {
  try {
    await navigator.clipboard.writeText(window.location.href)
    isCopied.value = true
    $q.notify({
      type: 'positive',
      message: 'Đã sao chép liên kết trang Giới thiệu.',
      position: 'top',
      timeout: 2000
    })
    setTimeout(() => {
      isCopied.value = false
    }, 2600)
  } catch {
    // ignore
  }
}

function scrollToSection(sectionId: string) {
  const el = document.getElementById(sectionId)
  if (el) {
    el.scrollIntoView({ behavior: 'smooth', block: 'start' })
  }
}

onMounted(async () => {
  window.scrollTo({ top: 0, behavior: 'instant' })
  await fetchAboutData(1)
})
</script>

<style lang="scss" scoped>
.about-page {
  min-height: 100vh;
  background: transparent;
  color: var(--color-ink);
}

.page-shell {
  padding-top: 14px;
  padding-bottom: 56px;
  display: flex;
  flex-direction: column;
  gap: 28px;
}

.act-pill {
  padding: 10px 24px;
  font-size: 0.87rem;
  cursor: pointer;
}

.about-error-state {
  min-height: 60vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 48px 20px;

  .error-card {
    max-width: 460px;
    width: 100%;
    padding: 36px 28px;
    background: rgba(255, 255, 255, 0.94);
    border: 1px solid var(--color-border-light);
    border-radius: 22px;
    box-shadow: var(--shadow-card);
    text-align: center;
  }

  .error-icon {
    font-size: 2rem;
    color: var(--color-burgundy);
    margin-bottom: 12px;
  }

  .error-title {
    margin: 0 0 8px;
    font-size: 1.6rem;
  }

  .error-desc {
    margin: 0 0 22px;
    color: var(--color-ink-soft);
    font-size: 0.9rem;
  }

  .error-actions {
    display: flex;
    justify-content: center;
    gap: 10px;
    flex-wrap: wrap;
  }
}

/* ==================== FRAMED HERO ==================== */
.about-hero-card {
  position: relative;
  min-height: clamp(420px, 58vh, 560px);
  border-radius: 26px;
  overflow: hidden;
  background-color: #1F181B;
  box-shadow: var(--shadow-card-hover);
  display: flex;
}

.hero-img {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  object-position: center 30%;
}

.hero-scrim {
  position: absolute;
  inset: 0;
  background:
    linear-gradient(90deg, rgba(26, 17, 21, 0.78) 0%, rgba(26, 17, 21, 0.34) 56%, rgba(26, 17, 21, 0.14) 100%),
    linear-gradient(to top, rgba(26, 17, 21, 0.68) 0%, rgba(26, 17, 21, 0.08) 60%);
}

.hero-foreground {
  position: relative;
  z-index: 2;
  width: 100%;
  padding: clamp(24px, 4vw, 48px);
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

.share-glass-btn {
  align-self: flex-end;
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 7px 14px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.16);
  backdrop-filter: blur(8px);
  border: 1px solid rgba(255, 255, 255, 0.28);
  color: #FFFFFF;
  font-size: 0.78rem;
  cursor: pointer;

  &:hover {
    background-color: rgba(255, 255, 255, 0.28);
  }
}

.hero-copy {
  max-width: 600px;
  margin-top: auto;
}

.hero-script {
  display: inline-block;
  font-size: clamp(1.3rem, 2vw, 1.65rem);
  color: #FAD3DC;
  margin-bottom: 6px;
}

.hero-title {
  margin: 0 0 12px;
  font-size: clamp(2rem, 4vw, 3.2rem);
  font-weight: 500;
  line-height: 1.1;
  color: #FFFFFF;
}

.hero-subtitle {
  margin: 0 0 24px;
  font-size: 0.94rem;
  line-height: 1.65;
  color: rgba(255, 250, 250, 0.88);
}

.hero-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.pill-primary {
  padding: 11px 24px;
  border-radius: 999px;
  border: none;
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  font-weight: 500;
  cursor: pointer;
  box-shadow: 0 8px 22px rgba(184, 41, 72, 0.35);

  &:hover {
    background-color: var(--color-burgundy-dark);
  }
}

.pill-glass {
  padding: 11px 22px;
  border-radius: 999px;
  background-color: rgba(255, 255, 255, 0.16);
  backdrop-filter: blur(8px);
  border: 1px solid rgba(255, 255, 255, 0.34);
  color: #FFFFFF;
  font-size: 0.86rem;
  font-weight: 500;
  text-decoration: none;

  &:hover {
    background-color: rgba(255, 255, 255, 0.28);
    color: #FFFFFF;
  }
}

/* ==================== MILESTONES ==================== */
.milestones-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 16px;

  @media (max-width: 900px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

.milestone-card {
  background: rgba(255, 255, 255, 0.92);
  backdrop-filter: blur(10px);
  border: 1px solid var(--color-border-light);
  border-radius: 20px;
  box-shadow: var(--shadow-card);
  padding: 22px 18px;
  text-align: center;
}

.milestone-num {
  font-size: clamp(2rem, 3.2vw, 2.7rem);
  font-weight: 600;
  color: var(--color-burgundy);
  line-height: 1.05;
  margin-bottom: 4px;
}

.milestone-label {
  font-size: 0.84rem;
  color: var(--color-ink-soft);
}

/* ==================== STORY SPLIT ==================== */
.story-card {
  display: grid;
  grid-template-columns: minmax(0, 0.9fr) minmax(0, 1.15fr);
  gap: clamp(24px, 4vw, 52px);
  align-items: center;
  background: rgba(255, 255, 255, 0.92);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 26px;
  box-shadow: var(--shadow-card);
  padding: clamp(24px, 4vw, 44px);

  @media (max-width: 900px) {
    grid-template-columns: 1fr;
  }
}

.story-visual {
  margin: 0;
  border-radius: 20px;
  overflow: hidden;
  box-shadow: var(--shadow-card);

  .portrait-img {
    width: 100%;
    aspect-ratio: 4 / 4.4;
    object-fit: cover;
    display: block;

    @media (max-width: 900px) {
      aspect-ratio: 16 / 10;
    }
  }
}

.story-heading {
  margin: 0 0 14px;
  font-size: clamp(1.75rem, 2.8vw, 2.45rem);
  font-weight: 500;
  line-height: 1.16;
}

.story-body {
  font-size: 0.93rem;
  line-height: 1.72;
  color: var(--color-ink-soft);
  margin-bottom: 22px;

  :deep(p) {
    margin: 0 0 12px;
  }
}

.story-pillars {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.pillar-chip {
  display: flex;
  align-items: flex-start;
  gap: 10px;
  padding: 14px;
  border-radius: 14px;
  background-color: var(--color-blush-soft);

  i {
    color: var(--color-burgundy);
    margin-top: 3px;
  }

  strong {
    display: block;
    font-size: 0.86rem;
    color: var(--color-ink);
    margin-bottom: 2px;
  }

  span {
    display: block;
    font-size: 0.79rem;
    color: var(--color-ink-soft);
    line-height: 1.45;
  }
}

/* ==================== VALUES ==================== */
.section-head {
  margin-bottom: 20px;
}

.section-title {
  margin: 0;
  font-size: clamp(1.75rem, 2.8vw, 2.35rem);
  font-weight: 500;
}

.values-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 16px;

  @media (max-width: 960px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 560px) {
    grid-template-columns: 1fr;
  }
}

.value-card {
  background: rgba(255, 255, 255, 0.92);
  border: 1px solid var(--color-border-light);
  border-radius: 20px;
  box-shadow: var(--shadow-card);
  padding: 22px;
}

.value-icon {
  width: 40px;
  height: 40px;
  border-radius: 12px;
  background-color: var(--color-blush-soft);
  color: var(--color-burgundy);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 12px;
}

.value-title {
  margin: 0 0 6px;
  font-size: 1.25rem;
  font-weight: 600;
}

.value-desc {
  margin: 0;
  font-size: 0.85rem;
  line-height: 1.58;
  color: var(--color-ink-soft);
}

/* ==================== FOUNDER QUOTE ==================== */
.founder-card {
  background: linear-gradient(135deg, #B82948 0%, #941E38 100%);
  color: #FFFFFF;
  border-radius: 26px;
  padding: clamp(32px, 4.5vw, 52px);
  text-align: center;
  box-shadow: 0 16px 38px rgba(184, 41, 72, 0.24);
}

.founder-quote {
  margin: 0 auto 18px;
  max-width: 34ch;
  font-size: clamp(1.45rem, 2.5vw, 2.05rem);
  font-style: italic;
  font-weight: 400;
  line-height: 1.38;
}

.founder-author {
  display: flex;
  flex-direction: column;
  gap: 2px;

  strong {
    font-size: 1.15rem;
  }

  span {
    font-size: 0.8rem;
    opacity: 0.82;
  }
}

/* ==================== TIMELINE ==================== */
.timeline-card {
  background: rgba(255, 255, 255, 0.92);
  border: 1px solid var(--color-border-light);
  border-radius: 26px;
  box-shadow: var(--shadow-card);
  padding: clamp(24px, 4vw, 42px);
}

.timeline-list {
  list-style: none;
  padding: 0;
  margin: 0;
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.timeline-item {
  display: grid;
  grid-template-columns: 92px 1fr;
  gap: 18px;
  padding-bottom: 18px;
  border-bottom: 1px solid var(--color-border-light);

  &:last-child {
    padding-bottom: 0;
    border-bottom: none;
  }

  @media (max-width: 560px) {
    grid-template-columns: 1fr;
    gap: 6px;
  }
}

.timeline-year {
  font-size: 1.55rem;
  font-weight: 600;
  color: var(--color-burgundy);
}

.timeline-title {
  margin: 0 0 4px;
  font-size: 1.25rem;
  font-weight: 600;
}

.timeline-desc {
  margin: 0;
  font-size: 0.88rem;
  line-height: 1.6;
  color: var(--color-ink-soft);
}

/* ==================== VISIT CTA ==================== */
.visit-cta-card {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px 32px;
  padding: clamp(26px, 3.6vw, 38px);
  background: rgba(255, 255, 255, 0.94);
  border: 1px solid var(--color-border-light);
  border-radius: 24px;
  box-shadow: var(--shadow-card);
  flex-wrap: wrap;
}

.visit-title {
  margin: 0 0 6px;
  font-size: clamp(1.55rem, 2.4vw, 2.05rem);
  font-weight: 500;
}

.visit-desc {
  margin: 0;
  font-size: 0.9rem;
  color: var(--color-ink-soft);
}

.visit-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}
</style>
