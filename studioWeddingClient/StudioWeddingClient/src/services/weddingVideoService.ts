import api from '@/boot/api-gateway/axios'
import type { PagedAdminResponse } from '@/types/admin'
import type {
  AdminAlbumOption,
  AdminVideoCategoryRow,
  AdminWeddingVideoRow,
  SaveVideoCategoryPayload,
  SaveWeddingVideoPayload,
  VideoCategoryItem,
  WeddingVideoCard,
  WeddingVideoDetail
} from '@/types/weddingVideo'

interface ApiDataResponse<T> {
  success: boolean
  data: T
  message?: string
}

interface ApiItemsResponse<T> {
  success: boolean
  items: T[]
  message?: string
}

interface ApiActionResponse {
  success: boolean
  message?: string
  videoId?: number
  categoryId?: number
  slug?: string
}

// ==================== PUBLIC / USER APIs ====================

export async function getPublicVideoCategories(): Promise<VideoCategoryItem[]> {
  const res = await api.get<ApiDataResponse<VideoCategoryItem[]>>('/WeddingVideo/categories')
  return res.data.data || []
}

export async function getPublicVideos(params?: {
  categorySlug?: string
  search?: string
  featuredOnly?: boolean
}): Promise<WeddingVideoCard[]> {
  const res = await api.get<ApiDataResponse<WeddingVideoCard[]>>('/WeddingVideo', { params })
  return res.data.data || []
}

export async function getPublicVideoDetail(slug: string): Promise<WeddingVideoDetail | null> {
  const res = await api.get<ApiDataResponse<WeddingVideoDetail>>(`/WeddingVideo/${encodeURIComponent(slug)}`)
  return res.data.data || null
}

// ==================== ADMIN APIs ====================

export async function getAdminVideos(params: {
  search?: string
  categoryId?: number | null
  source?: string
  status?: string
  sortBy?: string
  sortDir?: 'asc' | 'desc'
  page?: number
  pageSize?: number
}): Promise<PagedAdminResponse<AdminWeddingVideoRow>> {
  const res = await api.get<PagedAdminResponse<AdminWeddingVideoRow>>('/admin/videos', { params })
  return res.data
}

export async function createAdminVideo(payload: SaveWeddingVideoPayload): Promise<ApiActionResponse> {
  const res = await api.post<ApiActionResponse>('/admin/videos', payload)
  return res.data
}

export async function updateAdminVideo(id: number, payload: SaveWeddingVideoPayload): Promise<ApiActionResponse> {
  const res = await api.put<ApiActionResponse>(`/admin/videos/${id}`, payload)
  return res.data
}

export async function deleteAdminVideo(id: number): Promise<ApiActionResponse> {
  const res = await api.delete<ApiActionResponse>(`/admin/videos/${id}`)
  return res.data
}

export async function getAdminVideoCategories(): Promise<AdminVideoCategoryRow[]> {
  const res = await api.get<ApiItemsResponse<AdminVideoCategoryRow>>('/admin/videos/categories')
  return res.data.items || []
}

export async function createAdminVideoCategory(payload: SaveVideoCategoryPayload): Promise<ApiActionResponse> {
  const res = await api.post<ApiActionResponse>('/admin/videos/categories', payload)
  return res.data
}

export async function updateAdminVideoCategory(
  id: number,
  payload: SaveVideoCategoryPayload
): Promise<ApiActionResponse> {
  const res = await api.put<ApiActionResponse>(`/admin/videos/categories/${id}`, payload)
  return res.data
}

export async function deleteAdminVideoCategory(id: number): Promise<ApiActionResponse> {
  const res = await api.delete<ApiActionResponse>(`/admin/videos/categories/${id}`)
  return res.data
}

export async function getAdminAlbumOptions(): Promise<AdminAlbumOption[]> {
  const res = await api.get<ApiItemsResponse<AdminAlbumOption>>('/admin/videos/album-options')
  return res.data.items || []
}
