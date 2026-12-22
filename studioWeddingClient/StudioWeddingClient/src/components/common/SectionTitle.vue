<template>
  <header class="editorial-heading" :class="[`align-${align}`, { 'is-dark': dark }]">
    <div class="heading-main">
      <h2 class="section-title font-serif">{{ title }}</h2>
      <p v-if="subtitle" class="section-subtitle">{{ subtitle }}</p>
    </div>
    <div v-if="$slots.action" class="heading-action">
      <slot name="action"></slot>
    </div>
  </header>
</template>

<script setup lang="ts">
defineProps({
  title: {
    type: String,
    required: true
  },
  subtitle: {
    type: String,
    default: ''
  },
  tag: {
    type: String,
    default: ''
  },
  align: {
    type: String,
    default: 'left' // 'left' | 'center'
  },
  dark: {
    type: Boolean,
    default: false
  }
})
</script>

<style lang="scss" scoped>
.editorial-heading {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24px;
  margin-bottom: clamp(32px, 4.5vw, 52px);

  &.align-center {
    flex-direction: column;
    align-items: center;
    text-align: center;

    .section-subtitle {
      margin-left: auto;
      margin-right: auto;
    }
  }

  @media (max-width: 720px) {
    flex-direction: column;
    align-items: flex-start;
    gap: 14px;

    &.align-center {
      align-items: center;
    }
  }
}

.section-title {
  font-size: clamp(2rem, 3.6vw, 3rem);
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.12;
  letter-spacing: -0.015em;
  margin: 0;
}

.section-subtitle {
  font-size: 0.96rem;
  line-height: 1.65;
  color: var(--color-ink-soft);
  margin: 12px 0 0;
  max-width: 58ch;
  font-weight: 300;
}

.editorial-heading.is-dark {
  .section-title {
    color: var(--color-ivory-on-dark);
  }

  .section-subtitle {
    color: var(--color-muted-on-dark);
  }
}
</style>
