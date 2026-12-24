export type BookingStatus = 'PENDING' | 'CONFIRMED' | 'IN_PROGRESS' | 'COMPLETED' | 'CANCELLED'

export interface CreateBookingItemRequest {
  packageId?: number | null
  serviceId?: number | null
  quantity: number
}

export interface CreateBookingRequest {
  fullName: string
  phone: string
  email?: string | null
  address?: string | null
  eventDate: string // YYYY-MM-DD
  note?: string | null
  items: CreateBookingItemRequest[]
}

export interface BookingItemDto {
  bookingItemId: number
  packageId?: number | null
  serviceId?: number | null
  itemType: 'PACKAGE' | 'SERVICE'
  itemName: string
  slug?: string | null
  imageUrl?: string | null
  quantity: number
  unitPrice: number
  totalPrice: number
}

export interface BookingPaymentBriefDto {
  paymentId: number
  amount: number
  paymentMethod: string
  paymentStatus: string
  transactionCode?: string | null
  paymentDate?: string | null
  note?: string | null
  createdAt: string
}

export interface BookingReviewBriefDto {
  reviewId: number
  rating: number
  title?: string | null
  comment?: string | null
  isApproved: boolean
  createdAt: string
}

export interface BookingDetailDto {
  bookingId: number
  bookingCode: string
  bookingDate: string
  eventDate?: string | null
  status: BookingStatus
  subtotal: number
  discountAmount: number
  totalAmount: number
  depositAmount: number
  paidAmount: number
  remainingAmount: number
  note?: string | null
  createdAt: string
  customerName: string
  customerPhone: string
  customerEmail?: string | null
  customerAddress?: string | null
  canCancel: boolean
  canReview: boolean
  canPay: boolean
  items: BookingItemDto[]
  payments: BookingPaymentBriefDto[]
  review?: BookingReviewBriefDto | null
}

export interface BookingActionResponse {
  success: boolean
  message: string
  booking?: BookingDetailDto | null
}

export interface BookingListResponse {
  success: boolean
  message: string
  items: BookingDetailDto[]
  totalItems: number
  page: number
  pageSize: number
  totalPages: number
}

export interface DateAvailabilityDto {
  date: string
  bookingCount: number
  status: 'AVAILABLE' | 'LIMITED' | 'FULL'
}

export interface MonthAvailabilityResponse {
  success: boolean
  year: number
  month: number
  maxBookingsPerDay: number
  dates: DateAvailabilityDto[]
}

export interface CartItem {
  key: string // "PKG-1" or "SVC-2"
  itemType: 'PACKAGE' | 'SERVICE'
  packageId?: number | null
  serviceId?: number | null
  name: string
  slug: string
  price: number
  imageUrl?: string | null
  quantity: number
}
