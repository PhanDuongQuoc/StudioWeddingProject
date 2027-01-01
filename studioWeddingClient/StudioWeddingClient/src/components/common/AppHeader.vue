<template>
  <header class="app-header">
    <div class="studio-container header-outer">
      <div class="header-pill-shell">
        <!-- Brand Signature -->
        <router-link to="/trang-chu" class="brand-logo" @click="mobileMenuOpen = false">
          <svg class="flower-icon" viewBox="0 0 24 24" width="26" height="26" fill="none" aria-hidden="true">
            <circle cx="12" cy="12" r="11" fill="#B82948" stroke="#FAF6F4" stroke-width="0.75" />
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
          <span class="brand-name font-serif">Hỷ Sự Studio</span>
        </router-link>

        <!-- Desktop Navigation -->
        <nav class="desktop-nav" aria-label="Điều hướng chính">
          <router-link to="/trang-chu" class="nav-link" active-class="active">Trang chủ</router-link>
          <router-link to="/gioi-thieu" class="nav-link" active-class="active">Giới thiệu</router-link>
          <router-link to="/album" class="nav-link" active-class="active">Album</router-link>
          <router-link to="/video-cuoi" class="nav-link" active-class="active">Video cưới</router-link>
          <router-link to="/dich-vu" class="nav-link" active-class="active">Dịch vụ</router-link>
          <router-link to="/goi-cuoi" class="nav-link" active-class="active">Gói cưới</router-link>
          <router-link to="/mau-thiep-cuoi" class="nav-link" active-class="active">Thiệp cưới</router-link>
          <router-link to="/tra-cuu" class="nav-link" active-class="active">Tra cứu đơn</router-link>
          <router-link to="/lien-he" class="nav-link" active-class="active">Liên hệ</router-link>
        </nav>

        <!-- Utility Actions -->
        <div class="header-right">
        <NotificationBellPopover />

        <router-link to="/dat-lich" class="cart-icon-btn" aria-label="Giỏ đặt lịch cưới" title="Giỏ đặt lịch cưới">
          <i class="fa-solid fa-bag-shopping"></i>
          <span v-if="cartStore.totalQuantity > 0" class="cart-badge">{{ cartStore.totalQuantity }}</span>
        </router-link>

        <!-- Authenticated User Menu -->
        <div v-if="authStore.isAuthenticated" class="user-auth-menu">
          <q-btn-dropdown
            flat
            dense
            no-caps
            no-icon-animation
            dropdown-icon="none"
            class="user-dropdown-btn"
            content-class="vintage-menu-popup"
          >
            <template #label>
              <div class="user-pill">
                <span class="user-avatar">{{ userInitials }}</span>
                <span class="user-name desktop-only">{{ authStore.currentUser?.fullName || authStore.currentUser?.username }}</span>
                <i class="fa-solid fa-chevron-down user-pill-chevron desktop-only" aria-hidden="true"></i>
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
              <q-item clickable v-close-popup to="/thiep-cuoi-cua-toi">
                <q-item-section avatar>
                  <q-icon name="fa-regular fa-envelope-open" size="15px" />
                </q-item-section>
                <q-item-section>Thiệp cưới của tôi</q-item-section>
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
    </div>

    <!-- Left-Edge Off-Canvas Drawer for Mobile & iPad -->
    <Teleport to="body">
      <transition name="backdrop-fade">
        <div
          v-if="mobileMenuOpen"
          class="mobile-drawer-backdrop"
          aria-hidden="true"
          @click="mobileMenuOpen = false"
        ></div>
      </transition>

      <transition name="drawer-left-slide">
        <aside
          v-if="mobileMenuOpen"
          class="mobile-left-drawer"
          role="dialog"
          aria-modal="true"
          aria-label="Trình đơn điều hướng"
        >
          <!-- Drawer Darkroom Brand Header -->
          <div class="drawer-head">
            <router-link to="/trang-chu" class="drawer-brand" @click="mobileMenuOpen = false">
              <svg class="flower-icon" viewBox="0 0 24 24" width="24" height="24" fill="none" aria-hidden="true">
                <circle cx="12" cy="12" r="11" fill="#B82948" stroke="#FAF6F4" stroke-width="0.75" />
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
              <div class="drawer-brand-text">
                <span class="drawer-brand-name font-serif">Hỷ Sự Studio</span>
                <span class="drawer-brand-sub">SÀI GÒN · 1998</span>
              </div>
            </router-link>

            <button
              type="button"
              class="drawer-close-btn"
              aria-label="Đóng trình đơn"
              @click="mobileMenuOpen = false"
            >
              <i class="fa-solid fa-xmark"></i>
            </button>
          </div>

          <!-- Scrollable Editorial Links -->
          <nav class="drawer-links-scroll" aria-label="Điều hướng di động">
            <router-link to="/trang-chu" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">01</span>
              <span class="link-txt font-serif">Trang chủ</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/gioi-thieu" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">02</span>
              <span class="link-txt font-serif">Giới thiệu</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/album" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">03</span>
              <span class="link-txt font-serif">Album ảnh</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/video-cuoi" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">04</span>
              <span class="link-txt font-serif">Video cưới</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/dich-vu" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">05</span>
              <span class="link-txt font-serif">Dịch vụ</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/goi-cuoi" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">06</span>
              <span class="link-txt font-serif">Gói cưới</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/mau-thiep-cuoi" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">07</span>
              <span class="link-txt font-serif">Thiệp cưới online</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/dat-lich" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">08</span>
              <span class="link-txt font-serif">Giỏ đặt lịch</span>
              <span v-if="cartStore.totalQuantity > 0" class="drawer-cart-pill">{{ cartStore.totalQuantity }}</span>
              <i v-else class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/tra-cuu" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">09</span>
              <span class="link-txt font-serif">Tra cứu đơn đặt</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
            <router-link to="/lien-he" class="drawer-nav-link" active-class="active" @click="mobileMenuOpen = false">
              <span class="link-idx">10</span>
              <span class="link-txt font-serif">Liên hệ tư vấn</span>
              <i class="fa-solid fa-chevron-right link-arrow"></i>
            </router-link>
          </nav>

          <!-- Pinned Bottom Account Footer -->
          <div class="drawer-footer">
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
                <router-link to="/tai-khoan" class="drawer-act-btn" @click="mobileMenuOpen = false">
                  <i class="fa-regular fa-id-card"></i>
                  <span>Tài khoản</span>
                </router-link>
                <router-link to="/don-dat-cua-toi" class="drawer-act-btn" @click="mobileMenuOpen = false">
                  <i class="fa-regular fa-calendar-check"></i>
                  <span>Lịch đặt</span>
                </router-link>
              </div>

              <router-link
                v-if="authStore.isAdminOrStaff"
                to="/quan-tri-hy-su-studio"
                class="drawer-act-btn admin-link"
                @click="mobileMenuOpen = false"
              >
                <i class="fa-solid fa-gauge"></i>
                <span>Trang quản trị</span>
              </router-link>

              <button type="button" class="btn-logout-mobile" @click="handleLogout">
                <i class="fa-solid fa-right-from-bracket"></i>
                <span>Đăng xuất</span>
              </button>
            </div>
          </div>
        </aside>
      </transition>
    </Teleport>
  </header>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/authStore'
import { useBookingCartStore } from '@/stores/bookingCartStore'
import NotificationBellPopover from '@/components/common/NotificationBellPopover.vue'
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

function onKeydown(e: KeyboardEvent) {
  if (e.key === 'Escape' && mobileMenuOpen.value) {
    mobileMenuOpen.value = false
  }
}

watch(mobileMenuOpen, (open) => {
  document.body.style.overflow = open ? 'hidden' : ''
})

onMounted(() => {
  window.addEventListener('keydown', onKeydown)
})

onUnmounted(() => {
  window.removeEventListener('keydown', onKeydown)
  document.body.style.overflow = ''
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
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 1000;
  padding: 12px 0 6px;
  width: 100%;
  background: transparent;
  pointer-events: none;
}

.header-outer {
  width: 100%;
}

.header-pill-shell {
  pointer-events: auto;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  width: 100%;
  padding: 9px 18px;
  background-color: rgba(255, 255, 255, 0.92);
  backdrop-filter: blur(16px);
  border: 1px solid rgba(235, 224, 226, 0.9);
  border-radius: 999px;
  box-shadow: var(--shadow-pill);

  @media (max-width: 768px) {
    padding: 9px 14px;
    gap: 10px;
  }
}

.brand-logo {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  color: var(--color-ink);
  flex-shrink: 0;

  .flower-icon {
    flex-shrink: 0;
  }

  .brand-name {
    font-size: clamp(1.25rem, 2.2vw, 1.5rem);
    font-weight: 600;
    letter-spacing: 0.01em;
    color: var(--color-ink);
    white-space: nowrap;
  }
}

.desktop-nav {
  display: flex;
  align-items: center;
  gap: clamp(10px, 1.3vw, 20px);
  min-width: 0;

  @media (max-width: 1180px) {
    display: none;
  }

  .nav-link {
    display: inline-flex;
    align-items: center;
    gap: 5px;
    font-size: clamp(0.8rem, 0.88vw, 0.85rem);
    font-weight: 400;
    color: var(--color-ink-soft);
    position: relative;
    padding: 7px 0;
    white-space: nowrap;
    transition: color 0.2s ease;
    outline: none;

    .nav-home-ico {
      font-size: 0.78rem;
      opacity: 0.82;
    }

    &::after {
      content: '';
      position: absolute;
      bottom: 1px;
      left: 0;
      width: 100%;
      height: 2px;
      border-radius: 2px;
      background-color: var(--color-burgundy);
      transform: scaleX(0);
      transform-origin: right;
      transition: transform 0.26s cubic-bezier(0.22, 1, 0.36, 1);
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
      font-weight: 600;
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
  gap: 6px;
  flex-shrink: 0;

  .desktop-only {
    @media (max-width: 1180px) {
      display: none !important;
    }
  }

  .cart-icon-btn {
    position: relative;
    color: var(--color-ink-soft);
    width: 36px;
    height: 36px;
    border-radius: 50%;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    font-size: 0.96rem;
    transition: color 0.2s ease, background-color 0.2s ease;

    &:hover {
      color: var(--color-burgundy);
      background-color: var(--color-blush-soft);
    }

    .cart-badge {
      position: absolute;
      top: 1px;
      right: 1px;
      min-width: 17px;
      height: 17px;
      padding: 0 4px;
      border-radius: 99px;
      background-color: var(--color-burgundy);
      color: #FFFFFF;
      font-size: 0.65rem;
      font-weight: 600;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }

  .header-auth-btn {
    display: inline-flex;
    align-items: center;
    font-size: 0.83rem;
    font-weight: 500;
    color: #FFFFFF;
    background-color: var(--color-burgundy);
    padding: 8px 18px;
    border-radius: 999px;
    border: 1px solid var(--color-burgundy);
    box-shadow: 0 6px 16px rgba(184, 41, 72, 0.2);
    transition: background-color 0.2s ease;

    &:hover {
      background-color: var(--color-burgundy-dark);
      color: #FFFFFF;
    }
  }

  .user-auth-menu {
    display: inline-flex;
    align-items: center;

    .user-dropdown-btn {
      padding: 0;
      min-height: 0;
      min-width: 0;
      border-radius: 999px;

      :deep(.q-btn__content) {
        gap: 0;
        flex-wrap: nowrap;
      }

      :deep(.q-btn-dropdown__arrow) {
        display: none;
      }
    }

    .user-pill {
      display: inline-flex;
      align-items: center;
      gap: 7px;
      padding: 3px 11px 3px 3px;
      background-color: #FAF6F7;
      border: 1px solid var(--color-border);
      border-radius: 999px;
      color: var(--color-ink);
      transition: border-color 0.2s ease, background-color 0.2s ease;

      &:hover {
        border-color: var(--color-blush-border);
        background-color: var(--color-blush-soft);
      }

      @media (max-width: 1180px) {
        padding: 2px;
        border-radius: 50%;
      }

      .user-avatar {
        width: 28px;
        height: 28px;
        background-color: var(--color-burgundy);
        color: #FFFFFF;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 0.78rem;
        font-weight: 600;
        flex-shrink: 0;
      }

      .user-name {
        font-size: 0.8rem;
        font-weight: 500;
        max-width: 96px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
      }

      .user-pill-chevron {
        font-size: 0.64rem;
        color: var(--color-ink-soft);
        margin-left: 1px;
        flex-shrink: 0;
      }
    }
  }

  .mobile-menu-btn {
    display: none;
    background: #FAF6F7;
    border: 1px solid var(--color-border);
    border-radius: 50%;
    cursor: pointer;
    color: var(--color-ink);
    width: 38px;
    height: 38px;
    font-size: 1rem;

    @media (max-width: 1180px) {
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }
  }
}

// Left-Edge Slide-In Off-Canvas Drawer (Mobile & iPad)
.mobile-drawer-backdrop {
  position: fixed;
  inset: 0;
  z-index: 2400;
  background-color: rgba(17, 34, 32, 0.56);
  backdrop-filter: blur(3px);
}

.mobile-left-drawer {
  position: fixed;
  top: 0;
  left: 0;
  bottom: 0;
  z-index: 2500;
  width: min(332px, 84vw);
  height: 100dvh;
  background-color: var(--color-paper);
  border-right: 1px solid var(--color-border);
  box-shadow: 16px 0 44px rgba(17, 34, 32, 0.24);
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.drawer-head {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 18px 20px;
  background-color: #FFFFFF;
  border-bottom: 1px solid var(--color-border-light);

  .drawer-brand {
    display: inline-flex;
    align-items: center;
    gap: 11px;
    text-decoration: none;

    .drawer-brand-text {
      display: flex;
      flex-direction: column;
      line-height: 1.1;

      .drawer-brand-name {
        font-size: 1.35rem;
        font-weight: 600;
        color: var(--color-ink);
        letter-spacing: 0.01em;
      }

      .drawer-brand-sub {
        font-size: 0.64rem;
        letter-spacing: 0.16em;
        color: var(--color-burgundy);
        margin-top: 3px;
      }
    }
  }

  .drawer-close-btn {
    width: 34px;
    height: 34px;
    border-radius: 50%;
    border: 1px solid var(--color-border);
    background: var(--color-blush-soft);
    color: var(--color-burgundy);
    font-size: 0.96rem;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    cursor: pointer;
    transition: background-color 0.2s ease, color 0.2s ease;

    &:hover {
      background-color: var(--color-burgundy);
      border-color: var(--color-burgundy);
      color: #FFFFFF;
    }
  }
}

.drawer-links-scroll {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  padding: 10px 0;
  display: flex;
  flex-direction: column;

  .drawer-nav-link {
    position: relative;
    display: flex;
    align-items: center;
    gap: 14px;
    padding: 13px 20px;
    border-bottom: 1px solid var(--color-border-light);
    color: var(--color-ink);
    text-decoration: none;
    transition: background-color 0.2s ease, color 0.2s ease, padding-left 0.2s ease;

    &:last-child {
      border-bottom: none;
    }

    .link-idx {
      font-size: 0.7rem;
      letter-spacing: 0.14em;
      color: var(--color-muted);
      font-weight: 500;
      width: 22px;
    }

    .link-txt {
      flex: 1;
      font-size: 1.24rem;
      font-weight: 500;
      line-height: 1.2;
    }

    .link-arrow {
      font-size: 0.7rem;
      color: var(--color-border-dark);
      transition: transform 0.2s ease, color 0.2s ease;
    }

    .drawer-cart-pill {
      min-width: 22px;
      height: 22px;
      padding: 0 7px;
      border-radius: 99px;
      background-color: var(--color-burgundy);
      color: #F7F3EB;
      font-size: 0.72rem;
      font-weight: 600;
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }

    &:hover {
      background-color: var(--color-paper-silk);
      color: var(--color-burgundy);

      .link-arrow {
        color: var(--color-burgundy);
        transform: translateX(3px);
      }
    }

    &.active {
      background-color: #FDF3F3;
      color: var(--color-burgundy);
      padding-left: 24px;

      &::before {
        content: '';
        position: absolute;
        left: 0;
        top: 6px;
        bottom: 6px;
        width: 3px;
        background-color: var(--color-burgundy);
      }

      .link-idx,
      .link-arrow {
        color: var(--color-burgundy);
      }
    }
  }
}

.drawer-footer {
  flex-shrink: 0;
  padding: 16px 18px 20px;
  background-color: var(--color-paper-silk);
  border-top: 1px solid var(--color-border);

  .auth-btn-mobile {
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 12px;
    font-size: 0.9rem;
  }

  .mobile-logged-box {
    display: flex;
    flex-direction: column;
    gap: 9px;

    .logged-user-info {
      display: flex;
      align-items: center;
      gap: 11px;
      padding: 9px 11px;
      background-color: var(--color-paper-light);
      border: 1px solid var(--color-border-light);

      .logged-avatar {
        width: 34px;
        height: 34px;
        background-color: var(--color-burgundy);
        color: #F7F3EB;
        border-radius: 50%;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 0.88rem;
        font-weight: 600;
        flex-shrink: 0;
      }

      .logged-name-group {
        display: flex;
        flex-direction: column;
        min-width: 0;

        .logged-title {
          font-size: 0.68rem;
          letter-spacing: 0.06em;
          text-transform: uppercase;
          color: var(--color-muted);
        }

        .logged-name {
          font-size: 0.88rem;
          font-weight: 600;
          color: var(--color-ink);
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }
      }
    }

    .mobile-account-actions {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 8px;
    }

    .drawer-act-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 7px;
      padding: 8px 10px;
      background-color: var(--color-paper-light);
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      color: var(--color-ink);
      font-size: 0.8rem;
      font-weight: 500;
      text-decoration: none;
      transition: all 0.2s ease;

      &:hover {
        border-color: var(--color-burgundy);
        color: var(--color-burgundy);
      }

      &.admin-link {
        width: 100%;
        background-color: var(--color-burgundy);
        border-color: var(--color-burgundy);
        color: #FFFFFF;
        border-radius: 999px;

        &:hover {
          background-color: var(--color-burgundy-dark);
          color: #FFFFFF;
        }
      }
    }

    .btn-logout-mobile {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 7px;
      background: transparent;
      border: 1px solid rgba(155, 29, 32, 0.35);
      color: var(--color-burgundy);
      padding: 8px 10px;
      border-radius: var(--radius-xs);
      font-family: var(--font-sans);
      font-size: 0.82rem;
      font-weight: 500;
      cursor: pointer;
      transition: background-color 0.2s ease;

      &:hover {
        background-color: rgba(155, 29, 32, 0.08);
      }
    }
  }
}

.backdrop-fade-enter-active,
.backdrop-fade-leave-active {
  transition: opacity 0.26s ease;
}

.backdrop-fade-enter-from,
.backdrop-fade-leave-to {
  opacity: 0;
}

.drawer-left-slide-enter-active,
.drawer-left-slide-leave-active {
  transition: transform 0.3s cubic-bezier(0.22, 1, 0.36, 1);
}

.drawer-left-slide-enter-from,
.drawer-left-slide-leave-to {
  transform: translateX(-100%);
}
</style>
