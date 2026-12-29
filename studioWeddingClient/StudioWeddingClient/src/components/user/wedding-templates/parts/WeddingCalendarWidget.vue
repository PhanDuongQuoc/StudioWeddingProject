<template>
  <div class="wedding-calendar-block" :class="`cal-${theme}`">
    <div class="cal-head">
      <span class="cal-month font-serif">{{ calendar.monthLabel }}</span>
      <span class="cal-year">{{ calendar.year }}</span>
    </div>

    <div class="cal-weekdays">
      <span v-for="wd in calendar.weekdays" :key="wd">{{ wd }}</span>
    </div>

    <div class="cal-grid">
      <div
        v-for="cell in calendar.cells"
        :key="cell.key"
        class="cal-cell"
        :class="{ 'is-empty': cell.day === null, 'is-wedding-day': cell.isWeddingDay }"
      >
        <span v-if="cell.day !== null" class="cal-day-num">{{ cell.day }}</span>
        <i v-if="cell.isWeddingDay" class="fa-solid fa-heart cal-heart" aria-hidden="true"></i>
      </div>
    </div>

    <!-- Elegant Inline Countdown Below Calendar -->
    <div v-if="countdown" class="cal-countdown" aria-label="Đếm ngược ngày cưới">
      <div class="cd-unit">
        <strong class="font-serif">{{ countdown.days }}</strong>
        <span>Ngày</span>
      </div>
      <div class="cd-unit">
        <strong class="font-serif">{{ countdown.hours }}</strong>
        <span>Giờ</span>
      </div>
      <div class="cd-unit">
        <strong class="font-serif">{{ countdown.minutes }}</strong>
        <span>Phút</span>
      </div>
      <div class="cd-unit">
        <strong class="font-serif">{{ countdown.seconds }}</strong>
        <span>Giây</span>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { WeddingCalendarData } from '../useWeddingInvitation'

defineProps<{
  calendar: WeddingCalendarData
  countdown: { days: string; hours: string; minutes: string; seconds: string } | null
  theme: 'saigon-90s' | 'hk-cinema' | 'classic-red'
}>()
</script>

<style lang="scss" scoped>
.wedding-calendar-block {
  max-width: 440px;
  margin: 0 auto;
  padding: 26px 22px 24px;
  border-radius: 2px;

  &.cal-saigon-90s {
    background-color: #FAF7F1;
    border: 1px solid #DCD2C3;
    --c-ink: #1C1915;
    --c-muted: #7C7468;
    --c-accent: #9B1D20;
    --c-accent-ink: #FAF7F1;
    --c-rule: #E7DFD2;
  }

  &.cal-hk-cinema {
    background-color: #132523;
    border: 1px solid rgba(212, 154, 74, 0.3);
    --c-ink: #F2ECE0;
    --c-muted: #9AA6A2;
    --c-accent: #D49A4A;
    --c-accent-ink: #0D1B1A;
    --c-rule: rgba(212, 154, 74, 0.2);
  }

  &.cal-classic-red {
    background-color: #FFFFFF;
    border: 1px solid rgba(182, 139, 64, 0.45);
    border-top: 3px solid #8E191C;
    --c-ink: #241614;
    --c-muted: #7A6761;
    --c-accent: #8E191C;
    --c-accent-ink: #FFFDF8;
    --c-rule: rgba(182, 139, 64, 0.25);
  }
}

.cal-head {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  padding-bottom: 14px;
  margin-bottom: 14px;
  border-bottom: 1px solid var(--c-rule);

  .cal-month {
    font-size: 1.75rem;
    font-weight: 400;
    color: var(--c-ink);
  }

  .cal-year {
    font-size: 0.92rem;
    letter-spacing: 0.14em;
    color: var(--c-accent);
    font-weight: 500;
  }
}

.cal-weekdays {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  text-align: center;
  margin-bottom: 8px;
  font-size: 0.74rem;
  font-weight: 500;
  color: var(--c-muted);
}

.cal-grid {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  gap: 4px 2px;
}

.cal-cell {
  position: relative;
  height: 38px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 0.85rem;
  color: var(--c-ink);

  &.is-wedding-day {
    .cal-day-num {
      width: 34px;
      height: 34px;
      border-radius: 50%;
      background-color: var(--c-accent);
      color: var(--c-accent-ink);
      font-weight: 600;
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }

    .cal-heart {
      position: absolute;
      top: 0;
      right: 4px;
      font-size: 0.56rem;
      color: var(--c-accent);
      animation: weddingHeartBeat 2.2s ease-in-out infinite;
    }
  }
}

@keyframes weddingHeartBeat {
  0%,
  100% {
    transform: scale(1);
  }
  18% {
    transform: scale(1.28);
  }
  34% {
    transform: scale(0.96);
  }
  50% {
    transform: scale(1.18);
  }
  70% {
    transform: scale(1);
  }
}

.cal-countdown {
  margin-top: 20px;
  padding-top: 18px;
  border-top: 1px solid var(--c-rule);
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  text-align: center;
}

.cd-unit {
  strong {
    display: block;
    font-size: 1.65rem;
    font-weight: 400;
    line-height: 1;
    color: var(--c-accent);
  }

  span {
    display: block;
    margin-top: 5px;
    font-size: 0.72rem;
    color: var(--c-muted);
  }
}
</style>
