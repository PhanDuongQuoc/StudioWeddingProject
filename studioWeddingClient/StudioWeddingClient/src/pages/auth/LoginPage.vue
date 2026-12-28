<template>
  <div class="guestbook-login">
    <div class="login-intro">
      <h1 class="login-heading font-serif">Đăng nhập</h1>
      <p class="login-lead">
        Theo dõi lịch chụp cưới, thông tin đặt cọc và xem lại bộ ảnh của hai bạn.
      </p>
    </div>

    <div v-if="errorMessage" class="login-error" role="alert">
      {{ errorMessage }}
    </div>

    <form @submit.prevent="handleLogin" class="guestbook-form">
      <div class="field-row">
        <label class="field-label" for="guest-email">Email hoặc tên đăng nhập</label>
        <input
          id="guest-email"
          v-model="form.email"
          type="text"
          required
          autocomplete="username"
          class="underline-input"
          placeholder="nhapemail@example.com"
        />
      </div>

      <div class="field-row">
        <div class="label-split">
          <label class="field-label" for="guest-password">Mật khẩu</label>
          <router-link to="/quen-mat-khau" class="inline-text-link">Quên mật khẩu?</router-link>
        </div>
        <div class="password-wrap">
          <input
            id="guest-password"
            v-model="form.password"
            :type="isPwdVisible ? 'text' : 'password'"
            required
            autocomplete="current-password"
            class="underline-input has-action"
            placeholder="Nhập mật khẩu"
          />
          <button
            type="button"
            class="toggle-visibility-btn"
            @click="isPwdVisible = !isPwdVisible"
          >
            {{ isPwdVisible ? 'Ẩn' : 'Hiện' }}
          </button>
        </div>
      </div>

      <label class="remember-toggle">
        <input v-model="rememberMe" type="checkbox" />
        <span>Ghi nhớ đăng nhập trên thiết bị này</span>
      </label>

      <button type="submit" class="btn-sign-in" :disabled="authStore.isLoading">
        {{ authStore.isLoading ? 'Đang đăng nhập...' : 'Đăng nhập' }}
      </button>
    </form>

    <p class="register-prompt">
      Chưa có tài khoản?
      <router-link to="/dang-ky" class="register-link">Tạo tài khoản mới</router-link>
    </p>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useQuasar } from 'quasar'
import { useAuthStore } from '@/stores/authStore'

const router = useRouter()
const route = useRoute()
const $q = useQuasar()
const authStore = useAuthStore()

const isPwdVisible = ref(false)
const rememberMe = ref(true)
const errorMessage = ref('')

const form = reactive({
  email: '',
  password: ''
})

onMounted(() => {
  if (route.query.email && typeof route.query.email === 'string') {
    form.email = route.query.email
  }
})

async function handleLogin() {
  if (!form.email.trim() || !form.password) {
    errorMessage.value = 'Nhập email hoặc tên đăng nhập và mật khẩu để tiếp tục.'
    return
  }

  errorMessage.value = ''
  try {
    const res = await authStore.login({
      email: form.email.trim(),
      password: form.password
    })

    if (res.success) {
      $q.notify({
        type: 'positive',
        message: res.message || 'Đăng nhập thành công.',
        position: 'top',
        timeout: 2400
      })

      const redirect = typeof route.query.redirect === 'string' ? route.query.redirect : ''
      if (redirect && redirect.startsWith('/')) {
        await router.push(redirect)
      } else if (authStore.isAdminOrStaff) {
        await router.push('/quan-tri-hy-su-studio')
      } else {
        await router.push('/trang-chu')
      }
    }
  } catch (err: unknown) {
    const errorObj = err as { response?: { data?: { message?: string } }; message?: string }
    const msg = errorObj.response?.data?.message || errorObj.message || 'Thông tin đăng nhập chưa chính xác. Kiểm tra lại email và mật khẩu.'
    errorMessage.value = msg
    $q.notify({
      type: 'negative',
      message: msg,
      position: 'top',
      timeout: 3000
    })
  }
}
</script>

<style scoped lang="scss">
.guestbook-login {
  width: 100%;
  max-width: 380px;
}

.login-intro {
  margin-bottom: 34px;

  .login-heading {
    margin: 0 0 10px;
    font-size: clamp(2.3rem, 3.6vw, 2.95rem);
    font-weight: 500;
    line-height: 1.05;
    color: #1C1B18;
    letter-spacing: -0.015em;
  }

  .login-lead {
    margin: 0;
    font-size: 0.9rem;
    line-height: 1.65;
    color: #5E594F;
    max-width: 36ch;
  }
}

.login-error {
  margin-bottom: 24px;
  padding: 11px 14px;
  background-color: #FDF2F2;
  border-left: 2.5px solid #9B1D20;
  color: #8C1B1E;
  font-size: 0.85rem;
  line-height: 1.5;
}

.guestbook-form {
  display: flex;
  flex-direction: column;
  gap: 26px;
}

.field-row {
  display: flex;
  flex-direction: column;
  gap: 6px;

  .label-split {
    display: flex;
    align-items: baseline;
    justify-content: space-between;
    gap: 12px;
  }

  .field-label {
    font-size: 0.82rem;
    font-weight: 500;
    color: #3D3A34;
  }

  .inline-text-link {
    font-size: 0.8rem;
    color: #7C766B;
    text-decoration: none;
    transition: color 0.2s ease;

    &:hover {
      color: #9B1D20;
    }
  }
}

.password-wrap {
  position: relative;
  display: flex;
  align-items: center;
}

.underline-input {
  width: 100%;
  padding: 10px 0 11px;
  border: none;
  border-bottom: 1px solid #CFC6B7;
  border-radius: 0;
  background: transparent;
  color: #1C1B18;
  font-family: var(--font-sans);
  font-size: 0.96rem;
  outline: none;
  transition: border-color 0.22s ease;

  &.has-action {
    padding-right: 44px;
  }

  &::placeholder {
    color: #A69E91;
  }

  &:hover {
    border-bottom-color: #998F7F;
  }

  &:focus {
    border-bottom-color: var(--color-burgundy);
    box-shadow: 0 1px 0 0 var(--color-burgundy);
  }
}

.toggle-visibility-btn {
  position: absolute;
  right: 0;
  bottom: 9px;
  border: none;
  background: transparent;
  color: #7C766B;
  font-family: var(--font-sans);
  font-size: 0.8rem;
  font-weight: 500;
  padding: 4px 2px;
  cursor: pointer;
  transition: color 0.2s ease;

  &:hover {
    color: #9B1D20;
  }
}

.remember-toggle {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  font-size: 0.84rem;
  color: #5E594F;
  cursor: pointer;
  margin-top: -6px;

  input {
    width: 15px;
    height: 15px;
    accent-color: #9B1D20;
    cursor: pointer;
  }
}

.btn-sign-in {
  width: 100%;
  height: 48px;
  margin-top: 4px;
  border: none;
  border-radius: 999px;
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  font-family: var(--font-sans);
  font-size: 0.92rem;
  font-weight: 500;
  letter-spacing: 0.01em;
  box-shadow: 0 8px 20px rgba(184, 41, 72, 0.24);
  cursor: pointer;
  transition: background-color 0.22s ease, transform 0.18s ease;

  &:hover:not(:disabled) {
    background-color: var(--color-burgundy-dark);
    transform: translateY(-1px);
  }

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
}

.register-prompt {
  margin: 26px 0 0;
  font-size: 0.86rem;
  color: #5E594F;

  .register-link {
    margin-left: 6px;
    color: var(--color-burgundy);
    font-weight: 600;
    text-decoration: none;
    border-bottom: 1px solid rgba(184, 41, 72, 0.35);
    padding-bottom: 1px;
    transition: border-color 0.2s ease, color 0.2s ease;

    &:hover {
      color: var(--color-burgundy-dark);
      border-bottom-color: var(--color-burgundy-dark);
    }
  }
}
</style>
