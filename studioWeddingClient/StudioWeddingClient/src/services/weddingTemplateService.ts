import api from '@/boot/api-gateway/axios'
import type { PagedAdminResponse } from '@/types/admin'
import type {
  AdminCoupleWeddingRow,
  AdminWeddingTemplateRow,
  CoupleWeddingDetail,
  CoupleWeddingGuestsDashboard,
  CoupleWeddingSummary,
  PublicWeddingInvitation,
  UpsertCoupleWeddingPayload,
  UserStudioPhotoOption,
  WeddingRsvpItem,
  WeddingTemplateItem,
  WeddingWishItem
} from '@/types/weddingTemplate'

// ==================== USER & PUBLIC APIs ====================

export const getPublicWeddingTemplates = async (): Promise<WeddingTemplateItem[]> => {
  const res = await api.get<WeddingTemplateItem[]>('/wedding-templates')
  return res.data
}

export const getStudioPhotoOptions = async (limit = 48): Promise<UserStudioPhotoOption[]> => {
  const res = await api.get<UserStudioPhotoOption[]>('/wedding-templates/studio-photos', {
    params: { limit }
  })
  return res.data
}

export const uploadCoupleWeddingPhoto = async (file: File): Promise<string> => {
  const formData = new FormData()
  formData.append('file', file)
  const res = await api.post<{ success: boolean; url: string }>(
    '/wedding-templates/upload-photo',
    formData,
    { headers: { 'Content-Type': 'multipart/form-data' } }
  )
  return res.data.url
}

export const getMyWeddings = async (): Promise<CoupleWeddingSummary[]> => {
  const res = await api.get<CoupleWeddingSummary[]>('/my-weddings')
  return res.data
}

export const getMyWeddingById = async (weddingId: number): Promise<CoupleWeddingDetail> => {
  const res = await api.get<CoupleWeddingDetail>(`/my-weddings/${weddingId}`)
  return res.data
}

export const createMyWedding = async (
  payload: UpsertCoupleWeddingPayload
): Promise<{ success: boolean; message: string; data: CoupleWeddingDetail }> => {
  const res = await api.post('/my-weddings', payload)
  return res.data
}

export const updateMyWedding = async (
  weddingId: number,
  payload: UpsertCoupleWeddingPayload
): Promise<{ success: boolean; message: string; data: CoupleWeddingDetail }> => {
  const res = await api.put(`/my-weddings/${weddingId}`, payload)
  return res.data
}

export const deleteMyWedding = async (weddingId: number): Promise<{ success: boolean; message: string }> => {
  const res = await api.delete(`/my-weddings/${weddingId}`)
  return res.data
}

export const getMyWeddingGuests = async (weddingId: number): Promise<CoupleWeddingGuestsDashboard> => {
  const res = await api.get<CoupleWeddingGuestsDashboard>(`/my-weddings/${weddingId}/guests`)
  return res.data
}

export const toggleWeddingWishVisibility = async (
  weddingId: number,
  wishId: number,
  isVisible: boolean
): Promise<{ success: boolean; message: string }> => {
  const res = await api.patch(`/my-weddings/${weddingId}/wishes/${wishId}/visibility`, { isVisible })
  return res.data
}

export const deleteWeddingRsvp = async (
  weddingId: number,
  rsvpId: number
): Promise<{ success: boolean; message: string }> => {
  const res = await api.delete(`/my-weddings/${weddingId}/rsvps/${rsvpId}`)
  return res.data
}

export const getPublicWeddingInvitation = async (slug: string): Promise<PublicWeddingInvitation> => {
  const res = await api.get<PublicWeddingInvitation>(`/wedding-invitation/${encodeURIComponent(slug)}`)
  return res.data
}

export const submitPublicWeddingRsvp = async (
  slug: string,
  payload: {
    guestName: string
    phone?: string
    guestSide: string
    attendanceStatus: string
    guestCount: number
    note?: string
  }
): Promise<{ success: boolean; message: string; data: WeddingRsvpItem }> => {
  const res = await api.post(`/wedding-invitation/${encodeURIComponent(slug)}/rsvp`, payload)
  return res.data
}

export const submitPublicWeddingWish = async (
  slug: string,
  payload: {
    guestName: string
    relationship?: string
    message: string
  }
): Promise<{ success: boolean; message: string; data: WeddingWishItem }> => {
  const res = await api.post(`/wedding-invitation/${encodeURIComponent(slug)}/wishes`, payload)
  return res.data
}

// ==================== ADMIN CMS APIs ====================

export const getAdminWeddingTemplates = async (params: {
  search?: string
  status?: string
  page?: number
  pageSize?: number
}): Promise<PagedAdminResponse<AdminWeddingTemplateRow>> => {
  const res = await api.get<PagedAdminResponse<AdminWeddingTemplateRow>>('/admin/wedding-templates', { params })
  return res.data
}

export const createAdminWeddingTemplate = async (payload: {
  name: string
  templateKey: string
  category: string
  description?: string
  previewImageUrl?: string
  price: number
  isFreeWithVip: boolean
  isFeatured: boolean
  isActive: boolean
  displayOrder: number
  defaultConfigJson?: string
}): Promise<{ success: boolean; message: string; templateId: number }> => {
  const res = await api.post('/admin/wedding-templates', payload)
  return res.data
}

export const updateAdminWeddingTemplate = async (
  templateId: number,
  payload: {
    name: string
    templateKey: string
    category: string
    description?: string
    previewImageUrl?: string
    price: number
    isFreeWithVip: boolean
    isFeatured: boolean
    isActive: boolean
    displayOrder: number
    defaultConfigJson?: string
  }
): Promise<{ success: boolean; message: string }> => {
  const res = await api.put(`/admin/wedding-templates/${templateId}`, payload)
  return res.data
}

export const deleteAdminWeddingTemplate = async (
  templateId: number
): Promise<{ success: boolean; message: string }> => {
  const res = await api.delete(`/admin/wedding-templates/${templateId}`)
  return res.data
}

export const getAdminCoupleWeddings = async (params: {
  search?: string
  status?: string
  page?: number
  pageSize?: number
}): Promise<PagedAdminResponse<AdminCoupleWeddingRow>> => {
  const res = await api.get<PagedAdminResponse<AdminCoupleWeddingRow>>(
    '/admin/wedding-templates/couple-weddings',
    { params }
  )
  return res.data
}

export const updateAdminCoupleWeddingStatus = async (
  weddingId: number,
  status: 'DRAFT' | 'PUBLISHED' | 'ARCHIVED'
): Promise<{ success: boolean; message: string }> => {
  const res = await api.patch(`/admin/wedding-templates/couple-weddings/${weddingId}/status`, { status })
  return res.data
}

export const deleteAdminCoupleWedding = async (
  weddingId: number
): Promise<{ success: boolean; message: string }> => {
  const res = await api.delete(`/admin/wedding-templates/couple-weddings/${weddingId}`)
  return res.data
}
