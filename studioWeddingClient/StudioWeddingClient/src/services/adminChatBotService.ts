import api from '@/boot/api-gateway/axios'

export interface AdminChatBotHistoryItem {
  role: 'user' | 'model'
  text: string
}

export interface AdminChatBotSuggestedLink {
  label: string
  path: string
}

export interface AdminChatBotRequest {
  message: string
  history?: AdminChatBotHistoryItem[]
}

export interface AdminChatBotResponse {
  answer: string
  suggestedLinks: AdminChatBotSuggestedLink[]
  toolsUsed: string[]
  actionExecuted: boolean
}

export interface AdminChatBotConfig {
  botName: string
  welcomeMessage: string
  suggestedQuestions: string[]
  model: string
}

/**
 * Lấy cấu hình Trợ lý Quản trị từ Configurations/AdminPage/chatbot-admin.yml
 */
export const getAdminChatBotConfig = async (): Promise<AdminChatBotConfig> => {
  const response = await api.get<AdminChatBotConfig>('/admin/chatbot/config')
  return response.data
}

/**
 * Gửi câu hỏi hoặc lệnh vận hành tới Trợ lý AI Quản trị (JWT đính kèm tự động qua interceptor)
 */
export const sendAdminChatBotMessage = async (
  payload: AdminChatBotRequest
): Promise<AdminChatBotResponse> => {
  const response = await api.post<AdminChatBotResponse>('/admin/chatbot', payload, {
    timeout: 60000
  })
  return response.data
}

export default {
  getAdminChatBotConfig,
  sendAdminChatBotMessage
}
