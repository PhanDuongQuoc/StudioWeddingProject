import api from '@/boot/api-gateway/axios'
import type {
  CreateReviewRequest,
  ReviewActionResponse,
  ReviewListResponse
} from '@/types/review'

export const reviewService = {
  async getPublicReviews(params: {
    packageId?: number | null
    serviceId?: number | null
    rating?: number | null
    page?: number
    pageSize?: number
  }): Promise<ReviewListResponse> {
    const res = await api.get<ReviewListResponse>('/review', { params })
    return res.data
  },

  async createReview(payload: CreateReviewRequest): Promise<ReviewActionResponse> {
    const res = await api.post<ReviewActionResponse>('/review', payload)
    return res.data
  }
}

export default reviewService
