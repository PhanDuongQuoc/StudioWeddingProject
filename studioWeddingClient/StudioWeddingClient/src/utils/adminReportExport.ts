import * as XLSX from 'xlsx'
import PptxGenJS from 'pptxgenjs'
import type { AdminDashboardOverview } from '@/types/admin'

export interface ChartSlideExportInput {
  title: string
  subtitle: string
  imageDataUrl: string | null
}

function formatVnd(val: number): string {
  return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)
}

function todayTag(): string {
  const now = new Date()
  const y = now.getFullYear()
  const m = String(now.getMonth() + 1).padStart(2, '0')
  const d = String(now.getDate()).padStart(2, '0')
  return `${y}${m}${d}`
}

/**
 * Export full Admin Dashboard analytics to a multi-sheet Excel (.xlsx) workbook.
 */
export function exportDashboardToExcel(overview: AdminDashboardOverview) {
  const wb = XLSX.utils.book_new()

  // Sheet 1: KPI Overview
  const kpiRows = [
    { 'Chỉ số': 'Năm phân tích', 'Giá trị': overview.selectedYear },
    { 'Chỉ số': 'Tổng doanh thu thực thu (VNĐ)', 'Giá trị': overview.totalPaidRevenue },
    { 'Chỉ số': 'Doanh thu tháng hiện tại (VNĐ)', 'Giá trị': overview.currentMonthRevenue },
    { 'Chỉ số': 'Doanh thu tháng trước (VNĐ)', 'Giá trị': overview.previousMonthRevenue },
    { 'Chỉ số': 'Tăng trưởng doanh thu (%)', 'Giá trị': overview.revenueGrowthPercent },
    { 'Chỉ số': 'Tổng số đơn đặt lịch', 'Giá trị': overview.totalBookings },
    { 'Chỉ số': 'Đơn chờ xác nhận', 'Giá trị': overview.pendingBookings },
    { 'Chỉ số': 'Đơn đã xác nhận', 'Giá trị': overview.confirmedBookings },
    { 'Chỉ số': 'Đơn hoàn thành', 'Giá trị': overview.completedBookings },
    { 'Chỉ số': 'Tổng khách hàng', 'Giá trị': overview.totalCustomers },
    { 'Chỉ số': 'Khách hàng mới trong tháng', 'Giá trị': overview.newCustomersThisMonth },
    { 'Chỉ số': 'Điểm đánh giá trung bình', 'Giá trị': overview.averageRating },
    { 'Chỉ số': 'Đánh giá chờ duyệt', 'Giá trị': overview.pendingReviews },
    { 'Chỉ số': 'Yêu cầu tư vấn mới', 'Giá trị': overview.newContacts }
  ]
  const wsKpi = XLSX.utils.json_to_sheet(kpiRows)
  wsKpi['!cols'] = [{ wch: 34 }, { wch: 24 }]
  XLSX.utils.book_append_sheet(wb, wsKpi, 'Tong_Quan_KPI')

  // Sheet 2: Monthly Revenue & Bookings
  const monthlyRows = overview.monthlyTrends.map((t) => ({
    'Tháng': t.label,
    'Doanh thu thực thu (VNĐ)': t.revenue,
    'Số lượng booking': t.bookingCount
  }))
  const wsMonthly = XLSX.utils.json_to_sheet(monthlyRows)
  wsMonthly['!cols'] = [{ wch: 14 }, { wch: 26 }, { wch: 20 }]
  XLSX.utils.book_append_sheet(wb, wsMonthly, 'Doanh_Thu_Theo_Thang')

  // Sheet 3: Booking Status Distribution
  const statusRows = overview.bookingStatusDistribution.map((s) => ({
    'Mã trạng thái': s.key,
    'Trạng thái': s.label,
    'Số lượng đơn': s.count,
    'Tổng giá trị đơn (VNĐ)': s.amount
  }))
  const wsStatus = XLSX.utils.json_to_sheet(statusRows)
  wsStatus['!cols'] = [{ wch: 16 }, { wch: 22 }, { wch: 16 }, { wch: 26 }]
  XLSX.utils.book_append_sheet(wb, wsStatus, 'Trang_Thai_Don')

  // Sheet 4: Top Packages & Services
  const topRows = overview.topItems.map((item, idx) => ({
    'STT': idx + 1,
    'Loại': item.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ lẻ',
    'Tên gói / dịch vụ': item.itemName,
    'Số lượng đã đặt': item.quantitySold,
    'Tổng doanh thu (VNĐ)': item.totalRevenue
  }))
  const wsTop = XLSX.utils.json_to_sheet(topRows)
  wsTop['!cols'] = [{ wch: 8 }, { wch: 14 }, { wch: 36 }, { wch: 18 }, { wch: 24 }]
  XLSX.utils.book_append_sheet(wb, wsTop, 'Top_Goi_Dich_Vu')

  // Sheet 5: Payment Methods
  const payRows = overview.paymentMethodBreakdown.map((m) => ({
    'Mã phương thức': m.key,
    'Phương thức': m.label,
    'Số giao dịch PAID': m.count,
    'Tổng số tiền (VNĐ)': m.amount
  }))
  const wsPay = XLSX.utils.json_to_sheet(payRows)
  wsPay['!cols'] = [{ wch: 18 }, { wch: 22 }, { wch: 18 }, { wch: 24 }]
  XLSX.utils.book_append_sheet(wb, wsPay, 'Phuong_Thuc_TT')

  // Sheet 6: Upcoming Events
  const upcomingRows = overview.upcomingEvents.map((u) => ({
    'Mã đơn': u.bookingCode,
    'Khách hàng': u.customerName,
    'Số điện thoại': u.customerPhone,
    'Ngày sự kiện': u.eventDate || '',
    'Trạng thái': u.status,
    'Tổng tiền (VNĐ)': u.totalAmount,
    'Đã thu (VNĐ)': u.paidAmount
  }))
  const wsUpcoming = XLSX.utils.json_to_sheet(upcomingRows)
  wsUpcoming['!cols'] = [{ wch: 20 }, { wch: 26 }, { wch: 16 }, { wch: 16 }, { wch: 16 }, { wch: 20 }, { wch: 20 }]
  XLSX.utils.book_append_sheet(wb, wsUpcoming, 'Lich_Sap_Toi')

  XLSX.writeFile(wb, `HySuStudio_BaoCao_${overview.selectedYear}_${todayTag()}.xlsx`)
}

/**
 * Export a single chart's dataset to Excel (.xlsx).
 */
export function exportSingleChartToExcel(
  filePrefix: string,
  sheetName: string,
  rows: Record<string, string | number>[]
) {
  const wb = XLSX.utils.book_new()
  const ws = XLSX.utils.json_to_sheet(rows.length > 0 ? rows : [{ 'Thông báo': 'Chưa có dữ liệu' }])
  XLSX.utils.book_append_sheet(wb, ws, sheetName.slice(0, 31))
  XLSX.writeFile(wb, `${filePrefix}_${todayTag()}.xlsx`)
}

function addSlideHeader(slide: PptxGenJS.Slide, title: string, subtitle: string) {
  slide.background = { color: 'FFFFFF' }
  // Top Burgundy Accent Strip
  slide.addShape('rect', {
    x: 0,
    y: 0,
    w: '100%',
    h: 0.12,
    fill: { color: '8E2929' },
    line: { color: '8E2929', width: 0 }
  })
  slide.addText('HỶ SỰ WEDDING STUDIO · BÁO CÁO QUẢN TRỊ', {
    x: 0.5,
    y: 0.25,
    w: 9,
    h: 0.28,
    fontSize: 10,
    bold: true,
    color: '8E2929',
    fontFace: 'Arial'
  })
  slide.addText(title, {
    x: 0.5,
    y: 0.52,
    w: 12.2,
    h: 0.45,
    fontSize: 22,
    bold: true,
    color: '242421',
    fontFace: 'Georgia'
  })
  slide.addText(subtitle, {
    x: 0.5,
    y: 0.98,
    w: 12.2,
    h: 0.3,
    fontSize: 11,
    color: '77736A',
    fontFace: 'Arial'
  })
  slide.addShape('line', {
    x: 0.5,
    y: 1.32,
    w: 12.33,
    h: 0,
    line: { color: 'E4DDD2', width: 1 }
  })
}

/**
 * Export full Admin Dashboard (KPI Overview Slide + 4 White-BG Chart Slides) to PowerPoint (.pptx).
 */
export async function exportDashboardToPptx(
  overview: AdminDashboardOverview,
  charts: ChartSlideExportInput[]
) {
  const pptx = new PptxGenJS()
  pptx.layout = 'LAYOUT_WIDE' // 13.33 x 7.5 in
  pptx.author = 'Hỷ Sự Wedding Studio'
  pptx.title = `Báo cáo phân tích Hỷ Sự Studio ${overview.selectedYear}`

  // Slide 1: Cover & KPI Summary
  const slide1 = pptx.addSlide()
  addSlideHeader(
    slide1,
    `Báo Cáo Tổng Quan Hiệu Suất & Doanh Thu (${overview.selectedYear})`,
    `Xuất lúc ${new Date().toLocaleString('vi-VN')} · Hỷ Sự Studio Admin Portal`
  )

  const kpis = [
    {
      label: 'TỔNG DOANH THU THỰC THU',
      value: formatVnd(overview.totalPaidRevenue),
      sub: `Tháng này: ${formatVnd(overview.currentMonthRevenue)} (${overview.revenueGrowthPercent >= 0 ? '+' : ''}${overview.revenueGrowthPercent}%)`,
      accent: '8E2929'
    },
    {
      label: 'TỔNG ĐƠN ĐẶT LỊCH',
      value: `${overview.totalBookings} đơn`,
      sub: `Chờ xác nhận: ${overview.pendingBookings} · Hoàn thành: ${overview.completedBookings}`,
      accent: '1E4F8A'
    },
    {
      label: 'KHÁCH HÀNG',
      value: `${overview.totalCustomers} khách`,
      sub: `Khách mới tháng này: +${overview.newCustomersThisMonth}`,
      accent: '314C4B'
    },
    {
      label: 'ĐÁNH GIÁ & TƯ VẤN',
      value: `${overview.averageRating.toFixed(1)} / 5.0 ★`,
      sub: `Tư vấn mới: ${overview.newContacts} · Review chờ duyệt: ${overview.pendingReviews}`,
      accent: 'B47812'
    }
  ]

  kpis.forEach((k, idx) => {
    const col = idx % 2
    const row = Math.floor(idx / 2)
    const x = 0.5 + col * 6.3
    const y = 1.7 + row * 2.1

    slide1.addShape('roundRect', {
      x,
      y,
      w: 6.0,
      h: 1.8,
      fill: { color: 'FAF8F5' },
      line: { color: 'E4DDD2', width: 1 },
      rectRadius: 0.08
    })
    slide1.addShape('rect', {
      x,
      y,
      w: 0.1,
      h: 1.8,
      fill: { color: k.accent },
      line: { color: k.accent, width: 0 }
    })
    slide1.addText(k.label, {
      x: x + 0.3,
      y: y + 0.2,
      w: 5.4,
      h: 0.3,
      fontSize: 10,
      bold: true,
      color: '77736A',
      fontFace: 'Arial'
    })
    slide1.addText(k.value, {
      x: x + 0.3,
      y: y + 0.58,
      w: 5.4,
      h: 0.55,
      fontSize: 24,
      bold: true,
      color: k.accent,
      fontFace: 'Georgia'
    })
    slide1.addText(k.sub, {
      x: x + 0.3,
      y: y + 1.25,
      w: 5.4,
      h: 0.35,
      fontSize: 11,
      color: '55534B',
      fontFace: 'Arial'
    })
  })

  // Slides 2..5: One crisp white slide per chart
  for (const ch of charts) {
    const slide = pptx.addSlide()
    addSlideHeader(slide, ch.title, ch.subtitle)
    if (ch.imageDataUrl) {
      slide.addShape('rect', {
        x: 0.5,
        y: 1.55,
        w: 12.33,
        h: 5.45,
        fill: { color: 'FFFFFF' },
        line: { color: 'E4DDD2', width: 1 }
      })
      slide.addImage({
        data: ch.imageDataUrl,
        x: 0.7,
        y: 1.7,
        w: 11.93,
        h: 5.15,
        sizing: { type: 'contain', w: 11.93, h: 5.15 }
      })
    } else {
      slide.addText('Không có hình ảnh biểu đồ để xuất.', {
        x: 0.5,
        y: 3.5,
        w: 12.33,
        h: 0.5,
        align: 'center',
        color: '77736A'
      })
    }
  }

  await pptx.writeFile({ fileName: `HySuStudio_BaoCao_${overview.selectedYear}_${todayTag()}.pptx` })
}

/**
 * Export a single Highcharts chart directly to a 1-slide PowerPoint (.pptx).
 */
export async function exportSingleChartToPptx(
  filePrefix: string,
  title: string,
  subtitle: string,
  imageDataUrl: string | null
) {
  const pptx = new PptxGenJS()
  pptx.layout = 'LAYOUT_WIDE'
  pptx.author = 'Hỷ Sự Wedding Studio'

  const slide = pptx.addSlide()
  addSlideHeader(slide, title, subtitle)

  if (imageDataUrl) {
    slide.addShape('rect', {
      x: 0.5,
      y: 1.55,
      w: 12.33,
      h: 5.45,
      fill: { color: 'FFFFFF' },
      line: { color: 'E4DDD2', width: 1 }
    })
    slide.addImage({
      data: imageDataUrl,
      x: 0.7,
      y: 1.7,
      w: 11.93,
      h: 5.15,
      sizing: { type: 'contain', w: 11.93, h: 5.15 }
    })
  }

  await pptx.writeFile({ fileName: `${filePrefix}_${todayTag()}.pptx` })
}
