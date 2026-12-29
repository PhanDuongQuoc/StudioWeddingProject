<template>
  <transition name="envelope-dissolve">
    <div
      v-if="!opened"
      class="envelope-stage"
      :class="[`env-${theme}`, { 'is-opening': isAnimating }]"
      role="dialog"
      aria-modal="true"
      aria-label="Mở thiệp cưới"
    >
      <div class="envelope-card" @click="triggerOpen">
        <!-- Triangular Top Flap -->
        <div class="envelope-flap" aria-hidden="true"></div>

        <!-- Subtle Inner Paper Letter Peeking Out -->
        <div class="envelope-inner-sheet">
          <span class="sheet-invite-label">Trân trọng kính mời</span>
          <strong class="sheet-guest-name font-serif">{{ guestName }}</strong>
        </div>

        <!-- Wax Seal Trigger -->
        <button
          type="button"
          class="wax-seal-btn"
          aria-label="Chạm để mở thiệp cưới"
          @click.stop="triggerOpen"
        >
          <span class="wax-seal-inner font-chinese">囍</span>
        </button>

        <!-- Bottom Envelope Inscription -->
        <div class="envelope-footer">
          <p class="env-couple font-serif">
            {{ groomName || 'Quốc Bảo' }} <span>&amp;</span> {{ brideName || 'Minh Anh' }}
          </p>
          <p v-if="eventDateLabel" class="env-date">{{ eventDateLabel }}</p>
          <span class="env-tap-hint">Chạm vào dấu sáp để mở thiệp</span>
        </div>
      </div>
    </div>
  </transition>
</template>

<script setup lang="ts">
import { ref } from 'vue'

defineProps<{
  opened: boolean
  theme: 'saigon-90s' | 'hk-cinema' | 'classic-red'
  groomName: string
  brideName: string
  guestName: string
  eventDateLabel?: string
}>()

const emit = defineEmits<{
  (e: 'open'): void
}>()

const isAnimating = ref(false)

function triggerOpen() {
  if (isAnimating.value) return
  isAnimating.value = true
  setTimeout(() => {
    emit('open')
    isAnimating.value = false
  }, 560)
}
</script>

<style lang="scss" scoped>
.envelope-stage {
  position: absolute;
  inset: 0;
  z-index: 30;
  min-height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 24px;
  backdrop-filter: blur(4px);

  &.env-saigon-90s {
    background-color: #FAF6F4;
    --env-body: #FFFFFF;
    --env-flap: #F8EEF0;
    --env-border: #E8D5DA;
    --env-ink: #241F21;
    --env-soft: #6D6367;
    --env-seal: #B82948;
    --env-seal-ink: #FFFFFF;
    --env-accent: #B82948;
  }

  &.env-hk-cinema {
    background-color: #091413;
    --env-body: #112220;
    --env-flap: #172E2B;
    --env-border: rgba(212, 154, 74, 0.45);
    --env-ink: #F4EFE5;
    --env-soft: #B5AFA3;
    --env-seal: #C98A3A;
    --env-seal-ink: #0E1C1B;
    --env-accent: #D49A4A;
  }

  &.env-classic-red {
    background-color: #620D10;
    --env-body: #841518;
    --env-flap: #961B1E;
    --env-border: rgba(226, 190, 122, 0.58);
    --env-ink: #FFF9EE;
    --env-soft: #F3D9A4;
    --env-seal: #D6AD66;
    --env-seal-ink: #6E1013;
    --env-accent: #F3D9A4;
  }
}

.envelope-card {
  position: relative;
  width: min(390px, 92%);
  min-height: 430px;
  background-color: var(--env-body);
  border: 1px solid var(--env-border);
  border-radius: 16px;
  box-shadow: 0 24px 60px rgba(36, 31, 33, 0.18);
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  align-items: center;
  padding: 28px 24px 30px;
  cursor: pointer;
  overflow: hidden;
}

.envelope-flap {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 196px;
  background-color: var(--env-flap);
  clip-path: polygon(0 0, 100% 0, 50% 100%);
  border-bottom: 1px solid var(--env-border);
  transform-origin: top center;
  transition: transform 0.5s cubic-bezier(0.22, 1, 0.36, 1), opacity 0.45s ease;
  z-index: 2;
}

.is-opening .envelope-flap {
  transform: translateY(-48px) scaleY(0.2);
  opacity: 0;
}

.envelope-inner-sheet {
  position: relative;
  z-index: 3;
  margin-top: 22px;
  text-align: center;
  transition: transform 0.55s cubic-bezier(0.22, 1, 0.36, 1);

  .sheet-invite-label {
    display: block;
    font-size: 0.78rem;
    color: var(--env-soft);
    margin-bottom: 6px;
  }

  .sheet-guest-name {
    display: block;
    font-size: 1.55rem;
    font-weight: 500;
    color: var(--env-ink);
  }
}

.is-opening .envelope-inner-sheet {
  transform: translateY(-28px);
}

.wax-seal-btn {
  position: relative;
  z-index: 4;
  width: 72px;
  height: 72px;
  margin: 28px 0 12px;
  border-radius: 50%;
  border: 2px solid rgba(255, 255, 255, 0.28);
  background-color: var(--env-seal);
  color: var(--env-seal-ink);
  box-shadow: 0 10px 26px rgba(0, 0, 0, 0.26), inset 0 0 0 4px rgba(0, 0, 0, 0.12);
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  transition: transform 0.25s ease, opacity 0.35s ease;

  &:hover {
    transform: scale(1.06);
  }

  .wax-seal-inner {
    font-size: 1.75rem;
    line-height: 1;
  }
}

.is-opening .wax-seal-btn {
  transform: scale(0.8);
  opacity: 0;
}

.envelope-footer {
  position: relative;
  z-index: 3;
  text-align: center;
}

.env-couple {
  margin: 0 0 4px;
  font-size: 1.75rem;
  font-weight: 400;
  color: var(--env-ink);

  span {
    color: var(--env-accent);
    font-style: italic;
  }
}

.env-date {
  margin: 0 0 14px;
  font-size: 0.84rem;
  letter-spacing: 0.14em;
  color: var(--env-soft);
}

.env-tap-hint {
  display: inline-block;
  font-size: 0.78rem;
  color: var(--env-accent);
  border-bottom: 1px solid currentColor;
  padding-bottom: 2px;
}

.envelope-dissolve-leave-active {
  transition: opacity 0.45s ease;
}

.envelope-dissolve-leave-to {
  opacity: 0;
}
</style>
