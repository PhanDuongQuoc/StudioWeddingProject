<template>
  <Teleport to="body">
    <div class="notif-toast-stack" aria-live="polite" aria-label="Thông báo trực tuyến mới">
      <TransitionGroup name="toast-slide">
        <div
          v-for="item in notificationStore.liveToasts"
          :key="item.notificationId"
          class="notif-toast-card"
          role="status"
          @click="handleOpenToast(item)"
        >
          <div class="toast-accent-bar"></div>

          <div class="toast-media">
            <img
              v-if="resolveNotificationThumb(item.thumbnailUrl) && !brokenIds.has(item.notificationId)"
              :src="resolveNotificationThumb(item.thumbnailUrl) || ''"
              :alt="item.title"
              class="toast-thumb"
              @error="onImgError(item.notificationId)"
            />
            <div
              v-else
              class="toast-medallion"
              :style="{
                backgroundColor: getNotificationMeta(item.eventType).tintBg,
                color: getNotificationMeta(item.eventType).tintColor,
              }"
            >
              <i :class="getNotificationMeta(item.eventType).icon"></i>
            </div>
          </div>

          <div class="toast-content">
            <div class="toast-top-row">
              <span
                class="toast-badge"
                :style="{
                  backgroundColor: getNotificationMeta(item.eventType).tintBg,
                  color: getNotificationMeta(item.eventType).tintColor,
                }"
              >
                {{ getNotificationMeta(item.eventType).label }}
              </span>
              <span class="toast-now">Vừa xong</span>
            </div>

            <p class="toast-title">{{ item.title }}</p>
            <p class="toast-msg">{{ item.message }}</p>
          </div>

          <button
            type="button"
            class="toast-close-btn"
            aria-label="Đóng thông báo"
            @click.stop="notificationStore.dismissToast(item.notificationId)"
          >
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>
      </TransitionGroup>
    </div>
  </Teleport>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useNotificationStore } from '@/stores/notificationStore'
import {
  getNotificationMeta,
  resolveNotificationThumb,
  type NotificationItem,
} from '@/types/notification'

const router = useRouter()
const notificationStore = useNotificationStore()
const brokenIds = ref<Set<number>>(new Set())

function onImgError(id: number) {
  const next = new Set(brokenIds.value)
  next.add(id)
  brokenIds.value = next
}

async function handleOpenToast(item: NotificationItem) {
  await notificationStore.markAsRead(item.notificationId)
  if (item.linkUrl) {
    if (/^https?:\/\//i.test(item.linkUrl)) {
      window.open(item.linkUrl, '_blank', 'noopener,noreferrer')
    } else {
      await router.push(item.linkUrl)
    }
  }
}
</script>

<style lang="scss" scoped>
.notif-toast-stack {
  position: fixed;
  top: 88px;
  right: 20px;
  z-index: 1600;
  width: min(372px, calc(100vw - 24px));
  display: flex;
  flex-direction: column;
  gap: 10px;
  pointer-events: none;

  @media (max-width: 560px) {
    top: 76px;
    left: 12px;
    right: 12px;
    width: auto;
  }
}

.notif-toast-card {
  pointer-events: auto;
  position: relative;
  display: flex;
  align-items: flex-start;
  gap: 12px;
  padding: 13px 14px 13px 16px;
  background: rgba(255, 255, 255, 0.97);
  backdrop-filter: blur(16px);
  border: 1px solid var(--color-border);
  border-radius: 18px;
  box-shadow: 0 18px 46px rgba(138, 43, 66, 0.14), 0 4px 14px rgba(36, 31, 33, 0.06);
  cursor: pointer;
  overflow: hidden;
  transition: transform 0.2s ease, box-shadow 0.2s ease;

  &:hover {
    transform: translateY(-2px);
    box-shadow: 0 22px 52px rgba(138, 43, 66, 0.18);
  }
}

.toast-accent-bar {
  position: absolute;
  left: 0;
  top: 0;
  bottom: 0;
  width: 3.5px;
  background: linear-gradient(180deg, #D64B68, #B82948);
}

.toast-media {
  flex-shrink: 0;
  width: 48px;
  height: 48px;
  border-radius: 12px;
  overflow: hidden;
}

.toast-thumb {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.toast-medallion {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.05rem;
}

.toast-content {
  flex: 1;
  min-width: 0;
}

.toast-top-row {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 4px;
}

.toast-badge {
  padding: 2px 8px;
  border-radius: 99px;
  font-size: 0.67rem;
  font-weight: 600;
  line-height: 1.3;
}

.toast-now {
  font-size: 0.7rem;
  color: var(--color-muted);
}

.toast-title {
  margin: 0 0 2px;
  font-size: 0.85rem;
  font-weight: 600;
  line-height: 1.35;
  color: var(--color-ink);
  display: -webkit-box;
  -webkit-line-clamp: 1;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.toast-msg {
  margin: 0;
  font-size: 0.77rem;
  line-height: 1.45;
  color: var(--color-ink-soft);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.toast-close-btn {
  flex-shrink: 0;
  width: 26px;
  height: 26px;
  border: none;
  border-radius: 50%;
  background: transparent;
  color: var(--color-muted);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.8rem;
  cursor: pointer;
  transition: background-color 0.2s ease, color 0.2s ease;

  &:hover {
    background-color: var(--color-blush-soft);
    color: var(--color-burgundy);
  }
}

.toast-slide-enter-active,
.toast-slide-leave-active {
  transition: opacity 0.26s ease, transform 0.3s cubic-bezier(0.22, 1, 0.36, 1);
}

.toast-slide-enter-from {
  opacity: 0;
  transform: translateX(28px);
}

.toast-slide-leave-to {
  opacity: 0;
  transform: translateX(24px) scale(0.97);
}
</style>
