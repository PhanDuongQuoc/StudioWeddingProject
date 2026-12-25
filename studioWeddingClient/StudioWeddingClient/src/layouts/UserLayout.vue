<template>
  <div class="user-layout">
    <!-- Subtle Crimson Reading Progress Line (motion-ref 7.2) -->
    <div class="reading-progress-track" aria-hidden="true">
      <div class="reading-progress-fill" :style="{ transform: `scaleX(${scrollProgress})` }"></div>
    </div>

    <AppHeader />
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
import { ref, onMounted, onBeforeUnmount } from 'vue'
import AppHeader from '@/components/common/AppHeader.vue'
import AppFooter from '@/components/common/AppFooter.vue'
import FloatingContactWidget from '@/components/common/FloatingContactWidget.vue'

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

onMounted(() => {
  window.addEventListener('scroll', updateScrollProgress, { passive: true })
  updateScrollProgress()
})

onBeforeUnmount(() => {
  window.removeEventListener('scroll', updateScrollProgress)
  if (rafId !== null) cancelAnimationFrame(rafId)
})
</script>

<style lang="scss" scoped>
.user-layout {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background-color: var(--color-paper);
}

.reading-progress-track {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  height: 2px;
  z-index: 1200;
  pointer-events: none;
  background-color: transparent;
}

.reading-progress-fill {
  width: 100%;
  height: 100%;
  background-color: var(--color-burgundy);
  transform-origin: left center;
  transition: transform 90ms linear;
}

.layout-main-content {
  flex-grow: 1;
}
</style>
