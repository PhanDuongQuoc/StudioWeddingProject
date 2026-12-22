import type { BookingDetailDto } from '@/types/booking'

export interface AdminLoginRequest {
  identifier: string
  password: string
}

export interface AdminUserInfo {
  userId: string
  username: string
  email: string
  fullName: string
  phone?: string | null
}

export interface AdminBadgeSummary {
  pendingBookings: number
  pendingPayments: number
  pendingReviews: number
  newContacts: number
}

export interface AdminLoginResponse {
  success: boolean
  message: string
  accessToken: string
  tokenType: string
  user?: AdminUserInfo | null
  roles: string[]
  permissions: string[]
}

export interface AdminMeResponse {
  success: boolean
  message: string
  user?: AdminUserInfo | null
  roles: string[]
  permissions: string[]
  badges: AdminBadgeSummary
}

export interface MonthlyRevenuePoint {
  month: number
  label: string
  revenue: number
  bookingCount: number
}

export interface NamedCountPoint {
  key: string
  label: string
  count: number
  amount: number
}

export interface TopItemMetric {
  itemType: string
  itemName: string
  quantitySold: number
  totalRevenue: number
}

export interface UpcomingBookingRow {
  bookingId: number
  bookingCode: string
  customerName: string
  customerPhone: string
  eventDate?: string | null
  status: string
  totalAmount: number
  paidAmount: number
  createdAt: string
}

export interface AdminDashboardOverview {
  selectedYear: number
  availableYears: number[]
  totalPaidRevenue: number
  currentMonthRevenue: number
  previousMonthRevenue: number
  revenueGrowthPercent: number
  totalBookings: number
  pendingBookings: number
  confirmedBookings: number
  completedBookings: number
  totalCustomers: number
  newCustomersThisMonth: number
  averageRating: number
  pendingReviews: number
  newContacts: number
  monthlyTrends: MonthlyRevenuePoint[]
  bookingStatusDistribution: NamedCountPoint[]
  topItems: TopItemMetric[]
  paymentMethodBreakdown: NamedCountPoint[]
  upcomingEvents: UpcomingBookingRow[]
  recentBookings: UpcomingBookingRow[]
}

export interface AdminDashboardResponse {
  success: boolean
  message: string
  data?: AdminDashboardOverview | null
}

export interface AdminPaymentRow {
  paymentId: number
  bookingId: number
  bookingCode: string
  customerName: string
  customerPhone: string
  amount: number
  paymentMethod: string
  paymentStatus: string
  transactionCode?: string | null
  paymentDate?: string | null
  note?: string | null
  createdAt: string
}

export interface AdminReviewRow {
  reviewId: number
  bookingId: number
  bookingCode: string
  customerName: string
  customerPhone: string
  rating: number
  title?: string | null
  comment?: string | null
  isApproved: boolean
  createdAt: string
  bookedItems: string[]
}

export interface AdminCustomerRow {
  customerId: number
  userId?: string | null
  fullName: string
  phone: string
  email?: string | null
  address?: string | null
  dateOfBirth?: string | null
  note?: string | null
  totalBookings: number
  totalSpent: number
  createdAt: string
}

export interface AdminContactRow {
  contactRequestId: number
  name: string
  phone?: string | null
  email?: string | null
  subject?: string | null
  message: string
  status: string
  handledByName?: string | null
  handledAt?: string | null
  createdAt: string
}

export interface PagedAdminResponse<T> {
  success: boolean
  message: string
  items: T[]
  totalItems: number
  page: number
  pageSize: number
  totalPages: number
}

export type AdminBookingRow = BookingDetailDto
