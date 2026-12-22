import api from '@/boot/api-gateway/axios'
import type {
  AdminAlbumRow,
  AdminBannerRow,
  AdminImageBannerRow,
  AdminPackageRow,
  AdminPhotoRow,
  AdminPortfolioCategoryRow,
  AdminServiceRow,
  PagedAdminResponse,
  ServiceOptionItem
} from '@/types/admin'

export interface ApiActionResult {
  success: boolean
  message: string
}

export const adminCmsService = {
  // ==================== IMAGE UPLOAD ====================
  async uploadSingleImage(file: File, folder: 'albums' | 'photos' | 'banners' | 'services' | 'packages' | 'general' = 'general') {
    const formData = new FormData()
    formData.append('file', file)
    const res = await api.post<{ success: boolean; message: string; url?: string; fileName?: string }>(
      '/admin/upload/image',
      formData,
      {
        params: { folder },
        headers: { 'Content-Type': 'multipart/form-data' }
      }
    )
    return res.data
  },

  async uploadMultipleImages(files: File[], folder: 'photos' | 'banners' | 'albums' = 'photos') {
    const formData = new FormData()
    files.forEach((f) => formData.append('files', f))
    const res = await api.post<{ success: boolean; message: string; urls: string[] }>(
      '/admin/upload/images',
      formData,
      {
        params: { folder },
        headers: { 'Content-Type': 'multipart/form-data' }
      }
    )
    return res.data
  },

  // ==================== PORTFOLIO CATEGORIES ====================
  async getCategories(search?: string): Promise<{ success: boolean; items: AdminPortfolioCategoryRow[] }> {
    const res = await api.get<{ success: boolean; items: AdminPortfolioCategoryRow[] }>('/admin/portfolio/categories', {
      params: search ? { search } : {}
    })
    return res.data
  },

  async createCategory(payload: {
    name: string
    slug?: string
    description?: string
    isActive: boolean
    displayOrder: number
  }): Promise<ApiActionResult> {
    const res = await api.post<ApiActionResult>('/admin/portfolio/categories', payload)
    return res.data
  },

  async updateCategory(
    categoryId: number,
    payload: { name: string; slug?: string; description?: string; isActive: boolean; displayOrder: number }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/portfolio/categories/${categoryId}`, payload)
    return res.data
  },

  async deleteCategory(categoryId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/portfolio/categories/${categoryId}`)
    return res.data
  },

  // ==================== ALBUMS ====================
  async getAlbums(params: {
    search?: string
    categoryId?: number | null
    status?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminAlbumRow>> {
    const res = await api.get<PagedAdminResponse<AdminAlbumRow>>('/admin/portfolio/albums', { params })
    return res.data
  },

  async createAlbum(payload: {
    categoryId: number
    title: string
    slug?: string
    description?: string
    coverImageUrl?: string
    isFeatured: boolean
    isActive: boolean
    displayOrder: number
  }): Promise<ApiActionResult & { albumId?: number }> {
    const res = await api.post<ApiActionResult & { albumId?: number }>('/admin/portfolio/albums', payload)
    return res.data
  },

  async updateAlbum(
    albumId: number,
    payload: {
      categoryId: number
      title: string
      slug?: string
      description?: string
      coverImageUrl?: string
      isFeatured: boolean
      isActive: boolean
      displayOrder: number
    }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/portfolio/albums/${albumId}`, payload)
    return res.data
  },

  async deleteAlbum(albumId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/portfolio/albums/${albumId}`)
    return res.data
  },

  // ==================== ALBUM PHOTOS ====================
  async getAlbumPhotos(albumId: number): Promise<{ success: boolean; items: AdminPhotoRow[] }> {
    const res = await api.get<{ success: boolean; items: AdminPhotoRow[] }>(`/admin/portfolio/albums/${albumId}/photos`)
    return res.data
  },

  async addPhoto(
    albumId: number,
    payload: { imageUrl: string; thumbnailUrl?: string; caption?: string; displayOrder: number; isActive: boolean }
  ): Promise<ApiActionResult> {
    const res = await api.post<ApiActionResult>(`/admin/portfolio/albums/${albumId}/photos`, payload)
    return res.data
  },

  async bulkAddPhotos(
    albumId: number,
    photos: Array<{ imageUrl: string; caption?: string; displayOrder?: number; isActive?: boolean }>
  ): Promise<ApiActionResult> {
    const res = await api.post<ApiActionResult>(`/admin/portfolio/albums/${albumId}/photos/bulk`, {
      photos: photos.map((p) => ({
        imageUrl: p.imageUrl,
        caption: p.caption || '',
        displayOrder: p.displayOrder ?? 0,
        isActive: p.isActive ?? true
      }))
    })
    return res.data
  },

  async updatePhoto(
    photoId: number,
    payload: { imageUrl?: string; caption?: string; displayOrder: number; isActive: boolean }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/portfolio/photos/${photoId}`, payload)
    return res.data
  },

  async deletePhoto(photoId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/portfolio/photos/${photoId}`)
    return res.data
  },

  async setAlbumCoverFromPhoto(albumId: number, photoId: number): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/portfolio/albums/${albumId}/cover/${photoId}`)
    return res.data
  },

  // ==================== BANNERS ====================
  async getBanners(params: {
    search?: string
    status?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminBannerRow>> {
    const res = await api.get<PagedAdminResponse<AdminBannerRow>>('/admin/banner', { params })
    return res.data
  },

  async createBanner(payload: {
    title: string
    description?: string
    linkUrl?: string
    displayOrder: number
    isActive: boolean
    startDate?: string | null
    endDate?: string | null
  }): Promise<ApiActionResult & { bannerId?: number }> {
    const res = await api.post<ApiActionResult & { bannerId?: number }>('/admin/banner', payload)
    return res.data
  },

  async updateBanner(
    bannerId: number,
    payload: {
      title: string
      description?: string
      linkUrl?: string
      displayOrder: number
      isActive: boolean
      startDate?: string | null
      endDate?: string | null
    }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/banner/${bannerId}`, payload)
    return res.data
  },

  async deleteBanner(bannerId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/banner/${bannerId}`)
    return res.data
  },

  async getBannerImages(bannerId: number): Promise<{ success: boolean; items: AdminImageBannerRow[] }> {
    const res = await api.get<{ success: boolean; items: AdminImageBannerRow[] }>(`/admin/banner/${bannerId}/images`)
    return res.data
  },

  async addBannerImage(
    bannerId: number,
    payload: { imageUrl: string; mobileImageUrl?: string; altText?: string; displayOrder: number; isActive: boolean }
  ): Promise<ApiActionResult> {
    const res = await api.post<ApiActionResult>(`/admin/banner/${bannerId}/images`, payload)
    return res.data
  },

  async updateBannerImage(
    imageBannerId: number,
    payload: { imageUrl: string; mobileImageUrl?: string; altText?: string; displayOrder: number; isActive: boolean }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/banner/images/${imageBannerId}`, payload)
    return res.data
  },

  async deleteBannerImage(imageBannerId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/banner/images/${imageBannerId}`)
    return res.data
  },

  // ==================== SERVICES & PACKAGES ====================
  async getServices(params: {
    search?: string
    status?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminServiceRow>> {
    const res = await api.get<PagedAdminResponse<AdminServiceRow>>('/admin/catalog/services', { params })
    return res.data
  },

  async getAllServicesForSelect(): Promise<{ success: boolean; items: ServiceOptionItem[] }> {
    const res = await api.get<{ success: boolean; items: ServiceOptionItem[] }>('/admin/catalog/services/all')
    return res.data
  },

  async createService(payload: {
    name: string
    slug?: string
    description?: string
    price: number
    durationMinutes?: number | null
    imageUrl?: string
    isActive: boolean
  }): Promise<ApiActionResult> {
    const res = await api.post<ApiActionResult>('/admin/catalog/services', payload)
    return res.data
  },

  async updateService(
    serviceId: number,
    payload: {
      name: string
      slug?: string
      description?: string
      price: number
      durationMinutes?: number | null
      imageUrl?: string
      isActive: boolean
    }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/catalog/services/${serviceId}`, payload)
    return res.data
  },

  async deleteService(serviceId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/catalog/services/${serviceId}`)
    return res.data
  },

  async getPackages(params: {
    search?: string
    status?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminPackageRow>> {
    const res = await api.get<PagedAdminResponse<AdminPackageRow>>('/admin/catalog/packages', { params })
    return res.data
  },

  async createPackage(payload: {
    name: string
    slug?: string
    description?: string
    price: number
    imageUrl?: string
    isActive: boolean
    services: Array<{ serviceId: number; quantity: number }>
  }): Promise<ApiActionResult> {
    const res = await api.post<ApiActionResult>('/admin/catalog/packages', payload)
    return res.data
  },

  async updatePackage(
    packageId: number,
    payload: {
      name: string
      slug?: string
      description?: string
      price: number
      imageUrl?: string
      isActive: boolean
      services: Array<{ serviceId: number; quantity: number }>
    }
  ): Promise<ApiActionResult> {
    const res = await api.put<ApiActionResult>(`/admin/catalog/packages/${packageId}`, payload)
    return res.data
  },

  async deletePackage(packageId: number): Promise<ApiActionResult> {
    const res = await api.delete<ApiActionResult>(`/admin/catalog/packages/${packageId}`)
    return res.data
  }
}

export default adminCmsService
