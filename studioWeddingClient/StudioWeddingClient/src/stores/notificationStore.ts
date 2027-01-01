import { defineStore } from 'pinia'
import { HubConnectionBuilder, HubConnectionState, LogLevel, type HubConnection } from '@microsoft/signalr'
import {
  deleteAllNotifications,
  deleteNotification,
  getNotificationFeed,
  getNotificationHubUrl,
  markAllNotificationsAsRead,
  markNotificationAsRead,
} from '@/services/notificationService'
import type { NotificationItem } from '@/types/notification'
import { useAuthStore } from '@/stores/authStore'

const GUEST_READ_STORAGE_KEY = 'hysu_guest_read_notification_ids'
const GUEST_DELETED_STORAGE_KEY = 'hysu_guest_deleted_notification_ids'
const TOAST_TTL_MS = 6500
const MAX_VISIBLE_TOASTS = 3

let hubConnection: HubConnection | null = null
const toastTimers = new Map<number, ReturnType<typeof setTimeout>>()

function readGuestIdSet(storageKey: string): Set<number> {
  try {
    const raw = localStorage.getItem(storageKey)
    if (!raw) return new Set<number>()
    const parsed = JSON.parse(raw)
    if (!Array.isArray(parsed)) return new Set<number>()
    return new Set(parsed.map((id) => Number(id)).filter((id) => Number.isFinite(id)))
  } catch {
    return new Set<number>()
  }
}

function saveGuestIdSet(storageKey: string, ids: Set<number>): void {
  try {
    const trimmed = Array.from(ids).slice(-250)
    localStorage.setItem(storageKey, JSON.stringify(trimmed))
  } catch {
    // Ignore storage quota errors
  }
}

interface NotificationState {
  items: NotificationItem[]
  unreadCount: number
  isLoading: boolean
  isConnected: boolean
  bellRingTick: number
  liveToasts: NotificationItem[]
}

export const useNotificationStore = defineStore('notifications', {
  state: (): NotificationState => ({
    items: [],
    unreadCount: 0,
    isLoading: false,
    isConnected: false,
    bellRingTick: 0,
    liveToasts: [],
  }),

  actions: {
    async fetchFeed(limit = 25) {
      this.isLoading = true
      try {
        const authStore = useAuthStore()
        const res = await getNotificationFeed(limit)

        if (!authStore.isAuthenticated) {
          const guestReads = readGuestIdSet(GUEST_READ_STORAGE_KEY)
          const guestDeleted = readGuestIdSet(GUEST_DELETED_STORAGE_KEY)
          const merged = res.items
            .filter((item) => !guestDeleted.has(item.notificationId))
            .map((item) => ({
              ...item,
              isRead: guestReads.has(item.notificationId),
            }))
          this.items = merged
          this.unreadCount = merged.filter((item) => !item.isRead).length
        } else {
          this.items = res.items
          this.unreadCount = res.unreadCount
        }
      } catch (err) {
        console.warn('[NotificationStore] Không tải được danh sách thông báo:', err)
      } finally {
        this.isLoading = false
      }
    },

    async startRealtime() {
      if (
        hubConnection &&
        (hubConnection.state === HubConnectionState.Connected ||
          hubConnection.state === HubConnectionState.Connecting ||
          hubConnection.state === HubConnectionState.Reconnecting)
      ) {
        return
      }

      const hubUrl = getNotificationHubUrl()

      const connection = new HubConnectionBuilder()
        .withUrl(hubUrl, {
          accessTokenFactory: () => localStorage.getItem('access_token') || '',
        })
        .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
        .configureLogging(LogLevel.Warning)
        .build()

      connection.on('ReceiveNotification', (payload: NotificationItem) => {
        this.handleIncomingNotification(payload)
      })

      connection.onreconnecting(() => {
        this.isConnected = false
      })

      connection.onreconnected(() => {
        this.isConnected = true
        void this.fetchFeed()
      })

      connection.onclose(() => {
        this.isConnected = false
      })

      hubConnection = connection

      try {
        await connection.start()
        this.isConnected = true
      } catch (err) {
        this.isConnected = false
        console.warn('[NotificationStore] Kết nối SignalR tạm thời chưa sẵn sàng:', err)
      }
    },

    async restartRealtime() {
      await this.stopRealtime()
      await this.fetchFeed()
      await this.startRealtime()
    },

    async stopRealtime() {
      if (hubConnection) {
        const current = hubConnection
        hubConnection = null
        this.isConnected = false
        try {
          await current.stop()
        } catch {
          // Ignore close errors
        }
      }
    },

    handleIncomingNotification(payload: NotificationItem) {
      if (!payload || !payload.notificationId) return

      const existsIndex = this.items.findIndex(
        (x) => x.notificationId === payload.notificationId
      )

      const normalized: NotificationItem = {
        ...payload,
        isRead: false,
      }

      if (existsIndex >= 0) {
        this.items.splice(existsIndex, 1)
      } else {
        this.unreadCount += 1
      }

      this.items.unshift(normalized)
      if (this.items.length > 50) {
        this.items.length = 50
      }

      this.bellRingTick += 1
      this.pushLiveToast(normalized)
    },

    pushLiveToast(item: NotificationItem) {
      this.liveToasts = [
        item,
        ...this.liveToasts.filter((t) => t.notificationId !== item.notificationId),
      ].slice(0, MAX_VISIBLE_TOASTS)

      const existingTimer = toastTimers.get(item.notificationId)
      if (existingTimer) clearTimeout(existingTimer)

      const timer = setTimeout(() => {
        this.dismissToast(item.notificationId)
      }, TOAST_TTL_MS)

      toastTimers.set(item.notificationId, timer)
    },

    dismissToast(notificationId: number) {
      const existingTimer = toastTimers.get(notificationId)
      if (existingTimer) {
        clearTimeout(existingTimer)
        toastTimers.delete(notificationId)
      }
      this.liveToasts = this.liveToasts.filter((t) => t.notificationId !== notificationId)
    },

    async markAsRead(notificationId: number) {
      const target = this.items.find((item) => item.notificationId === notificationId)
      if (target && !target.isRead) {
        target.isRead = true
        this.unreadCount = Math.max(0, this.unreadCount - 1)
      }

      this.dismissToast(notificationId)

      const authStore = useAuthStore()
      if (!authStore.isAuthenticated) {
        const guestIds = readGuestIdSet(GUEST_READ_STORAGE_KEY)
        guestIds.add(notificationId)
        saveGuestIdSet(GUEST_READ_STORAGE_KEY, guestIds)
        return
      }

      try {
        await markNotificationAsRead(notificationId)
      } catch (err) {
        console.warn('[NotificationStore] Không thể cập nhật trạng thái đã đọc:', err)
      }
    },

    async markAllAsRead() {
      const unreadItems = this.items.filter((item) => !item.isRead)
      this.items.forEach((item) => {
        item.isRead = true
      })
      this.unreadCount = 0

      const authStore = useAuthStore()
      if (!authStore.isAuthenticated) {
        const guestIds = readGuestIdSet(GUEST_READ_STORAGE_KEY)
        unreadItems.forEach((item) => guestIds.add(item.notificationId))
        saveGuestIdSet(GUEST_READ_STORAGE_KEY, guestIds)
        return
      }

      try {
        await markAllNotificationsAsRead()
      } catch (err) {
        console.warn('[NotificationStore] Không thể đánh dấu tất cả đã đọc:', err)
      }
    },

    async removeNotification(notificationId: number) {
      const target = this.items.find((item) => item.notificationId === notificationId)
      if (target && !target.isRead) {
        this.unreadCount = Math.max(0, this.unreadCount - 1)
      }

      this.items = this.items.filter((item) => item.notificationId !== notificationId)
      this.dismissToast(notificationId)

      const authStore = useAuthStore()
      if (!authStore.isAuthenticated) {
        const guestDeleted = readGuestIdSet(GUEST_DELETED_STORAGE_KEY)
        guestDeleted.add(notificationId)
        saveGuestIdSet(GUEST_DELETED_STORAGE_KEY, guestDeleted)
        return
      }

      try {
        await deleteNotification(notificationId)
      } catch (err) {
        console.warn('[NotificationStore] Không thể xóa thông báo:', err)
      }
    },

    async removeAllNotifications() {
      const existingIds = this.items.map((item) => item.notificationId)
      this.items = []
      this.unreadCount = 0
      this.liveToasts.forEach((t) => this.dismissToast(t.notificationId))

      const authStore = useAuthStore()
      if (!authStore.isAuthenticated) {
        const guestDeleted = readGuestIdSet(GUEST_DELETED_STORAGE_KEY)
        existingIds.forEach((id) => guestDeleted.add(id))
        saveGuestIdSet(GUEST_DELETED_STORAGE_KEY, guestDeleted)
        return
      }

      try {
        await deleteAllNotifications()
      } catch (err) {
        console.warn('[NotificationStore] Không thể xóa toàn bộ thông báo:', err)
      }
    },
  },
})
