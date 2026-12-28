export type VideoSourceType = 'YOUTUBE' | 'VIMEO' | 'UPLOAD'

export interface VideoCategoryItem {
  categoryId: number
  name: string
  slug: string
  description?: string | null
  videoCount: number
}

export interface WeddingVideoCard {
  videoId: number
  categoryId: number
  categoryName: string
  categorySlug: string
  albumId?: number | null
  albumSlug?: string | null
  albumTitle?: string | null
  title: string
  slug: string
  coupleName?: string | null
  location?: string | null
  shootDate?: string | null
  description?: string | null
  videoSource: string
  videoUrl: string
  embedId?: string | null
  thumbnailUrl?: string | null
  durationSeconds: number
  viewCount: number
  isFeatured: boolean
  createdAt: string
}

export interface LinkedAlbumSummary {
  albumId: number
  title: string
  slug: string
  coverImageUrl?: string | null
  photoCount: number
}

export interface WeddingVideoDetail extends WeddingVideoCard {
  linkedAlbum?: LinkedAlbumSummary | null
  relatedVideos: WeddingVideoCard[]
}

// ==================== ADMIN DTOs ====================

export interface AdminVideoCategoryRow {
  categoryId: number
  name: string
  slug: string
  description?: string | null
  isActive: boolean
  displayOrder: number
  videoCount: number
  createdAt: string
}

export interface AdminWeddingVideoRow {
  videoId: number
  categoryId: number
  categoryName: string
  albumId?: number | null
  albumTitle?: string | null
  title: string
  slug: string
  coupleName?: string | null
  location?: string | null
  shootDate?: string | null
  description?: string | null
  videoSource: string
  videoUrl: string
  embedId?: string | null
  thumbnailUrl?: string | null
  durationSeconds: number
  viewCount: number
  isFeatured: boolean
  isActive: boolean
  displayOrder: number
  createdAt: string
  updatedAt: string
}

export interface SaveVideoCategoryPayload {
  name: string
  slug?: string
  description?: string
  isActive: boolean
  displayOrder: number
}

export interface SaveWeddingVideoPayload {
  categoryId: number
  albumId?: number | null
  title: string
  slug?: string
  coupleName?: string
  location?: string
  shootDate?: string | null
  description?: string
  videoSource: string
  videoUrl: string
  embedId?: string
  thumbnailUrl?: string
  durationSeconds: number
  isFeatured: boolean
  isActive: boolean
  displayOrder: number
}

export interface AdminAlbumOption {
  albumId: number
  title: string
  slug: string
}

// ==================== DISPLAY & EMBED HELPERS ====================

export function formatVideoDuration(seconds: number): string {
  if (!seconds || seconds <= 0) return ''
  const mins = Math.floor(seconds / 60)
  const secs = seconds % 60
  return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`
}

export function extractVideoEmbedId(source: string, url: string): string {
  const upper = (source || 'YOUTUBE').toUpperCase()
  const cleanUrl = (url || '').trim()
  if (upper === 'YOUTUBE') {
    const match = cleanUrl.match(/(?:youtube\.com\/(?:watch\?v=|embed\/|shorts\/)|youtu\.be\/)([A-Za-z0-9_-]{11})/i)
    return match?.[1] || ''
  }
  if (upper === 'VIMEO') {
    const match = cleanUrl.match(/vimeo\.com\/(?:video\/)?(\d+)/i)
    return match?.[1] || ''
  }
  return ''
}

export function resolveVideoEmbedUrl(
  video: Pick<WeddingVideoCard, 'videoSource' | 'videoUrl' | 'embedId'>,
  autoplay = false
): string {
  const source = (video.videoSource || 'YOUTUBE').toUpperCase()
  const id = video.embedId || extractVideoEmbedId(source, video.videoUrl)

  if (source === 'YOUTUBE' && id) {
    const auto = autoplay ? '1' : '0'
    return `https://www.youtube.com/embed/${id}?autoplay=${auto}&rel=0&modestbranding=1`
  }

  if (source === 'VIMEO' && id) {
    const auto = autoplay ? '1' : '0'
    return `https://player.vimeo.com/video/${id}?autoplay=${auto}&title=0&byline=0&portrait=0`
  }

  return video.videoUrl || ''
}

export function resolveVideoPoster(
  video: Pick<WeddingVideoCard, 'videoSource' | 'videoUrl' | 'embedId' | 'thumbnailUrl'>
): string {
  if (video.thumbnailUrl) return video.thumbnailUrl
  const source = (video.videoSource || 'YOUTUBE').toUpperCase()
  const id = video.embedId || extractVideoEmbedId(source, video.videoUrl)
  if (source === 'YOUTUBE' && id) {
    return `https://img.youtube.com/vi/${id}/hqdefault.jpg`
  }
  return '/images/banner-1.jpg'
}
