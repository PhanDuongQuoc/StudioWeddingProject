<template>
  <section class="story-interlude" aria-label="Triết lý nghệ thuật Hỷ Sự Studio">
    <div class="studio-container interlude-grid">
      <div class="interlude-text">
        <blockquote class="interlude-quote font-serif">
          “Một tấm ảnh cưới đẹp không nằm ở sự cầu kỳ, mà ở ánh mắt hai người nhìn nhau giữa khoảng sáng vàng năm ấy.”
        </blockquote>

        <p class="interlude-body">
          Tại Hỷ Sự Studio, chúng tôi chọn nhịp chụp chậm rãi như những cuộn phim nhựa 35mm cuối thập niên 90 — giữ trọn sắc áo dài son đỏ, nếp lụa cổ điển và những cái nắm tay mộc mạc không diễn xuất.
        </p>

        <router-link to="/gioi-thieu" class="interlude-link">
          Đọc câu chuyện Hỷ Sự Studio
        </router-link>
      </div>

      <figure class="interlude-frame">
        <div class="frame-photo-wrap">
          <img
            src="https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=900&auto=format&fit=crop"
            alt="Khoảnh khắc cưới phong cách Sài Gòn thập niên 90"
            class="frame-photo film-photo"
            loading="lazy"
          />
        </div>
        <figcaption class="frame-caption font-serif">
          Sài Gòn &amp; Hương Cảng — Lưu trữ ảnh phim từ 1996
        </figcaption>
      </figure>
    </div>
  </section>
</template>

<script setup lang="ts">
</script>

<style lang="scss" scoped>
.story-interlude {
  padding: clamp(64px, 8vw, 112px) 0;
  background-color: var(--color-paper);
  border-bottom: 1px solid var(--color-border-light);
}

.interlude-grid {
  display: grid;
  grid-template-columns: 1.35fr 0.85fr;
  gap: clamp(32px, 6vw, 88px);
  align-items: center;

  @media (max-width: 900px) {
    grid-template-columns: 1fr;
    gap: 36px;
  }
}

.interlude-quote {
  margin: 0 0 24px;
  font-size: clamp(1.75rem, 3.1vw, 2.75rem);
  font-style: italic;
  font-weight: 500;
  line-height: 1.24;
  color: var(--color-ink);
  max-width: 24ch;
}

.interlude-body {
  margin: 0 0 28px;
  font-size: 0.98rem;
  line-height: 1.75;
  color: var(--color-ink-soft);
  font-weight: 300;
  max-width: 54ch;
}

.interlude-link {
  display: inline-block;
  font-size: 0.92rem;
  font-weight: 500;
  color: var(--color-burgundy);
  padding-bottom: 4px;
  border-bottom: 1px solid var(--color-burgundy);

  &:hover {
    color: var(--color-burgundy-dark);
    border-bottom-color: var(--color-burgundy-dark);
  }
}

.interlude-frame {
  margin: 0;
}

.frame-photo-wrap {
  padding: 12px;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  overflow: hidden;
}

.frame-photo {
  width: 100%;
  aspect-ratio: 4 / 5;
  object-fit: cover;
  display: block;

  @media (max-width: 900px) {
    aspect-ratio: 16 / 10;
  }
}

.frame-caption {
  margin-top: 12px;
  font-size: 0.92rem;
  font-style: italic;
  color: var(--color-muted);
  text-align: right;
}
</style>
