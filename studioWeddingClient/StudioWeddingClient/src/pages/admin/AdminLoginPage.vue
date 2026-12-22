<template>
  <div class="admin-login-card paper-card">
    <div class="brand-header">
      <div class="seal-badge font-chinese">囍</div>
      <span class="portal-tag font-chinese">喜事・管理系統</span>
      <h1 class="login-title font-serif">Cổng Quản Trị Hỷ Sự Studio</h1>
      <p class="login-subtitle">Dành riêng cho Quản trị viên (ADMIN) và Nhân viên Studio (STAFF)</p>
    </div>

    <div v-if="errorMessage" class="error-banner">
      <i class="fa-solid fa-circle-exclamation"></i>
      <span>{{ errorMessage }}</span>
    </div>

    <form @submit.prevent="handleAdminLogin" class="admin-login-form">
      <div class="form-field">
        <label class="field-label font-serif">Email hoặc Tên đăng nhập *</label>
        <input
          v-model="form.identifier"
          type="text"
          required
          autocomplete="username"
          class="vintage-input"
          placeholder="admin@weddingstudio.vn hoặc admin"
        />
      </div>

      <div class="form-field">
        <label class="field-label font-serif">Mật khẩu *</label>
        <div class="pwd-wrap">
          <input
            v-model="form.password"
            :type="showPassword ? 'text' : 'password'"
            required
            autocomplete="current-password"
            class="vintage-input"
            placeholder="Nhập mật khẩu quản trị"
          />
          <button
            type="button"
            class="pwd-toggle"
            @click="showPassword = !showPassword"
            aria-label="Hiện/Ẩn mật khẩu"
          >
            <i class="fa-regular" :class="showPassword ? 'fa-eye-slash' : 'fa-eye'"></i>
          </button>
        </div>
      </div>

      <button type="submit" class="btn-vintage full-width submit-btn font-serif" :disabled="authStore.isLoading">
        <i class="fa-solid fa-right-to-bracket q-mr-xs"></i>
        <span>{{ authStore.isLoading ? 'Đang xác thực...' : 'Đăng Nhập Quản Trị' }}</span>
      </button>
    </form>

    <div class="card-footer">
      <router-link to="/trang-chu" class="back-site-link font-serif">
        <i class="fa-solid fa-arrow-left q-mr-xs"></i>
        Quay về trang khách hàng
      </router-link>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useQuasar } from 'quasar'
import { useAuthStore } from '@/stores/authStore'

const router = useRouter()
const route = useRoute()
const $q = useQuasar()
const authStore = useAuthStore()

const showPassword = ref(false)
const errorMessage = ref('')

const form = reactive({
  identifier: '',
  password: ''
})

onMounted(() => {
  if (authStore.isAuthenticated && authStore.isAdminOrStaff) {
    void router.replace('/quan-tri-hy-su-studio/tong-quan')
  }
})

async function handleAdminLogin() {
  errorMessage.value = ''
  try {
    const res = await authStore.adminLogin({
      identifier: form.identifier.trim(),
      password: form.password
    })

    if (res.success) {
      $q.notify({
        type: 'positive',
        message: `Chào mừng ${res.user?.fullName || 'Quản trị viên'} quay trở lại!`,
        position: 'top',
        timeout: 2500
      })

      const redirect = typeof route.query.redirect === 'string' ? route.query.redirect : ''
      if (redirect && redirect.startsWith('/quan-tri-hy-su-studio')) {
        await router.push(redirect)
      } else {
        await router.push('/quan-tri-hy-su-studio/tong-quan')
      }
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } }; message?: string }
    errorMessage.value = e.response?.data?.message || e.message || 'Đăng nhập quản trị thất bại.'
  }
}
</script>

<style scoped lang="scss">
.admin-login-card {
  padding: 36px 32px 28px;
  background-color: #faf7f2;
  border: 1px solid #d5cbbd;
  box-shadow: 0 24px 56px rgba(0, 0, 0, 0.4);

  &:hover {
    transform: none;
  }
}

.brand-header {
  text-align: center;
  margin-bottom: 24px;

  .seal-badge {
    width: 48px;
    height: 48px;
    margin: 0 auto 10px;
    background-color: var(--color-burgundy);
    color: #faf7f0;
    border-radius: 4px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.5rem;
    box-shadow: 0 6px 16px rgba(142, 41, 41, 0.3);
  }

  .portal-tag {
    display: block;
    font-size: 0.8rem;
    letter-spacing: 2px;
    color: var(--color-burgundy);
    margin-bottom: 4px;
  }

  .login-title {
    margin: 0 0 6px;
    font-size: 1.75rem;
    color: var(--color-ink);
  }

  .login-subtitle {
    margin: 0;
    font-size: 0.86rem;
    color: var(--color-muted);
  }
}

.error-banner {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 10px 14px;
  margin-bottom: 18px;
  border-radius: var(--radius-xs);
  background: #fdeaea;
  border: 1px solid #eab3b3;
  color: #a12626;
  font-size: 0.88rem;
}

.admin-login-form {
  display: flex;
  flex-direction: column;
  gap: 16px;

  .form-field {
    display: flex;
    flex-direction: column;
    gap: 6px;

    .field-label {
      font-size: 0.92rem;
      font-weight: 600;
      color: var(--color-ink);
    }

    .vintage-input {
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
    }
  }

  .pwd-wrap {
    position: relative;

    .vintage-input {
      padding-right: 40px;
    }

    .pwd-toggle {
      position: absolute;
      right: 8px;
      top: 50%;
      transform: translateY(-50%);
      border: none;
      background: none;
      color: var(--color-muted);
      cursor: pointer;
      padding: 4px 6px;

      &:hover {
        color: var(--color-burgundy);
      }
    }
  }

  .submit-btn {
    padding: 11px 18px;
    font-size: 1.02rem;
    cursor: pointer;
    margin-top: 4px;
  }
}

.card-footer {
  margin-top: 22px;
  padding-top: 16px;
  border-top: 1px solid var(--color-border-light);
  text-align: center;

  .back-site-link {
    font-size: 0.9rem;
    color: var(--color-ink-soft);

    &:hover {
      color: var(--color-burgundy);
    }
  }
}
</style>
