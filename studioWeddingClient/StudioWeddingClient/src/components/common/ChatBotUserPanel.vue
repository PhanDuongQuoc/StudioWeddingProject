<template>
  <div
    class="chat-panel-host"
    :class="{ 'is-expanded-host': isExpanded }"
    @click.self="handleBackdropClick"
  >
    <section
      class="studio-chat-panel"
      :class="{ 'is-expanded': isExpanded }"
      role="dialog"
      :aria-modal="isExpanded"
      :aria-label="botName"
    >
      <!-- Editorial Midnight Jade Header -->
      <header class="chat-header">
        <div class="chat-brand">
          <span class="chat-seal" aria-hidden="true">
            <i class="fa-solid fa-robot"></i>
          </span>
          <div class="chat-brand-text">
            <h2 class="chat-name font-serif">{{ botName }}</h2>
            <p class="chat-subtitle">
              <span class="presence-dot" aria-hidden="true"></span>
              Tư vấn gói cưới, lịch chụp &amp; dịch vụ
            </p>
          </div>
        </div>

        <div class="chat-header-actions">
          <button
            type="button"
            class="header-action-btn"
            title="Xóa cuộc trò chuyện"
            aria-label="Xóa cuộc trò chuyện"
            :disabled="isSending || messages.length <= 1"
            @click="resetConversation"
          >
            <i class="fa-regular fa-trash-can"></i>
          </button>
          <button
            type="button"
            class="header-action-btn desktop-only-btn"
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
            class="header-action-btn"
            title="Đóng khung chat"
            aria-label="Đóng khung chat"
            @click="emit('close')"
          >
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>
      </header>

      <!-- Archival Paper Message Stream -->
      <div ref="messagesContainerRef" class="chat-stream" aria-live="polite">
        <div v-if="isLoadingConfig && messages.length === 0" class="chat-loading-init">
          <span class="loading-pulse"></span>
          <span>Đang chuẩn bị bàn tư vấn Hỷ Sự Studio...</span>
        </div>

        <article
          v-for="msg in messages"
          :key="msg.id"
          class="chat-entry"
          :class="[
            msg.role === 'user' ? 'is-user' : 'is-advisor',
            { 'is-error': msg.isError }
          ]"
        >
          <div class="entry-body">
            <div class="entry-content" v-html="formatMessageHtml(msg.text)"></div>

            <!-- Actionable Retry on Network/API Error -->
            <div v-if="msg.isError && msg.retryPrompt" class="entry-error-actions">
              <button
                type="button"
                class="retry-btn"
                :disabled="isSending"
                @click="handleRetry(msg.retryPrompt)"
              >
                Thử gửi lại
              </button>
            </div>

            <!-- Real Navigation Links returned by Studio Tools -->
            <div
              v-if="msg.suggestedLinks && msg.suggestedLinks.length > 0"
              class="entry-links"
            >
              <button
                v-for="link in msg.suggestedLinks"
                :key="link.path"
                type="button"
                class="entry-link-chip"
                @click="navigateToLink(link.path)"
              >
                <i class="fa-regular fa-compass" aria-hidden="true"></i>
                <span>{{ link.label }}</span>
              </button>
            </div>

            <time class="entry-time">{{ msg.time }}</time>
          </div>
        </article>

        <!-- Quiet Suggested Questions from chatbot-user.yml -->
        <div
          v-if="showSuggestions && suggestedQuestions.length > 0 && !isSending"
          class="chat-suggestions"
        >
          <p class="suggestions-heading">Câu hỏi thường gặp</p>
          <div class="suggestions-list">
            <button
              v-for="question in suggestedQuestions"
              :key="question"
              type="button"
              class="suggestion-item"
              @click="sendMessage(question)"
            >
              {{ question }}
            </button>
          </div>
        </div>

        <!-- Calm In-Progress Advisor Indicator -->
        <div v-if="isSending" class="chat-thinking" role="status">
          <span class="thinking-bars" aria-hidden="true">
            <i></i><i></i><i></i>
          </span>
          <span>Đang tra cứu dữ liệu Hỷ Sự Studio...</span>
        </div>
      </div>

      <!-- Clean Hairline Composer (No Scrollbar) -->
      <form class="chat-composer" @submit.prevent="handleSubmit">
        <textarea
          ref="inputRef"
          v-model="draftMessage"
          class="composer-input"
          rows="1"
          maxlength="1000"
          placeholder="Nhập câu hỏi về gói cưới, lịch chụp..."
          :disabled="isSending"
          @input="autoResizeTextarea"
          @keydown.enter.exact.prevent="handleSubmit"
        ></textarea>

        <button
          type="submit"
          class="composer-send"
          :disabled="isSending || !draftMessage.trim()"
          aria-label="Gửi tin nhắn"
        >
          Gửi
        </button>
      </form>
    </section>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onBeforeUnmount, nextTick, watch } from 'vue'
import { useRouter } from 'vue-router'
import {
  getChatBotUserConfig,
  sendChatBotUserMessage,
  type ChatBotUserHistoryItem,
  type ChatBotUserSuggestedLink
} from '@/services/chatBotUserService'

interface ChatUiMessage {
  id: string
  role: 'user' | 'model'
  text: string
  time: string
  suggestedLinks?: ChatBotUserSuggestedLink[]
  isError?: boolean
  retryPrompt?: string
}

const STORAGE_KEY = 'hysu_user_chatbot_thread_v1'

const DEFAULT_WELCOME =
  'Xin chào! Mình là Trợ lý Hỷ Sự Studio. Mình có thể giúp bạn xem bảng giá gói cưới, dịch vụ lẻ, gợi ý album, kiểm tra ngày trống lịch hoặc để lại thông tin tư vấn. Bạn đang quan tâm điều gì ạ?'

const DEFAULT_SUGGESTIONS = [
  'Gói cưới nào dưới 20 triệu phù hợp chụp phong cách Hong Kong?',
  'Bên studio có những dịch vụ cưới lẻ nào?',
  'Cho mình xem vài album ảnh cưới nổi bật',
  'Ngày cuối tuần tới bên mình còn trống lịch không?'
]

const emit = defineEmits<{
  (e: 'close'): void
}>()

const router = useRouter()

const botName = ref('Trợ lý Hỷ Sự Studio')
const welcomeMessage = ref(DEFAULT_WELCOME)
const suggestedQuestions = ref<string[]>([...DEFAULT_SUGGESTIONS])

const messages = ref<ChatUiMessage[]>([])
const draftMessage = ref('')
const isLoadingConfig = ref(false)
const isSending = ref(false)
const isExpanded = ref(false)

const messagesContainerRef = ref<HTMLElement | null>(null)
const inputRef = ref<HTMLTextAreaElement | null>(null)

const showSuggestions = computed(() => {
  return messages.value.every((m) => m.role === 'model')
})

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
    const cleanMessages = messages.value.filter((m) => !m.isError).slice(-30)
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(cleanMessages))
  } catch {
    // Ignore storage quota errors
  }
}

function restoreThread(): boolean {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY)
    if (!raw) return false
    const parsed = JSON.parse(raw) as ChatUiMessage[]
    if (Array.isArray(parsed) && parsed.length > 0) {
      messages.value = parsed
      return true
    }
  } catch {
    // Ignore corrupted storage
  }
  return false
}

async function scrollToBottom() {
  await nextTick()
  const el = messagesContainerRef.value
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

async function loadConfig() {
  isLoadingConfig.value = true
  try {
    const cfg = await getChatBotUserConfig()
    if (cfg.botName) botName.value = cfg.botName
    if (cfg.welcomeMessage) welcomeMessage.value = cfg.welcomeMessage
    if (Array.isArray(cfg.suggestedQuestions) && cfg.suggestedQuestions.length > 0) {
      suggestedQuestions.value = cfg.suggestedQuestions
    }
  } catch {
    // Giữ nguyên giá trị mặc định nếu API config tạm chưa kết nối được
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

function buildHistoryForApi(): ChatBotUserHistoryItem[] {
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
    const res = await sendChatBotUserMessage({
      message: text,
      history: historyBeforeSend
    })

    messages.value.push({
      id: createId(),
      role: 'model',
      text: res.answer || 'Chưa nhận được nội dung phản hồi từ trợ lý.',
      time: nowTimeLabel(),
      suggestedLinks: res.suggestedLinks || []
    })
    saveThread()
  } catch {
    messages.value.push({
      id: createId(),
      role: 'model',
      text: 'Không thể kết nối tới máy chủ tư vấn lúc này. Kiểm tra kết nối mạng hoặc thử gửi lại câu hỏi.',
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
    emit('close')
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

onMounted(async () => {
  window.addEventListener('keydown', handleKeydown)
  restoreThread()
  await loadConfig()
  await nextTick()
  inputRef.value?.focus()
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', handleKeydown)
})
</script>

<style lang="scss" scoped>
.chat-panel-host {
  display: flex;
  align-items: flex-end;

  &.is-expanded-host {
    position: fixed;
    inset: 0;
    z-index: 1400;
    align-items: center;
    justify-content: center;
    padding: 24px;
    background-color: rgba(17, 34, 32, 0.48);
    backdrop-filter: blur(2px);
  }
}

.studio-chat-panel {
  width: 396px;
  height: min(600px, calc(100vh - 64px));
  max-width: calc(100vw - 104px);
  display: flex;
  flex-direction: column;
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  box-shadow: 0 22px 54px rgba(17, 34, 32, 0.22);
  overflow: hidden;

  &.is-expanded {
    width: min(840px, calc(100vw - 48px));
    max-width: calc(100vw - 48px);
    height: min(82vh, 760px);
    box-shadow: 0 28px 72px rgba(17, 34, 32, 0.34);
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
    z-index: 1200;

    &.is-expanded {
      width: 100vw;
      height: 100dvh;
    }
  }
}

/* --- Midnight Jade Editorial Header --- */
.chat-header {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  padding: 14px 16px;
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
  border-bottom: 1px solid rgba(201, 138, 58, 0.4);
}

.chat-brand {
  display: flex;
  align-items: center;
  gap: 12px;
  min-width: 0;
}

.chat-seal {
  flex-shrink: 0;
  width: 34px;
  height: 34px;
  border-radius: 50%;
  background-color: var(--color-burgundy);
  color: #F7F3EB;
  border: 1px solid rgba(247, 243, 235, 0.28);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.92rem;
  line-height: 1;
}

.chat-brand-text {
  min-width: 0;
}

.chat-name {
  margin: 0;
  font-size: 1.24rem;
  font-weight: 600;
  line-height: 1.15;
  color: var(--color-ivory-on-dark);
  letter-spacing: 0.01em;
}

.chat-subtitle {
  margin: 3px 0 0;
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 0.74rem;
  color: var(--color-muted-on-dark);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.presence-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  background-color: var(--color-amber);
  flex-shrink: 0;
}

.chat-header-actions {
  display: flex;
  align-items: center;
  gap: 4px;
  flex-shrink: 0;
}

.header-action-btn {
  width: 30px;
  height: 30px;
  border: 1px solid transparent;
  border-radius: var(--radius-xs);
  background: transparent;
  color: var(--color-muted-on-dark);
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 0.85rem;
  transition: color 0.18s ease, border-color 0.18s ease, background-color 0.18s ease;

  &:hover:not(:disabled) {
    color: var(--color-ivory-on-dark);
    border-color: rgba(201, 138, 58, 0.35);
    background-color: rgba(255, 255, 255, 0.05);
  }

  &:disabled {
    opacity: 0.4;
    cursor: not-allowed;
  }
}

.desktop-only-btn {
  @media (max-width: 600px) {
    display: none;
  }
}

/* --- Archival Paper Message Stream --- */
.chat-stream {
  flex: 1 1 auto;
  overflow-y: auto;
  padding: 18px 16px 14px;
  display: flex;
  flex-direction: column;
  gap: 14px;
  background-color: var(--color-paper-light);
}

.studio-chat-panel.is-expanded .chat-stream {
  padding: 22px 26px 18px;
}

.chat-loading-init {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 12px 14px;
  font-size: 0.84rem;
  color: var(--color-ink-soft);
  background-color: var(--color-paper);
  border: 1px solid var(--color-border-light);
  border-radius: var(--radius-xs);
}

.loading-pulse {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background-color: var(--color-burgundy);
  animation: quietPulse 1.3s ease-in-out infinite;
}

.chat-entry {
  display: flex;
  flex-direction: column;
  max-width: 88%;

  &.is-advisor {
    align-self: flex-start;

    .entry-body {
      background-color: var(--color-paper);
      color: var(--color-ink);
      border: 1px solid var(--color-border-light);
      border-left: 2px solid var(--color-burgundy);
      border-radius: var(--radius-xs);
      padding: 11px 13px 9px;
    }

    .entry-time {
      color: var(--color-muted);
    }
  }

  &.is-user {
    align-self: flex-end;

    .entry-body {
      background-color: var(--color-film-dark);
      color: var(--color-ivory-on-dark);
      border: 1px solid var(--color-film-teal);
      border-radius: var(--radius-xs);
      padding: 10px 13px 8px;
    }

    .entry-time {
      color: var(--color-muted-on-dark);
      text-align: right;
    }
  }

  &.is-error .entry-body {
    background-color: #FDF5F5;
    border-color: rgba(155, 29, 32, 0.28);
    border-left-color: var(--color-burgundy);
  }
}

.studio-chat-panel.is-expanded .chat-entry {
  max-width: 78%;
}

.entry-content {
  font-size: 0.87rem;
  line-height: 1.58;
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
    background-color: rgba(28, 27, 24, 0.07);
    border-radius: 2px;
  }

  :deep(.msg-divider) {
    border: none;
    border-top: 1px solid var(--color-border-light);
    margin: 9px 0;
  }

  :deep(.msg-heading) {
    font-weight: 600;
    color: var(--color-burgundy);
    margin: 6px 0 4px;
  }
}

.entry-time {
  display: block;
  margin-top: 6px;
  font-size: 0.69rem;
}

.entry-error-actions {
  margin-top: 8px;
}

.retry-btn {
  padding: 5px 11px;
  font-size: 0.78rem;
  font-weight: 500;
  color: var(--color-burgundy);
  background-color: transparent;
  border: 1px solid var(--color-burgundy);
  border-radius: var(--radius-xs);
  cursor: pointer;
  transition: background-color 0.18s ease, color 0.18s ease;

  &:hover:not(:disabled) {
    background-color: var(--color-burgundy);
    color: #F7F3EB;
  }
}

.entry-links {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  margin-top: 10px;
  padding-top: 9px;
  border-top: 1px solid var(--color-border-light);
}

.entry-link-chip {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 10px;
  font-size: 0.77rem;
  font-weight: 500;
  color: var(--color-burgundy);
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  cursor: pointer;
  transition: border-color 0.18s ease, background-color 0.18s ease, color 0.18s ease;

  i {
    font-size: 0.75rem;
  }

  &:hover {
    border-color: var(--color-burgundy);
    background-color: var(--color-burgundy);
    color: #F7F3EB;
  }
}

/* --- Quiet Suggested Prompts --- */
.chat-suggestions {
  margin-top: 2px;
  padding-top: 4px;
}

.suggestions-heading {
  margin: 0 0 8px;
  font-size: 0.76rem;
  font-weight: 500;
  color: var(--color-muted);
}

.suggestions-list {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.suggestion-item {
  width: 100%;
  text-align: left;
  padding: 9px 12px;
  font-family: var(--font-sans);
  font-size: 0.83rem;
  line-height: 1.42;
  color: var(--color-ink);
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  cursor: pointer;
  transition: border-color 0.18s ease, background-color 0.18s ease, color 0.18s ease;

  &:hover {
    border-color: var(--color-burgundy);
    background-color: var(--color-paper);
    color: var(--color-burgundy);
  }
}

/* --- Advisor Thinking State --- */
.chat-thinking {
  align-self: flex-start;
  display: inline-flex;
  align-items: center;
  gap: 9px;
  padding: 9px 12px;
  font-size: 0.8rem;
  color: var(--color-ink-soft);
  background-color: var(--color-paper);
  border: 1px solid var(--color-border-light);
  border-left: 2px solid var(--color-amber);
  border-radius: var(--radius-xs);
}

.thinking-bars {
  display: inline-flex;
  align-items: center;
  gap: 3px;

  i {
    display: block;
    width: 4px;
    height: 4px;
    border-radius: 50%;
    background-color: var(--color-burgundy);
    animation: quietPulse 1.1s ease-in-out infinite;

    &:nth-child(2) {
      animation-delay: 0.18s;
    }

    &:nth-child(3) {
      animation-delay: 0.36s;
    }
  }
}

@keyframes quietPulse {
  0%,
  100% {
    opacity: 0.25;
  }
  50% {
    opacity: 1;
  }
}

/* --- Hairline Composer (No Scrollbar) --- */
.chat-composer {
  flex-shrink: 0;
  display: flex;
  align-items: flex-end;
  gap: 8px;
  padding: 10px 12px;
  background-color: var(--color-paper);
  border-top: 1px solid var(--color-border);
}

.composer-input {
  flex: 1 1 auto;
  resize: none;
  height: 38px;
  min-height: 38px;
  max-height: 120px;
  padding: 8px 11px;
  font-family: var(--font-sans);
  font-size: 0.85rem;
  line-height: 20px;
  color: var(--color-ink);
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  outline: none;
  overflow-y: auto;
  scrollbar-width: none;
  -ms-overflow-style: none;
  transition: border-color 0.18s ease;

  &::-webkit-scrollbar {
    display: none;
  }

  &::placeholder {
    color: var(--color-muted);
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }

  &:focus {
    border-color: var(--color-burgundy);
  }

  &:disabled {
    opacity: 0.65;
  }
}

.composer-send {
  flex-shrink: 0;
  height: 38px;
  padding: 0 16px;
  font-family: var(--font-sans);
  font-size: 0.84rem;
  font-weight: 500;
  color: #F7F3EB;
  background-color: var(--color-burgundy);
  border: 1px solid var(--color-burgundy);
  border-radius: var(--radius-xs);
  cursor: pointer;
  transition: background-color 0.18s ease, border-color 0.18s ease;

  &:hover:not(:disabled) {
    background-color: var(--color-burgundy-dark);
    border-color: var(--color-burgundy-dark);
  }

  &:disabled {
    opacity: 0.45;
    cursor: not-allowed;
  }
}
</style>
