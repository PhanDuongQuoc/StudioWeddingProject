export type NotificationEventType =
  | 'VIDEO'
  | 'ALBUM'
  | 'SERVICE'
  | 'PACKAGE'
  | 'WEDDING_TEMPLATE'
  | 'BOOKING'
  | 'SYSTEM'

export type NotificationActionType = 'CREATED' | 'UPDATED' | 'PROMOTION' | 'STATUS_CHANGED'

export interface NotificationItem {
  notificationId: number
  eventType: string
  actionType: string
  title: string
  message: string
  thumbnailUrl?: string | null
  linkUrl: string
  entityId?: number | null
  isRead: boolean
  createdAt: string
}

export interface NotificationFeedResponse {
  success: boolean
  items: NotificationItem[]
  unreadCount: number
}

export interface NotificationEventMeta {
  label: string
  icon: string
  tintBg: string
  tintColor: string
}

export function getNotificationMeta(eventType: string): NotificationEventMeta {
  switch ((eventType || '').toUpperCase()) {
    case 'VIDEO':
      return {
        label: 'Video cưới',
        icon: 'fa-solid fa-clapperboard',
        tintBg: '#FDF0F3',
        tintColor: '#B82948',
      }
    case 'ALBUM':
      return {
        label: 'Album ảnh',
        icon: 'fa-regular fa-images',
        tintBg: '#FBF2EE',
        tintColor: '#A8433E',
      }
    case 'SERVICE':
      return {
        label: 'Dịch vụ',
        icon: 'fa-solid fa-wand-magic-sparkles',
        tintBg: '#FAF0F4',
        tintColor: '#9E2B52',
      }
    case 'PACKAGE':
      return {
        label: 'Gói cưới',
        icon: 'fa-solid fa-crown',
        tintBg: '#FBF4EA',
        tintColor: '#A97134',
      }
    case 'WEDDING_TEMPLATE':
      return {
        label: 'Thiệp cưới',
        icon: 'fa-regular fa-envelope-open',
        tintBg: '#FDF0F3',
        tintColor: '#B82948',
      }
    case 'BOOKING':
      return {
        label: 'Lịch đặt',
        icon: 'fa-regular fa-calendar-check',
        tintBg: '#EFF6F2',
        tintColor: '#2B6E4F',
      }
    default:
      return {
        label: 'Hỷ Sự Studio',
        icon: 'fa-regular fa-bell',
        tintBg: '#FDF0F3',
        tintColor: '#B82948',
      }
  }
}

export function formatRelativeTimeVi(isoDate: string): string {
  const date = new Date(isoDate)
  if (Number.isNaN(date.getTime())) return ''

  const diffSec = Math.floor((Date.now() - date.getTime()) / 1000)
  if (diffSec < 45) return 'Vừa xong'

  const diffMin = Math.floor(diffSec / 60)
  if (diffMin < 60) return `${diffMin} phút trước`

  const diffHour = Math.floor(diffMin / 60)
  if (diffHour < 24) return `${diffHour} giờ trước`

  const diffDay = Math.floor(diffHour / 24)
  if (diffDay === 1) return 'Hôm qua'
  if (diffDay < 7) return `${diffDay} ngày trước`

  return date.toLocaleDateString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
  })
}

export function resolveNotificationThumb(url?: string | null): string | null {
  if (!url) return null
  const trimmed = url.trim()
  if (!trimmed || trimmed.startsWith('/images/banner-')) return null

  if (/^https?:\/\//i.test(trimmed) || trimmed.startsWith('data:')) {
    return trimmed
  }

  if (trimmed.startsWith('/uploads/')) {
    const apiBase = (import.meta.env.VITE_API_URL || '').replace(/\/api\/?$/i, '')
    return apiBase ? `${apiBase}${trimmed}` : trimmed
  }

  return trimmed
}
