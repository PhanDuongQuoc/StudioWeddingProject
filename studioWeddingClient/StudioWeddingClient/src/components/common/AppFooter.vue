<template>
  <footer class="app-footer">
    <div class="studio-container">
      <div class="footer-grid">
        <!-- Brand & Philosophy -->
        <div class="footer-col brand-col">
          <div class="footer-brand-mark">
            <svg viewBox="0 0 24 24" width="26" height="26" fill="none" aria-hidden="true">
              <circle cx="12" cy="12" r="11" fill="#9B1D20" stroke="#F4EFE5" stroke-width="0.65" />
              <path
                d="M12 4C13 6.5 14.5 8.5 17 9C14.5 10.5 13 12.5 12 15C11 12.5 9.5 10.5 7 9C9.5 8.5 11 6.5 12 4Z"
                fill="#F4EFE5"
              />
              <path
                d="M20 12C17.5 13 15.5 14.5 15 17C13.5 14.5 11.5 13 9 12C11.5 11 13.5 9.5 15 7C15.5 9.5 17.5 11 20 12Z"
                fill="#F4EFE5"
              />
              <path
                d="M12 20C11 17.5 9.5 15.5 7 15C9.5 13.5 11 11.5 12 9C13 11.5 14.5 13.5 17 15C14.5 15.5 13 17.5 12 20Z"
                fill="#F4EFE5"
              />
              <path
                d="M4 12C6.5 11 8.5 9.5 9 7C10.5 9.5 12.5 11 15 12C12.5 13 10.5 14.5 9 17C8.5 14.5 6.5 13 4 12Z"
                fill="#F4EFE5"
              />
              <circle cx="12" cy="12" r="2.2" fill="#9B1D20" stroke="#F4EFE5" stroke-width="0.6" />
            </svg>
            <span class="footer-logo font-serif">Hỷ Sự Studio</span>
          </div>
          <p class="footer-slogan">
            Lưu giữ ký ức ngày chung đôi bằng ánh sáng phim nhựa 35mm, nét duyên Sài Gòn thập niên 90 và chất lãng mạn điện ảnh Hương Cảng.
          </p>
        </div>

        <!-- Column 2: Explore -->
        <div class="footer-col">
          <h3 class="footer-heading font-serif">Khám phá</h3>
          <nav class="footer-nav" aria-label="Điều hướng cuối trang">
            <router-link to="/trang-chu">Trang chủ</router-link>
            <router-link to="/gioi-thieu">Câu chuyện Hỷ Sự</router-link>
            <router-link to="/album">Thư viện album</router-link>
            <router-link to="/dich-vu">Dịch vụ chụp ảnh</router-link>
            <router-link to="/goi-cuoi">Gói cưới trọn gói</router-link>
          </nav>
        </div>

        <!-- Column 3: Customer Portal -->
        <div class="footer-col">
          <h3 class="footer-heading font-serif">Dành cho cặp đôi</h3>
          <nav class="footer-nav" aria-label="Tiện ích khách hàng">
            <router-link to="/dat-lich">Đặt lịch hẹn & Giỏ dịch vụ</router-link>
            <router-link to="/tra-cuu">Tra cứu đơn đặt lịch</router-link>
            <router-link to="/don-dat-cua-toi">Lịch đặt của tôi</router-link>
            <router-link to="/tai-khoan">Hồ sơ cá nhân</router-link>
            <router-link to="/lien-he">Gửi lời nhắn tư vấn</router-link>
          </nav>
        </div>

        <!-- Column 4: Studio Address -->
        <div class="footer-col">
          <h3 class="footer-heading font-serif">Ghé thăm Studio</h3>
          <div class="footer-contact-list">
            <p>123 Nguyễn Văn Cừ, Phường 4, Quận 5, TP. Hồ Chí Minh</p>
            <p><a href="tel:+84912345678">+84 912 345 678</a></p>
            <p><a href="mailto:contact@hysustudio.vn">contact@hysustudio.vn</a></p>
            <p class="hours-note">Mở cửa mỗi ngày, 08:00 – 21:00</p>
          </div>
        </div>
      </div>

      <!-- Cinema Closing Credits Bar -->
      <div class="footer-bottom">
        <p class="copyright">© 2026 Hỷ Sự Studio. Lưu giữ khoảnh khắc cưới thập niên 90.</p>
        <span class="seal-mark font-chinese" aria-hidden="true">囍 · 一九九六</span>
      </div>
    </div>
  </footer>
</template>

<script setup lang="ts">
</script>

<style lang="scss" scoped>
.app-footer {
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
  padding: clamp(56px, 7vw, 88px) 0 32px;
  border-top: 1px solid rgba(201, 138, 58, 0.22);
}

.footer-grid {
  display: grid;
  grid-template-columns: 1.5fr 1fr 1fr 1.2fr;
  gap: clamp(28px, 4vw, 56px);
  padding-bottom: clamp(40px, 5vw, 60px);
  border-bottom: 1px solid rgba(244, 239, 229, 0.12);

  @media (max-width: 960px) {
    grid-template-columns: 1fr 1fr;
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
    gap: 32px;
  }
}

.footer-brand-mark {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 16px;
}

.footer-logo {
  font-size: 1.75rem;
  font-weight: 500;
  color: var(--color-ivory-on-dark);
}

.footer-slogan {
  font-size: 0.9rem;
  line-height: 1.7;
  color: var(--color-muted-on-dark);
  max-width: 34ch;
  margin: 0;
  font-weight: 300;
}

.footer-heading {
  font-size: 1.2rem;
  font-weight: 500;
  color: var(--color-ivory-on-dark);
  margin: 0 0 16px;
}

.footer-nav {
  display: flex;
  flex-direction: column;
  gap: 10px;

  a {
    font-size: 0.88rem;
    color: var(--color-muted-on-dark);
    font-weight: 300;
    width: fit-content;

    &:hover {
      color: var(--color-ivory-on-dark);
    }
  }
}

.footer-contact-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
  font-size: 0.88rem;
  line-height: 1.65;
  color: var(--color-muted-on-dark);
  font-weight: 300;

  p {
    margin: 0;
  }

  a {
    color: var(--color-ivory-on-dark);

    &:hover {
      color: var(--color-amber);
    }
  }

  .hours-note {
    color: var(--color-amber);
    margin-top: 4px;
  }
}

.footer-bottom {
  padding-top: 24px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 12px;

  .copyright {
    font-size: 0.82rem;
    color: rgba(181, 175, 163, 0.72);
    margin: 0;
  }

  .seal-mark {
    font-size: 0.85rem;
    letter-spacing: 3px;
    color: rgba(201, 138, 58, 0.75);
  }
}
</style>
