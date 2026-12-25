<template>
  <div class="admin-chat-widget" :class="{ 'is-chat-open': isOpen }">
    <!-- Chat Panel docked to the LEFT of the floating button (or centered when expanded) -->
    <transition name="admin-chat-pop">
      <div
        v-if="isOpen"
        class="admin-chat-host"
        :class="{ 'is-expanded-host': isExpanded }"
        @click.self="handleBackdropClick"
      >
        <section
          class="admin-chat-panel"
          :class="{ 'is-expanded': isExpanded }"
          role="dialog"
          :aria-modal="isExpanded"
          :aria-label="botName"
        >
          <!-- Pure White Executive Header with Crimson Accent -->
          <header class="admin-chat-header">
            <div class="admin-chat-brand">
              <span class="admin-chat-logo" aria-hidden="true">
                <i class="fa-solid fa-robot"></i>
              </span>
              <div class="admin-chat-brand-text">
                <h2 class="admin-chat-title font-serif">{{ botName }}</h2>
                <p class="admin-chat-sub">
                  <span class="status-dot" aria-hidden="true"></span>
                  Báo cáo, tra cứu &amp; điều hành nhanh Studio
                </p>
              </div>
            </div>

            <div class="admin-chat-actions">
              <button
                type="button"
                class="hdr-btn"
                title="Xóa cuộc trò chuyện"
                aria-label="Xóa cuộc trò chuyện"
                :disabled="isSending || messages.length <= 1"
                @click="resetConversation"
              >
                <i class="fa-regular fa-trash-can"></i>
              </button>
              <button
                type="button"
                class="hdr-btn desktop-only-btn"
                :title="isExpanded ? 'Thu nhỏ về góc phải' : 'Phóng to giữa màn hình'"
                :aria-label="isExpanded ? 'Thu nhỏ về góc phải' : 'Phóng to giữa màn hình'"
                @click="isExpanded = !isExpanded"
              >
                <i
                  :class="
                    isExpanded
                      ? 'fa-solid fa-down-left-and-up-right-to-center'
                      : 'fa-solid fa-up-right-and-down-left-from-center'
                  "
                ></i>
              </button>
              <button
                type="button"
                class="hdr-btn"
                title="Đóng khung trợ lý"
                aria-label="Đóng khung trợ lý"
                @click="closeChat"
              >
                <i class="fa-solid fa-xmark"></i>
              </button>
            </div>
          </header>

          <!-- Pure White Stream -->
          <div ref="streamRef" class="admin-chat-stream" aria-live="polite">
            <div v-if="isLoadingConfig && messages.length === 0" class="stream-loading">
              <span class="pulse-dot"></span>
              <span>Đang tải cấu hình Trợ lý Quản trị...</span>
            </div>

            <article
              v-for="msg in messages"
              :key="msg.id"
              class="msg-row"
              :class="[
                msg.role === 'user' ? 'is-user' : 'is-assistant',
                { 'is-error': msg.isError }
              ]"
            >
              <div class="msg-box">
                <div v-if="msg.actionExecuted" class="msg-action-badge">
                  <i class="fa-solid fa-circle-check" aria-hidden="true"></i>
                  <span>Đã cập nhật dữ liệu hệ thống</span>
                </div>

                <div class="msg-html" v-html="formatMessageHtml(msg.text)"></div>

                <div v-if="msg.isError && msg.retryPrompt" class="msg-retry-row">
                  <button
                    type="button"
                    class="retry-btn"
                    :disabled="isSending"
                    @click="handleRetry(msg.retryPrompt)"
                  >
                    Thử gửi lại
                  </button>
                </div>

                <div
                  v-if="msg.suggestedLinks && msg.suggestedLinks.length > 0"
                  class="msg-links"
                >
                  <button
                    v-for="link in msg.suggestedLinks"
                    :key="link.path"
                    type="button"
                    class="msg-link-btn"
                    @click="navigateToLink(link.path)"
                  >
                    <i class="fa-solid fa-arrow-up-right-from-square" aria-hidden="true"></i>
                    <span>{{ link.label }}</span>
                  </button>
                </div>

                <time class="msg-time">{{ msg.time }}</time>
              </div>
            </article>

            <!-- Suggested Admin Operations from chatbot-admin.yml -->
            <div
              v-if="showSuggestions && suggestedQuestions.length > 0 && !isSending"
              class="admin-suggestions"
            >
              <p class="suggestions-label">Tác vụ quản trị nhanh</p>
              <div class="suggestions-list">
                <button
                  v-for="q in suggestedQuestions"
                  :key="q"
                  type="button"
                  class="suggestion-btn"
                  @click="sendMessage(q)"
                >
                  {{ q }}
                </button>
              </div>
            </div>

            <!-- In-Progress Thinking State -->
            <div v-if="isSending" class="admin-thinking" role="status">
              <span class="thinking-dots" aria-hidden="true">
                <i></i><i></i><i></i>
              </span>
              <span>Đang truy vấn &amp; xử lý dữ liệu quản trị...</span>
            </div>
          </div>

          <!-- Clean No-Scrollbar Composer -->
          <form class="admin-chat-composer" @submit.prevent="handleSubmit">
            <textarea
              ref="inputRef"
              v-model="draftMessage"
              class="composer-textarea"
              rows="1"
              maxlength="1200"
              placeholder="Hỏi doanh thu, việc cần duyệt hoặc ra lệnh xử lý đơn..."
              :disabled="isSending"
              @input="autoResizeTextarea"
              @keydown.enter.exact.prevent="handleSubmit"
            ></textarea>

            <button
              type="submit"
              class="composer-submit"
              :disabled="isSending || !draftMessage.trim()"
              aria-label="Gửi lệnh quản trị"
            >
              Gửi
            </button>
          </form>
        </section>
      </div>
    </transition>

    <!-- Floating Admin Chatbot Trigger (always visible on bottom-right) -->
    <div class="admin-trigger-wrap">
      <span class="trigger-tooltip">Trợ lý Quản trị AI</span>
      <button
        type="button"
        class="admin-chat-trigger"
        :class="{ 'is-active': isOpen }"
        :aria-expanded="isOpen"
        aria-label="Mở Trợ lý Quản trị AI"
        @click="toggleOpen"
      >
        <i class="fa-solid fa-robot"></i>
        <span class="trigger-online-dot" aria-hidden="true"></span>
      </button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onBeforeUnmount, nextTick, watch } from 'vue'
import { useRouter } from 'vue-router'
import {
  getAdminChatBotConfig,
  sendAdminChatBotMessage,
  type AdminChatBotHistoryItem,
  type AdminChatBotSuggestedLink
} from '@/services/adminChatBotService'

interface AdminChatUiMessage {
  id: string
  role: 'user' | 'model'
  text: string
  time: string
  suggestedLinks?: AdminChatBotSuggestedLink[]
  actionExecuted?: boolean
  isError?: boolean
  retryPrompt?: string
}

const STORAGE_KEY = 'hysu_admin_chatbot_thread_v1'

const DEFAULT_WELCOME =
  'Xin chào! Mình là Trợ lý Quản trị Hỷ Sự Studio. Mình có thể thống kê doanh thu, tổng hợp việc cần duyệt gấp, xem lịch chụp sắp tới hoặc thực hiện xác nhận đơn, duyệt cọc, xử lý tư vấn và duyệt đánh giá.'

const DEFAULT_SUGGESTIONS = [
  'Hôm nay còn những việc gì cần duyệt gấp?',
  'Doanh thu năm nay và tháng này bao nhiêu, gói nào bán chạy nhất?',
  '7 ngày tới studio có những lịch chụp nào?',
  'Xem các yêu cầu tư vấn mới chưa ai liên hệ'
]

const emit = defineEmits<{
  (e: 'refresh-badges'): void
}>()

const router = useRouter()

const isOpen = ref(false)
const isExpanded = ref(false)
const isLoadingConfig = ref(false)
const isSending = ref(false)
const configLoaded = ref(false)

const botName = ref('Trợ lý Quản trị Hỷ Sự')
const welcomeMessage = ref(DEFAULT_WELCOME)
const suggestedQuestions = ref<string[]>([...DEFAULT_SUGGESTIONS])

const messages = ref<AdminChatUiMessage[]>([])
const draftMessage = ref('')

const streamRef = ref<HTMLElement | null>(null)
const inputRef = ref<HTMLTextAreaElement | null>(null)

const showSuggestions = computed(() => messages.value.every((m) => m.role === 'model'))

function nowTimeLabel(): string {
  return new Date().toLocaleTimeString('vi-VN', {
    hour: '2-digit',
    minute: '2-digit'
  })
}

function createId(): string {
  return `${Date.now()}-${Math.random().toString(36).slice(2, 8)}`
}

function saveThread() {
  try {
    const clean = messages.value.filter((m) => !m.isError).slice(-30)
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(clean))
  } catch {
    // Ignore storage error
  }
}

function restoreThread() {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY)
    if (!raw) return
    const parsed = JSON.parse(raw) as AdminChatUiMessage[]
    if (Array.isArray(parsed) && parsed.length > 0) {
      messages.value = parsed
    }
  } catch {
    // Ignore invalid storage
  }
}

async function scrollToBottom() {
  await nextTick()
  const el = streamRef.value
  if (el) {
    el.scrollTop = el.scrollHeight
  }
}

function autoResizeTextarea() {
  const el = inputRef.value
  if (!el) return
  el.style.height = '38px'
  if (el.value.length === 0) return
  el.style.height = `${Math.min(el.scrollHeight, 120)}px`
}

async function ensureConfigLoaded() {
  if (configLoaded.value) return
  isLoadingConfig.value = true
  try {
    const cfg = await getAdminChatBotConfig()
    if (cfg.botName) botName.value = cfg.botName
    if (cfg.welcomeMessage) welcomeMessage.value = cfg.welcomeMessage
    if (Array.isArray(cfg.suggestedQuestions) && cfg.suggestedQuestions.length > 0) {
      suggestedQuestions.value = cfg.suggestedQuestions
    }
    configLoaded.value = true
  } catch {
    // Giữ giá trị mặc định nếu tạm không tải được config
  } finally {
    isLoadingConfig.value = false
    if (messages.value.length === 0) {
      messages.value.push({
        id: createId(),
        role: 'model',
        text: welcomeMessage.value,
        time: nowTimeLabel()
      })
      saveThread()
    }
    await scrollToBottom()
  }
}

async function toggleOpen() {
  isOpen.value = !isOpen.value
  if (isOpen.value) {
    await ensureConfigLoaded()
    await scrollToBottom()
    await nextTick()
    inputRef.value?.focus()
  } else {
    isExpanded.value = false
  }
}

function closeChat() {
  isOpen.value = false
  isExpanded.value = false
}

function handleBackdropClick() {
  if (isExpanded.value) {
    isExpanded.value = false
  }
}

function handleKeydown(e: KeyboardEvent) {
  if (e.key === 'Escape' && isExpanded.value) {
    isExpanded.value = false
  }
}

function buildHistoryForApi(): AdminChatBotHistoryItem[] {
  return messages.value
    .slice(1)
    .filter((m) => !m.isError && m.text.trim().length > 0)
    .slice(-12)
    .map((m) => ({
      role: m.role,
      text: m.text
    }))
}

async function sendMessage(rawText: string) {
  const text = rawText.trim()
  if (!text || isSending.value) return

  const historyBeforeSend = buildHistoryForApi()

  messages.value.push({
    id: createId(),
    role: 'user',
    text,
    time: nowTimeLabel()
  })
  draftMessage.value = ''
  if (inputRef.value) {
    inputRef.value.style.height = '38px'
  }
  saveThread()
  await scrollToBottom()

  isSending.value = true
  try {
    const res = await sendAdminChatBotMessage({
      message: text,
      history: historyBeforeSend
    })

    messages.value.push({
      id: createId(),
      role: 'model',
      text: res.answer || 'Chưa nhận được nội dung phản hồi từ trợ lý quản trị.',
      time: nowTimeLabel(),
      suggestedLinks: res.suggestedLinks || [],
      actionExecuted: Boolean(res.actionExecuted)
    })
    saveThread()

    if (res.actionExecuted) {
      emit('refresh-badges')
    }
  } catch (err: unknown) {
    const status = (err as { response?: { status?: number } })?.response?.status
    const errorMsg =
      status === 401 || status === 403
        ? 'Phiên đăng nhập quản trị đã hết hạn hoặc tài khoản không đủ quyền. Vui lòng đăng nhập lại.'
        : 'Không thể kết nối tới API Trợ lý Quản trị. Kiểm tra máy chủ Backend hoặc thử gửi lại.'

    messages.value.push({
      id: createId(),
      role: 'model',
      text: errorMsg,
      time: nowTimeLabel(),
      isError: true,
      retryPrompt: text
    })
  } finally {
    isSending.value = false
    await scrollToBottom()
    await nextTick()
    inputRef.value?.focus()
  }
}

function handleSubmit() {
  void sendMessage(draftMessage.value)
}

function handleRetry(promptText: string) {
  const lastIdx = messages.value.length - 1
  if (lastIdx >= 0 && messages.value[lastIdx]?.isError) {
    messages.value.splice(lastIdx, 1)
  }
  const prevIdx = messages.value.length - 1
  if (prevIdx >= 0 && messages.value[prevIdx]?.role === 'user' && messages.value[prevIdx]?.text === promptText) {
    messages.value.splice(prevIdx, 1)
  }
  void sendMessage(promptText)
}

function resetConversation() {
  if (isSending.value) return
  sessionStorage.removeItem(STORAGE_KEY)
  messages.value = [
    {
      id: createId(),
      role: 'model',
      text: welcomeMessage.value,
      time: nowTimeLabel()
    }
  ]
  saveThread()
  void scrollToBottom()
  void nextTick(() => inputRef.value?.focus())
}

function navigateToLink(path: string) {
  if (!path) return
  void router.push(path)
  if (isExpanded.value) {
    isExpanded.value = false
  }
  if (window.innerWidth <= 600) {
    closeChat()
  }
}

function escapeHtml(input: string): string {
  return input
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&#39;')
}

function applyInlineFormatting(escapedLine: string): string {
  return escapedLine
    .replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>')
    .replace(/`([^`]+)`/g, '<code>$1</code>')
}

function formatMessageHtml(raw: string): string {
  const safe = escapeHtml(raw || '')
  const lines = safe.split(/\r?\n/)
  const blocks: string[] = []
  let listItems: string[] = []

  const flushList = () => {
    if (listItems.length > 0) {
      blocks.push(`<ul>${listItems.join('')}</ul>`)
      listItems = []
    }
  }

  for (const line of lines) {
    const trimmed = line.trim()
    if (!trimmed) {
      flushList()
      continue
    }

    if (/^(-{3,}|\*{3,}|_{3,})$/.test(trimmed)) {
      flushList()
      blocks.push('<hr class="msg-divider" />')
      continue
    }

    const headingMatch = trimmed.match(/^#{1,4}\s+(.*)$/)
    if (headingMatch && headingMatch[1] !== undefined) {
      flushList()
      blocks.push(`<p class="msg-heading">${applyInlineFormatting(headingMatch[1])}</p>`)
      continue
    }

    const bulletMatch = trimmed.match(/^(?:[-*•]|\d+\.)\s+(.*)$/)
    if (bulletMatch && bulletMatch[1] !== undefined) {
      listItems.push(`<li>${applyInlineFormatting(bulletMatch[1])}</li>`)
    } else {
      flushList()
      blocks.push(`<p>${applyInlineFormatting(trimmed)}</p>`)
    }
  }

  flushList()
  return blocks.join('')
}

watch(
  () => messages.value.length,
  () => {
    void scrollToBottom()
  }
)

watch(isExpanded, async () => {
  await scrollToBottom()
  await nextTick()
  inputRef.value?.focus()
})

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
  restoreThread()
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleKeydown)
})
</script>

<style lang="scss" scoped>
.admin-chat-widget {
  position: fixed;
  right: 24px;
  bottom: 24px;
  display: flex;
  flex-direction: row;
  align-items: flex-end;
  gap: 14px;
  z-index: 2100;

  &.is-chat-open {
    z-index: 2500;
  }

  @media (max-width: 600px) {
    right: 16px;
    bottom: 18px;
  }
}

.admin-trigger-wrap {
  position: relative;
  display: flex;
  align-items: center;

  &:hover .trigger-tooltip {
    opacity: 1;
    visibility: visible;
    transform: translateX(0);
  }
}

.trigger-tooltip {
  position: absolute;
  right: calc(100% + 10px);
  white-space: nowrap;
  background-color: #1C1B18;
  color: #FFFFFF;
  font-size: 0.78rem;
  font-weight: 500;
  padding: 5px 10px;
  border-radius: 4px;
  box-shadow: 0 6px 18px rgba(28, 27, 24, 0.18);
  opacity: 0;
  visibility: hidden;
  transform: translateX(6px);
  transition: opacity 0.18s ease, transform 0.18s ease;
  pointer-events: none;

  @media (max-width: 600px) {
    display: none;
  }
}

.admin-chat-trigger {
  position: relative;
  width: 48px;
  height: 48px;
  border-radius: 50%;
  background-color: #9B1D20;
  color: #FFFFFF;
  border: 1px solid #7A1417;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.08rem;
  cursor: pointer;
  box-shadow: 0 8px 22px rgba(155, 29, 32, 0.28);
  transition: background-color 0.18s ease, transform 0.18s ease, box-shadow 0.18s ease;

  &:hover,
  &.is-active {
    background-color: #7A1417;
    transform: translateY(-1px);
  }

  &.is-active {
    box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.2), 0 8px 22px rgba(155, 29, 32, 0.3);
  }

  .trigger-online-dot {
    position: absolute;
    top: 3px;
    right: 3px;
    width: 9px;
    height: 9px;
    border-radius: 50%;
    background-color: #10B981;
    border: 2px solid #FFFFFF;
  }
}

/* --- Host & Centered Expanded Backdrop --- */
.admin-chat-host {
  display: flex;
  align-items: flex-end;

  &.is-expanded-host {
    position: fixed;
    inset: 0;
    z-index: 3000;
    align-items: center;
    justify-content: center;
    padding: 24px;
    background-color: rgba(28, 27, 24, 0.42);
    backdrop-filter: blur(2px);
  }
}

.admin-chat-panel {
  width: 408px;
  height: min(600px, calc(100vh - 64px));
  max-width: calc(100vw - 104px);
  display: flex;
  flex-direction: column;
  background-color: #FFFFFF;
  border: 1px solid #E2DDD5;
  border-radius: 6px;
  box-shadow: 0 20px 50px rgba(28, 27, 24, 0.16);
  overflow: hidden;

  &.is-expanded {
    width: min(860px, calc(100vw - 48px));
    max-width: calc(100vw - 48px);
    height: min(82vh, 760px);
    box-shadow: 0 28px 72px rgba(28, 27, 24, 0.26);
  }

  @media (max-width: 600px) {
    position: fixed;
    inset: 0;
    width: 100vw;
    max-width: 100vw;
    height: 100dvh;
    border: none;
    border-radius: 0;
    box-shadow: none;
    z-index: 2600;

    &.is-expanded {
      width: 100vw;
      height: 100dvh;
    }
  }
}

/* --- Pure White Executive Header --- */
.admin-chat-header {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 13px 16px;
  background-color: #FFFFFF;
  border-bottom: 1px solid #EAE6DF;
  border-top: 3px solid #9B1D20;
}

.admin-chat-brand {
  display: flex;
  align-items: center;
  gap: 11px;
  min-width: 0;
}

.admin-chat-logo {
  flex-shrink: 0;
  width: 34px;
  height: 34px;
  border-radius: 50%;
  background-color: #9B1D20;
  color: #FFFFFF;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.92rem;
}

.admin-chat-brand-text {
  min-width: 0;
}

.admin-chat-title {
  margin: 0;
  font-size: 1.2rem;
  font-weight: 600;
  line-height: 1.15;
  color: #1C1B18;
}

.admin-chat-sub {
  margin: 2px 0 0;
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 0.74rem;
  color: #6B655D;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.status-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background-color: #10B981;
  flex-shrink: 0;
}

.admin-chat-actions {
  display: flex;
  align-items: center;
  gap: 4px;
  flex-shrink: 0;
}

.hdr-btn {
  width: 30px;
  height: 30px;
  border: 1px solid transparent;
  border-radius: 4px;
  background: transparent;
  color: #5B554D;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.85rem;
  transition: color 0.16s ease, background-color 0.16s ease, border-color 0.16s ease;

  &:hover:not(:disabled) {
    color: #9B1D20;
    background-color: #FAF8F5;
    border-color: #E2DDD5;
  }

  &:disabled {
    opacity: 0.35;
    cursor: not-allowed;
  }
}

.desktop-only-btn {
  @media (max-width: 600px) {
    display: none;
  }
}

/* --- Message Stream --- */
.admin-chat-stream {
  flex: 1 1 auto;
  overflow-y: auto;
  padding: 16px;
  display: flex;
  flex-direction: column;
  gap: 13px;
  background-color: #FFFFFF;
}

.admin-chat-panel.is-expanded .admin-chat-stream {
  padding: 20px 26px;
}

.stream-loading {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 11px 13px;
  font-size: 0.83rem;
  color: #5B554D;
  background-color: #FAFAFA;
  border: 1px solid #EAE6DF;
  border-radius: 4px;
}

.pulse-dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background-color: #9B1D20;
  animation: quietFade 1.2s ease-in-out infinite;
}

.msg-row {
  display: flex;
  flex-direction: column;
  max-width: 90%;

  &.is-assistant {
    align-self: flex-start;

    .msg-box {
      background-color: #FAF9F7;
      color: #1C1B18;
      border: 1px solid #EAE6DF;
      border-left: 2px solid #9B1D20;
      border-radius: 4px;
      padding: 11px 13px 9px;
    }

    .msg-time {
      color: #8A8379;
    }
  }

  &.is-user {
    align-self: flex-end;

    .msg-box {
      background-color: #1F2937;
      color: #FFFFFF;
      border: 1px solid #1F2937;
      border-radius: 4px;
      padding: 10px 13px 8px;
    }

    .msg-time {
      color: #CBD5E1;
      text-align: right;
    }
  }

  &.is-error .msg-box {
    background-color: #FEF2F2;
    border-color: #FECACA;
    border-left-color: #9B1D20;
  }
}

.admin-chat-panel.is-expanded .msg-row {
  max-width: 78%;
}

.msg-action-badge {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  margin-bottom: 8px;
  padding: 3px 8px;
  font-size: 0.72rem;
  font-weight: 600;
  color: #065F46;
  background-color: #ECFDF5;
  border: 1px solid #A7F3D0;
  border-radius: 3px;
}

.msg-html {
  font-size: 0.86rem;
  line-height: 1.56;
  word-break: break-word;

  :deep(p) {
    margin: 0 0 7px;

    &:last-child {
      margin-bottom: 0;
    }
  }

  :deep(ul) {
    margin: 4px 0 8px;
    padding-left: 17px;

    &:last-child {
      margin-bottom: 0;
    }
  }

  :deep(li) {
    margin-bottom: 4px;

    &:last-child {
      margin-bottom: 0;
    }
  }

  :deep(strong) {
    font-weight: 600;
  }

  :deep(code) {
    font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, monospace;
    font-size: 0.82em;
    padding: 1px 4px;
    background-color: rgba(28, 27, 24, 0.06);
    border-radius: 2px;
  }

  :deep(.msg-divider) {
    border: none;
    border-top: 1px solid #EAE6DF;
    margin: 9px 0;
  }

  :deep(.msg-heading) {
    font-weight: 600;
    color: #9B1D20;
    margin: 6px 0 4px;
  }
}

.msg-time {
  display: block;
  margin-top: 6px;
  font-size: 0.69rem;
}

.msg-retry-row {
  margin-top: 8px;
}

.retry-btn {
  padding: 5px 11px;
  font-size: 0.77rem;
  font-weight: 500;
  color: #9B1D20;
  background-color: #FFFFFF;
  border: 1px solid #9B1D20;
  border-radius: 4px;
  cursor: pointer;

  &:hover:not(:disabled) {
    background-color: #9B1D20;
    color: #FFFFFF;
  }
}

.msg-links {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  margin-top: 10px;
  padding-top: 9px;
  border-top: 1px solid #EAE6DF;
}

.msg-link-btn {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 10px;
  font-size: 0.76rem;
  font-weight: 500;
  color: #9B1D20;
  background-color: #FFFFFF;
  border: 1px solid #DDD6CC;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.16s ease, color 0.16s ease, border-color 0.16s ease;

  i {
    font-size: 0.7rem;
  }

  &:hover {
    background-color: #9B1D20;
    border-color: #9B1D20;
    color: #FFFFFF;
  }
}

/* --- Quick Admin Suggestions --- */
.admin-suggestions {
  margin-top: 2px;
}

.suggestions-label {
  margin: 0 0 8px;
  font-size: 0.75rem;
  font-weight: 500;
  color: #7C766B;
}

.suggestions-list {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.suggestion-btn {
  width: 100%;
  text-align: left;
  padding: 8px 12px;
  font-size: 0.82rem;
  line-height: 1.42;
  color: #1C1B18;
  background-color: #FFFFFF;
  border: 1px solid #E2DDD5;
  border-radius: 4px;
  cursor: pointer;
  transition: border-color 0.16s ease, color 0.16s ease, background-color 0.16s ease;

  &:hover {
    border-color: #9B1D20;
    background-color: #FDF8F8;
    color: #9B1D20;
  }
}

/* --- Thinking Indicator --- */
.admin-thinking {
  align-self: flex-start;
  display: inline-flex;
  align-items: center;
  gap: 9px;
  padding: 9px 12px;
  font-size: 0.79rem;
  color: #5B554D;
  background-color: #FAF9F7;
  border: 1px solid #EAE6DF;
  border-left: 2px solid #9B1D20;
  border-radius: 4px;
}

.thinking-dots {
  display: inline-flex;
  align-items: center;
  gap: 3px;

  i {
    display: block;
    width: 4px;
    height: 4px;
    border-radius: 50%;
    background-color: #9B1D20;
    animation: quietFade 1.1s ease-in-out infinite;

    &:nth-child(2) {
      animation-delay: 0.18s;
    }

    &:nth-child(3) {
      animation-delay: 0.36s;
    }
  }
}

@keyframes quietFade {
  0%,
  100% {
    opacity: 0.25;
  }
  50% {
    opacity: 1;
  }
}

/* --- No-Scrollbar Composer --- */
.admin-chat-composer {
  flex-shrink: 0;
  display: flex;
  align-items: flex-end;
  gap: 8px;
  padding: 10px 12px;
  background-color: #FFFFFF;
  border-top: 1px solid #EAE6DF;
}

.composer-textarea {
  flex: 1 1 auto;
  resize: none;
  height: 38px;
  min-height: 38px;
  max-height: 120px;
  padding: 8px 11px;
  font-family: var(--font-sans);
  font-size: 0.85rem;
  line-height: 20px;
  color: #1C1B18;
  background-color: #FAFAFA;
  border: 1px solid #DDD6CC;
  border-radius: 4px;
  outline: none;
  overflow-y: auto;
  scrollbar-width: none;
  -ms-overflow-style: none;
  transition: border-color 0.16s ease, background-color 0.16s ease;

  &::-webkit-scrollbar {
    display: none;
  }

  &::placeholder {
    color: #8A8379;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }

  &:focus {
    background-color: #FFFFFF;
    border-color: #9B1D20;
  }

  &:disabled {
    opacity: 0.6;
  }
}

.composer-submit {
  flex-shrink: 0;
  height: 38px;
  padding: 0 16px;
  font-family: var(--font-sans);
  font-size: 0.84rem;
  font-weight: 500;
  color: #FFFFFF;
  background-color: #9B1D20;
  border: 1px solid #9B1D20;
  border-radius: 4px;
  cursor: pointer;
  transition: background-color 0.16s ease, border-color 0.16s ease;

  &:hover:not(:disabled) {
    background-color: #7A1417;
    border-color: #7A1417;
  }

  &:disabled {
    opacity: 0.45;
    cursor: not-allowed;
  }
}

.admin-chat-pop-enter-active,
.admin-chat-pop-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
}

.admin-chat-pop-enter-from,
.admin-chat-pop-leave-to {
  opacity: 0;
  transform: translateX(10px);
}
</style>
