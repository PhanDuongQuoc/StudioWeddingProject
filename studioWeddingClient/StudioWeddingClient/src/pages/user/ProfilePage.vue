<template>
  <div class="profile-page">
    <!-- Breadcrumb Bar -->
    <section class="page-breadcrumb-bar">
      <div class="studio-container">
        <nav class="breadcrumb-trail" aria-label="Breadcrumb">
          <router-link to="/trang-chu">Trang chủ</router-link>
          <span class="sep">/</span>
          <span class="current-crumb">Tài khoản của tôi</span>
        </nav>
      </div>
    </section>

    <div class="studio-container page-body">
      <VintageLoading v-if="isLoading" text="Đang mở hồ sơ thành viên..." />

      <div v-else class="profile-layout">
        <!-- Left Member Dossier Sidebar -->
        <aside class="profile-sidebar">
          <div class="avatar-header">
            <div class="big-avatar font-serif">{{ avatarLetter }}</div>
            <h2 class="user-fullname font-serif">{{ profile?.fullName || authStore.currentUser?.username }}</h2>
            <p class="user-email">{{ profile?.email }}</p>
            <span class="member-since">Thành viên từ {{ formatDate(profile?.createdAt) }}</span>
          </div>

          <div class="stats-grid">
            <div class="stat-box">
              <span class="stat-val font-serif">{{ profile?.totalBookings ?? 0 }}</span>
              <span class="stat-lbl">Đơn đặt</span>
            </div>
            <div class="stat-box">
              <span class="stat-val font-serif">{{ profile?.completedBookings ?? 0 }}</span>
              <span class="stat-lbl">Hoàn thành</span>
            </div>
            <div class="stat-box">
              <span class="stat-val font-serif">{{ profile?.totalReviews ?? 0 }}</span>
              <span class="stat-lbl">Đánh giá</span>
            </div>
          </div>

          <nav class="side-nav">
            <button
              type="button"
              class="side-nav-item"
              :class="{ active: activeTab === 'info' }"
              @click="activeTab = 'info'"
            >
              <i class="fa-regular fa-id-card"></i>
              <span>Hồ sơ cá nhân</span>
            </button>
            <button
              type="button"
              class="side-nav-item"
              :class="{ active: activeTab === 'password' }"
              @click="activeTab = 'password'"
            >
              <i class="fa-solid fa-key"></i>
              <span>Đổi mật khẩu</span>
            </button>
            <router-link to="/don-dat-cua-toi" class="side-nav-item">
              <i class="fa-regular fa-calendar-check"></i>
              <span>Lịch đặt của tôi</span>
            </router-link>
            <router-link to="/dat-lich" class="side-nav-item">
              <i class="fa-solid fa-bag-shopping"></i>
              <span>Giỏ đặt lịch cưới</span>
            </router-link>
          </nav>
        </aside>

        <!-- Right Stationery Content Panel -->
        <section class="profile-content">
          <!-- Tab 1: Profile Info -->
          <div v-if="activeTab === 'info'">
            <div class="panel-header">
              <span class="sub-tag">HỒ SƠ THÀNH VIÊN · 個人檔案</span>
              <h1 class="panel-title font-serif">Thông Tin Khách Hàng</h1>
              <p class="panel-desc">
                Thông tin này sẽ được tự động điền sẵn mỗi khi hai bạn đặt lịch gói cưới hoặc dịch vụ tại Hỷ Sự Studio.
              </p>
            </div>

            <form @submit.prevent="handleSaveProfile" class="profile-form">
              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label">Tên đăng nhập</label>
                  <input :value="profile?.username" type="text" class="editorial-input readonly" disabled />
                </div>
                <div class="form-field">
                  <label class="field-label">Email</label>
                  <input :value="profile?.email" type="email" class="editorial-input readonly" disabled />
                </div>
              </div>

              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label">Họ và tên <span class="req">*</span></label>
                  <input
                    v-model="profileForm.fullName"
                    type="text"
                    required
                    class="editorial-input"
                    placeholder="Nguyễn Văn A"
                  />
                </div>
                <div class="form-field">
                  <label class="field-label">Số điện thoại / Zalo <span class="req">*</span></label>
                  <input
                    v-model="profileForm.phone"
                    type="tel"
                    required
                    class="editorial-input"
                    placeholder="0901234567"
                  />
                </div>
              </div>

              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label">Ngày sinh</label>
                  <input v-model="profileForm.dateOfBirth" type="date" class="editorial-input" />
                </div>
                <div class="form-field">
                  <label class="field-label">Địa chỉ</label>
                  <input
                    v-model="profileForm.address"
                    type="text"
                    class="editorial-input"
                    placeholder="Số nhà, quận/huyện, tỉnh/thành phố"
                  />
                </div>
              </div>

              <div class="form-field">
                <label class="field-label">Ghi chú sở thích / phong cách cưới</label>
                <textarea
                  v-model="profileForm.note"
                  rows="3"
                  class="editorial-textarea"
                  placeholder="Ví dụ: Yêu thích tone màu film Hong Kong cổ điển, chụp ngoại cảnh..."
                ></textarea>
              </div>

              <div class="form-actions">
                <button type="submit" class="btn-vintage submit-btn" :disabled="isSaving">
                  <i class="fa-regular fa-floppy-disk"></i>
                  <span>{{ isSaving ? 'Đang lưu...' : 'Lưu Thay Đổi' }}</span>
                </button>
              </div>
            </form>
          </div>

          <!-- Tab 2: Change Password -->
          <div v-else>
            <div class="panel-header">
              <span class="sub-tag">BẢO MẬT TÀI KHOẢN · 帳號安全</span>
              <h1 class="panel-title font-serif">Đổi Mật Khẩu</h1>
              <p class="panel-desc">Đặt mật khẩu mạnh tối thiểu 6 ký tự để bảo vệ tài khoản và lịch đặt của bạn.</p>
            </div>

            <form @submit.prevent="handleChangePassword" class="profile-form narrow-form">
              <div class="form-field">
                <label class="field-label">Mật khẩu hiện tại <span class="req">*</span></label>
                <input
                  v-model="passwordForm.currentPassword"
                  type="password"
                  required
                  class="editorial-input"
                  placeholder="Nhập mật khẩu hiện tại"
                />
              </div>

              <div class="form-field">
                <label class="field-label">Mật khẩu mới <span class="req">*</span></label>
                <input
                  v-model="passwordForm.newPassword"
                  type="password"
                  required
                  minlength="6"
                  class="editorial-input"
                  placeholder="Tối thiểu 6 ký tự"
                />
              </div>

              <div class="form-field">
                <label class="field-label">Xác nhận mật khẩu mới <span class="req">*</span></label>
                <input
                  v-model="passwordForm.confirmPassword"
                  type="password"
                  required
                  minlength="6"
                  class="editorial-input"
                  placeholder="Nhập lại mật khẩu mới"
                />
              </div>

              <div class="form-actions">
                <button type="submit" class="btn-vintage submit-btn" :disabled="isChangingPwd">
                  <i class="fa-solid fa-shield-halved"></i>
                  <span>{{ isChangingPwd ? 'Đang cập nhật...' : 'Cập Nhật Mật Khẩu' }}</span>
                </button>
              </div>
            </form>
          </div>
        </section>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import VintageLoading from '@/components/common/VintageLoading.vue'
import { useAuthStore } from '@/stores/authStore'
import profileService from '@/services/profileService'
import type { CustomerProfile } from '@/types/profile'

const $q = useQuasar()
const authStore = useAuthStore()

const isLoading = ref(true)
const isSaving = ref(false)
const isChangingPwd = ref(false)
const activeTab = ref<'info' | 'password'>('info')
const profile = ref<CustomerProfile | null>(null)

const profileForm = reactive({
  fullName: '',
  phone: '',
  address: '',
  dateOfBirth: '',
  note: ''
})

const passwordForm = reactive({
  currentPassword: '',
  newPassword: '',
  confirmPassword: ''
})

const avatarLetter = computed(() => {
  const name = profile.value?.fullName || authStore.currentUser?.fullName || authStore.currentUser?.username || 'U'
  return name.charAt(0).toUpperCase()
})

const formatDate = (iso?: string | null) => {
  if (!iso) return ''
  return new Date(iso).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })
}

async function fetchProfile() {
  isLoading.value = true
  try {
    const res = await profileService.getMyProfile()
    if (res.success && res.profile) {
      profile.value = res.profile
      profileForm.fullName = res.profile.fullName || ''
      profileForm.phone = res.profile.phone || ''
      profileForm.address = res.profile.address || ''
      profileForm.dateOfBirth = res.profile.dateOfBirth || ''
      profileForm.note = res.profile.note || ''
    }
  } catch (err) {
    console.error('Lỗi tải hồ sơ:', err)
    $q.notify({ type: 'negative', message: 'Không thể tải hồ sơ cá nhân.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

async function handleSaveProfile() {
  isSaving.value = true
  try {
    const res = await profileService.updateMyProfile({
      fullName: profileForm.fullName.trim(),
      phone: profileForm.phone.trim(),
      address: profileForm.address.trim() || null,
      dateOfBirth: profileForm.dateOfBirth || null,
      note: profileForm.note.trim() || null
    })

    if (res.success && res.profile) {
      profile.value = res.profile
      authStore.updateUserFullName(res.profile.fullName)
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Cập nhật hồ sơ thất bại.',
      position: 'top'
    })
  } finally {
    isSaving.value = false
  }
}

async function handleChangePassword() {
  if (passwordForm.newPassword !== passwordForm.confirmPassword) {
    $q.notify({ type: 'warning', message: 'Mật khẩu xác nhận không khớp.', position: 'top' })
    return
  }

  isChangingPwd.value = true
  try {
    const res = await profileService.changePassword({
      currentPassword: passwordForm.currentPassword,
      newPassword: passwordForm.newPassword,
      confirmPassword: passwordForm.confirmPassword
    })

    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      passwordForm.currentPassword = ''
      passwordForm.newPassword = ''
      passwordForm.confirmPassword = ''
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({
      type: 'negative',
      message: e.response?.data?.message || 'Đổi mật khẩu thất bại.',
      position: 'top'
    })
  } finally {
    isChangingPwd.value = false
  }
}

onMounted(() => {
  void fetchProfile()
})
</script>

<style scoped lang="scss">
.profile-page {
  min-height: 82vh;
  padding-bottom: 88px;
  background-color: var(--color-paper);
  color: var(--color-ink);
}

.page-breadcrumb-bar {
  background-color: var(--color-paper-light);
  border-bottom: 1px solid var(--color-border-light);
  padding: 13px 0;
}

.page-body {
  padding-top: clamp(28px, 4.5vw, 48px);
}

.profile-layout {
  display: grid;
  grid-template-columns: 310px minmax(0, 1fr);
  gap: 32px;
  align-items: start;

  @media (max-width: 920px) {
    grid-template-columns: 1fr;
  }
}

.profile-sidebar {
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  overflow: hidden;

  .avatar-header {
    text-align: center;
    padding: 28px 20px 24px;
    background-color: var(--color-film-dark);
    color: var(--color-ivory-on-dark);

    .big-avatar {
      width: 66px;
      height: 66px;
      margin: 0 auto 12px;
      border-radius: 50%;
      background: var(--color-burgundy);
      border: 1.5px solid rgba(244, 239, 229, 0.35);
      color: var(--color-ivory-on-dark);
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.85rem;
      font-weight: 500;
    }

    .user-fullname {
      margin: 0 0 4px;
      font-size: 1.5rem;
      font-weight: 500;
      color: var(--color-ivory-on-dark);
    }

    .user-email {
      margin: 0 0 8px;
      font-size: 0.82rem;
      color: var(--color-muted-on-dark);
    }

    .member-since {
      font-size: 0.72rem;
      letter-spacing: 0.1em;
      color: var(--color-amber);
    }
  }

  .stats-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    border-bottom: 1px solid var(--color-border-light);
    text-align: center;

    .stat-box {
      padding: 16px 8px;
      display: flex;
      flex-direction: column;
      border-right: 1px solid var(--color-border-light);

      &:last-child {
        border-right: none;
      }

      .stat-val {
        font-size: 1.55rem;
        font-weight: 600;
        color: var(--color-burgundy);
        line-height: 1.1;
      }

      .stat-lbl {
        font-size: 0.72rem;
        color: var(--color-muted);
        margin-top: 4px;
      }
    }
  }

  .side-nav {
    display: flex;
    flex-direction: column;
    padding: 14px;
    gap: 4px;

    .side-nav-item {
      display: flex;
      align-items: center;
      gap: 11px;
      padding: 11px 14px;
      border: none;
      border-left: 3px solid transparent;
      background: transparent;
      color: var(--color-ink-soft);
      font-family: var(--font-sans);
      font-size: 0.88rem;
      cursor: pointer;
      text-align: left;
      transition: background-color 0.2s ease, color 0.2s ease, border-color 0.2s ease;

      &:hover,
      &.active {
        background-color: #FDF3F3;
        border-left-color: var(--color-burgundy);
        color: var(--color-burgundy);
        font-weight: 600;
      }
    }
  }
}

.profile-content {
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-top: 3px solid var(--color-burgundy);
  padding: clamp(24px, 4vw, 38px);

  .panel-header {
    margin-bottom: 28px;
    padding-bottom: 18px;
    border-bottom: 1px solid var(--color-border-light);

    .sub-tag {
      display: block;
      font-size: 0.7rem;
      letter-spacing: 0.16em;
      color: var(--color-burgundy);
      font-weight: 600;
      margin-bottom: 6px;
    }

    .panel-title {
      margin: 0 0 8px;
      font-size: 1.95rem;
      font-weight: 500;
      color: var(--color-ink);
    }

    .panel-desc {
      margin: 0;
      font-size: 0.9rem;
      color: var(--color-ink-soft);
      line-height: 1.65;
    }
  }
}

.profile-form {
  display: flex;
  flex-direction: column;
  gap: 18px;

  &.narrow-form {
    max-width: 480px;
  }

  .form-row-2 {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 18px;

    @media (max-width: 640px) {
      grid-template-columns: 1fr;
    }
  }

  .form-field {
    display: flex;
    flex-direction: column;
    gap: 7px;

    .field-label {
      font-size: 0.82rem;
      font-weight: 500;
      color: var(--color-ink);

      .req {
        color: var(--color-burgundy);
      }
    }

    .editorial-input,
    .editorial-textarea {
      width: 100%;
      padding: 11px 14px;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      background: #FFFFFF;
      font-family: var(--font-sans);
      font-size: 0.9rem;
      color: var(--color-ink);
      transition: border-color 0.2s ease, box-shadow 0.2s ease;

      &:focus {
        outline: none;
        border-color: var(--color-burgundy);
        box-shadow: 0 0 0 2px rgba(155, 29, 32, 0.08);
      }

      &.readonly {
        background: var(--color-paper);
        color: var(--color-muted);
        cursor: not-allowed;
      }
    }
  }

  .form-actions {
    margin-top: 6px;

    .submit-btn {
      padding: 12px 28px;
      font-size: 0.9rem;
      gap: 8px;
    }
  }
}
</style>
