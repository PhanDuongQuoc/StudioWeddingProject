export interface WeddingStoryMilestone {
  date: string
  title: string
  description: string
}

export interface WeddingScheduleEvent {
  name: string
  time: string
  date: string
  venue: string
  address: string
  mapUrl: string
}

export interface WeddingBankAccount {
  bankCode: string
  bankName: string
  accountNumber: string
  accountHolder: string
}

export interface CoupleWeddingContent {
  headline: string
  quote: string
  groomParents: string
  brideParents: string
  groomBio: string
  brideBio: string
  storyMilestones: WeddingStoryMilestone[]
  scheduleEvents: WeddingScheduleEvent[]
  galleryUrls: string[]
  groomBank: WeddingBankAccount
  brideBank: WeddingBankAccount
}

export interface WeddingTemplateItem {
  templateId: number
  name: string
  templateKey: string
  category: string
  description?: string | null
  previewImageUrl?: string | null
  price: number
  isFreeWithVip: boolean
  isFeatured: boolean
  displayOrder: number
  defaultConfigJson: string
}

export interface CoupleWeddingSummary {
  weddingId: number
  templateId: number
  templateName: string
  templateKey: string
  bookingId?: number | null
  bookingCode?: string | null
  slug: string
  title: string
  groomName: string
  brideName: string
  eventDate?: string | null
  venueName?: string | null
  coverImageUrl?: string | null
  status: string
  viewCount: number
  rsvpCount: number
  totalAttendingGuests: number
  wishCount: number
  publishedAt?: string | null
  updatedAt: string
}

export interface CoupleWeddingDetail extends CoupleWeddingSummary {
  venueAddress?: string | null
  musicUrl?: string | null
  contentJson: string
}

export interface UpsertCoupleWeddingPayload {
  templateId: number
  bookingId?: number | null
  slug?: string
  title: string
  groomName: string
  brideName: string
  eventDate?: string | null
  venueName?: string | null
  venueAddress?: string | null
  coverImageUrl?: string | null
  musicUrl?: string | null
  contentJson: string
  status?: 'DRAFT' | 'PUBLISHED' | 'ARCHIVED'
}

export interface WeddingWishItem {
  wishId: number
  guestName: string
  relationship?: string | null
  message: string
  isVisible: boolean
  createdAt: string
}

export interface WeddingRsvpItem {
  rsvpId: number
  guestName: string
  phone?: string | null
  guestSide: string
  attendanceStatus: string
  guestCount: number
  note?: string | null
  createdAt: string
}

export interface PublicWeddingInvitation {
  weddingId: number
  slug: string
  templateKey: string
  templateName: string
  title: string
  groomName: string
  brideName: string
  eventDate?: string | null
  venueName?: string | null
  venueAddress?: string | null
  coverImageUrl?: string | null
  musicUrl?: string | null
  contentJson: string
  viewCount: number
  wishes: WeddingWishItem[]
}

export interface CoupleWeddingGuestsDashboard {
  weddingId: number
  slug: string
  totalRsvpSubmissions: number
  attendingCount: number
  declinedCount: number
  maybeCount: number
  totalExpectedGuests: number
  groomSideGuests: number
  brideSideGuests: number
  bothSideGuests: number
  rsvps: WeddingRsvpItem[]
  wishes: WeddingWishItem[]
}

export interface UserStudioPhotoOption {
  photoId: number
  albumId: number
  albumTitle: string
  imageUrl: string
  caption?: string | null
}

export interface AdminWeddingTemplateRow {
  templateId: number
  name: string
  templateKey: string
  category: string
  description?: string | null
  previewImageUrl?: string | null
  price: number
  isFreeWithVip: boolean
  isFeatured: boolean
  isActive: boolean
  displayOrder: number
  defaultConfigJson: string
  usageCount: number
  createdAt: string
  updatedAt: string
}

export interface AdminCoupleWeddingRow {
  weddingId: number
  slug: string
  title: string
  groomName: string
  brideName: string
  eventDate?: string | null
  templateName: string
  templateKey: string
  ownerName: string
  ownerEmail: string
  bookingCode?: string | null
  status: string
  viewCount: number
  rsvpCount: number
  wishCount: number
  publishedAt?: string | null
  updatedAt: string
}

export function createDefaultWeddingContent(): CoupleWeddingContent {
  return {
    headline: 'Trân trọng báo tin lễ thành hôn',
    quote: 'Giữa Sài Gòn những năm tháng dịu êm, chúng mình tìm thấy nhau và chọn đi cùng nhau trọn đời.',
    groomParents: 'Ông Nguyễn Văn Minh & Bà Trần Thị Lan',
    brideParents: 'Ông Lê Hoàng Nam & Bà Phạm Thu Hà',
    groomBio: 'Trầm tĩnh, yêu nhiếp ảnh phim và luôn giữ lời hứa.',
    brideBio: 'Dịu dàng, yêu hoa tươi và những buổi chiều mưa Sài Gòn.',
    storyMilestones: [
      {
        date: 'Tháng 10, 2022',
        title: 'Lần đầu gặp gỡ',
        description: 'Một buổi chiều mưa nhẹ nơi góc phố Quận 1, cuộc trò chuyện đầu tiên kéo dài đến tận tối.'
      },
      {
        date: 'Tháng 05, 2024',
        title: 'Lời cầu hôn',
        description: 'Dưới ánh đèn vàng ấm áp ở Đà Lạt, hai chữ "Đồng ý" mở ra chương mới của cả hai.'
      },
      {
        date: 'Ngày chung đôi',
        title: 'Về chung một nhà',
        description: 'Rất mong được đón tiếp gia đình và những người bạn thân thương trong ngày trọng đại.'
      }
    ],
    scheduleEvents: [
      {
        name: 'Lễ Vu Quy',
        time: '08:30',
        date: '',
        venue: 'Tư gia Nhà Gái',
        address: '45 Đường Lê Lợi, Quận 1, TP. Hồ Chí Minh',
        mapUrl: 'https://maps.google.com/?q=Quan+1+Ho+Chi+Minh'
      },
      {
        name: 'Tiệc Cưới Chung Vui',
        time: '18:00',
        date: '',
        venue: 'Trung tâm Tiệc cưới Hỷ Sự Palace',
        address: '123 Đường Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh',
        mapUrl: 'https://maps.google.com/?q=Nguyen+Hue+Quan+1+Ho+Chi+Minh'
      }
    ],
    galleryUrls: [],
    groomBank: {
      bankCode: 'VCB',
      bankName: 'Vietcombank',
      accountNumber: '',
      accountHolder: ''
    },
    brideBank: {
      bankCode: 'MB',
      bankName: 'MB Bank',
      accountNumber: '',
      accountHolder: ''
    }
  }
}

export function parseWeddingContent(rawJson?: string | null): CoupleWeddingContent {
  const defaults = createDefaultWeddingContent()
  if (!rawJson) return defaults
  try {
    const parsed = JSON.parse(rawJson) as Partial<CoupleWeddingContent>
    return {
      headline: parsed.headline || defaults.headline,
      quote: parsed.quote || defaults.quote,
      groomParents: parsed.groomParents ?? defaults.groomParents,
      brideParents: parsed.brideParents ?? defaults.brideParents,
      groomBio: parsed.groomBio ?? defaults.groomBio,
      brideBio: parsed.brideBio ?? defaults.brideBio,
      storyMilestones: Array.isArray(parsed.storyMilestones) ? parsed.storyMilestones : defaults.storyMilestones,
      scheduleEvents: Array.isArray(parsed.scheduleEvents) ? parsed.scheduleEvents : defaults.scheduleEvents,
      galleryUrls: Array.isArray(parsed.galleryUrls) ? parsed.galleryUrls : defaults.galleryUrls,
      groomBank: { ...defaults.groomBank, ...(parsed.groomBank || {}) },
      brideBank: { ...defaults.brideBank, ...(parsed.brideBank || {}) }
    }
  } catch {
    return defaults
  }
}

export function resolveMediaUrl(raw?: string | null): string {
  if (!raw) return ''
  if (/^https?:\/\//i.test(raw) || raw.startsWith('data:')) return raw
  if (raw.startsWith('/uploads/')) {
    const apiBase = (import.meta.env.VITE_API_URL || '').replace(/\/api\/?$/i, '')
    return `${apiBase}${raw}`
  }
  return raw
}

export function buildVietQrUrl(bank: WeddingBankAccount, description: string): string {
  if (!bank.bankCode || !bank.accountNumber) return ''
  const code = encodeURIComponent(bank.bankCode.trim())
  const acc = encodeURIComponent(bank.accountNumber.trim())
  const addInfo = encodeURIComponent(description.slice(0, 50))
  const accName = encodeURIComponent(bank.accountHolder || '')
  return `https://img.vietqr.io/image/${code}-${acc}-compact2.png?addInfo=${addInfo}&accountName=${accName}`
}
