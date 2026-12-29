import { ref, computed, watch, onMounted, onBeforeUnmount, type Ref } from 'vue'
import { useRoute } from 'vue-router'
import {
  buildVietQrUrl,
  resolveMediaUrl,
  type CoupleWeddingContent,
  type WeddingWishItem
} from '@/types/weddingTemplate'
import { submitPublicWeddingRsvp, submitPublicWeddingWish } from '@/services/weddingTemplateService'

export const THEME_FALLBACK_MEDIA: Record<string, { cover: string; gallery: string[] }> = {
  'saigon-90s': {
    cover: 'https://images.unsplash.com/photo-1583939003579-730e3918a45a?auto=format&fit=crop&w=1600&q=85',
    gallery: [
      'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1522673607200-164d1b6ce486?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1606800052052-a08af7148866?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1519225421980-715cb0215aed?auto=format&fit=crop&w=1000&q=85'
    ]
  },
  'hk-cinema': {
    cover: 'https://images.unsplash.com/photo-1519225421980-715cb0215aed?auto=format&fit=crop&w=1800&q=85',
    gallery: [
      'https://images.unsplash.com/photo-1537633552985-df8429e8048b?auto=format&fit=crop&w=1400&q=85',
      'https://images.unsplash.com/photo-1529636798458-92182e662485?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1515934751635-c81c6bc9a2d8?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1520854221256-17451cc331bf?auto=format&fit=crop&w=1000&q=85'
    ]
  },
  'classic-red': {
    cover: 'https://images.unsplash.com/photo-1591604466107-ec97de577aff?auto=format&fit=crop&w=1600&q=85',
    gallery: [
      'https://images.unsplash.com/photo-1520854221256-17451cc331bf?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1525772764200-be829a350797?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1465495976277-4387d4b0b4c6?auto=format&fit=crop&w=1000&q=85',
      'https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1000&q=85'
    ]
  }
}

export function resolveThemeCoverImage(templateKey: string, rawCover?: string | null): string {
  const cleaned = (rawCover || '').trim()
  if (cleaned && !cleaned.startsWith('/images/banner-')) {
    return resolveMediaUrl(cleaned)
  }
  const fallback = THEME_FALLBACK_MEDIA[templateKey] ?? THEME_FALLBACK_MEDIA['saigon-90s']
  return fallback ? fallback.cover : ''
}

export interface WeddingTemplateProps {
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
}

export interface CalendarCell {
  key: string
  day: number | null
  isWeddingDay: boolean
}

export interface WeddingCalendarData {
  monthLabel: string
  year: number
  weekdays: string[]
  cells: CalendarCell[]
}

export function useWeddingInvitation(
  templateKey: string,
  props: WeddingTemplateProps,
  wishesSource: Ref<WeddingWishItem[] | undefined>
) {
  const route = useRoute()

  // Personalized guest name (prop or ?guest=... query param)
  const resolvedGuestName = computed(() => {
    if (props.guestName && props.guestName.trim()) return props.guestName.trim()
    const q = route.query.guest
    if (typeof q === 'string' && q.trim()) return q.trim()
    return 'Quý khách & Gia đình'
  })

  // Envelope reveal state
  const envelopeOpened = ref(!props.showEnvelope)
  watch(
    () => props.showEnvelope,
    (val) => {
      envelopeOpened.value = !val
    }
  )

  function openEnvelope() {
    envelopeOpened.value = true
  }

  function replayEnvelope() {
    envelopeOpened.value = false
  }

  const coverPhoto = computed(() => resolveThemeCoverImage(templateKey, props.coverImageUrl))

  const resolvedGallery = computed(() => {
    const custom = (props.content.galleryUrls || []).map((u) => resolveMediaUrl(u)).filter(Boolean)
    if (custom.length > 0) return custom
    if (props.isPreview) {
      return THEME_FALLBACK_MEDIA[templateKey]?.gallery || []
    }
    return []
  })

  const effectiveDateString = computed(() => props.eventDate || '2027-02-20')

  const formattedEventDate = computed(() => {
    const raw = effectiveDateString.value
    const parts = raw.split('-')
    if (parts.length !== 3) return raw
    return `${parts[2]}.${parts[1]}.${parts[0]}`
  })

  const formattedEventDateLong = computed(() => {
    const d = new Date(`${effectiveDateString.value}T00:00:00`)
    if (Number.isNaN(d.getTime())) return formattedEventDate.value
    return new Intl.DateTimeFormat('vi-VN', {
      weekday: 'long',
      day: '2-digit',
      month: 'long',
      year: 'numeric'
    }).format(d)
  })

  // Monthly visual calendar matching wedding date
  const calendarData = computed<WeddingCalendarData>(() => {
    const d = new Date(`${effectiveDateString.value}T00:00:00`)
    const safeDate = Number.isNaN(d.getTime()) ? new Date(2027, 1, 20) : d
    const year = safeDate.getFullYear()
    const monthIdx = safeDate.getMonth()
    const targetDay = safeDate.getDate()

    const firstOfMonth = new Date(year, monthIdx, 1)
    const daysInMonth = new Date(year, monthIdx + 1, 0).getDate()
    // Monday = 0, Sunday = 6
    const startOffset = (firstOfMonth.getDay() + 6) % 7

    const cells: CalendarCell[] = []
    for (let i = 0; i < startOffset; i++) {
      cells.push({ key: `pad-start-${i}`, day: null, isWeddingDay: false })
    }
    for (let day = 1; day <= daysInMonth; day++) {
      cells.push({
        key: `day-${day}`,
        day,
        isWeddingDay: day === targetDay
      })
    }
    while (cells.length % 7 !== 0) {
      cells.push({ key: `pad-end-${cells.length}`, day: null, isWeddingDay: false })
    }

    return {
      monthLabel: `Tháng ${String(monthIdx + 1).padStart(2, '0')}`,
      year,
      weekdays: ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'],
      cells
    }
  })

  // Live countdown
  const nowTick = ref(Date.now())
  let timerId: ReturnType<typeof setInterval> | null = null

  const countdown = computed(() => {
    const target = new Date(`${effectiveDateString.value}T09:00:00`).getTime()
    if (Number.isNaN(target)) return null
    const diff = Math.max(0, target - nowTick.value)
    const days = Math.floor(diff / (1000 * 60 * 60 * 24))
    const hours = Math.floor((diff / (1000 * 60 * 60)) % 24)
    const minutes = Math.floor((diff / (1000 * 60)) % 60)
    const seconds = Math.floor((diff / 1000) % 60)
    return {
      days: String(days).padStart(2, '0'),
      hours: String(hours).padStart(2, '0'),
      minutes: String(minutes).padStart(2, '0'),
      seconds: String(seconds).padStart(2, '0')
    }
  })

  // Monogram initials (e.g. B & A)
  const coupleInitials = computed(() => {
    const getLastWordInitial = (name: string, fallback: string) => {
      const parts = (name || '').trim().split(/\s+/).filter(Boolean)
      const last = parts[parts.length - 1]
      return last ? last.charAt(0).toUpperCase() : fallback
    }
    return {
      groom: getLastWordInitial(props.groomName, 'B'),
      bride: getLastWordInitial(props.brideName, 'A')
    }
  })

  // VietQR Gift URLs + Gift Popup Modal
  const groomQrUrl = computed(() =>
    buildVietQrUrl(props.content.groomBank, `Mung cuoi ${props.groomName} ${props.brideName}`)
  )
  const brideQrUrl = computed(() =>
    buildVietQrUrl(props.content.brideBank, `Mung cuoi ${props.groomName} ${props.brideName}`)
  )
  const hasBankGift = computed(() => Boolean(groomQrUrl.value || brideQrUrl.value))
  const giftModalOpen = ref(false)

  // Lightbox state
  const lightboxIndex = ref<number | null>(null)

  function openLightbox(idx: number) {
    lightboxIndex.value = idx
  }

  function closeLightbox() {
    lightboxIndex.value = null
  }

  function prevLightbox() {
    if (lightboxIndex.value === null || resolvedGallery.value.length === 0) return
    lightboxIndex.value =
      (lightboxIndex.value - 1 + resolvedGallery.value.length) % resolvedGallery.value.length
  }

  function nextLightbox() {
    if (lightboxIndex.value === null || resolvedGallery.value.length === 0) return
    lightboxIndex.value = (lightboxIndex.value + 1) % resolvedGallery.value.length
  }

  // RSVP state
  const rsvpForm = ref({
    guestName: '',
    phone: '',
    guestSide: 'BOTH',
    attendanceStatus: 'ATTENDING',
    guestCount: 1,
    note: ''
  })
  const isSubmittingRsvp = ref(false)
  const rsvpDoneMessage = ref('')
  const rsvpErrorMessage = ref('')

  async function handleRsvpSubmit() {
    if (props.isPreview || !props.slug || isSubmittingRsvp.value) return
    isSubmittingRsvp.value = true
    rsvpErrorMessage.value = ''
    try {
      const res = await submitPublicWeddingRsvp(props.slug, rsvpForm.value)
      rsvpDoneMessage.value = res.message || 'Đã ghi nhận xác nhận tham dự.'
    } catch {
      rsvpErrorMessage.value = 'Không thể gửi xác nhận lúc này. Vui lòng thử lại.'
    } finally {
      isSubmittingRsvp.value = false
    }
  }

  // Guestbook Wishes state
  const localWishes = ref<WeddingWishItem[]>([...(wishesSource.value || [])])
  watch(wishesSource, (next) => {
    localWishes.value = [...(next || [])]
  })

  const wishForm = ref({
    guestName: '',
    relationship: '',
    message: ''
  })
  const isSubmittingWish = ref(false)
  const wishErrorMessage = ref('')

  async function handleWishSubmit() {
    if (props.isPreview || !props.slug || isSubmittingWish.value) return
    isSubmittingWish.value = true
    wishErrorMessage.value = ''
    try {
      const res = await submitPublicWeddingWish(props.slug, wishForm.value)
      if (res.data) {
        localWishes.value.unshift(res.data)
      }
      wishForm.value = { guestName: '', relationship: '', message: '' }
    } catch {
      wishErrorMessage.value = 'Không thể gửi lời chúc lúc này. Vui lòng thử lại.'
    } finally {
      isSubmittingWish.value = false
    }
  }

  onMounted(() => {
    timerId = setInterval(() => {
      nowTick.value = Date.now()
    }, 1000)
  })

  onBeforeUnmount(() => {
    if (timerId) clearInterval(timerId)
  })

  return {
    resolvedGuestName,
    envelopeOpened,
    openEnvelope,
    replayEnvelope,
    coverPhoto,
    resolvedGallery,
    formattedEventDate,
    formattedEventDateLong,
    calendarData,
    countdown,
    coupleInitials,
    groomQrUrl,
    brideQrUrl,
    hasBankGift,
    giftModalOpen,
    lightboxIndex,
    openLightbox,
    closeLightbox,
    prevLightbox,
    nextLightbox,
    rsvpForm,
    isSubmittingRsvp,
    rsvpDoneMessage,
    rsvpErrorMessage,
    handleRsvpSubmit,
    localWishes,
    wishForm,
    isSubmittingWish,
    wishErrorMessage,
    handleWishSubmit
  }
}
