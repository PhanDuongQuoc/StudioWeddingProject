<template>
  <section class="story-interlude" aria-label="Triết lý nghệ thuật Hỷ Sự Studio">
    <div class="studio-container">
      <div class="interlude-card">
        <div class="interlude-text">
          <span class="script-kicker">Triết lý Hỷ Sự...</span>
          <blockquote class="interlude-quote font-serif">
            “Một tấm ảnh cưới đẹp không nằm ở sự cầu kỳ, mà ở ánh mắt hai người nhìn nhau trong khoảnh khắc trọn vẹn nhất.”
          </blockquote>

          <p class="interlude-body">
            Chúng tôi chọn nhịp chụp chậm rãi và ánh sáng mềm mại, lưu giữ nét duyên tự nhiên, nếp lụa tinh tế và những cái nắm tay chân thật không diễn xuất.
          </p>

          <router-link to="/gioi-thieu" class="btn-vintage-outline interlude-pill">
            Đọc câu chuyện Hỷ Sự Studio
          </router-link>
        </div>

        <figure class="interlude-frame">
          <img
            src="https://images.unsplash.com/photo-1519741497674-611481863552?q=80&w=900&auto=format&fit=crop"
            alt="Khoảnh khắc cưới tinh tế tại Hỷ Sự Studio"
            class="frame-photo film-photo"
            loading="lazy"
          />
        </figure>
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
</script>

<style lang="scss" scoped>
.story-interlude {
  padding: clamp(32px, 5vw, 56px) 0;
}

.interlude-card {
  display: grid;
  grid-template-columns: 1.3fr 0.85fr;
  gap: clamp(24px, 5vw, 64px);
  align-items: center;
  padding: clamp(28px, 4.5vw, 52px);
  background: rgba(255, 255, 255, 0.88);
  backdrop-filter: blur(12px);
  border: 1px solid var(--color-border-light);
  border-radius: 26px;
  box-shadow: var(--shadow-card);

  @media (max-width: 900px) {
    grid-template-columns: 1fr;
    gap: 28px;
  }
}

.interlude-quote {
  margin: 0 0 16px;
  font-size: clamp(1.55rem, 2.7vw, 2.3rem);
  font-style: italic;
  font-weight: 500;
  line-height: 1.28;
  color: var(--color-ink);
}

.interlude-body {
  margin: 0 0 24px;
  font-size: 0.92rem;
  line-height: 1.7;
  color: var(--color-ink-soft);
  max-width: 52ch;
}

.interlude-pill {
  padding: 10px 22px;
  font-size: 0.86rem;
}

.interlude-frame {
  margin: 0;
  border-radius: 20px;
  overflow: hidden;
  box-shadow: var(--shadow-card);
}

.frame-photo {
  width: 100%;
  aspect-ratio: 4 / 4.2;
  object-fit: cover;
  display: block;

  @media (max-width: 900px) {
    aspect-ratio: 16 / 10;
  }
}
</style>
