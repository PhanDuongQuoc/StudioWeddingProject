import api from '@/boot/api-gateway/axios'
import type {
  CreatePaymentRequest,
  CreatePaymentResponse,
  PaymentSummaryResponse
} from '@/types/payment'

export const paymentService = {
  async getBookingPaymentSummary(bookingCode: string, phone?: string | null): Promise<PaymentSummaryResponse> {
    const res = await api.get<PaymentSummaryResponse>(
      `/payment/booking/${encodeURIComponent(bookingCode)}`,
      { params: phone ? { phone } : {} }
    )
    return res.data
  },

  async createPayment(payload: CreatePaymentRequest): Promise<CreatePaymentResponse> {
    const res = await api.post<CreatePaymentResponse>('/payment/create', payload)
    return res.data
  },

  async confirmDemoPayment(paymentId: number, phone?: string | null): Promise<PaymentSummaryResponse> {
    const res = await api.post<PaymentSummaryResponse>(`/payment/${paymentId}/confirm-demo`, {
      phone: phone || null
    })
    return res.data
  }
}

export default paymentService
