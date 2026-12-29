<template>
  <component
    :is="resolvedTemplate"
    :slug="slug"
    :groom-name="groomName"
    :bride-name="brideName"
    :event-date="eventDate"
    :venue-name="venueName"
    :cover-image-url="coverImageUrl"
    :content="content"
    :wishes="wishes"
    :is-preview="isPreview"
    :show-envelope="showEnvelope"
    :guest-name="guestName"
  />
</template>

<script setup lang="ts">
import { computed } from 'vue'
import Saigon90sTemplate from './Saigon90sTemplate.vue'
import HongKongCinemaTemplate from './HongKongCinemaTemplate.vue'
import ClassicRedTemplate from './ClassicRedTemplate.vue'
import type { CoupleWeddingContent, WeddingWishItem } from '@/types/weddingTemplate'

const props = withDefaults(
  defineProps<{
    templateKey: string
    slug?: string
    groomName: string
    brideName: string
    eventDate?: string | null
    venueName?: string | null
    coverImageUrl?: string | null
    content: CoupleWeddingContent
    wishes?: WeddingWishItem[]
    isPreview?: boolean
    showEnvelope?: boolean
    guestName?: string
  }>(),
  {
    slug: '',
    eventDate: null,
    venueName: null,
    coverImageUrl: null,
    wishes: () => [],
    isPreview: false,
    showEnvelope: false,
    guestName: ''
  }
)

const resolvedTemplate = computed(() => {
  const key = (props.templateKey || 'saigon-90s').toLowerCase()
  if (key === 'hk-cinema') return HongKongCinemaTemplate
  if (key === 'classic-red') return ClassicRedTemplate
  return Saigon90sTemplate
})
</script>
