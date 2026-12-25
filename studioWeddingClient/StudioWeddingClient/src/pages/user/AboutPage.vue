<template>
  <div class="about-page">
    <!-- 1. Loading State -->
    <VintageLoading v-if="isLoading" text="Đang mở cuốn biên niên sử Hỷ Sự Studio..." />

    <!-- 2. Error State -->
    <div v-else-if="error || !aboutData" class="about-error-state studio-container">
      <div class="error-box">
        <i class="fa-solid fa-circle-exclamation error-icon"></i>
        <h2 class="error-title font-serif">Không thể tải thông tin Giới thiệu</h2>
        <p class="error-desc">{{ error || 'Đã có lỗi xảy ra trong quá trình kết nối đến máy chủ.' }}</p>
        <div class="error-actions">
          <button type="button" @click="fetchAboutData(1)" class="btn-vintage">
            <i class="fa-solid fa-rotate-right"></i>
            <span>Thử lại</span>
          </button>
          <router-link to="/trang-chu" class="btn-vintage-outline">
            <i class="fa-solid fa-arrow-left"></i>
            <span>Về trang chủ</span>
          </router-link>
        </div>
      </div>
    </div>

    <!-- 3. Main Content -->
    <main v-else class="about-main-content">
      <!-- Top Editorial Breadcrumb Bar -->
      <section class="about-breadcrumb-bar">
        <div class="studio-container breadcrumb-inner">
          <nav class="breadcrumb-trail" aria-label="Breadcrumb">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <span class="sep">/</span>
            <span class="current-crumb">Giới thiệu</span>
          </nav>

          <button type="button" @click="copyShareLink" class="share-link-btn" title="Sao chép liên kết">
            <i class="fa-solid" :class="isCopied ? 'fa-check' : 'fa-arrow-up-right-from-square'"></i>
            <span>{{ isCopied ? 'Đã sao chép liên kết' : 'Chia sẻ' }}</span>
          </button>
        </div>
      </section>

      <!-- Section 1: Cinema Letterbox Heritage Hero -->
      <section class="about-hero">
        <div class="hero-media">
          <img
            :src="aboutData.heroImageUrl || defaultHeroImg"
            alt="Hỷ Sự Wedding Studio Heritage"
            class="hero-img film-photo"
          />
          <div class="hero-scrim"></div>
        </div>

        <div class="studio-container hero-foreground">
          <div class="hero-meta-top">
            <span class="hero-colophon">HỶ SỰ ARCHIVE · SÀI GÒN 1998 — 2026</span>
            <span class="hero-hanzi font-chinese">喜事 · 百年好合</span>
          </div>

          <div class="hero-copy">
            <p class="hero-kicker">PHÒNG ẢNH CƯỚI ĐIỆN ẢNH THẬP NIÊN 90</p>
            <h1 class="hero-title font-serif">
              {{ aboutData.heroTitle || 'Nơi Lưu Giữ Tình Yêu Bằng Nước Màu Ký Ức' }}
            </h1>
            <p class="hero-subtitle">
              {{ aboutData.heroSubtitle || 'Hành trình gần ba thập kỷ gìn giữ nghệ thuật ảnh cưới mang đậm sắc phim hoài niệm Sài Gòn và điện ảnh lãng mạn Hong Kong.' }}
            </p>

            <div class="hero-actions">
              <button type="button" @click="scrollToSection('brand-story')" class="btn-hero-primary">
                <span>Đọc câu chuyện thương hiệu</span>
                <i class="fa-solid fa-arrow-down-long"></i>
              </button>
              <router-link to="/album" class="btn-hero-ghost">
                <span>Xem kho lưu trữ Album</span>
              </router-link>
            </div>
          </div>
        </div>
      </section>

      <!-- Section 2: Hairline Typographic Milestones -->
      <section class="milestones-band">
        <div class="studio-container">
          <div v-reveal="'stagger'" class="milestones-grid">
            <div class="milestone-cell">
              <span class="milestone-index">01</span>
              <div class="milestone-num font-serif">{{ aboutData.yearsExperience }}+</div>
              <div class="milestone-label">Năm Di Sản Nghệ Thuật</div>
              <p class="milestone-desc">Bền bỉ bảo tồn sắc màu phim cưới Sài Gòn – Hong Kong thập niên 90.</p>
            </div>

            <div class="milestone-cell">
              <span class="milestone-index">02</span>
              <div class="milestone-num font-serif">{{ formatNumber(aboutData.happyCouples) }}+</div>
              <div class="milestone-label">Cặp Đôi Đồng Hành</div>
              <p class="milestone-desc">Được nhiều thế hệ dâu rể tin chọn gửi gắm ngày trọng đại.</p>
            </div>

            <div class="milestone-cell">
              <span class="milestone-index">03</span>
              <div class="milestone-num font-serif">{{ aboutData.satisfactionRate || '99.8%' }}</div>
              <div class="milestone-label">Mức Độ Hài Lòng</div>
              <p class="milestone-desc">Đánh giá cao về chất ảnh hoài niệm, sự tinh tế và thái độ tận tâm.</p>
            </div>

            <div class="milestone-cell">
              <span class="milestone-index">04</span>
              <div class="milestone-num font-serif">100%</div>
              <div class="milestone-label">Màu Phim Thủ Công</div>
              <p class="milestone-desc">Cân chỉnh quang học và in ấn mỹ thuật giữ nguyên xúc cảm tự nhiên.</p>
            </div>
          </div>
        </div>
      </section>

      <!-- Section 3: Asymmetric Editorial Brand Story -->
      <section id="brand-story" class="brand-story-section">
        <div class="studio-container">
          <div class="story-layout">
            <!-- Left: Gallery-Matted Portrait -->
            <div class="story-visual">
              <figure class="matted-portrait">
                <div class="portrait-frame">
                  <img
                    :src="aboutData.storyImageUrl || defaultStoryImg"
                    alt="Câu chuyện thương hiệu Hỷ Sự"
                    class="portrait-img film-photo"
                    loading="lazy"
                  />
                  <span class="chop-seal font-chinese" aria-hidden="true">囍</span>
                </div>
                <figcaption class="portrait-caption">
                  <span class="cap-meta">SÀI GÒN · 1998</span>
                  <span class="cap-quote font-serif">“Từng khuôn hình tráng bạc — một đời chung đôi.”</span>
                </figcaption>
              </figure>
            </div>

            <!-- Right: Narrative Prose -->
            <div class="story-editorial">
              <div class="editorial-kicker">
                <span class="kicker-text">CÂU CHUYỆN THƯƠNG HIỆU</span>
                <span class="kicker-rule"></span>
                <span class="kicker-hanzi font-chinese">喜事源流</span>
              </div>

              <h2 class="story-heading font-serif">
                {{ aboutData.storyTitle || 'Từ Tiệm Ảnh Nhỏ Góc Phố Đến Di Sản Nghệ Thuật Cưới 90s' }}
              </h2>

              <div class="story-body" v-html="formattedStoryContent"></div>

              <div class="story-pillars">
                <div class="pillar-item">
                  <h3 class="pillar-title font-serif">Tôn Trọng Cảm Xúc Tự Nhiên</h3>
                  <p class="pillar-text">
                    Không tạo dáng công nghiệp rập khuôn — chúng tôi chờ đợi ánh nhìn e ấp và nhịp thở thật nhất của hai người.
                  </p>
                </div>
                <div class="pillar-item">
                  <h3 class="pillar-title font-serif">Chế Bản In Ấn Mỹ Thuật</h3>
                  <p class="pillar-text">
                    Mỗi cuốn photobook được in trên giấy mỹ thuật nhập khẩu, bền màu qua nhiều thế hệ như một kỷ vật gia đình.
                  </p>
                </div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- Section 4: Four Core Principles (Editorial Ledger) -->
      <section class="philosophy-section">
        <div class="studio-container">
          <div class="section-head">
            <span class="section-kicker">TRIẾT LÝ NGHỆ THUẬT · 四大堅持</span>
            <h2 class="section-title font-serif">Bốn Giá Trị Tạo Nên Di Sản Hỷ Sự</h2>
            <p class="section-lead">
              Từng thước ảnh cưới trao tay là kết tinh của đam mê phòng tối, sự tỉ mỉ thủ công và lòng trân trọng dành cho tình yêu đôi lứa.
            </p>
          </div>

          <div class="philosophy-ledger">
            <article class="ledger-card">
              <div class="ledger-top">
                <span class="ledger-num font-serif">01</span>
                <span class="ledger-hanzi font-chinese">真</span>
              </div>
              <h3 class="ledger-title font-serif">Chân Thực Trong Từng Cảm Xúc</h3>
              <p class="ledger-desc">
                Chúng tôi không đi tìm sự hoàn hảo lạnh lẽo, mà trân trọng ánh nhìn dịu dàng, cái nắm tay siết nhẹ và nụ cười rạng rỡ tự nhiên của dâu rể.
              </p>
            </article>

            <article class="ledger-card">
              <div class="ledger-top">
                <span class="ledger-num font-serif">02</span>
                <span class="ledger-hanzi font-chinese">影</span>
              </div>
              <h3 class="ledger-title font-serif">Nước Màu Điện Ảnh Hong Kong</h3>
              <p class="ledger-desc">
                Gam màu ấm áp hoài niệm, chiều sâu ánh sáng mượt mà cùng lớp hạt phim 35mm lấy cảm hứng từ điện ảnh kinh điển thập niên 90.
              </p>
            </article>

            <article class="ledger-card">
              <div class="ledger-top">
                <span class="ledger-num font-serif">03</span>
                <span class="ledger-hanzi font-chinese">藝</span>
              </div>
              <h3 class="ledger-title font-serif">Y Phục & Tạo Hình Độc Bản</h3>
              <p class="ledger-desc">
                Bộ sưu tập áo dài truyền thống, khỏa thêu tay, sườn xám cổ điển, comple và váy ren vintage được tuyển chọn đúng tỷ lệ mỹ thuật xưa.
              </p>
            </article>

            <article class="ledger-card">
              <div class="ledger-top">
                <span class="ledger-num font-serif">04</span>
                <span class="ledger-hanzi font-chinese">傳</span>
              </div>
              <h3 class="ledger-title font-serif">Kỷ Vật Truyền Đời Lưu Giữ</h3>
              <p class="ledger-desc">
                Từ bìa bọc vải lanh, nhung đỏ đến giấy mỹ thuật chống ẩm, mỗi cuốn album tại Hỷ Sự là một bảo vật gia đình sống mãi cùng năm tháng.
              </p>
            </article>
          </div>
        </div>
      </section>

      <!-- Section 5: Founder Darkroom Statement -->
      <section v-if="aboutData.founderQuote" class="founder-interlude">
        <div class="studio-container founder-inner">
          <div class="quote-mark font-serif" aria-hidden="true">“</div>
          <blockquote class="founder-quote font-serif">
            {{ aboutData.founderQuote }}
          </blockquote>
          <div class="founder-signoff">
            <div class="founder-meta">
              <div class="founder-name font-serif">{{ aboutData.founderName || 'Nhiếp ảnh gia Trần Hỷ' }}</div>
              <div class="founder-role">Người Sáng Lập & Giám Đốc Nghệ Thuật · Hỷ Sự Studio</div>
            </div>
            <div class="vermilion-chop font-chinese" aria-hidden="true">
              <span>喜事</span>
              <span>之印</span>
            </div>
          </div>
        </div>
      </section>

      <!-- Section 6: Chronological Archive Timeline -->
      <section v-if="aboutData.timelines && aboutData.timelines.length > 0" class="timeline-section">
        <div class="studio-container">
          <div class="section-head">
            <span class="section-kicker">BIÊN NIÊN SỬ · 歲月留痕</span>
            <h2 class="section-title font-serif">Hành Trình Gìn Giữ & Sáng Tạo</h2>
            <p class="section-lead">
              Mỗi cột mốc là một chương ký ức cùng sự kiên định với nghệ thuật nhiếp ảnh cưới truyền thống.
            </p>
          </div>

          <ol class="archive-timeline">
            <li
              v-for="(item, index) in aboutData.timelines"
              :key="item.timelineId || index"
              class="timeline-row"
            >
              <div class="timeline-year-col">
                <span class="timeline-year font-serif">{{ item.year }}</span>
                <span class="timeline-dot" aria-hidden="true"></span>
              </div>
              <div class="timeline-body-col">
                <h3 class="timeline-title font-serif">{{ item.title }}</h3>
                <p class="timeline-desc">{{ item.description }}</p>
              </div>
            </li>
          </ol>
        </div>
      </section>

      <!-- Section 7: Atelier Visit & Consultation CTA -->
      <section class="atelier-visit-section">
        <div class="studio-container">
          <div class="atelier-split">
            <div class="atelier-info">
              <span class="section-kicker">PHÒNG ẢNH SÀI GÒN</span>
              <h2 class="atelier-title font-serif">Ghé Thăm Không Gian Cưới Cổ Điển</h2>
              <p class="atelier-desc">
                Mời hai bạn ghé qua tiệm ảnh nhỏ góc phố Nguyễn Văn Cừ để thưởng trà ấm, xem trực tiếp các ấn bản album giấy mỹ thuật và thử những mẫu áo dài, váy cưới vintage tinh tuyển.
              </p>

              <dl class="atelier-details">
                <div class="detail-row">
                  <dt>Địa chỉ</dt>
                  <dd>123 Nguyễn Văn Cừ, Phường 2, Quận 5, TP. Hồ Chí Minh</dd>
                </div>
                <div class="detail-row">
                  <dt>Hotline</dt>
                  <dd>+84 912 345 678 (Tư vấn trực tiếp 08:30 — 21:00)</dd>
                </div>
                <div class="detail-row">
                  <dt>Giờ mở cửa</dt>
                  <dd>08:30 — 21:00 · Tất cả các ngày trong tuần</dd>
                </div>
              </dl>
            </div>

            <div class="atelier-card">
              <div class="atelier-seal font-chinese" aria-hidden="true">囍</div>
              <h3 class="card-heading font-serif">Cùng Kể Câu Chuyện Tình Của Bạn</h3>
              <p class="card-copy">
                Đặt lịch hẹn riêng để đội ngũ nghệ sĩ hình ảnh tư vấn concept, trang phục và lịch trình chụp trọn vẹn nhất.
              </p>
              <div class="card-actions">
                <router-link to="/lien-he" class="btn-vintage">
                  <span>Đặt lịch tư vấn & thử váy</span>
                </router-link>
                <router-link to="/goi-cuoi" class="btn-vintage-outline">
                  <span>Xem các gói cưới</span>
                </router-link>
              </div>
            </div>
          </div>
        </div>
      </section>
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
    return `<p class="story-p"><span class="drop-cap font-serif">H</span>ỷ Sự Studio ra đời từ niềm say mê sâu sắc với vẻ đẹp kinh điển của nghệ thuật nhiếp ảnh cưới phong cách Hong Kong và Sài Gòn thập niên 90. Trải qua gần ba thập kỷ bền bỉ gìn giữ từng giá trị truyền thống, chúng tôi tin rằng tình yêu đích thực luôn mang một vẻ đẹp dung dị, tự nhiên và trường tồn cùng thời gian.</p><p class="story-p">Chúng tôi không chỉ chụp ảnh, mà cùng bạn chắt chiu từng khoảnh khắc son rỗi, viết nên khúc tình ca bằng những gam màu phim hoài niệm độc bản.</p>`
  }

  const raw = aboutData.value.storyContent
  if (!raw.includes('<p>')) {
    const paragraphs = raw.split('\n\n').filter(p => p.trim().length > 0)
    return paragraphs.map((p, idx) => {
      const cleanP = p.trim()
      if (idx === 0 && cleanP.length > 1) {
        const firstLetter = cleanP.charAt(0)
        const rest = cleanP.slice(1)
        return `<p class="story-p"><span class="drop-cap font-serif">${firstLetter}</span>${rest}</p>`
      }
      return `<p class="story-p">${cleanP}</p>`
    }).join('')
  }

  return raw
})

function formatNumber(num?: number): string {
  if (!num) return '0'
  return new Intl.NumberFormat('vi-VN').format(num)
}

async function copyShareLink() {
  try {
    const url = window.location.href
    await navigator.clipboard.writeText(url)
    isCopied.value = true
    $q.notify({
      type: 'positive',
      message: 'Đã sao chép liên kết trang Giới thiệu!',
      position: 'top',
      timeout: 2000
    })
    setTimeout(() => {
      isCopied.value = false
    }, 3000)
  } catch (err) {
    console.error('Không thể sao chép link:', err)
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
  background-color: var(--color-paper);
  color: var(--color-ink);
}

// Error State
.about-error-state {
  padding: 96px 0;
  display: flex;
  justify-content: center;

  .error-box {
    max-width: 520px;
    width: 100%;
    text-align: center;
    padding: 48px 36px;
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);

    .error-icon {
      font-size: 2rem;
      color: var(--color-burgundy);
      margin-bottom: 16px;
    }

    .error-title {
      font-size: 1.7rem;
      margin: 0 0 10px;
      color: var(--color-ink);
    }

    .error-desc {
      font-size: 0.92rem;
      color: var(--color-ink-soft);
      margin: 0 0 28px;
    }

    .error-actions {
      display: flex;
      justify-content: center;
      gap: 12px;
      flex-wrap: wrap;
    }
  }
}

// Breadcrumb Bar
.about-breadcrumb-bar {
  background-color: var(--color-paper-light);
  border-bottom: 1px solid var(--color-border-light);
  padding: 13px 0;

  .breadcrumb-inner {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 12px;
    flex-wrap: wrap;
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
    transition: color 0.2s ease, border-color 0.2s ease, background-color 0.2s ease;

    &:hover {
      color: var(--color-burgundy);
      border-color: var(--color-burgundy);
      background-color: var(--color-paper);
    }
  }
}

// Section 1: Cinema Letterbox Hero
.about-hero {
  position: relative;
  min-height: clamp(500px, 68vh, 680px);
  background-color: var(--color-film-dark);
  display: flex;
  overflow: hidden;

  .hero-media {
    position: absolute;
    inset: 0;
    z-index: 1;

    .hero-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      object-position: center 35%;
    }

    .hero-scrim {
      position: absolute;
      inset: 0;
      background:
        linear-gradient(90deg, rgba(17, 34, 32, 0.9) 0%, rgba(17, 34, 32, 0.62) 55%, rgba(17, 34, 32, 0.28) 100%),
        linear-gradient(180deg, rgba(17, 34, 32, 0.45) 0%, transparent 35%, rgba(17, 34, 32, 0.82) 100%);
    }
  }

  .hero-foreground {
    position: relative;
    z-index: 2;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    padding-top: 32px;
    padding-bottom: clamp(44px, 7vh, 72px);
    min-height: inherit;
  }

  .hero-meta-top {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 16px;
    padding-bottom: 16px;
    border-bottom: 1px solid rgba(244, 239, 229, 0.16);
    flex-wrap: wrap;

    .hero-colophon {
      font-size: 0.72rem;
      letter-spacing: 0.18em;
      color: rgba(244, 239, 229, 0.74);
      font-weight: 500;
    }

    .hero-hanzi {
      font-size: 0.88rem;
      letter-spacing: 0.22em;
      color: var(--color-amber);
    }
  }

  .hero-copy {
    max-width: 680px;
    margin-top: auto;
    padding-top: 48px;

    .hero-kicker {
      font-size: 0.74rem;
      letter-spacing: 0.2em;
      color: var(--color-amber);
      margin: 0 0 14px;
      font-weight: 500;
    }

    .hero-title {
      font-size: clamp(2.2rem, 5vw, 3.7rem);
      font-weight: 500;
      line-height: 1.08;
      color: var(--color-ivory-on-dark);
      margin: 0 0 18px;
      letter-spacing: -0.015em;
    }

    .hero-subtitle {
      font-size: clamp(0.95rem, 1.4vw, 1.05rem);
      line-height: 1.75;
      color: rgba(244, 239, 229, 0.84);
      margin: 0 0 32px;
      max-width: 580px;
    }

    .hero-actions {
      display: flex;
      align-items: center;
      gap: 14px;
      flex-wrap: wrap;
    }

    .btn-hero-primary {
      display: inline-flex;
      align-items: center;
      gap: 10px;
      padding: 13px 26px;
      background-color: var(--color-burgundy);
      color: var(--color-ivory-on-dark);
      border: 1px solid var(--color-burgundy);
      border-radius: var(--radius-xs);
      font-family: var(--font-sans);
      font-size: 0.88rem;
      font-weight: 500;
      cursor: pointer;
      transition: background-color 0.25s ease, transform 0.2s ease;

      &:hover {
        background-color: var(--color-burgundy-dark);
        transform: translateY(-1px);
      }
    }

    .btn-hero-ghost {
      display: inline-flex;
      align-items: center;
      padding: 13px 24px;
      background-color: transparent;
      color: var(--color-ivory-on-dark);
      border: 1px solid rgba(244, 239, 229, 0.45);
      border-radius: var(--radius-xs);
      font-size: 0.88rem;
      font-weight: 400;
      transition: background-color 0.25s ease, border-color 0.25s ease;

      &:hover {
        background-color: rgba(244, 239, 229, 0.12);
        border-color: var(--color-ivory-on-dark);
      }
    }
  }
}

// Section 2: Milestones Hairline Band
.milestones-band {
  background-color: var(--color-paper-silk);
  border-bottom: 1px solid var(--color-border-light);

  .milestones-grid {
    display: grid;
    grid-template-columns: repeat(4, 1fr);

    @media (max-width: 960px) {
      grid-template-columns: repeat(2, 1fr);
    }

    @media (max-width: 560px) {
      grid-template-columns: 1fr;
    }
  }

  .milestone-cell {
    padding: 36px 28px 34px;
    border-right: 1px solid var(--color-border);

    &:first-child {
      padding-left: 0;
    }

    &:last-child {
      border-right: none;
      padding-right: 0;
    }

    @media (max-width: 960px) {
      padding: 28px 20px;
      border-bottom: 1px solid var(--color-border);

      &:first-child {
        padding-left: 20px;
      }

      &:nth-child(2n) {
        border-right: none;
      }
    }

    @media (max-width: 560px) {
      border-right: none;
      padding: 24px 0;

      &:first-child {
        padding-left: 0;
      }
    }

    .milestone-index {
      display: block;
      font-size: 0.7rem;
      letter-spacing: 0.18em;
      color: var(--color-muted);
      margin-bottom: 10px;
    }

    .milestone-num {
      font-size: clamp(2.2rem, 3.6vw, 3rem);
      font-weight: 500;
      line-height: 1;
      color: var(--color-burgundy);
      margin-bottom: 10px;
    }

    .milestone-label {
      font-size: 0.92rem;
      font-weight: 600;
      color: var(--color-ink);
      margin-bottom: 6px;
    }

    .milestone-desc {
      font-size: 0.84rem;
      line-height: 1.6;
      color: var(--color-ink-soft);
      margin: 0;
    }
  }
}

// Section 3: Asymmetric Editorial Brand Story
.brand-story-section {
  padding: clamp(64px, 8vw, 108px) 0;
  background-color: var(--color-paper);

  .story-layout {
    display: grid;
    grid-template-columns: minmax(0, 0.92fr) minmax(0, 1.08fr);
    gap: clamp(36px, 6vw, 84px);
    align-items: start;

    @media (max-width: 960px) {
      grid-template-columns: 1fr;
    }
  }

  .matted-portrait {
    margin: 0;
    padding: 16px;
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);

    .portrait-frame {
      position: relative;
      aspect-ratio: 4 / 5;
      overflow: hidden;
      background-color: var(--color-paper-dark);

      .portrait-img {
        width: 100%;
        height: 100%;
        object-fit: cover;
        display: block;
      }

      .chop-seal {
        position: absolute;
        bottom: 16px;
        right: 16px;
        width: 42px;
        height: 42px;
        background-color: var(--color-burgundy);
        color: var(--color-ivory-on-dark);
        border: 1px solid rgba(244, 239, 229, 0.45);
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 1.15rem;
      }
    }

    .portrait-caption {
      display: flex;
      flex-direction: column;
      gap: 4px;
      padding: 16px 4px 4px;

      .cap-meta {
        font-size: 0.7rem;
        letter-spacing: 0.16em;
        color: var(--color-muted);
      }

      .cap-quote {
        font-size: 1.05rem;
        font-style: italic;
        color: var(--color-ink-soft);
      }
    }
  }

  .editorial-kicker {
    display: flex;
    align-items: center;
    gap: 12px;
    margin-bottom: 18px;

    .kicker-text {
      font-size: 0.72rem;
      letter-spacing: 0.18em;
      color: var(--color-burgundy);
      font-weight: 600;
    }

    .kicker-rule {
      flex: 1;
      max-width: 64px;
      height: 1px;
      background-color: var(--color-border-dark);
    }

    .kicker-hanzi {
      font-size: 0.85rem;
      letter-spacing: 0.14em;
      color: var(--color-muted);
    }
  }

  .story-heading {
    font-size: clamp(1.9rem, 3.4vw, 2.75rem);
    font-weight: 500;
    line-height: 1.16;
    color: var(--color-ink);
    margin: 0 0 26px;
  }

  .story-body {
    font-size: 0.96rem;
    line-height: 1.85;
    color: var(--color-ink-soft);
    margin-bottom: 34px;

    :deep(.story-p) {
      margin: 0 0 18px;

      &:last-child {
        margin-bottom: 0;
      }
    }

    :deep(.drop-cap) {
      float: left;
      font-size: 3.4rem;
      line-height: 0.85;
      padding-right: 10px;
      padding-top: 4px;
      color: var(--color-burgundy);
      font-weight: 500;
    }
  }

  .story-pillars {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    gap: 24px;
    padding-top: 26px;
    border-top: 1px solid var(--color-border);

    @media (max-width: 600px) {
      grid-template-columns: 1fr;
    }

    .pillar-title {
      font-size: 1.25rem;
      font-weight: 600;
      color: var(--color-ink);
      margin: 0 0 8px;
    }

    .pillar-text {
      font-size: 0.86rem;
      line-height: 1.65;
      color: var(--color-ink-soft);
      margin: 0;
    }
  }
}

// Shared Section Header
.section-head {
  max-width: 680px;
  margin-bottom: clamp(36px, 5vw, 54px);

  .section-kicker {
    display: inline-block;
    font-size: 0.72rem;
    letter-spacing: 0.18em;
    color: var(--color-burgundy);
    font-weight: 600;
    margin-bottom: 12px;
  }

  .section-title {
    font-size: clamp(1.9rem, 3.4vw, 2.75rem);
    font-weight: 500;
    line-height: 1.14;
    color: var(--color-ink);
    margin: 0 0 14px;
  }

  .section-lead {
    font-size: 0.94rem;
    line-height: 1.7;
    color: var(--color-ink-soft);
    margin: 0;
  }
}

// Section 4: Philosophy Ledger
.philosophy-section {
  padding: clamp(64px, 8vw, 100px) 0;
  background-color: var(--color-paper-silk);
  border-top: 1px solid var(--color-border-light);
  border-bottom: 1px solid var(--color-border-light);

  .philosophy-ledger {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    border-top: 1px solid var(--color-border);
    border-left: 1px solid var(--color-border);

    @media (max-width: 768px) {
      grid-template-columns: 1fr;
    }
  }

  .ledger-card {
    padding: clamp(28px, 4vw, 44px);
    background-color: var(--color-paper-light);
    border-right: 1px solid var(--color-border);
    border-bottom: 1px solid var(--color-border);
    transition: background-color 0.25s ease;

    &:hover {
      background-color: #FFFFFF;
    }

    .ledger-top {
      display: flex;
      align-items: baseline;
      justify-content: space-between;
      margin-bottom: 22px;

      .ledger-num {
        font-size: 2.1rem;
        font-weight: 500;
        color: var(--color-burgundy);
        line-height: 1;
      }

      .ledger-hanzi {
        font-size: 1.65rem;
        color: rgba(28, 27, 24, 0.16);
      }
    }

    .ledger-title {
      font-size: 1.45rem;
      font-weight: 500;
      color: var(--color-ink);
      margin: 0 0 12px;
      line-height: 1.25;
    }

    .ledger-desc {
      font-size: 0.9rem;
      line-height: 1.75;
      color: var(--color-ink-soft);
      margin: 0;
    }
  }
}

// Section 5: Founder Darkroom Interlude
.founder-interlude {
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
  padding: clamp(64px, 8vw, 104px) 0;

  .founder-inner {
    max-width: 860px;
    text-align: center;
  }

  .quote-mark {
    font-size: 4.5rem;
    line-height: 0.6;
    color: var(--color-amber);
    margin-bottom: 14px;
  }

  .founder-quote {
    font-size: clamp(1.5rem, 2.8vw, 2.2rem);
    font-style: italic;
    font-weight: 400;
    line-height: 1.5;
    color: var(--color-ivory-on-dark);
    margin: 0 0 36px;
  }

  .founder-signoff {
    display: inline-flex;
    align-items: center;
    gap: 20px;
    padding-top: 24px;
    border-top: 1px solid rgba(244, 239, 229, 0.18);
    text-align: left;

    .founder-name {
      font-size: 1.3rem;
      font-weight: 500;
      color: var(--color-ivory-on-dark);
    }

    .founder-role {
      font-size: 0.78rem;
      letter-spacing: 0.08em;
      color: var(--color-muted-on-dark);
      margin-top: 2px;
    }

    .vermilion-chop {
      width: 44px;
      height: 44px;
      border: 1.5px solid var(--color-burgundy-soft);
      background-color: rgba(155, 29, 32, 0.22);
      color: #F4EFE5;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      font-size: 0.72rem;
      line-height: 1.15;
      letter-spacing: 0.08em;
      flex-shrink: 0;
    }
  }
}

// Section 6: Archive Timeline
.timeline-section {
  padding: clamp(64px, 8vw, 100px) 0;
  background-color: var(--color-paper);

  .archive-timeline {
    list-style: none;
    margin: 0;
    padding: 0;
    border-top: 1px solid var(--color-border);
  }

  .timeline-row {
    display: grid;
    grid-template-columns: 180px minmax(0, 1fr);
    gap: 32px;
    padding: 28px 0;
    border-bottom: 1px solid var(--color-border-light);
    align-items: baseline;

    @media (max-width: 640px) {
      grid-template-columns: 1fr;
      gap: 10px;
      padding: 22px 0;
    }

    .timeline-year-col {
      display: flex;
      align-items: center;
      justify-content: space-between;

      .timeline-year {
        font-size: 2rem;
        font-weight: 500;
        color: var(--color-burgundy);
        line-height: 1;
      }

      .timeline-dot {
        width: 7px;
        height: 7px;
        border-radius: 50%;
        background-color: var(--color-amber);

        @media (max-width: 640px) {
          display: none;
        }
      }
    }

    .timeline-title {
      font-size: 1.4rem;
      font-weight: 500;
      color: var(--color-ink);
      margin: 0 0 8px;
    }

    .timeline-desc {
      font-size: 0.9rem;
      line-height: 1.72;
      color: var(--color-ink-soft);
      margin: 0;
      max-width: 680px;
    }
  }
}

// Section 7: Atelier Visit Split
.atelier-visit-section {
  padding: clamp(56px, 7vw, 96px) 0;
  background-color: var(--color-paper-silk);
  border-top: 1px solid var(--color-border-light);

  .atelier-split {
    display: grid;
    grid-template-columns: minmax(0, 1.15fr) minmax(0, 0.85fr);
    gap: clamp(32px, 5vw, 68px);
    align-items: center;

    @media (max-width: 900px) {
      grid-template-columns: 1fr;
    }
  }

  .atelier-title {
    font-size: clamp(1.85rem, 3.2vw, 2.55rem);
    font-weight: 500;
    color: var(--color-ink);
    margin: 0 0 16px;
    line-height: 1.15;
  }

  .atelier-desc {
    font-size: 0.94rem;
    line-height: 1.75;
    color: var(--color-ink-soft);
    margin: 0 0 28px;
  }

  .atelier-details {
    margin: 0;
    border-top: 1px solid var(--color-border);

    .detail-row {
      display: grid;
      grid-template-columns: 110px minmax(0, 1fr);
      gap: 16px;
      padding: 13px 0;
      border-bottom: 1px solid var(--color-border-light);
      font-size: 0.88rem;

      dt {
        font-weight: 600;
        color: var(--color-ink);
      }

      dd {
        margin: 0;
        color: var(--color-ink-soft);
      }
    }
  }

  .atelier-card {
    background-color: var(--color-paper-light);
    border: 1px solid var(--color-border);
    border-top: 3px solid var(--color-burgundy);
    padding: clamp(28px, 4vw, 44px);
    text-align: center;

    .atelier-seal {
      width: 44px;
      height: 44px;
      margin: 0 auto 18px;
      background-color: var(--color-burgundy);
      color: var(--color-ivory-on-dark);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.2rem;
    }

    .card-heading {
      font-size: 1.65rem;
      font-weight: 500;
      color: var(--color-ink);
      margin: 0 0 12px;
      line-height: 1.25;
    }

    .card-copy {
      font-size: 0.88rem;
      line-height: 1.7;
      color: var(--color-ink-soft);
      margin: 0 0 26px;
    }

    .card-actions {
      display: flex;
      flex-direction: column;
      gap: 10px;
    }
  }
}
</style>
