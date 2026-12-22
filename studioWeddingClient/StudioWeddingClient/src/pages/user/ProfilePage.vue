<template>
  <div class="profile-page">
    <div class="studio-container">
      <nav class="breadcrumb-trail font-serif" aria-label="Breadcrumb">
        <router-link to="/trang-chu">Trang chủ</router-link>
        <span class="sep">/</span>
        <span class="current-crumb">Tài khoản của tôi</span>
      </nav>

      <VintageLoading v-if="isLoading" text="Đang tải hồ sơ cá nhân..." />

      <div v-else class="profile-layout">
        <!-- Left Sidebar Summary -->
        <aside class="profile-sidebar paper-card">
          <div class="avatar-header">
            <div class="big-avatar font-serif">{{ avatarLetter }}</div>
            <h2 class="user-fullname font-serif">{{ profile?.fullName || authStore.currentUser?.username }}</h2>
            <p class="user-email">{{ profile?.email }}</p>
            <span class="member-since">Thành viên từ {{ formatDate(profile?.createdAt) }}</span>
          </div>

          <div class="stats-grid">
            <div class="stat-box">
              <span class="stat-val font-serif">{{ profile?.totalBookings ?? 0 }}</span>
              <span class="stat-lbl">Đơn đặt lịch</span>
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
              class="side-nav-item font-serif"
              :class="{ active: activeTab === 'info' }"
              @click="activeTab = 'info'"
            >
              <i class="fa-regular fa-id-card"></i>
              <span>Hồ sơ cá nhân</span>
            </button>
            <button
              type="button"
              class="side-nav-item font-serif"
              :class="{ active: activeTab === 'password' }"
              @click="activeTab = 'password'"
            >
              <i class="fa-solid fa-key"></i>
              <span>Đổi mật khẩu</span>
            </button>
            <router-link to="/don-dat-cua-toi" class="side-nav-item font-serif">
              <i class="fa-regular fa-calendar-check"></i>
              <span>Lịch đặt của tôi</span>
            </router-link>
            <router-link to="/dat-lich" class="side-nav-item font-serif">
              <i class="fa-solid fa-bag-shopping"></i>
              <span>Giỏ đặt lịch cưới</span>
            </router-link>
          </nav>
        </aside>

        <!-- Right Content Panel -->
        <section class="profile-content paper-card">
          <!-- Tab 1: Profile Info -->
          <div v-if="activeTab === 'info'">
            <div class="panel-header">
              <span class="sub-tag font-chinese">喜事・個人檔案</span>
              <h1 class="panel-title font-serif">Thông Tin Khách Hàng</h1>
              <p class="panel-desc">
                Thông tin này sẽ được tự động điền sẵn mỗi khi bạn đặt lịch gói cưới hoặc dịch vụ tại Hỷ Sự Studio.
              </p>
            </div>

            <form @submit.prevent="handleSaveProfile" class="profile-form">
              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label font-serif">Tên đăng nhập</label>
                  <input :value="profile?.username" type="text" class="vintage-input readonly" disabled />
                </div>
                <div class="form-field">
                  <label class="field-label font-serif">Email</label>
                  <input :value="profile?.email" type="email" class="vintage-input readonly" disabled />
                </div>
              </div>

              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label font-serif">Họ và tên *</label>
                  <input
                    v-model="profileForm.fullName"
                    type="text"
                    required
                    class="vintage-input font-serif"
                    placeholder="Nguyễn Văn A"
                  />
                </div>
                <div class="form-field">
                  <label class="field-label font-serif">Số điện thoại / Zalo *</label>
                  <input
                    v-model="profileForm.phone"
                    type="tel"
                    required
                    class="vintage-input font-serif"
                    placeholder="0901234567"
                  />
                </div>
              </div>

              <div class="form-row-2">
                <div class="form-field">
                  <label class="field-label font-serif">Ngày sinh</label>
                  <input v-model="profileForm.dateOfBirth" type="date" class="vintage-input font-serif" />
                </div>
                <div class="form-field">
                  <label class="field-label font-serif">Địa chỉ</label>
                  <input
                    v-model="profileForm.address"
                    type="text"
                    class="vintage-input font-serif"
                    placeholder="Số nhà, quận/huyện, tỉnh/thành phố"
                  />
                </div>
              </div>

              <div class="form-field">
                <label class="field-label font-serif">Ghi chú sở thích / phong cách cưới</label>
                <textarea
                  v-model="profileForm.note"
                  rows="3"
                  class="vintage-textarea font-serif"
                  placeholder="Ví dụ: Yêu thích tone màu film Hong Kong cổ điển, chụp ngoại cảnh..."
                ></textarea>
              </div>

              <div class="form-actions">
                <button type="submit" class="btn-vintage submit-btn font-serif" :disabled="isSaving">
                  <i class="fa-regular fa-floppy-disk q-mr-xs"></i>
                  <span>{{ isSaving ? 'Đang lưu...' : 'Lưu Thay Đổi' }}</span>
                </button>
              </div>
            </form>
          </div>

          <!-- Tab 2: Change Password -->
          <div v-else>
            <div class="panel-header">
              <span class="sub-tag font-chinese">喜事・帳號安全</span>
              <h1 class="panel-title font-serif">Đổi Mật Khẩu</h1>
              <p class="panel-desc">Đặt mật khẩu mạnh tối thiểu 6 ký tự để bảo vệ tài khoản và lịch đặt của bạn.</p>
            </div>

            <form @submit.prevent="handleChangePassword" class="profile-form narrow-form">
              <div class="form-field">
                <label class="field-label font-serif">Mật khẩu hiện tại *</label>
                <input
                  v-model="passwordForm.currentPassword"
                  type="password"
                  required
                  class="vintage-input"
                  placeholder="Nhập mật khẩu hiện tại"
                />
              </div>

              <div class="form-field">
                <label class="field-label font-serif">Mật khẩu mới *</label>
                <input
                  v-model="passwordForm.newPassword"
                  type="password"
                  required
                  minlength="6"
                  class="vintage-input"
                  placeholder="Tối thiểu 6 ký tự"
                />
              </div>

              <div class="form-field">
                <label class="field-label font-serif">Xác nhận mật khẩu mới *</label>
                <input
                  v-model="passwordForm.confirmPassword"
                  type="password"
                  required
                  minlength="6"
                  class="vintage-input"
                  placeholder="Nhập lại mật khẩu mới"
                />
              </div>

              <div class="form-actions">
                <button type="submit" class="btn-vintage submit-btn font-serif" :disabled="isChangingPwd">
                  <i class="fa-solid fa-shield-halved q-mr-xs"></i>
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
  min-height: 80vh;
  padding: 28px 0 80px;
  background-color: var(--color-paper);
}

.breadcrumb-trail {
  margin-bottom: 24px;
}

.profile-layout {
  display: grid;
  grid-template-columns: 300px 1fr;
  gap: 28px;
  align-items: start;

  @media (max-width: 900px) {
    grid-template-columns: 1fr;
  }
}

.profile-sidebar {
  padding: 26px 20px;

  &:hover {
    transform: none;
  }

  .avatar-header {
    text-align: center;
    padding-bottom: 18px;
    border-bottom: 1px solid var(--color-border-light);

    .big-avatar {
      width: 68px;
      height: 68px;
      margin: 0 auto 12px;
      border-radius: 50%;
      background: var(--color-burgundy);
      color: #faf7f0;
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 1.8rem;
      font-weight: 600;
    }

    .user-fullname {
      margin: 0 0 4px;
      font-size: 1.35rem;
      color: var(--color-ink);
    }

    .user-email {
      margin: 0 0 6px;
      font-size: 0.86rem;
      color: var(--color-muted);
    }

    .member-since {
      font-size: 0.78rem;
      color: var(--color-ink-soft);
    }
  }

  .stats-grid {
    display: grid;
    grid-template-columns: repeat(3, 1fr);
    gap: 8px;
    padding: 16px 0;
    border-bottom: 1px solid var(--color-border-light);
    text-align: center;

    .stat-box {
      display: flex;
      flex-direction: column;

      .stat-val {
        font-size: 1.35rem;
        font-weight: 700;
        color: var(--color-burgundy);
      }

      .stat-lbl {
        font-size: 0.74rem;
        color: var(--color-muted);
      }
    }
  }

  .side-nav {
    display: flex;
    flex-direction: column;
    gap: 6px;
    margin-top: 16px;

    .side-nav-item {
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 10px 14px;
      border: 1px solid transparent;
      border-radius: var(--radius-xs);
      background: none;
      color: var(--color-ink-soft);
      font-size: 0.96rem;
      cursor: pointer;
      text-align: left;
      transition: all 0.2s;

      &:hover,
      &.active {
        background: #fdf6f6;
        border-color: rgba(142, 41, 41, 0.25);
        color: var(--color-burgundy);
        font-weight: 600;
      }
    }
  }
}

.profile-content {
  padding: 32px;

  &:hover {
    transform: none;
  }

  @media (max-width: 600px) {
    padding: 20px;
  }

  .panel-header {
    margin-bottom: 24px;
    padding-bottom: 16px;
    border-bottom: 1px solid var(--color-border-light);

    .sub-tag {
      font-size: 0.8rem;
      color: var(--color-burgundy);
      letter-spacing: 1.5px;
    }

    .panel-title {
      margin: 4px 0 6px;
      font-size: 1.75rem;
      color: var(--color-ink);
    }

    .panel-desc {
      margin: 0;
      font-size: 0.92rem;
      color: var(--color-muted);
    }
  }
}

.profile-form {
  display: flex;
  flex-direction: column;
  gap: 16px;

  &.narrow-form {
    max-width: 480px;
  }

  .form-row-2 {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 16px;

    @media (max-width: 640px) {
      grid-template-columns: 1fr;
    }
  }

  .form-field {
    display: flex;
    flex-direction: column;
    gap: 6px;

    .field-label {
      font-size: 0.9rem;
      font-weight: 500;
      color: var(--color-ink);
    }

    .vintage-input,
    .vintage-textarea {
      width: 100%;
      padding: 10px 12px;
      border: 1px solid var(--color-border);
      border-radius: var(--radius-xs);
      background: #fff;
      font-size: 0.94rem;
      outline: none;

      &:focus {
        border-color: var(--color-burgundy);
      }

      &.readonly {
        background: #f5f3ef;
        color: var(--color-muted);
        cursor: not-allowed;
      }
    }
  }

  .form-actions {
    margin-top: 8px;

    .submit-btn {
      padding: 11px 28px;
      font-size: 1rem;
      cursor: pointer;
    }
  }
}
</style>
