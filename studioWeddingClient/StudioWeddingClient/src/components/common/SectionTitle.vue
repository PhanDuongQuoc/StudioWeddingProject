<template>
  <header class="editorial-heading" :class="[`align-${align}`, { 'is-dark': dark }]">
    <div class="heading-main">
      <span v-if="tag" class="script-kicker heading-script">{{ tag }}</span>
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
    default: 'left'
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
  gap: 20px;
  margin-bottom: clamp(24px, 3.6vw, 40px);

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
    gap: 12px;

    &.align-center {
      align-items: center;
    }
  }
}

.heading-script {
  margin-bottom: 2px;
}

.section-title {
  font-size: clamp(1.95rem, 3.3vw, 2.85rem);
  font-weight: 500;
  color: var(--color-ink);
  line-height: 1.12;
  letter-spacing: -0.015em;
  margin: 0;
}

.section-subtitle {
  font-size: 0.92rem;
  line-height: 1.62;
  color: var(--color-ink-soft);
  margin: 8px 0 0;
  max-width: 54ch;
}

.editorial-heading.is-dark {
  .heading-script {
    color: #F4B4C2;
  }

  .section-title {
    color: var(--color-ivory-on-dark);
  }

  .section-subtitle {
    color: var(--color-muted-on-dark);
  }
}
</style>
