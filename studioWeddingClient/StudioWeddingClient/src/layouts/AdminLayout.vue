<template>
  <q-layout view="lHh Lpr lFf" class="admin-shell">
    <!-- Pure White Editorial Topbar -->
    <q-header class="admin-topbar">
      <q-toolbar class="topbar-inner">
        <q-btn
          flat
          dense
          round
          icon="fa-solid fa-bars"
          aria-label="Mở trình đơn quản trị"
          class="menu-toggle-btn"
          @click="leftDrawerOpen = !leftDrawerOpen"
        />

        <div class="topbar-title-group">
          <h1 class="topbar-page-title font-serif">{{ currentPageTitle }}</h1>
          <span class="topbar-date">{{ formattedToday }}</span>
        </div>

        <q-space />

        <div class="topbar-actions">
          <router-link to="/trang-chu" target="_blank" class="visit-site-btn" title="Mở trang khách hàng">
            <i class="fa-solid fa-arrow-up-right-from-square"></i>
            <span class="desktop-label">Trang khách</span>
          </router-link>

          <q-btn-dropdown flat dense no-caps class="admin-user-dropdown">
            <template #label>
              <div class="admin-user-pill">
                <span class="admin-avatar">{{ userInitial }}</span>
                <div class="admin-user-meta desktop-label">
                  <span class="admin-name">{{ authStore.currentUser?.fullName || authStore.currentUser?.username }}</span>
                  <span class="admin-role">{{ primaryRoleLabel }}</span>
                </div>
              </div>
            </template>
            <q-list style="min-width: 196px">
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

    <!-- Pure White Atelier Sidebar -->
    <q-drawer v-model="leftDrawerOpen" show-if-above :width="236" class="admin-sidebar">
      <router-link to="/quan-tri-hy-su-studio/tong-quan" class="sidebar-brand">
        <svg class="brand-flower-logo" viewBox="0 0 24 24" width="32" height="32" fill="none" aria-hidden="true">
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

      <q-scroll-area class="sidebar-scroll">
        <nav class="nav-group" aria-label="Tổng quan">
          <div class="nav-group-label">Phân tích</div>
          <router-link to="/quan-tri-hy-su-studio/tong-quan" class="side-link" active-class="active">
            <i class="fa-solid fa-chart-pie nav-ico"></i>
            <span class="nav-txt">Tổng quan hiệu suất</span>
          </router-link>
        </nav>

        <nav class="nav-group" aria-label="Vận hành Studio">
          <div class="nav-group-label">Vận hành</div>

          <router-link
            v-if="authStore.hasPermission('BOOKING_VIEW')"
            to="/quan-tri-hy-su-studio/don-dat-lich"
            class="side-link"
            active-class="active"
          >
            <i class="fa-regular fa-calendar-check nav-ico"></i>
            <span class="nav-txt">Đơn đặt lịch</span>
            <span v-if="badges.pendingBookings > 0" class="nav-badge amber">{{ badges.pendingBookings }}</span>
          </router-link>

          <router-link
            v-if="authStore.hasPermission('BOOKING_VIEW')"
            to="/quan-tri-hy-su-studio/thanh-toan"
            class="side-link"
            active-class="active"
          >
            <i class="fa-solid fa-credit-card nav-ico"></i>
            <span class="nav-txt">Thanh toán &amp; cọc</span>
            <span v-if="badges.pendingPayments > 0" class="nav-badge amber">{{ badges.pendingPayments }}</span>
          </router-link>

          <router-link
            v-if="authStore.hasPermission('REVIEW_VIEW')"
            to="/quan-tri-hy-su-studio/danh-gia"
            class="side-link"
            active-class="active"
          >
            <i class="fa-regular fa-star nav-ico"></i>
            <span class="nav-txt">Duyệt đánh giá</span>
            <span v-if="badges.pendingReviews > 0" class="nav-badge">{{ badges.pendingReviews }}</span>
          </router-link>

          <router-link to="/quan-tri-hy-su-studio/tu-van" class="side-link" active-class="active">
            <i class="fa-regular fa-envelope nav-ico"></i>
            <span class="nav-txt">Yêu cầu tư vấn</span>
            <span v-if="badges.newContacts > 0" class="nav-badge">{{ badges.newContacts }}</span>
          </router-link>

          <router-link to="/quan-tri-hy-su-studio/khach-hang" class="side-link" active-class="active">
            <i class="fa-solid fa-users nav-ico"></i>
            <span class="nav-txt">Danh bạ khách hàng</span>
          </router-link>
        </nav>

        <nav class="nav-group" aria-label="Nội dung và Hình ảnh">
          <div class="nav-group-label">Nội dung &amp; Hình ảnh</div>

          <router-link
            v-if="authStore.hasPermission('PORTFOLIO_VIEW')"
            to="/quan-tri-hy-su-studio/album"
            class="side-link"
            active-class="active"
          >
            <i class="fa-regular fa-images nav-ico"></i>
            <span class="nav-txt">Album &amp; Thư viện ảnh</span>
          </router-link>

          <router-link
            to="/quan-tri-hy-su-studio/video"
            class="side-link"
            active-class="active"
          >
            <i class="fa-solid fa-film nav-ico"></i>
            <span class="nav-txt">Video cưới</span>
          </router-link>

          <router-link
            v-if="authStore.hasPermission('BANNER_VIEW')"
            to="/quan-tri-hy-su-studio/banner"
            class="side-link"
            active-class="active"
          >
            <i class="fa-solid fa-panorama nav-ico"></i>
            <span class="nav-txt">Banner trang chủ</span>
          </router-link>

          <router-link
            v-if="authStore.hasPermission('SERVICE_VIEW')"
            to="/quan-tri-hy-su-studio/dich-vu"
            class="side-link"
            active-class="active"
          >
            <i class="fa-solid fa-wand-magic-sparkles nav-ico"></i>
            <span class="nav-txt">Dịch vụ cưới</span>
          </router-link>

          <router-link
            v-if="authStore.hasPermission('PACKAGE_VIEW')"
            to="/quan-tri-hy-su-studio/goi-cuoi"
            class="side-link"
            active-class="active"
          >
            <i class="fa-solid fa-box-open nav-ico"></i>
            <span class="nav-txt">Gói cưới trọn gói</span>
          </router-link>

          <router-link
            to="/quan-tri-hy-su-studio/mau-thiep-cuoi"
            class="side-link"
            active-class="active"
          >
            <i class="fa-regular fa-envelope-open nav-ico"></i>
            <span class="nav-txt">Mẫu thiệp cưới</span>
          </router-link>
        </nav>

        <nav v-if="authStore.hasRole('ADMIN')" class="nav-group" aria-label="Hệ thống">
          <div class="nav-group-label">Hệ thống</div>

          <router-link
            to="/quan-tri-hy-su-studio/phan-quyen"
            class="side-link"
            active-class="active"
          >
            <i class="fa-solid fa-user-shield nav-ico"></i>
            <span class="nav-txt">Tài khoản &amp; Phân quyền</span>
          </router-link>
        </nav>
      </q-scroll-area>

      <div class="sidebar-footer">
        <button type="button" class="sidebar-logout-btn" @click="handleLogout">
          <i class="fa-solid fa-right-from-bracket"></i>
          <span>Đăng xuất</span>
        </button>
      </div>
    </q-drawer>

    <!-- Pure White Main Admin Canvas (Full-Width Responsive) -->
    <q-page-container class="admin-page-container">
      <div class="admin-content-inner">
        <router-view @refresh-badges="fetchAdminSession" />
      </div>
    </q-page-container>

    <!-- Trợ lý AI Quản trị (tách biệt hoàn toàn khỏi Chatbot User) -->
    <AdminChatBotWidget @refresh-badges="fetchAdminSession" />
  </q-layout>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useQuasar } from 'quasar'
import { useAuthStore } from '@/stores/authStore'
import adminService from '@/services/adminService'
import AdminChatBotWidget from '@/components/admin/AdminChatBotWidget.vue'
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

const primaryRoleLabel = computed(() => {
  const r = (authStore.userRoles[0] || 'ADMIN').toUpperCase()
  return r === 'ADMIN' ? 'Quản trị viên' : r === 'STAFF' ? 'Nhân viên Studio' : r
})

const formattedToday = computed(() =>
  new Intl.DateTimeFormat('vi-VN', {
    weekday: 'long',
    day: '2-digit',
    month: '2-digit',
    year: 'numeric'
  }).format(new Date())
)

const currentPageTitle = computed(() => {
  const path = route.path
  if (path.includes('/tong-quan')) return 'Tổng quan & Phân tích'
  if (path.includes('/don-dat-lich')) return 'Quản lý đơn đặt lịch'
  if (path.includes('/thanh-toan')) return 'Quản lý thanh toán & cọc'
  if (path.includes('/danh-gia')) return 'Kiểm duyệt đánh giá'
  if (path.includes('/khach-hang')) return 'Danh bạ khách hàng'
  if (path.includes('/tu-van')) return 'Yêu cầu tư vấn'
  if (path.includes('/album')) return 'Album & Thư viện hình ảnh'
  if (path.includes('/video')) return 'Quản lý Video cưới'
  if (path.includes('/banner')) return 'Banner & Ảnh trang chủ'
  if (path.includes('/dich-vu')) return 'Quản lý dịch vụ cưới'
  if (path.includes('/goi-cuoi')) return 'Quản lý gói cưới trọn gói'
  if (path.includes('/mau-thiep-cuoi')) return 'Mẫu thiệp cưới & Trang cưới cặp đôi'
  if (path.includes('/phan-quyen')) return 'Tài khoản & Phân quyền'
  return 'Hệ thống quản trị'
})

async function fetchAdminSession() {
  try {
    const res = await adminService.getMe()
    if (res.success) {
      if (res.badges) {
        badges.value = res.badges
      }
      authStore.syncRolesAndPermissions(res.roles || [], res.permissions || [])
      if (route.path.includes('/phan-quyen') && !authStore.hasRole('ADMIN')) {
        await router.replace('/quan-tri-hy-su-studio/tong-quan')
      }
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
    message: 'Đã đăng xuất khỏi cổng quản trị.',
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
  background-color: #ffffff;
  color: var(--color-ink);
}

.admin-topbar {
  background-color: #ffffff;
  color: var(--color-ink);
  border-bottom: 1px solid #ece6dd;
  box-shadow: none;

  .topbar-inner {
    min-height: 66px;
    padding: 0 22px;
  }

  .menu-toggle-btn {
    color: var(--color-ink);
    margin-right: 10px;
  }

  .topbar-title-group {
    display: flex;
    flex-direction: column;

    .topbar-page-title {
      margin: 0;
      font-size: 1.45rem;
      font-weight: 500;
      line-height: 1.15;
      color: var(--color-ink);
    }

    .topbar-date {
      font-size: 0.76rem;
      color: var(--color-muted);
      text-transform: capitalize;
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
    gap: 7px;
    padding: 7px 13px;
    border: 1px solid #e2dbd0;
    border-radius: var(--radius-xs);
    font-size: 0.82rem;
    font-weight: 500;
    color: var(--color-ink-soft);
    background: #ffffff;
    transition: border-color 0.2s ease, color 0.2s ease;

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
      color: #ffffff;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 600;
      font-size: 0.84rem;
    }

    .admin-user-meta {
      display: flex;
      flex-direction: column;
      text-align: left;

      .admin-name {
        font-size: 0.85rem;
        font-weight: 600;
        line-height: 1.2;
        color: var(--color-ink);
      }

      .admin-role {
        font-size: 0.72rem;
        color: var(--color-burgundy);
        font-weight: 500;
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
  background: #ffffff;
  color: var(--color-ink);
  border-right: 1px solid #ece6dd;
  display: flex;
  flex-direction: column;
}

.sidebar-brand {
  display: flex;
  align-items: center;
  gap: 11px;
  padding: 17px 20px;
  min-height: 66px;
  border-bottom: 1px solid #ece6dd;
  color: var(--color-ink);

  .brand-flower-logo {
    flex-shrink: 0;
  }

  .brand-name {
    font-size: 1.4rem;
    font-weight: 600;
    color: var(--color-ink);
    line-height: 1.1;
    white-space: nowrap;
  }
}

.sidebar-scroll {
  flex: 1;
  height: calc(100vh - 134px);
}

.nav-group {
  padding: 18px 12px 4px;

  .nav-group-label {
    font-size: 0.74rem;
    color: #9a948a;
    padding: 0 12px 8px;
    font-weight: 500;
  }
}

.side-link {
  position: relative;
  display: flex;
  align-items: center;
  gap: 11px;
  padding: 10px 12px;
  margin-bottom: 3px;
  border-radius: 6px;
  color: #46443e;
  font-size: 0.88rem;
  font-weight: 400;
  transition: background-color 0.18s ease, color 0.18s ease;

  .nav-ico {
    width: 18px;
    text-align: center;
    font-size: 0.9rem;
    color: #857e73;
    transition: color 0.18s ease;
  }

  .nav-txt {
    flex: 1;
  }

  .nav-badge {
    min-width: 20px;
    height: 20px;
    padding: 0 6px;
    border-radius: 99px;
    background: var(--color-burgundy);
    color: #ffffff;
    font-size: 0.7rem;
    font-weight: 600;
    display: inline-flex;
    align-items: center;
    justify-content: center;

    &.amber {
      background: #c98a3a;
    }
  }

  &:hover {
    background: #faf7f2;
    color: var(--color-ink);

    .nav-ico {
      color: var(--color-burgundy);
    }
  }

  &.active {
    background: #fdf3f3;
    color: var(--color-burgundy);
    font-weight: 600;

    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 7px;
      bottom: 7px;
      width: 3px;
      border-radius: 2px;
      background: var(--color-burgundy);
    }

    .nav-ico {
      color: var(--color-burgundy);
    }
  }
}

.sidebar-footer {
  padding: 14px 14px;
  border-top: 1px solid #ece6dd;

  .sidebar-logout-btn {
    width: 100%;
    padding: 9px 12px;
    border: 1px solid #e2dbd0;
    border-radius: 6px;
    background: #ffffff;
    color: var(--color-ink-soft);
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 8px;
    cursor: pointer;
    font-size: 0.85rem;
    font-weight: 500;
    transition: all 0.2s ease;

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
      background: #fdf3f3;
    }
  }
}

.admin-page-container {
  min-height: 100vh;
  background-color: #ffffff;
}

.admin-content-inner {
  width: 100%;
  max-width: none;
  padding: 16px 20px 18px;

  @media (max-width: 640px) {
    padding: 12px 10px;
  }
}
</style>
