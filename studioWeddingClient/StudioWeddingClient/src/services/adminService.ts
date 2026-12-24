import api from '@/boot/api-gateway/axios'
import type { BookingActionResponse } from '@/types/booking'
import type {
  AdminBookingRow,
  AdminContactRow,
  AdminCustomerRow,
  AdminDashboardResponse,
  AdminLoginRequest,
  AdminLoginResponse,
  AdminMeResponse,
  AdminPaymentRow,
  AdminReviewRow,
  PagedAdminResponse,
  UpcomingBookingRow
} from '@/types/admin'

export const adminService = {
  async login(payload: AdminLoginRequest): Promise<AdminLoginResponse> {
    const res = await api.post<AdminLoginResponse>('/admin/auth/login', payload)
    return res.data
  },

  async getMe(): Promise<AdminMeResponse> {
    const res = await api.get<AdminMeResponse>('/admin/auth/me')
    return res.data
  },

  async getDashboardOverview(year?: number): Promise<AdminDashboardResponse> {
    const res = await api.get<AdminDashboardResponse>('/admin/dashboard/overview', {
      params: year ? { year } : {}
    })
    return res.data
  },

  async getUpcomingEventsPaged(page = 1, pageSize = 6): Promise<PagedAdminResponse<UpcomingBookingRow>> {
    const res = await api.get<PagedAdminResponse<UpcomingBookingRow>>('/admin/dashboard/upcoming-events', {
      params: { page, pageSize }
    })
    return res.data
  },

  async getRecentBookingsPaged(page = 1, pageSize = 6): Promise<PagedAdminResponse<UpcomingBookingRow>> {
    const res = await api.get<PagedAdminResponse<UpcomingBookingRow>>('/admin/dashboard/recent-bookings', {
      params: { page, pageSize }
    })
    return res.data
  },

  // Bookings
  async getBookings(params: {
    search?: string
    status?: string
    eventFrom?: string
    eventTo?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminBookingRow>> {
    const res = await api.get<PagedAdminResponse<AdminBookingRow>>('/admin/booking', { params })
    return res.data
  },

  async updateBookingStatus(bookingId: number, status: string, note?: string): Promise<BookingActionResponse> {
    const res = await api.put<BookingActionResponse>(`/admin/booking/${bookingId}/status`, { status, note })
    return res.data
  },

  async adjustBooking(
    bookingId: number,
    payload: { discountAmount: number; depositAmount?: number | null; eventDate?: string | null; note?: string | null }
  ): Promise<BookingActionResponse> {
    const res = await api.put<BookingActionResponse>(`/admin/booking/${bookingId}/adjustment`, payload)
    return res.data
  },

  // Payments
  async getPayments(params: {
    search?: string
    status?: string
    method?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminPaymentRow>> {
    const res = await api.get<PagedAdminResponse<AdminPaymentRow>>('/admin/payment', { params })
    return res.data
  },

  async recordPayment(payload: {
    bookingCode: string
    amount: number
    paymentMethod: string
    paymentStatus: string
    transactionCode?: string
    note?: string
  }): Promise<{ success: boolean; message: string }> {
    const res = await api.post<{ success: boolean; message: string }>('/admin/payment/record', payload)
    return res.data
  },

  async updatePaymentStatus(
    paymentId: number,
    paymentStatus: string,
    note?: string
  ): Promise<{ success: boolean; message: string }> {
    const res = await api.put<{ success: boolean; message: string }>(`/admin/payment/${paymentId}/status`, {
      paymentStatus,
      note
    })
    return res.data
  },

  // Reviews
  async getReviews(params: {
    approval?: string
    rating?: number | null
    search?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminReviewRow>> {
    const res = await api.get<PagedAdminResponse<AdminReviewRow>>('/admin/review', { params })
    return res.data
  },

  async setReviewApproval(reviewId: number, isApproved: boolean): Promise<{ success: boolean; message: string }> {
    const res = await api.put<{ success: boolean; message: string }>(`/admin/review/${reviewId}/approval`, {
      isApproved
    })
    return res.data
  },

  async deleteReview(reviewId: number): Promise<{ success: boolean; message: string }> {
    const res = await api.delete<{ success: boolean; message: string }>(`/admin/review/${reviewId}`)
    return res.data
  },

  // Customers & Contact Requests
  async getCustomers(params: {
    search?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminCustomerRow>> {
    const res = await api.get<PagedAdminResponse<AdminCustomerRow>>('/admin/customer', { params })
    return res.data
  },

  async getContactRequests(params: {
    status?: string
    search?: string
    sortBy?: string
    sortDir?: 'asc' | 'desc'
    page?: number
    pageSize?: number
  }): Promise<PagedAdminResponse<AdminContactRow>> {
    const res = await api.get<PagedAdminResponse<AdminContactRow>>('/admin/contact-request', { params })
    return res.data
  },

  async updateContactStatus(contactRequestId: number, status: string): Promise<{ success: boolean; message: string }> {
    const res = await api.put<{ success: boolean; message: string }>(
      `/admin/contact-request/${contactRequestId}/status`,
      { status }
    )
    return res.data
  }
}

export default adminService
