import api from '@/boot/api-gateway/axios'
import type {
  ProfileResponse,
  UpdateProfileRequest,
  ChangePasswordRequest,
  SimpleActionResponse
} from '@/types/profile'

export const profileService = {
  async getMyProfile(): Promise<ProfileResponse> {
    const res = await api.get<ProfileResponse>('/profile/me')
    return res.data
  },

  async updateMyProfile(payload: UpdateProfileRequest): Promise<ProfileResponse> {
    const res = await api.put<ProfileResponse>('/profile/me', payload)
    return res.data
  },

  async changePassword(payload: ChangePasswordRequest): Promise<SimpleActionResponse> {
    const res = await api.put<SimpleActionResponse>('/profile/change-password', payload)
    return res.data
  }
}

export default profileService
