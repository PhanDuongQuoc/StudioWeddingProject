import api from '@/boot/api-gateway/axios'
import type {
  CreateBookingRequest,
  BookingActionResponse,
  BookingListResponse,
  MonthAvailabilityResponse
} from '@/types/booking'

export const bookingService = {
  async getMonthAvailability(year: number, month: number): Promise<MonthAvailabilityResponse> {
    const res = await api.get<MonthAvailabilityResponse>('/booking/availability', {
      params: { year, month }
    })
    return res.data
  },

  async createBooking(payload: CreateBookingRequest): Promise<BookingActionResponse> {
    const res = await api.post<BookingActionResponse>('/booking', payload)
    return res.data
  },

  async getMyBookings(status = 'ALL', page = 1, pageSize = 10): Promise<BookingListResponse> {
    const res = await api.get<BookingListResponse>('/booking/my-bookings', {
      params: { status, page, pageSize }
    })
    return res.data
  },

  async getBookingDetail(bookingCode: string): Promise<BookingActionResponse> {
    const res = await api.get<BookingActionResponse>(`/booking/${encodeURIComponent(bookingCode)}`)
    return res.data
  },

  async lookupBooking(bookingCode: string, phone: string): Promise<BookingActionResponse> {
    const res = await api.get<BookingActionResponse>('/booking/lookup', {
      params: { bookingCode, phone }
    })
    return res.data
  },

  async cancelBooking(bookingId: number, reason?: string): Promise<BookingActionResponse> {
    const res = await api.put<BookingActionResponse>(`/booking/${bookingId}/cancel`, {
      reason: reason || ''
    })
    return res.data
  }
}

export default bookingService
