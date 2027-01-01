<template>
  <div class="notif-bell-wrap">
    <!-- Bell Trigger Button -->
    <button
      type="button"
      class="notif-bell-btn"
      :class="{ 'is-open': isOpen, 'is-ringing': isRinging }"
      :aria-expanded="isOpen"
      aria-haspopup="dialog"
      aria-label="Thông báo mới từ Hỷ Sự Studio"
      title="Thông báo mới"
      @click="toggleModal"
    >
      <i class="fa-regular fa-bell"></i>
      <span v-if="notificationStore.unreadCount > 0" class="notif-badge">
        {{ notificationStore.unreadCount > 99 ? '99+' : notificationStore.unreadCount }}
      </span>
    </button>

    <!-- Centered Luxury Notification Modal -->
    <Teleport to="body">
      <transition name="notif-backdrop-fade">
        <div
          v-if="isOpen"
          class="notif-modal-backdrop"
          role="presentation"
          @click.self="closeModal"
        >
          <transition name="notif-modal-zoom" appear>
            <div
              v-if="isOpen"
              class="notif-modal-card"
              role="dialog"
              aria-modal="true"
              aria-label="Danh sách thông báo"
            >
              <!-- Rose-Crimson Brand Header with Inline Toggle Switch -->
              <div class="notif-modal-header">
                <div class="notif-header-left">
                  <span class="notif-header-icon" aria-hidden="true">
                    <i class="fa-regular fa-bell"></i>
                  </span>
                  <h3 class="notif-header-title font-serif">Thông báo</h3>
                  <span
                    class="notif-live-dot"
                    :class="{ online: notificationStore.isConnected }"
                    :title="notificationStore.isConnected ? 'Đang kết nối trực tuyến' : 'Đang đồng bộ'"
                  ></span>
                </div>

                <div class="notif-header-right">
                  <!-- Segmented Sliding Toggle Switch: Tất cả <-> Chưa đọc -->
                  <div
                    class="notif-segmented-toggle"
                    role="tablist"
                    aria-label="Lọc trạng thái thông báo"
                  >
                    <span
                      class="toggle-thumb"
                      :class="{ 'is-right': activeTab === 'unread' }"
                      aria-hidden="true"
                    ></span>
                    <button
                      type="button"
                      role="tab"
                      :aria-selected="activeTab === 'all'"
                      class="toggle-option"
                      :class="{ active: activeTab === 'all' }"
                      @click="activeTab = 'all'"
                    >
                      Tất cả
                    </button>
                    <button
                      type="button"
                      role="tab"
                      :aria-selected="activeTab === 'unread'"
                      class="toggle-option"
                      :class="{ active: activeTab === 'unread' }"
                      @click="activeTab = 'unread'"
                    >
                      <span>Chưa đọc</span>
                      <span v-if="notificationStore.unreadCount > 0" class="toggle-count">
                        {{ notificationStore.unreadCount > 99 ? '99+' : notificationStore.unreadCount }}
                      </span>
                    </button>
                  </div>

                  <button
                    type="button"
                    class="notif-close-btn"
                    aria-label="Đóng hộp thông báo"
                    @click="closeModal"
                  >
                    <i class="fa-solid fa-xmark"></i>
                  </button>
                </div>
              </div>

              <!-- Subtle Utility Action Strip -->
              <div v-if="notificationStore.items.length > 0" class="notif-action-strip">
                <span class="strip-summary">
                  <template v-if="notificationStore.unreadCount > 0">
                    Có <strong>{{ notificationStore.unreadCount }}</strong> thông báo chưa đọc
                  </template>
                  <template v-else>
                    Tổng <strong>{{ notificationStore.items.length }}</strong> thông báo
                  </template>
                </span>

                <div class="strip-actions">
                  <button
                    v-if="notificationStore.unreadCount > 0"
                    type="button"
                    class="notif-action-link"
                    @click="handleMarkAllRead"
                  >
                    <i class="fa-solid fa-check-double"></i>
                    <span>Đánh dấu đã đọc</span>
                  </button>

                  <button
                    type="button"
                    class="notif-action-link is-danger"
                    @click="handleDeleteAll"
                  >
                    <i class="fa-regular fa-trash-can"></i>
                    <span>Xóa tất cả</span>
                  </button>
                </div>
              </div>

              <!-- Scrollable Notification Feed -->
              <div class="notif-feed-scroll">
                <div
                  v-if="notificationStore.isLoading && notificationStore.items.length === 0"
                  class="notif-loading"
                >
                  <q-spinner-dots color="primary" size="28px" />
                  <span>Đang tải thông báo...</span>
                </div>

                <div v-else-if="filteredItems.length === 0" class="notif-empty">
                  <div class="notif-empty-icon">
                    <i class="fa-regular fa-bell-slash"></i>
                  </div>
                  <p class="notif-empty-title font-serif">
                    {{ activeTab === 'unread' ? 'Bạn đã xem hết thông báo' : 'Chưa có thông báo mới' }}
                  </p>
                  <p class="notif-empty-desc">
                    {{
                      activeTab === 'unread'
                        ? 'Khi Hỷ Sự Studio đăng phim cưới, album hay gói ưu đãi mới, tin sẽ xuất hiện ngay tại đây.'
                        : 'Mọi cập nhật mới về Video cưới, Album, Dịch vụ, Gói cưới và Thiệp cưới sẽ hiển thị tại đây.'
                    }}
                  </p>
                </div>

                <TransitionGroup v-else name="notif-row" tag="ul" class="notif-list">
                  <li v-for="item in filteredItems" :key="item.notificationId" class="notif-list-row">
                    <div class="notif-item-card" :class="{ 'is-unread': !item.isRead }">
                      <button
                        type="button"
                        class="notif-item-main"
                        @click="handleOpenItem(item)"
                      >
                        <!-- Thumbnail or Category Medallion -->
                        <div class="notif-media">
                          <img
                            v-if="getThumbUrl(item) && !brokenThumbs.has(item.notificationId)"
                            :src="getThumbUrl(item) || ''"
                            :alt="item.title"
                            class="notif-thumb"
                            loading="lazy"
                            @error="onThumbError(item.notificationId)"
                          />
                          <div
                            v-else
                            class="notif-medallion"
                            :style="{
                              backgroundColor: getNotificationMeta(item.eventType).tintBg,
                              color: getNotificationMeta(item.eventType).tintColor,
                            }"
                          >
                            <i :class="getNotificationMeta(item.eventType).icon"></i>
                          </div>
                        </div>

                        <!-- Content -->
                        <div class="notif-body">
                          <div class="notif-meta-row">
                            <span
                              class="notif-category-tag"
                              :style="{
                                backgroundColor: getNotificationMeta(item.eventType).tintBg,
                                color: getNotificationMeta(item.eventType).tintColor,
                              }"
                            >
                              {{ getNotificationMeta(item.eventType).label }}
                            </span>
                            <span class="notif-time">{{ formatRelativeTimeVi(item.createdAt) }}</span>
                          </div>

                          <p class="notif-title">{{ item.title }}</p>
                          <p class="notif-excerpt">{{ item.message }}</p>
                        </div>
                      </button>

                      <!-- Right Column: Unread Dot + Per-item Delete Button -->
                      <div class="notif-item-side">
                        <span v-if="!item.isRead" class="notif-unread-dot" aria-label="Chưa đọc"></span>
                        <button
                          type="button"
                          class="notif-delete-btn"
                          aria-label="Xóa thông báo này"
                          title="Xóa thông báo"
                          @click.stop="handleDeleteItem(item.notificationId)"
                        >
                          <i class="fa-regular fa-trash-can"></i>
                        </button>
                      </div>
                    </div>
                  </li>
                </TransitionGroup>
              </div>
            </div>
          </transition>
        </div>
      </transition>
    </Teleport>
  </div>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useNotificationStore } from '@/stores/notificationStore'
import {
  formatRelativeTimeVi,
  getNotificationMeta,
  resolveNotificationThumb,
  type NotificationItem,
} from '@/types/notification'

const router = useRouter()
const notificationStore = useNotificationStore()

const isOpen = ref(false)
const isRinging = ref(false)
const activeTab = ref<'all' | 'unread'>('all')
const brokenThumbs = ref<Set<number>>(new Set())
let ringTimer: ReturnType<typeof setTimeout> | null = null

const filteredItems = computed(() => {
  if (activeTab.value === 'unread') {
    return notificationStore.items.filter((item) => !item.isRead)
  }
  return notificationStore.items
})

function getThumbUrl(item: NotificationItem): string | null {
  return resolveNotificationThumb(item.thumbnailUrl)
}

function onThumbError(id: number) {
  const next = new Set(brokenThumbs.value)
  next.add(id)
  brokenThumbs.value = next
}

function toggleModal() {
  isOpen.value = !isOpen.value
  if (isOpen.value && notificationStore.items.length === 0) {
    void notificationStore.fetchFeed()
  }
}

function closeModal() {
  isOpen.value = false
}

async function handleOpenItem(item: NotificationItem) {
  isOpen.value = false
  await notificationStore.markAsRead(item.notificationId)

  if (item.linkUrl) {
    if (/^https?:\/\//i.test(item.linkUrl)) {
      window.open(item.linkUrl, '_blank', 'noopener,noreferrer')
    } else {
      await router.push(item.linkUrl)
    }
  }
}

async function handleMarkAllRead() {
  await notificationStore.markAllAsRead()
}

async function handleDeleteItem(notificationId: number) {
  await notificationStore.removeNotification(notificationId)
}

async function handleDeleteAll() {
  await notificationStore.removeAllNotifications()
}

function handleKeydown(event: KeyboardEvent) {
  if (event.key === 'Escape' && isOpen.value) {
    isOpen.value = false
  }
}

watch(isOpen, (open) => {
  document.body.style.overflow = open ? 'hidden' : ''
})

watch(
  () => notificationStore.bellRingTick,
  (tick) => {
    if (tick <= 0) return
    isRinging.value = true
    if (ringTimer) clearTimeout(ringTimer)
    ringTimer = setTimeout(() => {
      isRinging.value = false
    }, 900)
  }
)

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleKeydown)
  document.body.style.overflow = ''
  if (ringTimer) clearTimeout(ringTimer)
})
</script>

<style lang="scss" scoped>
.notif-bell-wrap {
  position: relative;
  display: inline-flex;
  align-items: center;
}

.notif-bell-btn {
  position: relative;
  width: 36px;
  height: 36px;
  border-radius: 50%;
  border: 1px solid transparent;
  background: transparent;
  color: var(--color-ink-soft);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.98rem;
  cursor: pointer;
  transition: color 0.2s ease, background-color 0.2s ease, border-color 0.2s ease;

  &:hover,
  &.is-open {
    color: var(--color-burgundy);
    background-color: var(--color-blush-soft);
    border-color: var(--color-blush-border);
  }

  &.is-ringing i {
    animation: bell-chime 0.78s cubic-bezier(0.22, 1, 0.36, 1);
    transform-origin: top center;
  }
}

@keyframes bell-chime {
  0% { transform: rotate(0deg); }
  18% { transform: rotate(18deg); }
  36% { transform: rotate(-15deg); }
  54% { transform: rotate(11deg); }
  72% { transform: rotate(-7deg); }
  100% { transform: rotate(0deg); }
}

.notif-badge {
  position: absolute;
  top: 1px;
  right: 1px;
  min-width: 17px;
  height: 17px;
  padding: 0 4px;
  border-radius: 99px;
  background-color: var(--color-burgundy);
  color: #FFFFFF;
  font-size: 0.64rem;
  font-weight: 600;
  line-height: 1;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 2px 6px rgba(184, 41, 72, 0.35);
}

/* ==================== CENTERED MODAL BACKDROP & SHELL ==================== */
.notif-modal-backdrop {
  position: fixed;
  inset: 0;
  z-index: 2600;
  background: rgba(36, 31, 33, 0.44);
  backdrop-filter: blur(5px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px 14px;
}

.notif-modal-card {
  width: min(560px, 100%);
  max-height: min(640px, 86vh);
  background: #FFFFFF;
  border: 1px solid rgba(184, 41, 72, 0.16);
  border-radius: 24px;
  box-shadow: 0 28px 72px rgba(36, 31, 33, 0.24), 0 10px 28px rgba(184, 41, 72, 0.14);
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

/* ==================== ROSE BRAND HEADER WITH INLINE TOGGLE ==================== */
.notif-modal-header {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 16px 20px;
  background: linear-gradient(135deg, #C93556 0%, #B82948 58%, #9D203C 100%);
  color: #FFFFFF;

  @media (max-width: 520px) {
    padding: 14px 14px;
    gap: 8px;
  }
}

.notif-header-left {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  min-width: 0;
}

.notif-header-icon {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  background: rgba(255, 255, 255, 0.16);
  border: 1px solid rgba(255, 255, 255, 0.26);
  color: #FFFFFF;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.9rem;
  flex-shrink: 0;

  @media (max-width: 440px) {
    display: none;
  }
}

.notif-header-title {
  margin: 0;
  font-size: clamp(1.22rem, 2.8vw, 1.48rem);
  font-weight: 600;
  line-height: 1.1;
  color: #FFFFFF;
  white-space: nowrap;
}

.notif-live-dot {
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background-color: rgba(255, 255, 255, 0.45);
  flex-shrink: 0;
  transition: background-color 0.25s ease;

  &.online {
    background-color: #7CF2B2;
    box-shadow: 0 0 0 3px rgba(124, 242, 178, 0.28);
  }
}

.notif-header-right {
  display: inline-flex;
  align-items: center;
  gap: 10px;
  flex-shrink: 0;

  @media (max-width: 480px) {
    gap: 7px;
  }
}

/* Segmented Toggle Switch (Tất cả <-> Chưa đọc) */
.notif-segmented-toggle {
  position: relative;
  display: grid;
  grid-template-columns: 1fr 1fr;
  align-items: center;
  padding: 3px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.18);
  border: 1px solid rgba(255, 255, 255, 0.28);
  min-width: 186px;

  @media (max-width: 480px) {
    min-width: 158px;
  }
}

.toggle-thumb {
  position: absolute;
  top: 3px;
  bottom: 3px;
  left: 3px;
  width: calc(50% - 3px);
  border-radius: 999px;
  background: #FFFFFF;
  box-shadow: 0 3px 10px rgba(84, 15, 31, 0.22);
  transition: transform 0.24s cubic-bezier(0.22, 1, 0.36, 1);

  &.is-right {
    transform: translateX(100%);
  }
}

.toggle-option {
  position: relative;
  z-index: 1;
  border: none;
  background: transparent;
  padding: 5px 12px;
  border-radius: 999px;
  font-family: var(--font-sans);
  font-size: 0.77rem;
  font-weight: 500;
  color: rgba(255, 255, 255, 0.9);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 5px;
  white-space: nowrap;
  cursor: pointer;
  transition: color 0.2s ease;

  @media (max-width: 480px) {
    padding: 5px 8px;
    font-size: 0.72rem;
  }

  &.active {
    color: var(--color-burgundy);
    font-weight: 600;

    .toggle-count {
      background: var(--color-blush-soft);
      color: var(--color-burgundy);
    }
  }

  .toggle-count {
    min-width: 17px;
    height: 17px;
    padding: 0 5px;
    border-radius: 99px;
    background: rgba(255, 255, 255, 0.26);
    color: #FFFFFF;
    font-size: 0.66rem;
    font-weight: 700;
    line-height: 1;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    transition: background-color 0.2s ease, color 0.2s ease;
  }
}

.notif-close-btn {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  border: 1px solid rgba(255, 255, 255, 0.28);
  background: rgba(255, 255, 255, 0.14);
  color: #FFFFFF;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.9rem;
  cursor: pointer;
  transition: background-color 0.2s ease, transform 0.2s ease;

  &:hover {
    background: rgba(255, 255, 255, 0.28);
    transform: rotate(90deg);
  }
}

/* ==================== UNREAD ACTION STRIP ==================== */
.notif-action-strip {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px;
  padding: 9px 20px;
  background: #FDF5F7;
  border-bottom: 1px solid var(--color-border-light);

  @media (max-width: 520px) {
    padding: 8px 14px;
  }
}

.strip-summary {
  font-size: 0.79rem;
  color: var(--color-ink-soft);

  strong {
    color: var(--color-burgundy);
    font-weight: 600;
  }
}

.strip-actions {
  display: inline-flex;
  align-items: center;
  gap: 6px;
}

.notif-action-link {
  display: inline-flex;
  align-items: center;
  gap: 5px;
  border: none;
  background: transparent;
  padding: 4px 10px;
  border-radius: 99px;
  font-family: var(--font-sans);
  font-size: 0.76rem;
  font-weight: 600;
  color: var(--color-burgundy);
  cursor: pointer;
  transition: background-color 0.2s ease, color 0.2s ease;

  i {
    font-size: 0.72rem;
  }

  &:hover {
    background-color: rgba(184, 41, 72, 0.1);
    color: var(--color-burgundy-dark);
  }

  &.is-danger {
    color: var(--color-ink-soft);

    &:hover {
      background-color: rgba(184, 41, 72, 0.1);
      color: var(--color-burgundy);
    }
  }
}

/* ==================== FEED BODY ==================== */
.notif-feed-scroll {
  flex: 1;
  min-height: 220px;
  overflow-y: auto;
  overscroll-behavior: contain;
  background: #FFFFFF;

  &::-webkit-scrollbar {
    width: 6px;
  }

  &::-webkit-scrollbar-thumb {
    background: var(--color-border-dark);
    border-radius: 99px;
  }
}

.notif-loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 10px;
  padding: 56px 24px;
  color: var(--color-muted);
  font-size: 0.85rem;
}

.notif-empty {
  padding: 52px 28px 56px;
  text-align: center;

  .notif-empty-icon {
    width: 54px;
    height: 54px;
    margin: 0 auto 14px;
    border-radius: 50%;
    background: var(--color-blush-soft);
    color: var(--color-burgundy);
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.25rem;
  }

  .notif-empty-title {
    margin: 0 0 6px;
    font-size: 1.28rem;
    font-weight: 600;
    color: var(--color-ink);
  }

  .notif-empty-desc {
    margin: 0 auto;
    max-width: 360px;
    font-size: 0.84rem;
    line-height: 1.55;
    color: var(--color-muted);
  }
}

.notif-list {
  list-style: none;
  margin: 0;
  padding: 10px;
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.notif-item-card {
  width: 100%;
  border: 1px solid var(--color-border-light);
  border-radius: 16px;
  background: #FFFFFF;
  display: flex;
  align-items: stretch;
  gap: 4px;
  transition: background-color 0.2s ease, border-color 0.2s ease, transform 0.18s ease;

  &:hover {
    background-color: #FAF6F7;
    border-color: var(--color-blush-border);
    transform: translateY(-1px);

    .notif-delete-btn {
      opacity: 1;
    }
  }

  &.is-unread {
    background-color: #FDF5F7;
    border-color: #F4D8E0;

    &:hover {
      background-color: #FBECEF;
    }

    .notif-title {
      font-weight: 600;
      color: var(--color-ink);
    }
  }
}

.notif-item-main {
  flex: 1;
  min-width: 0;
  border: none;
  background: transparent;
  padding: 12px 4px 12px 14px;
  display: flex;
  align-items: flex-start;
  gap: 14px;
  text-align: left;
  cursor: pointer;
}

.notif-item-side {
  flex-shrink: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: space-between;
  padding: 12px 10px 10px 2px;
  gap: 8px;
}

.notif-delete-btn {
  width: 28px;
  height: 28px;
  border: none;
  border-radius: 50%;
  background: transparent;
  color: var(--color-muted);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.78rem;
  cursor: pointer;
  opacity: 0.42;
  transition: opacity 0.2s ease, background-color 0.2s ease, color 0.2s ease;

  &:hover {
    opacity: 1;
    background-color: rgba(184, 41, 72, 0.12);
    color: var(--color-burgundy);
  }

  @media (hover: none), (max-width: 768px) {
    opacity: 0.78;
  }
}

.notif-media {
  flex-shrink: 0;
  width: 56px;
  height: 56px;
  border-radius: 13px;
  overflow: hidden;
}

.notif-thumb {
  width: 100%;
  height: 100%;
  object-fit: cover;
  display: block;
}

.notif-medallion {
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.15rem;
}

.notif-body {
  flex: 1;
  min-width: 0;
}

.notif-meta-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
  margin-bottom: 4px;
}

.notif-category-tag {
  display: inline-flex;
  align-items: center;
  padding: 2px 9px;
  border-radius: 99px;
  font-size: 0.7rem;
  font-weight: 600;
  line-height: 1.3;
}

.notif-time {
  font-size: 0.73rem;
  color: var(--color-muted);
  white-space: nowrap;
}

.notif-title {
  margin: 0 0 3px;
  font-size: 0.9rem;
  font-weight: 500;
  line-height: 1.35;
  color: var(--color-ink);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.notif-excerpt {
  margin: 0;
  font-size: 0.8rem;
  line-height: 1.48;
  color: var(--color-ink-soft);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.notif-unread-dot {
  flex-shrink: 0;
  width: 9px;
  height: 9px;
  margin-top: 2px;
  border-radius: 50%;
  background-color: var(--color-burgundy);
}

.notif-row-leave-active {
  transition: opacity 0.2s ease, transform 0.22s ease;
}

.notif-row-leave-to {
  opacity: 0;
  transform: translateX(18px);
}

.notif-row-move {
  transition: transform 0.22s ease;
}

/* ==================== MODAL TRANSITIONS ==================== */
.notif-backdrop-fade-enter-active,
.notif-backdrop-fade-leave-active {
  transition: opacity 0.22s ease;
}

.notif-backdrop-fade-enter-from,
.notif-backdrop-fade-leave-to {
  opacity: 0;
}

.notif-modal-zoom-enter-active,
.notif-modal-zoom-leave-active {
  transition: opacity 0.22s ease, transform 0.26s cubic-bezier(0.22, 1, 0.36, 1);
}

.notif-modal-zoom-enter-from,
.notif-modal-zoom-leave-to {
  opacity: 0;
  transform: scale(0.94) translateY(8px);
}
</style>
