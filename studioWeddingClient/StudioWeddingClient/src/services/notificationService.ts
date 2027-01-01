import api from '@/boot/api-gateway/axios'
import type { NotificationFeedResponse } from '@/types/notification'

export function getNotificationHubUrl(): string {
  const rawApi = (import.meta.env.VITE_API_URL || 'http://localhost:5148/api').trim()
  const baseOrigin = rawApi.replace(/\/api\/?$/i, '')
  return `${baseOrigin}/hubs/notifications`
}

export async function getNotificationFeed(limit = 25): Promise<NotificationFeedResponse> {
  const res = await api.get<NotificationFeedResponse>('/notifications', {
    params: { limit },
  })
  return {
    success: Boolean(res.data?.success),
    items: res.data?.items || [],
    unreadCount: Number(res.data?.unreadCount || 0),
  }
}

export async function markNotificationAsRead(notificationId: number): Promise<void> {
  await api.post(`/notifications/${notificationId}/read`)
}

export async function markAllNotificationsAsRead(): Promise<void> {
  await api.post('/notifications/read-all')
}

export async function deleteNotification(notificationId: number): Promise<void> {
  await api.delete(`/notifications/${notificationId}`)
}

export async function deleteAllNotifications(): Promise<void> {
  await api.delete('/notifications')
}
