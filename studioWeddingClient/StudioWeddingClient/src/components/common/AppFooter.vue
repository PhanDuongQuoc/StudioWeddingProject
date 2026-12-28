<template>
  <footer class="app-footer">
    <div class="studio-container">
      <div class="footer-surface">
        <div class="footer-grid">
          <!-- Brand & Philosophy -->
          <div class="footer-col brand-col">
            <div class="footer-brand-mark">
              <svg viewBox="0 0 24 24" width="28" height="28" fill="none" aria-hidden="true">
                <circle cx="12" cy="12" r="11" fill="#B82948" stroke="#FAF6F4" stroke-width="0.65" />
                <path
                  d="M12 4C13 6.5 14.5 8.5 17 9C14.5 10.5 13 12.5 12 15C11 12.5 9.5 10.5 7 9C9.5 8.5 11 6.5 12 4Z"
                  fill="#FAF6F4"
                />
                <path
                  d="M20 12C17.5 13 15.5 14.5 15 17C13.5 14.5 11.5 13 9 12C11.5 11 13.5 9.5 15 7C15.5 9.5 17.5 11 20 12Z"
                  fill="#FAF6F4"
                />
                <path
                  d="M12 20C11 17.5 9.5 15.5 7 15C9.5 13.5 11 11.5 12 9C13 11.5 14.5 13.5 17 15C14.5 15.5 13 17.5 12 20Z"
                  fill="#FAF6F4"
                />
                <path
                  d="M4 12C6.5 11 8.5 9.5 9 7C10.5 9.5 12.5 11 15 12C12.5 13 10.5 14.5 9 17C8.5 14.5 6.5 13 4 12Z"
                  fill="#FAF6F4"
                />
                <circle cx="12" cy="12" r="2.2" fill="#B82948" stroke="#FAF6F4" stroke-width="0.6" />
              </svg>
              <span class="footer-logo font-serif">Hỷ Sự Studio</span>
            </div>
            <p class="footer-slogan">
              Lưu giữ trọn vẹn khoảnh khắc ngày chung đôi qua từng bức ảnh nghệ thuật, thước phim cưới điện ảnh và thiệp cưới mang dấu ấn riêng.
            </p>
          </div>

          <!-- Column 2: Explore -->
          <div class="footer-col">
            <h3 class="footer-heading font-serif">Khám phá</h3>
            <nav class="footer-nav" aria-label="Điều hướng cuối trang">
              <router-link to="/trang-chu">Trang chủ</router-link>
              <router-link to="/gioi-thieu">Giới thiệu</router-link>
              <router-link to="/album">Album ảnh cưới</router-link>
              <router-link to="/video-cuoi">Video cưới</router-link>
              <router-link to="/dich-vu">Dịch vụ</router-link>
              <router-link to="/goi-cuoi">Gói cưới</router-link>
            </nav>
          </div>

          <!-- Column 3: Customer Portal -->
          <div class="footer-col">
            <h3 class="footer-heading font-serif">Dành cho cặp đôi</h3>
            <nav class="footer-nav" aria-label="Tiện ích khách hàng">
              <router-link to="/mau-thiep-cuoi">Mẫu thiệp cưới online</router-link>
              <router-link to="/dat-lich">Đặt lịch hẹn</router-link>
              <router-link to="/tra-cuu">Tra cứu đơn đặt</router-link>
              <router-link to="/don-dat-cua-toi">Lịch đặt của tôi</router-link>
              <router-link to="/lien-he">Liên hệ tư vấn</router-link>
            </nav>
          </div>

          <!-- Column 4: Studio Address -->
          <div class="footer-col">
            <h3 class="footer-heading font-serif">Ghé thăm Studio</h3>
            <div class="footer-contact-list">
              <p><i class="fa-solid fa-location-dot"></i> 123 Nguyễn Văn Cừ, Phường 4, Quận 5, TP. HCM</p>
              <p><i class="fa-solid fa-phone"></i> <a href="tel:+84912345678">+84 912 345 678</a></p>
              <p><i class="fa-regular fa-envelope"></i> <a href="mailto:contact@hysustudio.vn">contact@hysustudio.vn</a></p>
              <p class="hours-note"><i class="fa-regular fa-clock"></i> 08:00 – 21:00 mỗi ngày</p>
            </div>
          </div>
        </div>

        <div class="footer-bottom">
          <p class="copyright">© 2026 Hỷ Sự Studio. Lưu giữ khoảnh khắc đẹp nhất ngày chung đôi.</p>
          <span class="seal-mark font-script">Khoảnh khắc trăm năm</span>
        </div>
      </div>
    </div>
  </footer>
</template>

<script setup lang="ts">
</script>

<style lang="scss" scoped>
.app-footer {
  position: relative;
  z-index: 1;
  padding: 24px 0 36px;
}

.footer-surface {
  background: rgba(255, 255, 255, 0.88);
  backdrop-filter: blur(14px);
  border: 1px solid var(--color-border-light);
  border-radius: 26px;
  box-shadow: var(--shadow-card);
  padding: clamp(36px, 5vw, 56px) clamp(24px, 4vw, 48px) 26px;
}

.footer-grid {
  display: grid;
  grid-template-columns: 1.5fr 1fr 1fr 1.25fr;
  gap: clamp(24px, 3.5vw, 48px);
  padding-bottom: 32px;
  border-bottom: 1px solid var(--color-border-light);

  @media (max-width: 960px) {
    grid-template-columns: 1fr 1fr;
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
    gap: 28px;
  }
}

.footer-brand-mark {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 14px;
}

.footer-logo {
  font-size: 1.65rem;
  font-weight: 600;
  color: var(--color-ink);
}

.footer-slogan {
  font-size: 0.88rem;
  line-height: 1.7;
  color: var(--color-ink-soft);
  max-width: 34ch;
  margin: 0;
}

.footer-heading {
  font-size: 1.25rem;
  font-weight: 600;
  color: var(--color-ink);
  margin: 0 0 14px;
}

.footer-nav {
  display: flex;
  flex-direction: column;
  gap: 9px;

  a {
    font-size: 0.87rem;
    color: var(--color-ink-soft);
    width: fit-content;
    transition: color 0.18s ease, transform 0.18s ease;

    &:hover {
      color: var(--color-burgundy);
      transform: translateX(2px);
    }
  }
}

.footer-contact-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
  font-size: 0.86rem;
  line-height: 1.6;
  color: var(--color-ink-soft);

  p {
    margin: 0;
    display: flex;
    align-items: baseline;
    gap: 9px;

    i {
      color: var(--color-burgundy);
      font-size: 0.8rem;
      width: 14px;
      text-align: center;
      flex-shrink: 0;
    }
  }

  a {
    color: var(--color-ink);
    font-weight: 500;

    &:hover {
      color: var(--color-burgundy);
    }
  }

  .hours-note {
    color: var(--color-burgundy);
    font-weight: 500;
    margin-top: 2px;
  }
}

.footer-bottom {
  padding-top: 20px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;

  .copyright {
    font-size: 0.82rem;
    color: var(--color-muted);
    margin: 0;
  }

  .seal-mark {
    font-size: 1.15rem;
    color: var(--color-burgundy);
    opacity: 0.85;
  }
}
</style>
