<template>
  <div class="auth-layout">
    <!-- Top Minimal Editorial Navigation -->
    <header class="auth-header">
      <div class="studio-container header-wrapper">
        <router-link to="/trang-chu" class="brand-logo">
          <svg class="flower-icon" viewBox="0 0 24 24" width="24" height="24" fill="none" aria-hidden="true">
            <circle cx="12" cy="12" r="11" fill="#9B1D20" stroke="#F7F3EB" stroke-width="0.75" />
            <path
              d="M12 4C13 6.5 14.5 8.5 17 9C14.5 10.5 13 12.5 12 15C11 12.5 9.5 10.5 7 9C9.5 8.5 11 6.5 12 4Z"
              fill="#F7F3EB"
              stroke="#F7F3EB"
              stroke-width="0.3"
            />
            <path
              d="M20 12C17.5 13 15.5 14.5 15 17C13.5 14.5 11.5 13 9 12C11.5 11 13.5 9.5 15 7C15.5 9.5 17.5 11 20 12Z"
              fill="#F7F3EB"
              stroke="#F7F3EB"
              stroke-width="0.3"
            />
            <path
              d="M12 20C11 17.5 9.5 15.5 7 15C9.5 13.5 11 11.5 12 9C13 11.5 14.5 13.5 17 15C14.5 15.5 13 17.5 12 20Z"
              fill="#F7F3EB"
              stroke="#F7F3EB"
              stroke-width="0.3"
            />
            <path
              d="M4 12C6.5 11 8.5 9.5 9 7C10.5 9.5 12.5 11 15 12C12.5 13 10.5 14.5 9 17C8.5 14.5 6.5 13 4 12Z"
              fill="#F7F3EB"
              stroke="#F7F3EB"
              stroke-width="0.3"
            />
            <circle cx="12" cy="12" r="2.2" fill="#9B1D20" stroke="#F7F3EB" stroke-width="0.6" />
          </svg>
          <span class="brand-title font-serif">Hỷ Sự Studio</span>
        </router-link>

        <router-link to="/trang-chu" class="back-home-link">
          <i class="fa-solid fa-arrow-left"></i>
          <span>Về trang chủ</span>
        </router-link>
      </div>
    </header>

    <!-- Main Auth Shell (Editorial 2-Column Split) -->
    <main class="auth-main">
      <div class="studio-container auth-wrapper">
        <div class="auth-card-container">
          <!-- Left Column: Wong Kar-wai Midnight Jade Film Showcase -->
          <div class="auth-visual-side">
            <div class="visual-top-badge">
              <span class="archive-label">SÀI GÒN · 1998 — 2026</span>
              <span class="stamp-tag font-chinese">喜事 · 百年好合</span>
            </div>

            <div class="visual-content">
              <div class="quote-symbol font-serif" aria-hidden="true">“</div>
              <h2 class="visual-title font-serif">Lưu Giữ Trăm Năm</h2>
              <p class="visual-desc">
                Mỗi khung hình cưới là một thước phim nhuốm màu ký ức, lưu giữ trọn vẹn ánh nhìn dịu dàng và khoảnh khắc đẹp nhất của tình yêu đôi lứa.
              </p>

              <div class="visual-meta">
                <span class="meta-seal font-chinese" aria-hidden="true">囍</span>
                <span class="meta-item">HỶ SỰ STUDIO ARCHIVE</span>
              </div>
            </div>
          </div>

          <!-- Right Column: Form Router View -->
          <div class="auth-form-side">
            <router-view #default="{ Component }">
              <transition name="film-dissolve" mode="out-in">
                <component :is="Component" />
              </transition>
            </router-view>
          </div>
        </div>
      </div>
    </main>

    <!-- Minimal Editorial Footer -->
    <footer class="auth-footer">
      <div class="studio-container footer-inner">
        <span class="footer-copy">© 2026 HỶ SỰ STUDIO · SÀI GÒN WEDDING ARCHIVE</span>
        <div class="footer-links">
          <router-link to="/lien-he">Liên hệ hỗ trợ</router-link>
          <span class="sep">·</span>
          <router-link to="/tra-cuu">Tra cứu đơn</router-link>
        </div>
      </div>
    </footer>
  </div>
</template>

<script setup lang="ts">
</script>

<style scoped lang="scss">
.auth-layout {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background-color: var(--color-paper);
  color: var(--color-ink);
}

.auth-header {
  height: 70px;
  border-bottom: 1px solid var(--color-border-light);
  background-color: var(--color-paper-light);
  display: flex;
  align-items: center;

  .header-wrapper {
    display: flex;
    justify-content: space-between;
    align-items: center;
    width: 100%;
  }

  .brand-logo {
    display: inline-flex;
    align-items: center;
    gap: 10px;
    text-decoration: none;
    color: var(--color-ink);

    .brand-title {
      font-size: 1.4rem;
      font-weight: 600;
      letter-spacing: 0.02em;
    }
  }

  .back-home-link {
    display: inline-flex;
    align-items: center;
    gap: 7px;
    font-size: 0.84rem;
    font-weight: 500;
    color: var(--color-ink-soft);
    padding: 7px 14px;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    background-color: var(--color-paper);
    transition: all 0.2s ease;

    &:hover {
      color: var(--color-burgundy);
      border-color: var(--color-burgundy);
      background-color: #FFFFFF;
    }
  }
}

.auth-main {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: clamp(28px, 5vw, 52px) 0;
}

.auth-card-container {
  display: grid;
  grid-template-columns: 0.95fr 1.15fr;
  max-width: 1060px;
  margin: 0 auto;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  overflow: hidden;

  @media (max-width: 860px) {
    grid-template-columns: 1fr;
    max-width: 520px;
  }
}

.auth-visual-side {
  position: relative;
  background-color: var(--color-film-dark);
  background-image: url('https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=1000&q=80');
  background-size: cover;
  background-position: center 30%;
  color: var(--color-ivory-on-dark);
  padding: 40px 38px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  min-height: 560px;
  overflow: hidden;

  &::before {
    content: '';
    position: absolute;
    inset: 0;
    background: linear-gradient(
      180deg,
      rgba(17, 34, 32, 0.56) 0%,
      rgba(17, 34, 32, 0.72) 48%,
      rgba(17, 34, 32, 0.94) 100%
    );
    z-index: 1;
  }

  .visual-top-badge {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding-bottom: 14px;
    border-bottom: 1px solid rgba(244, 239, 229, 0.16);
    position: relative;
    z-index: 2;

    .archive-label {
      font-size: 0.7rem;
      letter-spacing: 0.18em;
      color: var(--color-amber);
      font-weight: 500;
    }

    .stamp-tag {
      font-size: 0.85rem;
      letter-spacing: 0.18em;
      color: rgba(244, 239, 229, 0.85);
    }
  }

  .visual-content {
    position: relative;
    z-index: 2;
    margin-top: auto;

    .quote-symbol {
      font-size: 4rem;
      line-height: 0.6;
      color: var(--color-amber);
      margin-bottom: 12px;
    }

    .visual-title {
      font-size: 2.35rem;
      font-weight: 500;
      letter-spacing: 0.01em;
      margin: 0 0 14px;
      color: var(--color-ivory-on-dark);
      line-height: 1.1;
    }

    .visual-desc {
      font-size: 0.92rem;
      line-height: 1.75;
      color: rgba(244, 239, 229, 0.82);
      margin: 0 0 28px;
    }

    .visual-meta {
      display: flex;
      align-items: center;
      gap: 12px;
      padding-top: 18px;
      border-top: 1px solid rgba(244, 239, 229, 0.16);

      .meta-seal {
        width: 28px;
        height: 28px;
        background-color: var(--color-burgundy);
        color: var(--color-ivory-on-dark);
        display: inline-flex;
        align-items: center;
        justify-content: center;
        font-size: 0.85rem;
      }

      .meta-item {
        font-size: 0.72rem;
        letter-spacing: 0.18em;
        color: var(--color-muted-on-dark);
      }
    }
  }

  @media (max-width: 860px) {
    display: none;
  }
}

.auth-form-side {
  padding: clamp(32px, 4.5vw, 48px) clamp(24px, 4vw, 44px);
  display: flex;
  flex-direction: column;
  justify-content: center;
  background-color: var(--color-paper-light);
}

.auth-footer {
  border-top: 1px solid var(--color-border-light);
  padding: 18px 0;
  background-color: var(--color-paper);
  font-size: 0.78rem;
  color: var(--color-muted);

  .footer-inner {
    display: flex;
    justify-content: space-between;
    align-items: center;
    flex-wrap: wrap;
    gap: 12px;

    @media (max-width: 680px) {
      flex-direction: column;
      text-align: center;
    }
  }

  .footer-links {
    display: flex;
    align-items: center;
    gap: 10px;

    a {
      color: var(--color-muted);
      transition: color 0.2s ease;

      &:hover {
        color: var(--color-burgundy);
      }
    }

    .sep {
      color: var(--color-border);
    }
  }
}
</style>
