<template>
  <div class="user-layout">
    <!-- Subtle Champagne Rose Reading Progress Line -->
    <div class="reading-progress-track" aria-hidden="true">
      <div class="reading-progress-fill" :style="{ transform: `scaleX(${scrollProgress})` }"></div>
    </div>

    <!-- Global 4-Corner Watercolor Blush Rose Floral Canvas (Seamless Multiply + Radial Mask) -->
    <div class="floral-canvas-backdrop" aria-hidden="true">
      <div class="blush-glow glow-tr"></div>
      <div class="blush-glow glow-bl"></div>

      <!-- Top-Right -->
      <img src="/images/floral-corner-tr.jpg" alt="" class="floral-corner floral-tr" />
      <!-- Top-Left -->
      <img src="/images/floral-corner-bl.jpg" alt="" class="floral-corner floral-tl" />
      <!-- Bottom-Left -->
      <img src="/images/floral-corner-bl.jpg" alt="" class="floral-corner floral-bl" />
      <!-- Bottom-Right -->
      <img src="/images/floral-corner-tr.jpg" alt="" class="floral-corner floral-br" />
    </div>

    <AppHeader />
    <NotificationToastStack />
    <div class="layout-main-content">
      <router-view #default="{ Component }">
        <transition name="film-dissolve" mode="out-in">
          <component :is="Component" />
        </transition>
      </router-view>
    </div>
    <FloatingContactWidget />
    <AppFooter />
  </div>
</template>

<script setup lang="ts">
import { ref, watch, onMounted, onBeforeUnmount } from 'vue'
import AppHeader from '@/components/common/AppHeader.vue'
import AppFooter from '@/components/common/AppFooter.vue'
import FloatingContactWidget from '@/components/common/FloatingContactWidget.vue'
import NotificationToastStack from '@/components/common/NotificationToastStack.vue'
import { useNotificationStore } from '@/stores/notificationStore'
import { useAuthStore } from '@/stores/authStore'

const notificationStore = useNotificationStore()
const authStore = useAuthStore()
const scrollProgress = ref(0)
let rafId: number | null = null

function updateScrollProgress() {
  if (rafId !== null) return
  rafId = requestAnimationFrame(() => {
    const doc = document.documentElement
    const maxScroll = doc.scrollHeight - window.innerHeight
    scrollProgress.value = maxScroll > 0 ? Math.min(1, Math.max(0, window.scrollY / maxScroll)) : 0
    rafId = null
  })
}

watch(
  () => authStore.token,
  () => {
    void notificationStore.restartRealtime()
  }
)

onMounted(() => {
  window.addEventListener('scroll', updateScrollProgress, { passive: true })
  updateScrollProgress()
  void notificationStore.fetchFeed()
  void notificationStore.startRealtime()
})

onBeforeUnmount(() => {
  window.removeEventListener('scroll', updateScrollProgress)
  if (rafId !== null) cancelAnimationFrame(rafId)
  void notificationStore.stopRealtime()
})
</script>

<style lang="scss" scoped>
.user-layout {
  position: relative;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background: linear-gradient(160deg, #FDF9F8 0%, #FAF5F3 48%, #FBF7F5 100%);
}

/* ==================== GLOBAL 4-CORNER FLORAL WATERCOLOR BACKDROP ==================== */
.floral-canvas-backdrop {
  position: fixed;
  inset: 0;
  z-index: 0;
  pointer-events: none;
  overflow: hidden;
}

.blush-glow {
  position: absolute;
  border-radius: 50%;
  filter: blur(78px);

  &.glow-tr {
    top: -120px;
    right: -100px;
    width: 500px;
    height: 500px;
    background: radial-gradient(circle, rgba(244, 203, 213, 0.3) 0%, rgba(250, 245, 243, 0) 70%);
  }

  &.glow-bl {
    bottom: -140px;
    left: -120px;
    width: 460px;
    height: 460px;
    background: radial-gradient(circle, rgba(242, 211, 204, 0.25) 0%, rgba(250, 245, 243, 0) 70%);
  }
}

.floral-corner {
  position: absolute;
  mix-blend-mode: multiply;
  filter: brightness(1.07) contrast(1.06);
  user-select: none;
  object-fit: contain;

  &.floral-tr {
    top: -16px;
    right: -16px;
    width: clamp(230px, 26vw, 390px);
    opacity: 0.82;
    -webkit-mask-image: radial-gradient(ellipse 68% 68% at 100% 0%, #000 36%, transparent 82%);
    mask-image: radial-gradient(ellipse 68% 68% at 100% 0%, #000 36%, transparent 82%);
  }

  &.floral-tl {
    top: -18px;
    left: -18px;
    width: clamp(190px, 21vw, 310px);
    opacity: 0.64;
    transform: scaleY(-1);
    -webkit-mask-image: radial-gradient(ellipse 64% 64% at 0% 100%, #000 34%, transparent 78%);
    mask-image: radial-gradient(ellipse 64% 64% at 0% 100%, #000 34%, transparent 78%);
  }

  &.floral-bl {
    bottom: -18px;
    left: -18px;
    width: clamp(210px, 23vw, 350px);
    opacity: 0.74;
    -webkit-mask-image: radial-gradient(ellipse 68% 68% at 0% 100%, #000 36%, transparent 82%);
    mask-image: radial-gradient(ellipse 68% 68% at 0% 100%, #000 36%, transparent 82%);
  }

  &.floral-br {
    bottom: -18px;
    right: -18px;
    width: clamp(200px, 22vw, 330px);
    opacity: 0.66;
    transform: scaleY(-1);
    -webkit-mask-image: radial-gradient(ellipse 64% 64% at 100% 0%, #000 34%, transparent 78%);
    mask-image: radial-gradient(ellipse 64% 64% at 100% 0%, #000 34%, transparent 78%);
  }

  @media (max-width: 768px) {
    &.floral-tr {
      width: 175px;
      opacity: 0.56;
    }

    &.floral-tl {
      width: 140px;
      opacity: 0.42;
    }

    &.floral-bl {
      width: 155px;
      opacity: 0.48;
    }

    &.floral-br {
      width: 145px;
      opacity: 0.42;
    }
  }
}

.reading-progress-track {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  height: 2.5px;
  z-index: 1200;
  pointer-events: none;
  background-color: transparent;
}

.reading-progress-fill {
  width: 100%;
  height: 100%;
  background: linear-gradient(90deg, #D64B68, #B82948);
  transform-origin: left center;
  transition: transform 90ms linear;
}

.layout-main-content {
  position: relative;
  z-index: 1;
  flex-grow: 1;
  padding-top: var(--header-height);
}
</style>
