export interface CreateReviewRequest {
  bookingId: number
  rating: number
  title?: string | null
  comment: string
}

export interface PublicReviewItem {
  reviewId: number
  customerName: string
  rating: number
  title?: string | null
  comment?: string | null
  createdAt: string
  bookedItemNames: string[]
}

export interface RatingBreakdown {
  star: number
  count: number
}

export interface ReviewActionResponse {
  success: boolean
  message: string
  review?: PublicReviewItem | null
}

export interface ReviewListResponse {
  success: boolean
  message: string
  averageRating: number
  totalApprovedReviews: number
  ratingBreakdown: RatingBreakdown[]
  items: PublicReviewItem[]
  totalItems: number
  page: number
  pageSize: number
  totalPages: number
}
