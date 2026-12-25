import api from '@/boot/api-gateway/axios'

export interface ChatBotUserHistoryItem {
  role: 'user' | 'model'
  text: string
}

export interface ChatBotUserSuggestedLink {
  label: string
  path: string
}

export interface ChatBotUserRequest {
  message: string
  history?: ChatBotUserHistoryItem[]
}

export interface ChatBotUserResponse {
  answer: string
  suggestedLinks: ChatBotUserSuggestedLink[]
  toolsUsed: string[]
}

export interface ChatBotUserConfig {
  botName: string
  welcomeMessage: string
  suggestedQuestions: string[]
  model: string
}

/**
 * Lấy cấu hình Trợ lý AI trang User từ Configurations/UserPage/chatbot-user.yml
 */
export const getChatBotUserConfig = async (): Promise<ChatBotUserConfig> => {
  const response = await api.get<ChatBotUserConfig>('/ChatBotUser/config')
  return response.data
}

/**
 * Gửi tin nhắn tới Trợ lý AI trang User (hỗ trợ lịch sử hội thoại + Tool Calling)
 */
export const sendChatBotUserMessage = async (
  payload: ChatBotUserRequest
): Promise<ChatBotUserResponse> => {
  const response = await api.post<ChatBotUserResponse>('/ChatBotUser', payload, {
    timeout: 60000
  })
  return response.data
}

export default {
  getChatBotUserConfig,
  sendChatBotUserMessage
}
