export type PaymentMethod = 'BANK_TRANSFER' | 'VNPAY' | 'MOMO' | 'CASH' | 'CARD' | 'OTHER'
export type PaymentStatus = 'PENDING' | 'PAID' | 'FAILED' | 'REFUNDED'

export interface BankTransferInfo {
  bankCode: string
  bankName: string
  accountNumber: string
  accountName: string
  transferContent: string
  suggestedAmount: number
  qrImageUrl: string
}

export interface PaymentRecord {
  paymentId: number
  bookingId: number
  amount: number
  paymentMethod: PaymentMethod
  paymentStatus: PaymentStatus
  transactionCode?: string | null
  paymentDate?: string | null
  note?: string | null
  createdAt: string
}

export interface BookingPaymentSummary {
  bookingId: number
  bookingCode: string
  bookingStatus: string
  totalAmount: number
  depositAmount: number
  paidAmount: number
  remainingAmount: number
  isDepositCompleted: boolean
  bankTransferInfo: BankTransferInfo
  payments: PaymentRecord[]
}

export interface PaymentSummaryResponse {
  success: boolean
  message: string
  summary?: BookingPaymentSummary | null
}

export interface CreatePaymentRequest {
  bookingCode: string
  phone?: string | null
  amount: number
  paymentMethod: PaymentMethod
  note?: string | null
}

export interface CreatePaymentResponse {
  success: boolean
  message: string
  payment?: PaymentRecord | null
  bankTransferInfo?: BankTransferInfo | null
  summary?: BookingPaymentSummary | null
}
