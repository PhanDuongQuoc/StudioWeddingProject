<template>
  <q-layout view="lHh Lpr lFf" class="admin-shell">
    <!-- Top Header -->
    <q-header class="admin-topbar">
      <q-toolbar class="topbar-inner">
        <q-btn flat dense round icon="fa-solid fa-bars" aria-label="Menu" class="menu-toggle-btn"
          @click="leftDrawerOpen = !leftDrawerOpen" />

        <div class="topbar-title-group">
          <span class="topbar-page-title font-serif">{{ currentPageTitle }}</span>
          <span class="topbar-sub">Hỷ Sự Studio Admin Portal</span>
        </div>

        <q-space />

        <div class="topbar-actions">
          <router-link to="/trang-chu" target="_blank" class="visit-site-btn" title="Xem trang khách hàng">
            <i class="fa-solid fa-arrow-up-right-from-square"></i>
            <span class="desktop-label">Xem Website</span>
          </router-link>

          <q-btn-dropdown flat dense no-caps class="admin-user-dropdown">
            <template #label>
              <div class="admin-user-pill">
                <span class="admin-avatar">{{ userInitial }}</span>
                <div class="admin-user-meta desktop-label">
                  <span class="admin-name">{{ authStore.currentUser?.fullName || authStore.currentUser?.username
                    }}</span>
                  <span class="admin-role">{{ primaryRole }}</span>
                </div>
              </div>
            </template>
            <q-list style="min-width: 190px">
              <q-item clickable v-close-popup to="/quan-tri-hy-su-studio/tong-quan">
                <q-item-section avatar><q-icon name="fa-solid fa-chart-line" size="15px" /></q-item-section>
                <q-item-section>Tổng quan</q-item-section>
              </q-item>
              <q-item clickable v-close-popup to="/trang-chu">
                <q-item-section avatar><q-icon name="fa-solid fa-house" size="15px" /></q-item-section>
                <q-item-section>Về trang người dùng</q-item-section>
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
      </q-toolbar>
    </q-header>

    <!-- Left Sidebar Drawer -->
    <q-drawer v-model="leftDrawerOpen" show-if-above :width="236" class="admin-sidebar">
      <div class="sidebar-brand">
        <div class="brand-seal font-chinese">囍</div>
        <div class="brand-text">
          <span class="brand-name font-serif">Hỷ Sự Studio</span>
          <!-- <span class="brand-tag">MANAGEMENT CONSOLE</span> -->
        </div>
      </div>

      <q-scroll-area class="sidebar-scroll">
        <div class="nav-group">
          <div class="nav-group-label">TỔNG QUAN</div>
          <router-link to="/quan-tri-hy-su-studio/tong-quan" class="side-link" active-class="active">
            <i class="fa-solid fa-chart-pie nav-ico"></i>
            <span class="nav-txt">Dashboard Phân Tích</span>
          </router-link>
        </div>

        <div class="nav-group">
          <div class="nav-group-label">VẬN HÀNH STUDIO</div>

          <router-link v-if="authStore.hasPermission('BOOKING_VIEW')" to="/quan-tri-hy-su-studio/don-dat-lich"
            class="side-link" active-class="active">
            <i class="fa-regular fa-calendar-check nav-ico"></i>
            <span class="nav-txt">Đơn Đặt Lịch</span>
            <span v-if="badges.pendingBookings > 0" class="nav-badge warn">{{ badges.pendingBookings }}</span>
          </router-link>

          <router-link v-if="authStore.hasPermission('BOOKING_VIEW')" to="/quan-tri-hy-su-studio/thanh-toan"
            class="side-link" active-class="active">
            <i class="fa-solid fa-credit-card nav-ico"></i>
            <span class="nav-txt">Thanh Toán & Cọc</span>
            <span v-if="badges.pendingPayments > 0" class="nav-badge warn">{{ badges.pendingPayments }}</span>
          </router-link>

          <router-link v-if="authStore.hasPermission('REVIEW_VIEW')" to="/quan-tri-hy-su-studio/danh-gia"
            class="side-link" active-class="active">
            <i class="fa-regular fa-star nav-ico"></i>
            <span class="nav-txt">Duyệt Đánh Giá</span>
            <span v-if="badges.pendingReviews > 0" class="nav-badge">{{ badges.pendingReviews }}</span>
          </router-link>

          <router-link to="/quan-tri-hy-su-studio/tu-van" class="side-link" active-class="active">
            <i class="fa-regular fa-envelope nav-ico"></i>
            <span class="nav-txt">Yêu Cầu Tư Vấn</span>
            <span v-if="badges.newContacts > 0" class="nav-badge">{{ badges.newContacts }}</span>
          </router-link>

          <router-link to="/quan-tri-hy-su-studio/khach-hang" class="side-link" active-class="active">
            <i class="fa-solid fa-users nav-ico"></i>
            <span class="nav-txt">Khách Hàng</span>
          </router-link>
        </div>
      </q-scroll-area>

      <div class="sidebar-footer">
        <button type="button" class="sidebar-logout-btn" @click="handleLogout">
          <i class="fa-solid fa-right-from-bracket"></i>
          <span>Đăng xuất quản trị</span>
        </button>
      </div>
    </q-drawer>

    <!-- Main Admin Page Content -->
    <q-page-container class="admin-page-container">
      <div class="admin-content-inner">
        <router-view @refresh-badges="fetchAdminSession" />
      </div>
    </q-page-container>
  </q-layout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useQuasar } from 'quasar'
import { useAuthStore } from '@/stores/authStore'
import adminService from '@/services/adminService'
import type { AdminBadgeSummary } from '@/types/admin'

const route = useRoute()
const router = useRouter()
const $q = useQuasar()
const authStore = useAuthStore()

const leftDrawerOpen = ref(false)
const badges = ref<AdminBadgeSummary>({
  pendingBookings: 0,
  pendingPayments: 0,
  pendingReviews: 0,
  newContacts: 0
})

const userInitial = computed(() => {
  const name = authStore.currentUser?.fullName || authStore.currentUser?.username || 'A'
  return name.charAt(0).toUpperCase()
})

const primaryRole = computed(() => authStore.userRoles[0] || 'ADMIN')

const currentPageTitle = computed(() => {
  const path = route.path
  if (path.includes('/tong-quan')) return 'Dashboard Phân Tích & Thống Kê'
  if (path.includes('/don-dat-lich')) return 'Quản Lý Đơn Đặt Lịch'
  if (path.includes('/thanh-toan')) return 'Quản Lý Thanh Toán & Công Nợ'
  if (path.includes('/danh-gia')) return 'Kiểm Duyệt Đánh Giá Khách Hàng'
  if (path.includes('/khach-hang')) return 'Danh Bạ Khách Hàng'
  if (path.includes('/tu-van')) return 'Yêu Cầu Tư Vấn Từ Website'
  return 'Trang Quản Trị'
})

async function fetchAdminSession() {
  try {
    const res = await adminService.getMe()
    if (res.success && res.badges) {
      badges.value = res.badges
    }
  } catch (err: unknown) {
    const e = err as { response?: { status?: number } }
    if (e.response?.status === 401 || e.response?.status === 403) {
      authStore.logout()
      await router.replace('/dang-nhap-quan-tri-hy-su-studio')
    }
  }
}

async function handleLogout() {
  authStore.logout()
  $q.notify({
    type: 'info',
    message: 'Đã đăng xuất khỏi cổng Quản trị.',
    position: 'top',
    timeout: 2200
  })
  await router.push('/dang-nhap-quan-tri-hy-su-studio')
}

onMounted(() => {
  void fetchAdminSession()
})
</script>

<style scoped lang="scss">
.admin-shell {
  background-color: #f6f4f0;
  color: var(--color-ink);
}

.admin-topbar {
  background-color: #ffffff;
  color: var(--color-ink);
  border-bottom: 1px solid #e4ddd2;
  box-shadow: 0 2px 10px rgba(36, 36, 33, 0.04);

  .topbar-inner {
    min-height: 64px;
    padding: 0 20px;
  }

  .menu-toggle-btn {
    color: var(--color-ink);
    margin-right: 10px;
  }

  .topbar-title-group {
    display: flex;
    flex-direction: column;

    .topbar-page-title {
      font-size: 1.25rem;
      font-weight: 600;
      line-height: 1.2;
      color: var(--color-ink);
    }

    .topbar-sub {
      font-size: 0.74rem;
      color: var(--color-muted);
    }
  }

  .topbar-actions {
    display: flex;
    align-items: center;
    gap: 14px;
  }

  .visit-site-btn {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    padding: 6px 12px;
    border: 1px solid var(--color-border);
    border-radius: var(--radius-xs);
    font-size: 0.84rem;
    color: var(--color-ink-soft);
    background: #faf8f5;

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }

  .admin-user-pill {
    display: flex;
    align-items: center;
    gap: 10px;

    .admin-avatar {
      width: 32px;
      height: 32px;
      border-radius: 50%;
      background: var(--color-burgundy);
      color: #faf7f0;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 700;
      font-size: 0.88rem;
    }

    .admin-user-meta {
      display: flex;
      flex-direction: column;
      text-align: left;

      .admin-name {
        font-size: 0.86rem;
        font-weight: 600;
        line-height: 1.2;
        color: var(--color-ink);
      }

      .admin-role {
        font-size: 0.7rem;
        color: var(--color-burgundy);
        font-weight: 600;
      }
    }
  }

  .desktop-label {
    @media (max-width: 720px) {
      display: none !important;
    }
  }
}

:deep(.admin-sidebar) {
  background: linear-gradient(180deg, #1b2423 0%, #161b1b 100%);
  color: #f4efe6;
  display: flex;
  flex-direction: column;
}

.sidebar-brand {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 20px 18px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);

  .brand-seal {
    width: 38px;
    height: 38px;
    background: var(--color-burgundy);
    color: #faf7f0;
    border-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.25rem;
    flex-shrink: 0;
  }

  .brand-text {
    display: flex;
    flex-direction: column;

    .brand-name {
      font-size: 1.25rem;
      font-weight: 600;
      color: #faf7f0;
      line-height: 1.1;
    }

    .brand-tag {
      font-size: 0.65rem;
      letter-spacing: 1.4px;
      color: #c2b6a4;
      margin-top: 2px;
    }
  }
}

.sidebar-scroll {
  flex: 1;
  height: calc(100vh - 140px);
}

.nav-group {
  padding: 16px 12px 6px;

  .nav-group-label {
    font-size: 0.68rem;
    letter-spacing: 1.5px;
    color: #9b9284;
    padding: 0 10px 8px;
    font-weight: 600;
  }
}

.side-link {
  display: flex;
  align-items: center;
  gap: 11px;
  padding: 10px 12px;
  margin-bottom: 4px;
  border-radius: 4px;
  color: #dfd8cc;
  font-size: 0.9rem;
  transition: all 0.2s ease;

  .nav-ico {
    width: 18px;
    text-align: center;
    font-size: 0.92rem;
    opacity: 0.85;
  }

  .nav-txt {
    flex: 1;
  }

  .nav-badge {
    min-width: 20px;
    height: 20px;
    padding: 0 6px;
    border-radius: 12px;
    background: var(--color-burgundy);
    color: #fff;
    font-size: 0.72rem;
    font-weight: 700;
    display: inline-flex;
    align-items: center;
    justify-content: center;

    &.warn {
      background: #c87b1a;
    }
  }

  &:hover {
    background: rgba(255, 255, 255, 0.08);
    color: #ffffff;
  }

  &.active {
    background: var(--color-burgundy);
    color: #ffffff;
    font-weight: 600;

    .nav-badge {
      background: #faf7f0;
      color: var(--color-burgundy);
    }
  }
}

.sidebar-footer {
  padding: 14px 12px;
  border-top: 1px solid rgba(255, 255, 255, 0.08);

  .sidebar-logout-btn {
    width: 100%;
    padding: 10px 12px;
    border: 1px solid rgba(255, 255, 255, 0.16);
    border-radius: 4px;
    background: rgba(255, 255, 255, 0.04);
    color: #f1dede;
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 8px;
    cursor: pointer;
    font-size: 0.88rem;
    transition: all 0.2s;

    &:hover {
      background: rgba(142, 41, 41, 0.45);
      border-color: var(--color-burgundy);
      color: #fff;
    }
  }
}

.admin-page-container {
  min-height: 100vh;
}

.admin-content-inner {
  width: 100%;
  max-width: none;
  padding: 16px 20px 28px;

  @media (max-width: 640px) {
    padding: 14px 12px;
  }
}
</style>
