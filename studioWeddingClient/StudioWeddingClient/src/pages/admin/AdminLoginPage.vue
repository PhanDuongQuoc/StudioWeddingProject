<template>
  <div class="admin-login-split">
    <!-- Left: Quiet 1990s Archival Film Visual Panel (Desktop) -->
    <aside class="login-visual-pane" aria-hidden="true">
      <img
        src="https://images.unsplash.com/photo-1583939003579-730e3918a45a?q=80&w=1400&auto=format&fit=crop"
        alt=""
        class="visual-img"
      />
      <div class="visual-overlay"></div>
      <div class="visual-caption">
        <span class="visual-seal font-chinese">囍 · 一九九六</span>
        <p class="visual-quote font-serif">
          “Chỉn chu trong từng lịch hẹn, trân trọng từng khoảnh khắc trăm năm.”
        </p>
        <span class="visual-meta">Hệ thống điều hành nội bộ · Hỷ Sự Studio</span>
      </div>
    </aside>

    <!-- Right: Pure White Executive Sign-in Column -->
    <main class="login-form-pane">
      <div class="login-box">
        <div class="brand-header">
          <svg class="brand-flower-logo" viewBox="0 0 24 24" width="44" height="44" fill="none" aria-hidden="true">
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
        </div>

        <h1 class="login-title font-serif">Đăng nhập quản trị</h1>
        <p class="login-subtitle">Dành cho Quản trị viên và Nhân viên điều hành Studio.</p>

        <div v-if="errorMessage" class="error-banner" role="alert">
          <i class="fa-solid fa-circle-exclamation"></i>
          <span>{{ errorMessage }}</span>
        </div>

        <form @submit.prevent="handleAdminLogin" class="admin-login-form">
          <div class="form-field">
            <label for="adm-id" class="field-label">Email hoặc tên đăng nhập</label>
            <input
              id="adm-id"
              v-model="form.identifier"
              type="text"
              required
              autocomplete="username"
              class="editorial-input"
              placeholder="admin@weddingstudio.vn"
            />
          </div>

          <div class="form-field">
            <label for="adm-pwd" class="field-label">Mật khẩu</label>
            <div class="pwd-wrap">
              <input
                id="adm-pwd"
                v-model="form.password"
                :type="showPassword ? 'text' : 'password'"
                required
                autocomplete="current-password"
                class="editorial-input"
                placeholder="Nhập mật khẩu"
              />
              <button
                type="button"
                class="pwd-toggle"
                aria-label="Hiện hoặc ẩn mật khẩu"
                @click="showPassword = !showPassword"
              >
                <i class="fa-regular" :class="showPassword ? 'fa-eye-slash' : 'fa-eye'"></i>
              </button>
            </div>
          </div>

          <button type="submit" class="btn-vintage submit-btn" :disabled="authStore.isLoading">
            {{ authStore.isLoading ? 'Đang xác thực...' : 'Vào hệ thống quản trị' }}
          </button>
        </form>

        <div class="login-footer">
          <router-link to="/trang-chu" class="back-site-link">
            Quay về trang khách hàng
          </router-link>
        </div>
      </div>
    </main>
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
        message: `Chào mừng ${res.user?.fullName || 'Quản trị viên'} quay trở lại.`,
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
.admin-login-split {
  display: grid;
  grid-template-columns: 1.05fr 1fr;
  width: 100%;
  min-height: 100vh;
  background-color: #ffffff;

  @media (max-width: 920px) {
    grid-template-columns: 1fr;
  }
}

.login-visual-pane {
  position: relative;
  overflow: hidden;
  background-color: #112220;
  display: flex;
  align-items: flex-end;
  padding: clamp(32px, 5vw, 60px);

  @media (max-width: 920px) {
    display: none;
  }

  .visual-img {
    position: absolute;
    inset: 0;
    width: 100%;
    height: 100%;
    object-fit: cover;
    filter: saturate(0.82) contrast(1.04) sepia(0.08);
  }

  .visual-overlay {
    position: absolute;
    inset: 0;
    background: linear-gradient(
      0deg,
      rgba(17, 34, 32, 0.88) 0%,
      rgba(17, 34, 32, 0.25) 55%,
      rgba(17, 34, 32, 0.35) 100%
    );
  }

  .visual-caption {
    position: relative;
    z-index: 2;
    max-width: 440px;
    color: #F4EFE5;

    .visual-seal {
      display: inline-block;
      font-size: 0.85rem;
      letter-spacing: 3px;
      color: #C98A3A;
      margin-bottom: 14px;
    }

    .visual-quote {
      margin: 0 0 14px;
      font-size: clamp(1.55rem, 2.3vw, 2.1rem);
      font-style: italic;
      font-weight: 400;
      line-height: 1.3;
    }

    .visual-meta {
      font-size: 0.82rem;
      color: rgba(244, 239, 229, 0.72);
    }
  }
}

.login-form-pane {
  background-color: #ffffff;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: clamp(28px, 5vw, 64px);
}

.login-box {
  width: 100%;
  max-width: 400px;
}

.brand-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 28px;

  .brand-name {
    font-size: 1.65rem;
    font-weight: 600;
    color: var(--color-ink);
  }
}

.login-title {
  margin: 0 0 8px;
  font-size: 2.15rem;
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.15;
}

.login-subtitle {
  margin: 0 0 28px;
  font-size: 0.9rem;
  color: var(--color-ink-soft);
  font-weight: 300;
}

.error-banner {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 10px 14px;
  margin-bottom: 20px;
  border-radius: var(--radius-xs);
  background: #fdf2f2;
  border: 1px solid #f0c5c5;
  color: var(--color-burgundy);
  font-size: 0.86rem;
}

.admin-login-form {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.form-field {
  display: flex;
  flex-direction: column;
  gap: 6px;

  .field-label {
    font-size: 0.84rem;
    font-weight: 500;
    color: var(--color-ink-soft);
  }
}

.editorial-input {
  width: 100%;
  padding: 11px 12px;
  border: 1px solid #ded7cc;
  border-radius: var(--radius-xs);
  background: #ffffff;
  color: var(--color-ink);
  font-size: 0.94rem;
  outline: none;
  transition: border-color 0.2s ease;

  &:focus {
    border-color: var(--color-burgundy);
  }
}

.pwd-wrap {
  position: relative;

  .editorial-input {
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
  width: 100%;
  padding: 13px 18px;
  font-size: 0.94rem;
  font-weight: 500;
  cursor: pointer;
  margin-top: 4px;
}

.login-footer {
  margin-top: 28px;
  padding-top: 20px;
  border-top: 1px solid #eee9e1;

  .back-site-link {
    font-size: 0.86rem;
    color: var(--color-ink-soft);
    padding-bottom: 3px;
    border-bottom: 1px solid transparent;

    &:hover {
      color: var(--color-burgundy);
      border-bottom-color: var(--color-burgundy);
    }
  }
}
</style>
