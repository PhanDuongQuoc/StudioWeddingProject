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

// ==================== CMS & PORTFOLIO ====================
export interface AdminPortfolioCategoryRow {
  categoryId: number
  name: string
  slug: string
  description?: string | null
  isActive: boolean
  displayOrder: number
  albumCount: number
  createdAt: string
}

export interface AdminAlbumRow {
  albumId: number
  categoryId: number
  categoryName: string
  title: string
  slug: string
  description?: string | null
  coverImageUrl?: string | null
  isFeatured: boolean
  isActive: boolean
  displayOrder: number
  photoCount: number
  createdAt: string
  updatedAt: string
}

export interface AdminPhotoRow {
  photoId: number
  albumId: number
  imageUrl: string
  thumbnailUrl?: string | null
  caption?: string | null
  displayOrder: number
  isActive: boolean
  createdAt: string
}

export interface AdminBannerRow {
  bannerId: number
  title: string
  description?: string | null
  linkUrl?: string | null
  displayOrder: number
  isActive: boolean
  startDate?: string | null
  endDate?: string | null
  imageCount: number
  firstImageUrl?: string | null
  createdAt: string
  updatedAt: string
}

export interface AdminImageBannerRow {
  imageBannerId: number
  bannerId: number
  imageUrl: string
  mobileImageUrl?: string | null
  altText?: string | null
  displayOrder: number
  isActive: boolean
  createdAt: string
}

export interface AdminServiceRow {
  serviceId: number
  name: string
  slug: string
  description?: string | null
  price: number
  durationMinutes?: number | null
  imageUrl?: string | null
  isActive: boolean
  createdAt: string
  updatedAt: string
}

export interface AdminPackageServiceItem {
  serviceId: number
  serviceName: string
  servicePrice: number
  quantity: number
}

export interface AdminPackageRow {
  packageId: number
  name: string
  slug: string
  description?: string | null
  price: number
  imageUrl?: string | null
  isActive: boolean
  createdAt: string
  updatedAt: string
  includedServices: AdminPackageServiceItem[]
}

export interface ServiceOptionItem {
  serviceId: number
  name: string
  price: number
  isActive: boolean
}

// ==================== RBAC (ADMIN ONLY) ====================
export interface AdminAccountRow {
  userId: string
  username: string
  email: string
  fullName: string
  phone?: string | null
  isActive: boolean
  createdAt: string
  updatedAt: string
  roleIds: number[]
  roleNames: string[]
  isCurrentUser: boolean
}

export interface AdminPermissionItem {
  permissionId: number
  name: string
  description?: string | null
  groupKey: string
  groupLabel: string
}

export interface AdminRoleDetail {
  roleId: number
  name: string
  description?: string | null
  isSystemRole: boolean
  canEditPermissions: boolean
  userCount: number
  permissionIds: number[]
  createdAt: string
}
