<template>
  <header class="app-header">
    <div class="studio-container header-inner">
      <!-- Brand Signature -->
      <router-link to="/trang-chu" class="brand-logo" @click="mobileMenuOpen = false">
        <svg class="flower-icon" viewBox="0 0 24 24" width="24" height="24" fill="none" aria-hidden="true">
          <circle cx="12" cy="12" r="11" fill="#9B1D20" stroke="#F7F3EB" stroke-width="0.75" />
          <path
            d="M12 4C13 6.5 14.5 8.5 17 9C14.5 10.5 13 12.5 12 15C11 12.5 9.5 10.5 7 9C9.5 8.5 11 6.5 12 4Z"
            fill="#F7F3EB"
          />
          <path
            d="M20 12C17.5 13 15.5 14.5 15 17C13.5 14.5 11.5 13 9 12C11.5 11 13.5 9.5 15 7C15.5 9.5 17.5 11 20 12Z"
            fill="#F7F3EB"
          />
          <path
            d="M12 20C11 17.5 9.5 15.5 7 15C9.5 13.5 11 11.5 12 9C13 11.5 14.5 13.5 17 15C14.5 15.5 13 17.5 12 20Z"
            fill="#F7F3EB"
          />
          <path
            d="M4 12C6.5 11 8.5 9.5 9 7C10.5 9.5 12.5 11 15 12C12.5 13 10.5 14.5 9 17C8.5 14.5 6.5 13 4 12Z"
            fill="#F7F3EB"
          />
          <circle cx="12" cy="12" r="2.2" fill="#9B1D20" stroke="#F7F3EB" stroke-width="0.6" />
        </svg>
        <span class="brand-name font-serif">Hỷ Sự Studio</span>
      </router-link>

      <!-- Desktop Navigation -->
      <nav class="desktop-nav" aria-label="Điều hướng chính">
        <router-link to="/trang-chu" class="nav-link" active-class="active">Trang chủ</router-link>
        <router-link to="/gioi-thieu" class="nav-link" active-class="active">Giới thiệu</router-link>
        <router-link to="/album" class="nav-link" active-class="active">Album</router-link>
        <router-link to="/dich-vu" class="nav-link" active-class="active">Dịch vụ</router-link>
        <router-link to="/goi-cuoi" class="nav-link" active-class="active">Gói cưới</router-link>
        <router-link to="/tra-cuu" class="nav-link" active-class="active">Tra cứu đơn</router-link>
        <router-link to="/lien-he" class="nav-link" active-class="active">Liên hệ</router-link>
      </nav>

      <!-- Utility Actions -->
      <div class="header-right">
        <router-link to="/dat-lich" class="cart-icon-btn" aria-label="Giỏ đặt lịch cưới" title="Giỏ đặt lịch cưới">
          <i class="fa-solid fa-bag-shopping"></i>
          <span v-if="cartStore.totalQuantity > 0" class="cart-badge">{{ cartStore.totalQuantity }}</span>
        </router-link>

        <!-- Authenticated User Menu -->
        <div v-if="authStore.isAuthenticated" class="user-auth-menu">
          <q-btn-dropdown flat dense no-caps class="user-dropdown-btn" content-class="vintage-menu-popup">
            <template #label>
              <div class="user-pill">
                <span class="user-avatar">{{ userInitials }}</span>
                <span class="user-name desktop-only">{{ authStore.currentUser?.fullName || authStore.currentUser?.username }}</span>
              </div>
            </template>
            <q-list class="user-menu-list">
              <q-item clickable v-close-popup to="/tai-khoan">
                <q-item-section avatar>
                  <q-icon name="fa-regular fa-id-card" size="15px" />
                </q-item-section>
                <q-item-section>Tài khoản của tôi</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/don-dat-cua-toi">
                <q-item-section avatar>
                  <q-icon name="fa-regular fa-calendar-check" size="15px" />
                </q-item-section>
                <q-item-section>Lịch đặt của tôi</q-item-section>
              </q-item>
              <q-item clickable v-close-popup v-if="authStore.isAdminOrStaff" to="/quan-tri-hy-su-studio">
                <q-item-section avatar>
                  <q-icon name="fa-solid fa-gauge" size="15px" />
                </q-item-section>
                <q-item-section>Trang quản trị</q-item-section>
              </q-item>
              <q-separator />
              <q-item clickable v-close-popup @click="handleLogout">
                <q-item-section avatar>
                  <q-icon name="fa-solid fa-right-from-bracket" color="negative" size="15px" />
                </q-item-section>
                <q-item-section class="text-negative">Đăng xuất</q-item-section>
              </q-item>
            </q-list>
          </q-btn-dropdown>
        </div>

        <router-link v-else to="/dang-nhap" class="header-auth-btn desktop-only">
          Đăng nhập
        </router-link>

        <!-- Mobile Menu Button -->
        <button
          type="button"
          class="mobile-menu-btn"
          :aria-expanded="mobileMenuOpen"
          aria-label="Mở trình đơn"
          @click="mobileMenuOpen = !mobileMenuOpen"
        >
          <i class="fa-solid" :class="mobileMenuOpen ? 'fa-xmark' : 'fa-bars'"></i>
        </button>
      </div>
    </div>

    <!-- Mobile Navigation Drawer -->
    <transition name="drawer-slide">
      <div v-if="mobileMenuOpen" class="mobile-nav-drawer">
        <nav class="mobile-links-list" aria-label="Điều hướng di động">
          <router-link to="/trang-chu" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Trang chủ</span>
          </router-link>
          <router-link to="/gioi-thieu" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Giới thiệu</span>
          </router-link>
          <router-link to="/album" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Album ảnh</span>
          </router-link>
          <router-link to="/dich-vu" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Dịch vụ</span>
          </router-link>
          <router-link to="/goi-cuoi" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Gói cưới</span>
          </router-link>
          <router-link to="/dat-lich" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Giỏ đặt lịch ({{ cartStore.totalQuantity }})</span>
          </router-link>
          <router-link to="/tra-cuu" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Tra cứu đơn đặt</span>
          </router-link>
          <router-link to="/lien-he" class="mobile-nav-link font-serif" @click="mobileMenuOpen = false">
            <span>Liên hệ tư vấn</span>
          </router-link>
        </nav>

        <div class="mobile-drawer-footer">
          <router-link
            v-if="!authStore.isAuthenticated"
            to="/dang-nhap"
            class="btn-vintage full-width auth-btn-mobile"
            @click="mobileMenuOpen = false"
          >
            Đăng nhập / Đăng ký
          </router-link>

          <div v-else class="mobile-logged-box">
            <div class="logged-user-info">
              <span class="logged-avatar">{{ userInitials }}</span>
              <div class="logged-name-group">
                <span class="logged-title">Đang đăng nhập</span>
                <span class="logged-name">{{ authStore.currentUser?.fullName || authStore.currentUser?.username }}</span>
              </div>
            </div>

            <div class="mobile-account-actions">
              <router-link to="/tai-khoan" class="btn-vintage-outline mobile-act-btn" @click="mobileMenuOpen = false">
                Tài khoản
              </router-link>
              <router-link to="/don-dat-cua-toi" class="btn-vintage-outline mobile-act-btn" @click="mobileMenuOpen = false">
                Lịch đặt của tôi
              </router-link>
            </div>

            <router-link
              v-if="authStore.isAdminOrStaff"
              to="/quan-tri-hy-su-studio"
              class="btn-vintage-outline full-width mobile-act-btn"
              @click="mobileMenuOpen = false"
            >
              Trang quản trị
            </router-link>

            <button type="button" class="btn-logout-mobile" @click="handleLogout">
              Đăng xuất
            </button>
          </div>
        </div>
      </div>
    </transition>
  </header>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { useBookingCartStore } from '@/stores/bookingCartStore'
import { useQuasar } from 'quasar'

const router = useRouter()
const $q = useQuasar()
const authStore = useAuthStore()
const cartStore = useBookingCartStore()
const mobileMenuOpen = ref(false)

const userInitials = computed(() => {
  const name = authStore.currentUser?.fullName || authStore.currentUser?.username || 'U'
  return name.charAt(0).toUpperCase()
})

async function handleLogout() {
  authStore.logout()
  $q.notify({
    type: 'info',
    message: 'Đã đăng xuất tài khoản',
    position: 'top',
    timeout: 2000
  })
  mobileMenuOpen.value = false
  await router.push('/dang-nhap')
}
</script>

<style lang="scss" scoped>
.app-header {
  position: sticky;
  top: 0;
  z-index: 1000;
  background-color: rgba(247, 243, 235, 0.94);
  backdrop-filter: blur(10px);
  border-bottom: 1px solid var(--color-border-light);
  height: var(--header-height);
  display: flex;
  align-items: center;
  width: 100%;
}

.header-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  width: 100%;
}

.brand-logo {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  color: var(--color-ink);
  flex-shrink: 0;

  .flower-icon {
    flex-shrink: 0;
  }

  .brand-name {
    font-size: clamp(1.3rem, 2.4vw, 1.55rem);
    font-weight: 600;
    letter-spacing: 0.02em;
    color: var(--color-ink);
    white-space: nowrap;
  }
}

.desktop-nav {
  display: flex;
  align-items: center;
  gap: clamp(18px, 2.2vw, 32px);

  @media (max-width: 980px) {
    display: none;
  }

  .nav-link {
    font-size: 0.9rem;
    font-weight: 400;
    color: var(--color-ink-soft);
    position: relative;
    padding: 8px 0;
    white-space: nowrap;
    transition: color 0.2s ease;
    outline: none;

    &::after {
      content: '';
      position: absolute;
      bottom: 2px;
      left: 0;
      width: 100%;
      height: 1px;
      background-color: var(--color-burgundy);
      transform: scaleX(0);
      transform-origin: right;
      transition: transform 0.28s cubic-bezier(0.22, 1, 0.36, 1);
    }

    &:focus {
      outline: none;
    }

    &:focus-visible {
      outline: none;
      color: var(--color-burgundy);

      &::after {
        transform: scaleX(1);
        transform-origin: left;
      }
    }

    &:hover,
    &.active {
      color: var(--color-burgundy);
    }

    &.active {
      font-weight: 500;
    }

    &:hover::after,
    &.active::after {
      transform: scaleX(1);
      transform-origin: left;
    }
  }
}

.header-right {
  display: flex;
  align-items: center;
  gap: 14px;
  flex-shrink: 0;

  .desktop-only {
    @media (max-width: 980px) {
      display: none !important;
    }
  }

  .cart-icon-btn {
    position: relative;
    color: var(--color-ink-soft);
    padding: 6px 8px;
    display: inline-flex;
    align-items: center;
    font-size: 1.02rem;
    transition: color 0.2s ease;

    &:hover {
      color: var(--color-burgundy);
    }

    .cart-badge {
      position: absolute;
      top: 0;
      right: -1px;
      min-width: 17px;
      height: 17px;
      padding: 0 4px;
      border-radius: 99px;
      background-color: var(--color-burgundy);
      color: #F7F3EB;
      font-size: 0.66rem;
      font-weight: 600;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .header-auth-btn {
    display: inline-flex;
    align-items: center;
    font-size: 0.86rem;
    font-weight: 500;
    color: #F7F3EB;
    background-color: var(--color-burgundy);
    padding: 8px 18px;
    border-radius: var(--radius-xs);
    border: 1px solid var(--color-burgundy);
    transition: background-color 0.2s ease;

    &:hover {
      background-color: var(--color-burgundy-dark);
      color: #F7F3EB;
    }
  }

  .user-auth-menu {
    .user-pill {
      display: inline-flex;
      align-items: center;
      gap: 8px;
      padding: 3px 10px 3px 3px;
      background-color: var(--color-paper-light);
      border: 1px solid var(--color-border);
      border-radius: 99px;
      color: var(--color-ink);

      @media (max-width: 980px) {
        padding: 2px;
        border-radius: 50%;
      }

      .user-avatar {
        width: 26px;
        height: 26px;
        background-color: var(--color-burgundy);
        color: #F7F3EB;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 0.76rem;
        font-weight: 600;
      }

      .user-name {
        font-size: 0.84rem;
        font-weight: 500;
        max-width: 112px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
      }
    }
  }

  .mobile-menu-btn {
    display: none;
    background: transparent;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    cursor: pointer;
    color: var(--color-ink);
    width: 38px;
    height: 38px;
    font-size: 1.05rem;

    @media (max-width: 980px) {
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }
  }
}

.mobile-nav-drawer {
  position: absolute;
  top: var(--header-height);
  left: 0;
  width: 100%;
  background-color: var(--color-paper);
  border-bottom: 1px solid var(--color-border);
  padding: 18px 24px 28px;
  display: flex;
  flex-direction: column;
  gap: 20px;
  box-shadow: 0 18px 40px rgba(17, 34, 32, 0.12);
  max-height: calc(100vh - var(--header-height));
  overflow-y: auto;

  .mobile-links-list {
    display: flex;
    flex-direction: column;
  }

  .mobile-nav-link {
    font-size: 1.3rem;
    font-weight: 500;
    color: var(--color-ink);
    padding: 12px 0;
    border-bottom: 1px solid var(--color-border-light);

    &:hover {
      color: var(--color-burgundy);
    }
  }

  .auth-btn-mobile {
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 12px;
    font-size: 0.94rem;
  }

  .mobile-logged-box {
    display: flex;
    flex-direction: column;
    gap: 10px;

    .logged-user-info {
      display: flex;
      align-items: center;
      gap: 12px;
      padding: 10px 12px;
      background-color: var(--color-paper-silk);
      border: 1px solid var(--color-border-light);

      .logged-avatar {
        width: 32px;
        height: 32px;
        background-color: var(--color-burgundy);
        color: #F7F3EB;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        font-weight: 600;
      }

      .logged-name-group {
        display: flex;
        flex-direction: column;

        .logged-title {
          font-size: 0.72rem;
          color: var(--color-muted);
        }

        .logged-name {
          font-size: 0.9rem;
          font-weight: 600;
          color: var(--color-ink);
        }
      }
    }

    .mobile-account-actions {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 10px;
    }

    .mobile-act-btn {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 9px 12px;
      font-size: 0.86rem;
    }

    .btn-logout-mobile {
      background: transparent;
      border: 1px solid rgba(155, 29, 32, 0.35);
      color: var(--color-burgundy);
      padding: 10px;
      border-radius: var(--radius-xs);
      font-size: 0.88rem;
      cursor: pointer;
    }
  }
}

.drawer-slide-enter-active,
.drawer-slide-leave-active {
  transition: opacity 0.25s ease, transform 0.25s ease;
}

.drawer-slide-enter-from,
.drawer-slide-leave-to {
  opacity: 0;
  transform: translateY(-6px);
}
</style>
