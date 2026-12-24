export interface CustomerProfile {
  userId: string
  customerId?: number | null
  username: string
  email: string
  fullName: string
  phone?: string | null
  address?: string | null
  dateOfBirth?: string | null
  note?: string | null
  createdAt: string
  totalBookings: number
  completedBookings: number
  totalReviews: number
}

export interface ProfileResponse {
  success: boolean
  message: string
  profile?: CustomerProfile | null
}

export interface UpdateProfileRequest {
  fullName: string
  phone: string
  address?: string | null
  dateOfBirth?: string | null
  note?: string | null
}

export interface ChangePasswordRequest {
  currentPassword: string
  newPassword: string
  confirmPassword: string
}

export interface SimpleActionResponse {
  success: boolean
  message: string
}
