<template>
  <div class="concierge-widget">
    <!-- Quick Chatbot Panel -->
    <transition name="menu-pop">
      <div v-if="isChatOpen" class="chatbot-panel" role="dialog" aria-label="Trợ lý AI Hỷ Sự">
        <div class="chat-head">
          <div class="chat-head-info">
            <span class="chat-avatar"><i class="fa-solid fa-robot"></i></span>
            <div>
              <strong class="chat-title font-serif">Trợ lý AI Hỷ Sự</strong>
              <span class="chat-status">Sẵn sàng hỗ trợ</span>
            </div>
          </div>
          <button type="button" class="chat-close" aria-label="Đóng khung chat" @click="isChatOpen = false">
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>

        <div class="chat-body">
          <p class="chat-greeting">
            Xin chào hai bạn! Tôi là trợ lý Hỷ Sự Studio. Hai bạn đang muốn tìm hiểu nội dung nào cho ngày trọng đại?
          </p>
          <div class="chat-quick-links">
            <router-link to="/goi-cuoi" class="quick-pill" @click="isChatOpen = false">
              Xem bảng giá gói cưới
            </router-link>
            <router-link to="/album" class="quick-pill" @click="isChatOpen = false">
              Xem album ảnh cưới 90s
            </router-link>
            <router-link to="/dat-lich" class="quick-pill" @click="isChatOpen = false">
              Đặt lịch hẹn tại Studio
            </router-link>
            <router-link to="/lien-he" class="quick-pill" @click="isChatOpen = false">
              Nhận tư vấn trực tiếp
            </router-link>
          </div>
        </div>
      </div>
    </transition>

    <!-- Contact Channels Popover -->
    <transition name="menu-pop">
      <div v-if="isContactOpen" class="concierge-menu" role="menu">
        <a href="tel:+84912345678" class="concierge-link" role="menuitem">
          <i class="fa-solid fa-phone"></i>
          <span>Gọi 0912 345 678</span>
        </a>
        <a href="https://zalo.me" target="_blank" rel="noopener noreferrer" class="concierge-link" role="menuitem">
          <i class="fa-regular fa-comment-dots"></i>
          <span>Nhắn Zalo Studio</span>
        </a>
        <a href="https://facebook.com" target="_blank" rel="noopener noreferrer" class="concierge-link" role="menuitem">
          <i class="fa-brands fa-facebook-f"></i>
          <span>Facebook</span>
        </a>
        <a href="https://instagram.com" target="_blank" rel="noopener noreferrer" class="concierge-link" role="menuitem">
          <i class="fa-brands fa-instagram"></i>
          <span>Instagram</span>
        </a>
        <router-link to="/lien-he" class="concierge-link" role="menuitem" @click="isContactOpen = false">
          <i class="fa-regular fa-envelope"></i>
          <span>Đặt lịch tư vấn</span>
        </router-link>
      </div>
    </transition>

    <!-- Stacked Floating Buttons: Chatbot AI on top, 囍 Concierge Seal below -->
    <div class="floating-stack">
      <div class="btn-wrap">
        <span class="btn-tooltip font-serif">Trợ lý AI Hỷ Sự</span>
        <button
          type="button"
          class="floating-circle chatbot-trigger"
          :aria-expanded="isChatOpen"
          aria-label="Mở Trợ lý AI Hỷ Sự"
          @click="toggleChat"
        >
          <i v-if="!isChatOpen" class="fa-solid fa-robot"></i>
          <i v-else class="fa-solid fa-xmark"></i>
          <span class="online-dot" aria-hidden="true"></span>
        </button>
      </div>

      <div class="btn-wrap">
        <span class="btn-tooltip font-serif">Liên hệ nhanh</span>
        <button
          type="button"
          class="floating-circle seal-trigger"
          :aria-expanded="isContactOpen"
          aria-label="Mở kênh liên hệ nhanh Hỷ Sự Studio"
          @click="toggleContact"
        >
          <span v-if="!isContactOpen" class="trigger-seal font-chinese">囍</span>
          <i v-else class="fa-solid fa-xmark"></i>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'

const isChatOpen = ref(false)
const isContactOpen = ref(false)

function toggleChat() {
  isChatOpen.value = !isChatOpen.value
  if (isChatOpen.value) isContactOpen.value = false
}

function toggleContact() {
  isContactOpen.value = !isContactOpen.value
  if (isContactOpen.value) isChatOpen.value = false
}
</script>

<style lang="scss" scoped>
.concierge-widget {
  position: fixed;
  right: 26px;
  bottom: 28px;
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 12px;
  z-index: 950;

  @media (max-width: 600px) {
    right: 16px;
    bottom: 20px;
  }
}

.floating-stack {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 12px;
}

.btn-wrap {
  position: relative;
  display: flex;
  align-items: center;

  &:hover .btn-tooltip {
    opacity: 1;
    visibility: visible;
    transform: translateX(0);
  }
}

.btn-tooltip {
  position: absolute;
  right: calc(100% + 10px);
  white-space: nowrap;
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
  font-size: 0.84rem;
  padding: 5px 11px;
  border-radius: var(--radius-xs);
  border: 1px solid rgba(201, 138, 58, 0.35);
  box-shadow: 0 6px 18px rgba(17, 34, 32, 0.22);
  opacity: 0;
  visibility: hidden;
  transform: translateX(6px);
  transition: opacity 0.2s ease, transform 0.2s ease;
  pointer-events: none;

  @media (max-width: 600px) {
    display: none;
  }
}

.floating-circle {
  position: relative;
  width: 48px;
  height: 48px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  font-size: 1.08rem;
  transition: background-color 0.2s ease, transform 0.2s ease, border-color 0.2s ease;
  box-shadow: 0 8px 24px rgba(17, 34, 32, 0.24);

  &:hover {
    transform: translateY(-2px);
  }
}

.chatbot-trigger {
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
  border: 1px solid rgba(201, 138, 58, 0.65);

  &:hover {
    background-color: var(--color-film-teal);
    border-color: var(--color-amber);
  }

  .online-dot {
    position: absolute;
    top: 3px;
    right: 3px;
    width: 9px;
    height: 9px;
    border-radius: 50%;
    background-color: #2ecc71;
    border: 2px solid var(--color-film-dark);
  }
}

.seal-trigger {
  background-color: var(--color-burgundy);
  color: #F7F3EB;
  border: 1px solid rgba(247, 243, 235, 0.35);

  .trigger-seal {
    font-size: 1.15rem;
    line-height: 1;
  }

  &:hover {
    background-color: var(--color-burgundy-dark);
  }
}

.concierge-menu {
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  padding: 6px;
  min-width: 200px;
  box-shadow: 0 14px 36px rgba(17, 34, 32, 0.16);
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.concierge-link {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 9px 12px;
  font-size: 0.85rem;
  color: var(--color-ink);
  border-radius: var(--radius-xs);
  transition: background-color 0.2s ease, color 0.2s ease;

  i {
    width: 16px;
    text-align: center;
    color: var(--color-burgundy);
    font-size: 0.88rem;
  }

  &:hover {
    background-color: var(--color-paper-silk);
    color: var(--color-burgundy);
  }
}

// Vintage Chatbot Popover Panel
.chatbot-panel {
  width: 300px;
  max-width: calc(100vw - 32px);
  background-color: var(--color-paper-light);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-xs);
  box-shadow: 0 16px 40px rgba(17, 34, 32, 0.2);
  overflow: hidden;
}

.chat-head {
  background-color: var(--color-film-dark);
  color: var(--color-ivory-on-dark);
  padding: 12px 14px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  border-bottom: 1px solid rgba(201, 138, 58, 0.3);

  .chat-head-info {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  .chat-avatar {
    width: 32px;
    height: 32px;
    border-radius: 50%;
    background: var(--color-burgundy);
    color: #F7F3EB;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 0.88rem;
  }

  .chat-title {
    display: block;
    font-size: 1.05rem;
    line-height: 1.15;
  }

  .chat-status {
    font-size: 0.72rem;
    color: var(--color-amber);
  }

  .chat-close {
    border: none;
    background: none;
    color: var(--color-muted-on-dark);
    cursor: pointer;
    padding: 4px;

    &:hover {
      color: #ffffff;
    }
  }
}

.chat-body {
  padding: 14px;

  .chat-greeting {
    margin: 0 0 12px;
    font-size: 0.85rem;
    line-height: 1.55;
    color: var(--color-ink-soft);
  }

  .chat-quick-links {
    display: flex;
    flex-direction: column;
    gap: 6px;
  }

  .quick-pill {
    display: block;
    padding: 8px 12px;
    font-size: 0.83rem;
    color: var(--color-ink);
    background-color: var(--color-paper);
    border: 1px solid var(--color-border-light);
    border-radius: var(--radius-xs);
    transition: border-color 0.2s ease, color 0.2s ease;

    &:hover {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }
}

.menu-pop-enter-active,
.menu-pop-leave-active {
  transition: opacity 0.2s ease, transform 0.2s ease;
}

.menu-pop-enter-from,
.menu-pop-leave-to {
  opacity: 0;
  transform: translateY(8px);
}
</style>
