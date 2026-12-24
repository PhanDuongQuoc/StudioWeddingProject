<template>
  <div class="admin-dashboard">
    <!-- Top Executive Filter & Export Toolbar -->
    <div class="dash-toolbar">
      <div class="toolbar-title-block">
        <h2 class="dash-heading">Phân Tích Kinh Doanh & Vận Hành</h2>
        <p class="dash-sub">Tổng hợp doanh thu thực thu, xu hướng đặt lịch và hiệu suất dịch vụ cưới</p>
      </div>

      <div class="toolbar-controls">
        <div class="pill-select-wrap">
          <select v-model.number="selectedYear" class="pill-select" @change="fetchOverview">
            <option v-for="y in availableYears" :key="y" :value="y">Năm {{ y }}</option>
          </select>
        </div>

        <div class="pill-select-wrap">
          <select v-model="granularity" class="pill-select">
            <option value="monthly">Theo tháng</option>
            <option value="quarterly">Theo quý</option>
          </select>
        </div>

        <button
          type="button"
          class="toolbar-icon-btn excel"
          title="Tải toàn bộ báo cáo Excel (.xlsx)"
          :disabled="!overview || isExporting"
          @click="handleExportAllExcel"
        >
          <i class="fa-solid fa-file-excel"></i>
          <span>Excel</span>
        </button>

        <button
          type="button"
          class="toolbar-icon-btn ppt"
          title="Tải toàn bộ báo cáo PowerPoint (.pptx)"
          :disabled="!overview || isExporting"
          @click="handleExportAllPpt"
        >
          <i class="fa-solid fa-file-powerpoint"></i>
          <span>{{ isExporting ? 'Đang xuất...' : 'PPT' }}</span>
        </button>

        <button
          type="button"
          class="toolbar-refresh-btn"
          title="Làm mới dữ liệu"
          :disabled="isLoading"
          @click="fetchOverview"
        >
          <i class="fa-solid fa-rotate" :class="{ 'fa-spin': isLoading }"></i>
        </button>
      </div>
    </div>

    <div v-if="isLoading && !overview" class="loading-wrap">
      <q-spinner-dots color="primary" size="36px" />
      <span>Đang tổng hợp số liệu phân tích...</span>
    </div>

    <template v-else-if="overview">
      <!-- Row 0: 4 Balanced Editorial KPI Cards (Pure White) -->
      <div class="kpi-grid">
        <div class="kpi-card accent-lacquer">
          <div class="kpi-top">
            <span class="kpi-label">Doanh thu thực thu</span>
            <span class="kpi-trend" :class="overview.revenueGrowthPercent >= 0 ? 'up' : 'down'">
              {{ overview.revenueGrowthPercent >= 0 ? '+' : '' }}{{ overview.revenueGrowthPercent }}%
            </span>
          </div>
          <div class="kpi-value font-serif">{{ formatCurrency(overview.totalPaidRevenue) }}</div>
          <div class="kpi-foot">
            Tháng này: <strong>{{ formatCurrency(overview.currentMonthRevenue) }}</strong>
          </div>
        </div>

        <div class="kpi-card accent-jade">
          <div class="kpi-top">
            <span class="kpi-label">Tổng đơn đặt lịch</span>
            <span class="kpi-trend neutral">{{ overview.pendingBookings }} chờ duyệt</span>
          </div>
          <div class="kpi-value font-serif">{{ overview.totalBookings }} <span class="unit font-sans">đơn</span></div>
          <div class="kpi-foot">
            Đã xác nhận: <strong>{{ overview.confirmedBookings }}</strong> · Hoàn thành: <strong>{{ overview.completedBookings }}</strong>
          </div>
        </div>

        <div class="kpi-card accent-amber">
          <div class="kpi-top">
            <span class="kpi-label">Tổng khách hàng</span>
            <span class="kpi-trend up">+{{ overview.newCustomersThisMonth }} tháng này</span>
          </div>
          <div class="kpi-value font-serif">{{ overview.totalCustomers }} <span class="unit font-sans">khách</span></div>
          <div class="kpi-foot">
            Yêu cầu tư vấn mới: <strong>{{ overview.newContacts }}</strong>
          </div>
        </div>

        <div class="kpi-card accent-slate">
          <div class="kpi-top">
            <span class="kpi-label">Đánh giá khách hàng</span>
            <span class="kpi-trend warn">{{ overview.pendingReviews }} chờ duyệt</span>
          </div>
          <div class="kpi-value font-serif">{{ overview.averageRating.toFixed(1) }} <span class="unit font-sans">/ 5.0 ★</span></div>
          <div class="kpi-foot">
            Điểm hài lòng từ các đơn hoàn thành
          </div>
        </div>
      </div>

      <!-- Row 1: Two Equal 50/50 Charts (Revenue Trend Area + Top Packages/Services Column) -->
      <div class="charts-row-equal">
        <div class="chart-card">
          <div class="chart-head">
            <h3 class="chart-title">Xu Hướng Doanh Thu ({{ overview.selectedYear }})</h3>
            <div class="chart-controls">
              <select v-model="granularity" class="card-pill-select">
                <option value="monthly">Theo tháng</option>
                <option value="quarterly">Theo quý</option>
              </select>
              <button type="button" class="exp-badge excel" title="Tải Excel" @click="exportChart1Excel">
                <i class="fa-solid fa-file-excel"></i>
              </button>
              <button type="button" class="exp-badge ppt" title="Tải PPT" @click="exportSinglePpt('revenueTrend')">
                <i class="fa-solid fa-file-powerpoint"></i>
              </button>
            </div>
          </div>
          <HighchartBox ref="revenueTrendChartRef" :options="revenueTrendOptions" height="320px" />
        </div>

        <div class="chart-card">
          <div class="chart-head">
            <h3 class="chart-title">Doanh Thu Theo Gói & Dịch Vụ</h3>
            <div class="chart-controls">
              <span class="card-tag-pill">Top {{ overview.topItems.length }}</span>
              <button type="button" class="exp-badge excel" title="Tải Excel" @click="exportChart3Excel">
                <i class="fa-solid fa-file-excel"></i>
              </button>
              <button type="button" class="exp-badge ppt" title="Tải PPT" @click="exportSinglePpt('topItems')">
                <i class="fa-solid fa-file-powerpoint"></i>
              </button>
            </div>
          </div>
          <HighchartBox ref="topItemsChartRef" :options="topItemsColumnOptions" height="320px" />
        </div>
      </div>

      <!-- Row 2: Full-Width Wide Trend Chart (12 Months / Quarterly Orders & Revenue Combo) -->
      <div class="chart-card full-width-card">
        <div class="chart-head">
          <h3 class="chart-title">
            Số Lượng Đặt Lịch & Doanh Thu Thực Thu ({{ granularity === 'monthly' ? '12 Tháng' : '4 Quý' }} - {{ overview.selectedYear }})
          </h3>
          <div class="chart-controls">
            <select v-model="granularity" class="card-pill-select">
              <option value="monthly">Theo tháng</option>
              <option value="quarterly">Theo quý</option>
            </select>
            <button type="button" class="exp-badge excel" title="Tải Excel" @click="exportChart1Excel">
              <i class="fa-solid fa-file-excel"></i>
            </button>
            <button type="button" class="exp-badge ppt" title="Tải PPT" @click="exportSinglePpt('monthlyCombo')">
              <i class="fa-solid fa-file-powerpoint"></i>
            </button>
          </div>
        </div>
        <HighchartBox ref="monthlyComboChartRef" :options="monthlyComboOptions" height="310px" />
      </div>

      <!-- Row 3: Two Equal 50/50 Donut Charts (Booking Status + Payment Methods) -->
      <div class="charts-row-equal">
        <div class="chart-card">
          <div class="chart-head">
            <h3 class="chart-title">Phân Bố Trạng Thái Đơn Đặt</h3>
            <div class="chart-controls">
              <span class="card-tag-pill">Click để lọc</span>
              <button type="button" class="exp-badge excel" title="Tải Excel" @click="exportChart2Excel">
                <i class="fa-solid fa-file-excel"></i>
              </button>
              <button type="button" class="exp-badge ppt" title="Tải PPT" @click="exportSinglePpt('status')">
                <i class="fa-solid fa-file-powerpoint"></i>
              </button>
            </div>
          </div>
          <HighchartBox ref="statusChartRef" :options="statusDonutOptions" height="320px" />
        </div>

        <div class="chart-card">
          <div class="chart-head">
            <h3 class="chart-title">Cơ Cấu Phương Thức Thanh Toán</h3>
            <div class="chart-controls">
              <span class="card-tag-pill">Giao dịch PAID</span>
              <button type="button" class="exp-badge excel" title="Tải Excel" @click="exportChart4Excel">
                <i class="fa-solid fa-file-excel"></i>
              </button>
              <button type="button" class="exp-badge ppt" title="Tải PPT" @click="exportSinglePpt('payment')">
                <i class="fa-solid fa-file-powerpoint"></i>
              </button>
            </div>
          </div>
          <HighchartBox ref="paymentChartRef" :options="paymentMethodOptions" height="320px" />
        </div>
      </div>

      <!-- Row 4: Two Equal 50/50 Executive Data Tables with Backend Pagination & Viewport Scroll -->
      <div class="tables-row-equal">
        <div class="table-card">
          <div class="table-head">
            <div>
              <h3 class="chart-title">Lịch Sự Kiện Sắp Diễn Ra</h3>
              <span class="tbl-sub">Trong vòng 30 ngày tới</span>
            </div>
            <router-link to="/quan-tri-hy-su-studio/don-dat-lich" class="view-all-link">
              Xem tất cả →
            </router-link>
          </div>

          <div class="dash-table-viewport">
            <div v-if="upcomingLoading" class="empty-tbl">
              <q-spinner-dots color="primary" size="26px" />
              <span>Đang tải lịch sự kiện...</span>
            </div>
            <div v-else-if="upcomingRows.length === 0" class="empty-tbl">
              <i class="fa-regular fa-calendar"></i>
              <span>Không có lịch sự kiện nào trong 30 ngày tới.</span>
            </div>
            <table v-else class="exec-table">
              <thead>
                <tr>
                  <th>Mã đơn</th>
                  <th>Khách hàng</th>
                  <th>Ngày sự kiện</th>
                  <th class="text-right">Trạng thái</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="row in upcomingRows" :key="row.bookingId">
                  <td><strong class="code-txt">{{ row.bookingCode }}</strong></td>
                  <td>
                    <div class="cell-primary">{{ row.customerName }}</div>
                    <div class="cell-secondary">{{ row.customerPhone }}</div>
                  </td>
                  <td class="num-cell">{{ formatDateOnly(row.eventDate) }}</td>
                  <td class="text-right">
                    <span class="st-pill" :class="`st-${row.status.toLowerCase()}`">
                      <span class="st-dot"></span>
                      {{ formatStatus(row.status) }}
                    </span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="dash-pg-footer">
            <span class="dash-pg-info">
              Hiển thị <strong>{{ upcomingRangeStart }}–{{ upcomingRangeEnd }}</strong> / <strong>{{ upcomingTotal }}</strong>
            </span>
            <div class="dash-pg-btns">
              <button
                type="button"
                class="dpg-btn"
                :disabled="upcomingPage <= 1 || upcomingLoading"
                @click="fetchUpcomingPaged(upcomingPage - 1)"
              >
                Trước
              </button>
              <span class="dpg-cur">{{ upcomingPage }} / {{ Math.max(1, upcomingTotalPages) }}</span>
              <button
                type="button"
                class="dpg-btn"
                :disabled="upcomingPage >= upcomingTotalPages || upcomingLoading"
                @click="fetchUpcomingPaged(upcomingPage + 1)"
              >
                Sau
              </button>
            </div>
          </div>
        </div>

        <div class="table-card">
          <div class="table-head">
            <div>
              <h3 class="chart-title">Đơn Đặt Lịch Mới Nhất</h3>
              <span class="tbl-sub">Phân trang trực tiếp từ hệ thống</span>
            </div>
            <router-link to="/quan-tri-hy-su-studio/don-dat-lich" class="view-all-link">
              Quản lý đơn →
            </router-link>
          </div>

          <div class="dash-table-viewport">
            <div v-if="recentLoading" class="empty-tbl">
              <q-spinner-dots color="primary" size="26px" />
              <span>Đang tải đơn mới nhất...</span>
            </div>
            <div v-else-if="recentRows.length === 0" class="empty-tbl">
              <i class="fa-regular fa-folder-open"></i>
              <span>Chưa có đơn đặt lịch nào.</span>
            </div>
            <table v-else class="exec-table">
              <thead>
                <tr>
                  <th>Mã đơn</th>
                  <th>Khách hàng</th>
                  <th class="text-right">Tổng / Đã thu</th>
                  <th class="text-right">Trạng thái</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="row in recentRows" :key="row.bookingId">
                  <td><strong class="code-txt">{{ row.bookingCode }}</strong></td>
                  <td>
                    <div class="cell-primary">{{ row.customerName }}</div>
                    <div class="cell-secondary">{{ row.customerPhone }}</div>
                  </td>
                  <td class="text-right num-cell">
                    <div class="cell-money">{{ formatCurrency(row.totalAmount) }}</div>
                    <div class="cell-paid">Đã thu: {{ formatCurrency(row.paidAmount) }}</div>
                  </td>
                  <td class="text-right">
                    <span class="st-pill" :class="`st-${row.status.toLowerCase()}`">
                      <span class="st-dot"></span>
                      {{ formatStatus(row.status) }}
                    </span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div class="dash-pg-footer">
            <span class="dash-pg-info">
              Hiển thị <strong>{{ recentRangeStart }}–{{ recentRangeEnd }}</strong> / <strong>{{ recentTotal }}</strong>
            </span>
            <div class="dash-pg-btns">
              <button
                type="button"
                class="dpg-btn"
                :disabled="recentPage <= 1 || recentLoading"
                @click="fetchRecentPaged(recentPage - 1)"
              >
                Trước
              </button>
              <span class="dpg-cur">{{ recentPage }} / {{ Math.max(1, recentTotalPages) }}</span>
              <button
                type="button"
                class="dpg-btn"
                :disabled="recentPage >= recentTotalPages || recentLoading"
                @click="fetchRecentPaged(recentPage + 1)"
              >
                Sau
              </button>
            </div>
          </div>
        </div>
      </div>
    </template>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useQuasar } from 'quasar'
import type Highcharts from 'highcharts'
import HighchartBox from '@/components/admin/HighchartBox.vue'
import adminService from '@/services/adminService'
import {
  exportDashboardToExcel,
  exportDashboardToPptx,
  exportSingleChartToExcel,
  exportSingleChartToPptx
} from '@/utils/adminReportExport'
import type { AdminDashboardOverview, UpcomingBookingRow } from '@/types/admin'

type ChartBoxExposed = { exportToPngDataUrl: () => Promise<string | null> }

const router = useRouter()
const $q = useQuasar()
const isLoading = ref(false)
const isExporting = ref(false)
const selectedYear = ref(new Date().getFullYear())
const granularity = ref<'monthly' | 'quarterly'>('monthly')
const overview = ref<AdminDashboardOverview | null>(null)

// Backend-paginated Dashboard Tables
const dashTablePageSize = 5
const upcomingRows = ref<UpcomingBookingRow[]>([])
const upcomingPage = ref(1)
const upcomingTotal = ref(0)
const upcomingTotalPages = ref(1)
const upcomingLoading = ref(false)

const recentRows = ref<UpcomingBookingRow[]>([])
const recentPage = ref(1)
const recentTotal = ref(0)
const recentTotalPages = ref(1)
const recentLoading = ref(false)

const upcomingRangeStart = computed(() => (upcomingTotal.value === 0 ? 0 : (upcomingPage.value - 1) * dashTablePageSize + 1))
const upcomingRangeEnd = computed(() => Math.min(upcomingPage.value * dashTablePageSize, upcomingTotal.value))
const recentRangeStart = computed(() => (recentTotal.value === 0 ? 0 : (recentPage.value - 1) * dashTablePageSize + 1))
const recentRangeEnd = computed(() => Math.min(recentPage.value * dashTablePageSize, recentTotal.value))

const revenueTrendChartRef = ref<ChartBoxExposed | null>(null)
const topItemsChartRef = ref<ChartBoxExposed | null>(null)
const monthlyComboChartRef = ref<ChartBoxExposed | null>(null)
const statusChartRef = ref<ChartBoxExposed | null>(null)
const paymentChartRef = ref<ChartBoxExposed | null>(null)

const availableYears = computed(() => {
  if (overview.value?.availableYears?.length) return overview.value.availableYears
  return [new Date().getFullYear()]
})

const formatCurrency = (val: number | undefined | null) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDateOnly = (dateStr?: string | null) => {
  if (!dateStr) return '—'
  const parts = dateStr.split('-')
  return parts.length === 3 ? `${parts[2]}/${parts[1]}/${parts[0]}` : dateStr
}

const formatStatus = (status: string) => {
  const map: Record<string, string> = {
    PENDING: 'Chờ xác nhận',
    CONFIRMED: 'Đã xác nhận',
    IN_PROGRESS: 'Đang thực hiện',
    COMPLETED: 'Hoàn thành',
    CANCELLED: 'Đã hủy'
  }
  return map[status] || status
}

// Compute Monthly vs Quarterly aggregated buckets dynamically
const periodBuckets = computed(() => {
  const trends = overview.value?.monthlyTrends || []
  if (granularity.value === 'monthly') {
    return trends.map((t) => ({
      label: `T${t.month}`,
      fullLabel: t.label,
      revenue: t.revenue,
      bookingCount: t.bookingCount
    }))
  }

  return [0, 1, 2, 3].map((qIdx) => {
    const slice = trends.slice(qIdx * 3, qIdx * 3 + 3)
    return {
      label: `Quý ${qIdx + 1}`,
      fullLabel: `Quý ${qIdx + 1}`,
      revenue: slice.reduce((acc, x) => acc + x.revenue, 0),
      bookingCount: slice.reduce((acc, x) => acc + x.bookingCount, 0)
    }
  })
})

function formatShortMoney(val: number): string {
  if (val >= 1_000_000_000) return `${(val / 1_000_000_000).toFixed(1)}tỷ`
  if (val >= 1_000_000) return `${(val / 1_000_000).toFixed(1)}tr`
  if (val >= 1_000) return `${Math.round(val / 1_000)}k`
  return String(val)
}

// Chart 1: Smooth Area Gradient Revenue Trend (like Revenue/Profit Trend in reference)
const revenueTrendOptions = computed<Highcharts.Options>(() => {
  const buckets = periodBuckets.value
  return {
    chart: { type: 'areaspline' },
    xAxis: {
      categories: buckets.map((b) => b.label)
    },
    yAxis: {
      title: { text: '' },
      labels: {
        formatter() {
          return formatShortMoney(Number(this.value))
        }
      }
    },
    tooltip: {
      pointFormat: '<span style="color:{series.color}">●</span> {series.name}: <b>{point.y:,.0f} ₫</b><br/>'
    },
    plotOptions: {
      areaspline: {
        fillColor: {
          linearGradient: { x1: 0, y1: 0, x2: 0, y2: 1 },
          stops: [
            [0, 'rgba(155, 29, 32, 0.22)'],
            [1, 'rgba(155, 29, 32, 0.01)']
          ]
        },
        lineWidth: 2.5,
        marker: {
          radius: 4,
          fillColor: '#FFFFFF',
          lineWidth: 2,
          lineColor: '#9B1D20'
        }
      }
    },
    series: [
      {
        name: 'Doanh thu thực thu',
        type: 'areaspline',
        color: '#9B1D20',
        data: buckets.map((b) => b.revenue)
      }
    ]
  }
})

// Chart 2: Rounded Vertical Columns for Top Packages & Services (like Sales By Category in reference)
const topItemsColumnOptions = computed<Highcharts.Options>(() => {
  const items = overview.value?.topItems || []
  return {
    chart: { type: 'column' },
    xAxis: {
      categories: items.map((i) =>
        i.itemName.length > 16 ? `${i.itemName.slice(0, 15)}…` : i.itemName
      ),
      labels: {
        autoRotation: [-30, -45]
      }
    },
    yAxis: {
      min: 0,
      title: { text: '' },
      labels: {
        formatter() {
          return formatShortMoney(Number(this.value))
        }
      }
    },
    tooltip: {
      pointFormat: '<span style="color:{series.color}">■</span> Doanh thu: <b>{point.y:,.0f} ₫</b>'
    },
    series: [
      {
        name: 'Doanh thu gói / dịch vụ',
        type: 'column',
        color: '#C98A3A',
        borderRadius: 6,
        data: items.map((i) => ({
          name: i.itemName,
          y: i.totalRevenue
        }))
      }
    ]
  }
})

// Chart 3 (Full-Width): Monthly/Quarterly Bookings Spline + Revenue Columns (like Monthly Orders / Revenue Target)
const monthlyComboOptions = computed<Highcharts.Options>(() => {
  const buckets = periodBuckets.value
  return {
    xAxis: {
      categories: buckets.map((b) => b.fullLabel),
      crosshair: { color: '#F6F3EE' }
    },
    yAxis: [
      {
        title: { text: 'Doanh thu (VNĐ)' },
        labels: {
          formatter() {
            return formatShortMoney(Number(this.value))
          }
        }
      },
      {
        title: { text: 'Số lượng đơn' },
        opposite: true,
        allowDecimals: false
      }
    ],
    tooltip: { shared: true },
    series: [
      {
        name: 'Doanh thu thực thu',
        type: 'column',
        yAxis: 0,
        color: '#B84A4D',
        borderRadius: 6,
        maxPointWidth: 36,
        data: buckets.map((b) => b.revenue),
        tooltip: { valueSuffix: ' ₫' }
      },
      {
        name: 'Số lượng đơn đặt lịch',
        type: 'spline',
        yAxis: 1,
        color: '#1D4B46',
        lineWidth: 2.5,
        marker: {
          radius: 4.5,
          fillColor: '#FFFFFF',
          lineWidth: 2,
          lineColor: '#1D4B46'
        },
        data: buckets.map((b) => b.bookingCount),
        tooltip: { valueSuffix: ' đơn' }
      }
    ]
  }
})

// Chart 4: Modern Donut - Booking Status Distribution (like Customer Segments)
const statusDonutOptions = computed<Highcharts.Options>(() => {
  const dist = (overview.value?.bookingStatusDistribution || []).filter((d) => d.count > 0)
  const colorMap: Record<string, string> = {
    PENDING: '#C98A3A',
    CONFIRMED: '#4B6473',
    IN_PROGRESS: '#7A4E5D',
    COMPLETED: '#1D4B46',
    CANCELLED: '#9B1D20'
  }

  return {
    tooltip: {
      pointFormat: '<b>{point.y} đơn</b> ({point.percentage:.1f}%)'
    },
    plotOptions: {
      pie: {
        innerSize: '58%',
        borderColor: '#FFFFFF',
        borderWidth: 3,
        allowPointSelect: true,
        cursor: 'pointer',
        dataLabels: {
          enabled: true,
          distance: 18,
          format: '{point.name}: {point.percentage:.0f}%'
        },
        showInLegend: true,
        point: {
          events: {
            click() {
              const key = (this as unknown as { custom?: { statusKey?: string } }).custom?.statusKey
              if (key) {
                void router.push({ path: '/quan-tri-hy-su-studio/don-dat-lich', query: { status: key } })
              }
            }
          }
        }
      }
    },
    series: [
      {
        name: 'Đơn đặt lịch',
        type: 'pie',
        data: dist.map((d) => ({
          name: d.label,
          y: d.count,
          color: colorMap[d.key] || '#9B1D20',
          custom: { statusKey: d.key }
        }))
      }
    ]
  }
})

// Chart 5: Modern Donut - Payment Method Breakdown
const paymentMethodOptions = computed<Highcharts.Options>(() => {
  const rows = overview.value?.paymentMethodBreakdown || []
  const palette = ['#9B1D20', '#1D4B46', '#C98A3A', '#4B6473', '#7A4E5D', '#857E73']
  return {
    tooltip: {
      pointFormat: 'Tổng thu: <b>{point.y:,.0f} ₫</b> ({point.percentage:.1f}%)'
    },
    plotOptions: {
      pie: {
        innerSize: '58%',
        borderColor: '#FFFFFF',
        borderWidth: 3,
        dataLabels: {
          enabled: true,
          distance: 18,
          format: '{point.name}: {point.percentage:.0f}%'
        },
        showInLegend: true
      }
    },
    series: [
      {
        name: 'Phương thức',
        type: 'pie',
        data: rows.map((r, idx) => ({
          name: `${r.label} (${r.count})`,
          y: r.amount,
          color: palette[idx % palette.length]
        }))
      }
    ]
  }
})

// Full Dashboard Exports
function handleExportAllExcel() {
  if (!overview.value) return
  try {
    exportDashboardToExcel(overview.value)
    $q.notify({ type: 'positive', message: 'Đã xuất báo cáo Excel (.xlsx)!', position: 'top', timeout: 2500 })
  } catch (err) {
    console.error('Lỗi xuất Excel:', err)
    $q.notify({ type: 'negative', message: 'Không thể xuất file Excel.', position: 'top' })
  }
}

async function handleExportAllPpt() {
  if (!overview.value) return
  isExporting.value = true
  try {
    const [img1, img2, img3, img4, img5] = await Promise.all([
      revenueTrendChartRef.value?.exportToPngDataUrl() ?? Promise.resolve(null),
      topItemsChartRef.value?.exportToPngDataUrl() ?? Promise.resolve(null),
      monthlyComboChartRef.value?.exportToPngDataUrl() ?? Promise.resolve(null),
      statusChartRef.value?.exportToPngDataUrl() ?? Promise.resolve(null),
      paymentChartRef.value?.exportToPngDataUrl() ?? Promise.resolve(null)
    ])

    await exportDashboardToPptx(overview.value, [
      {
        title: `Xu Hướng Doanh Thu Thực Thu (${overview.value.selectedYear})`,
        subtitle: `Biểu đồ miền theo ${granularity.value === 'monthly' ? '12 tháng' : '4 quý'}`,
        imageDataUrl: img1
      },
      {
        title: 'Doanh Thu Theo Gói Cưới & Dịch Vụ',
        subtitle: 'Thống kê doanh thu các gói và dịch vụ nổi bật (không tính đơn đã hủy)',
        imageDataUrl: img2
      },
      {
        title: `Kết Hợp Số Đơn Đặt & Doanh Thu (${overview.value.selectedYear})`,
        subtitle: 'So sánh tốc độ tăng trưởng đơn đặt lịch và dòng tiền thực thu',
        imageDataUrl: img3
      },
      {
        title: 'Phân Bố Trạng Thái Đơn Đặt Lịch',
        subtitle: `Tổng số ${overview.value.totalBookings} đơn đặt lịch trong hệ thống`,
        imageDataUrl: img4
      },
      {
        title: 'Cơ Cấu Phương Thức Thanh Toán (PAID)',
        subtitle: 'Phân bổ dòng tiền đã xác nhận theo từng kênh thanh toán',
        imageDataUrl: img5
      }
    ])
    $q.notify({ type: 'positive', message: 'Đã xuất báo cáo PowerPoint (.pptx)!', position: 'top', timeout: 2500 })
  } catch (err) {
    console.error('Lỗi xuất PPT:', err)
    $q.notify({ type: 'negative', message: 'Không thể xuất file PowerPoint.', position: 'top' })
  } finally {
    isExporting.value = false
  }
}

// Per-Chart Excel Exports
function exportChart1Excel() {
  if (!overview.value) return
  exportSingleChartToExcel(
    `HySu_DoanhThu_${overview.value.selectedYear}`,
    'Doanh_Thu_Don',
    periodBuckets.value.map((b) => ({
      'Kỳ thống kê': b.fullLabel,
      'Doanh thu thực thu (VNĐ)': b.revenue,
      'Số lượng booking': b.bookingCount
    }))
  )
}

function exportChart2Excel() {
  if (!overview.value) return
  exportSingleChartToExcel(
    'HySu_TrangThai_DonHang',
    'Trang_Thai_Don',
    overview.value.bookingStatusDistribution.map((s) => ({
      'Trạng thái': s.label,
      'Số đơn': s.count,
      'Tổng giá trị (VNĐ)': s.amount
    }))
  )
}

function exportChart3Excel() {
  if (!overview.value) return
  exportSingleChartToExcel(
    'HySu_Top_Goi_DichVu',
    'Top_Goi_DichVu',
    overview.value.topItems.map((i, idx) => ({
      'STT': idx + 1,
      'Loại': i.itemType === 'PACKAGE' ? 'Gói cưới' : 'Dịch vụ',
      'Tên hạng mục': i.itemName,
      'Số lượng đặt': i.quantitySold,
      'Doanh thu (VNĐ)': i.totalRevenue
    }))
  )
}

function exportChart4Excel() {
  if (!overview.value) return
  exportSingleChartToExcel(
    'HySu_PhuongThuc_ThanhToan',
    'Phuong_Thuc_TT',
    overview.value.paymentMethodBreakdown.map((m) => ({
      'Phương thức': m.label,
      'Số giao dịch PAID': m.count,
      'Tổng tiền (VNĐ)': m.amount
    }))
  )
}

// Per-Chart PPT Export
async function exportSinglePpt(chartKey: 'revenueTrend' | 'topItems' | 'monthlyCombo' | 'status' | 'payment') {
  if (!overview.value) return
  isExporting.value = true
  try {
    const configMap = {
      revenueTrend: {
        ref: revenueTrendChartRef.value,
        prefix: `HySu_XuHuong_DoanhThu_${overview.value.selectedYear}`,
        title: `Xu Hướng Doanh Thu (${overview.value.selectedYear})`,
        subtitle: `Thống kê theo ${granularity.value === 'monthly' ? 'tháng' : 'quý'}`
      },
      topItems: {
        ref: topItemsChartRef.value,
        prefix: 'HySu_Top_GoiDichVu',
        title: 'Doanh Thu Theo Gói Cưới & Dịch Vụ',
        subtitle: 'Tổng hợp từ các đơn không bị hủy'
      },
      monthlyCombo: {
        ref: monthlyComboChartRef.value,
        prefix: `HySu_TongHop_DonVaDoanhThu_${overview.value.selectedYear}`,
        title: `Số Lượng Đặt Lịch & Doanh Thu (${overview.value.selectedYear})`,
        subtitle: `Biểu đồ kết hợp theo ${granularity.value === 'monthly' ? '12 tháng' : '4 quý'}`
      },
      status: {
        ref: statusChartRef.value,
        prefix: 'HySu_TrangThai_Don',
        title: 'Phân Bố Trạng Thái Đơn Đặt Lịch',
        subtitle: `Tổng số ${overview.value.totalBookings} đơn đặt lịch`
      },
      payment: {
        ref: paymentChartRef.value,
        prefix: 'HySu_PhuongThuc_ThanhToan',
        title: 'Cơ Cấu Phương Thức Thanh Toán',
        subtitle: 'Chỉ tính các giao dịch đã thanh toán (PAID)'
      }
    }
    const cfg = configMap[chartKey]
    const img = (await cfg.ref?.exportToPngDataUrl()) ?? null
    await exportSingleChartToPptx(cfg.prefix, cfg.title, cfg.subtitle, img)
    $q.notify({ type: 'positive', message: 'Đã xuất slide PowerPoint (.pptx)!', position: 'top', timeout: 2200 })
  } catch (err) {
    console.error('Lỗi xuất slide PPT:', err)
    $q.notify({ type: 'negative', message: 'Không thể xuất slide PowerPoint.', position: 'top' })
  } finally {
    isExporting.value = false
  }
}

async function fetchUpcomingPaged(nextPage = 1) {
  upcomingLoading.value = true
  try {
    const res = await adminService.getUpcomingEventsPaged(nextPage, dashTablePageSize)
    if (res.success) {
      upcomingRows.value = res.items
      upcomingPage.value = res.page
      upcomingTotal.value = res.totalItems
      upcomingTotalPages.value = Math.max(1, res.totalPages || 1)
    }
  } catch (err) {
    console.error('Lỗi tải lịch sắp tới:', err)
  } finally {
    upcomingLoading.value = false
  }
}

async function fetchRecentPaged(nextPage = 1) {
  recentLoading.value = true
  try {
    const res = await adminService.getRecentBookingsPaged(nextPage, dashTablePageSize)
    if (res.success) {
      recentRows.value = res.items
      recentPage.value = res.page
      recentTotal.value = res.totalItems
      recentTotalPages.value = Math.max(1, res.totalPages || 1)
    }
  } catch (err) {
    console.error('Lỗi tải đơn mới nhất:', err)
  } finally {
    recentLoading.value = false
  }
}

async function fetchOverview() {
  isLoading.value = true
  try {
    const res = await adminService.getDashboardOverview(selectedYear.value)
    if (res.success && res.data) {
      overview.value = res.data
      selectedYear.value = res.data.selectedYear
    }
  } catch (err) {
    console.error('Lỗi tải dashboard:', err)
  } finally {
    isLoading.value = false
  }
  void Promise.all([fetchUpcomingPaged(upcomingPage.value), fetchRecentPaged(recentPage.value)])
}

onMounted(() => {
  void fetchOverview()
})
</script>

<style scoped lang="scss">
.admin-dashboard {
  width: 100%;
  display: flex;
  flex-direction: column;
  gap: 16px;
}

// Top Executive Toolbar
.dash-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 14px;

  .dash-heading {
    margin: 0 0 2px;
    font-size: 1.45rem;
    font-weight: 700;
    color: #1f2421;
    letter-spacing: -0.01em;
  }

  .dash-sub {
    margin: 0;
    font-size: 0.86rem;
    color: #78756e;
  }

  .toolbar-controls {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 8px;
  }
}

.pill-select {
  padding: 7px 14px;
  border: 1px solid #e2dcd2;
  border-radius: 10px;
  background: #ffffff;
  color: #2c2b28;
  font-size: 0.85rem;
  font-weight: 500;
  cursor: pointer;
  outline: none;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.03);

  &:hover,
  &:focus {
    border-color: var(--color-burgundy);
  }
}

.toolbar-icon-btn {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 7px 13px;
  border-radius: 10px;
  font-size: 0.84rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s ease;

  &.excel {
    background: #ffffff;
    border: 1px solid #c5e3cf;
    color: #1f6d3b;

    &:hover:not(:disabled) {
      background: #1f6d3b;
      border-color: #1f6d3b;
      color: #ffffff;
    }
  }

  &.ppt {
    background: #ffffff;
    border: 1px solid #f4cab7;
    color: #c2410c;

    &:hover:not(:disabled) {
      background: #c2410c;
      border-color: #c2410c;
      color: #ffffff;
    }
  }

  &:disabled {
    opacity: 0.55;
    cursor: not-allowed;
  }
}

.toolbar-refresh-btn {
  width: 36px;
  height: 36px;
  border-radius: 10px;
  border: 1px solid var(--color-burgundy);
  background: var(--color-burgundy);
  color: #ffffff;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: background 0.2s;

  &:hover {
    background: var(--color-burgundy-dark);
  }
}

.loading-wrap {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  padding: 64px 0;
  color: #78756e;
}

// 4 Modern KPI Cards
.kpi-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 16px;

  @media (max-width: 1120px) {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }

  @media (max-width: 600px) {
    grid-template-columns: 1fr;
  }
}

.kpi-card {
  background: #ffffff;
  border: 1px solid #eae4db;
  border-top: 2px solid var(--color-burgundy);
  border-radius: 12px;
  padding: 18px 20px;
  box-shadow: 0 2px 12px rgba(28, 27, 24, 0.03);
  display: flex;
  flex-direction: column;
  gap: 8px;
  transition: border-color 0.2s ease;

  &.accent-lacquer { border-top-color: #9b1d20; }
  &.accent-jade { border-top-color: #1d4b46; }
  &.accent-amber { border-top-color: #c98a3a; }
  &.accent-slate { border-top-color: #4b6473; }

  &:hover {
    border-color: #d6cdc0;
  }

  .kpi-top {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 8px;

    .kpi-label {
      font-size: 0.82rem;
      font-weight: 500;
      color: var(--color-muted);
    }

    .kpi-trend {
      font-size: 0.72rem;
      font-weight: 600;
      padding: 2px 8px;
      border-radius: 99px;

      &.up { background: #edf6f3; color: #1d4b46; }
      &.down { background: #fdf2f2; color: #9b1d20; }
      &.neutral { background: #f2f5f7; color: #4b6473; }
      &.warn { background: #fdf6eb; color: #9a6318; }
    }
  }

  .kpi-value {
    font-size: clamp(1.7rem, 2.2vw, 2.05rem);
    font-weight: 600;
    color: var(--color-ink);
    line-height: 1.15;
    font-variant-numeric: tabular-nums;

    .unit {
      font-size: 0.84rem;
      font-weight: 400;
      color: var(--color-muted);
    }
  }

  .kpi-foot {
    font-size: 0.79rem;
    color: var(--color-ink-soft);
  }
}

// Equal 50/50 Grid Rows (matching Sales Analytics reference)
.charts-row-equal,
.tables-row-equal {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 16px;
  align-items: stretch;

  @media (max-width: 1024px) {
    grid-template-columns: 1fr;
  }
}

.chart-card,
.table-card {
  background: #ffffff;
  border: 1px solid #e9e4dc;
  border-radius: 14px;
  padding: 20px 22px 16px;
  box-shadow: 0 4px 18px rgba(24, 35, 34, 0.04);
  display: flex;
  flex-direction: column;
  min-width: 0;
}

.chart-head,
.table-head {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 12px;
  margin-bottom: 12px;

  .chart-title {
    margin: 0;
    font-size: 1.02rem;
    font-weight: 700;
    color: #1f2421;
    line-height: 1.3;
  }

  .tbl-sub {
    font-size: 0.76rem;
    color: #8c8880;
  }

  .chart-controls {
    display: flex;
    align-items: center;
    gap: 6px;
    flex-shrink: 0;
  }
}

.card-pill-select {
  padding: 5px 10px;
  border: 1px solid #e4dfd6;
  border-radius: 8px;
  background: #faf9f7;
  color: #45433d;
  font-size: 0.78rem;
  font-weight: 500;
  cursor: pointer;
  outline: none;

  &:hover {
    border-color: var(--color-burgundy);
  }
}

.card-tag-pill {
  padding: 4px 10px;
  border-radius: 8px;
  background: #f7f5f1;
  border: 1px solid #eae4db;
  color: #6b6861;
  font-size: 0.75rem;
  font-weight: 500;
}

// Reference-style compact X / P export icon buttons inside chart header
.exp-badge {
  width: 30px;
  height: 30px;
  border-radius: 8px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  font-size: 0.85rem;
  transition: all 0.18s ease;

  &.excel {
    background: #eef8f1;
    border: 1px solid #cde8d5;
    color: #1f6d3b;

    &:hover {
      background: #1f6d3b;
      border-color: #1f6d3b;
      color: #ffffff;
      transform: translateY(-1px);
    }
  }

  &.ppt {
    background: #fef3ed;
    border: 1px solid #f7d1bf;
    color: #c2410c;

    &:hover {
      background: #c2410c;
      border-color: #c2410c;
      color: #ffffff;
      transform: translateY(-1px);
    }
  }
}

.view-all-link {
  font-size: 0.82rem;
  color: var(--color-burgundy);
  font-weight: 600;
  white-space: nowrap;

  &:hover {
    text-decoration: underline;
  }
}

.empty-tbl {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 32px 16px;
  color: #8c8880;
  font-size: 0.88rem;
}

.dash-table-viewport {
  height: 310px;
  overflow: auto;
  border-radius: 10px;

  &::-webkit-scrollbar {
    width: 6px;
    height: 6px;
  }

  &::-webkit-scrollbar-track {
    background: #f6f3ee;
  }

  &::-webkit-scrollbar-thumb {
    background: #cfc6b9;
    border-radius: 99px;
  }
}

.dash-pg-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-top: 10px;
  margin-top: 8px;
  border-top: 1px solid #efeae2;

  .dash-pg-info {
    font-size: 0.8rem;
    color: #78756e;

    strong {
      color: #1f2421;
    }
  }

  .dash-pg-btns {
    display: flex;
    align-items: center;
    gap: 6px;

    .dpg-btn {
      padding: 4px 10px;
      border-radius: 7px;
      border: 1px solid #e2dcd2;
      background: #ffffff;
      color: #45433d;
      font-size: 0.78rem;
      cursor: pointer;

      &:hover:not(:disabled) {
        border-color: var(--color-burgundy);
        color: var(--color-burgundy);
      }

      &:disabled {
        opacity: 0.45;
        cursor: not-allowed;
      }
    }

    .dpg-cur {
      font-size: 0.78rem;
      font-weight: 700;
      padding: 4px 9px;
      border-radius: 7px;
      background: #9b1d20;
      color: #ffffff;
    }
  }
}

.exec-table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  font-size: 0.85rem;

  thead {
    position: sticky;
    top: 0;
    z-index: 2;
  }

  th {
    text-align: left;
    padding: 11px 12px;
    background: #9b1d20;
    color: #ffffff;
    font-weight: 700;
    font-size: 0.72rem;
    text-transform: uppercase;
    letter-spacing: 0.5px;
    white-space: nowrap;
    border-top: 1px solid #84171a;
    border-bottom: 1px solid #84171a;
    border-right: 1px solid rgba(255, 255, 255, 0.24);

    &:first-child {
      border-left: 1px solid #84171a;
      border-top-left-radius: 9px;
    }

    &:last-child {
      border-right: 1px solid #84171a;
      border-top-right-radius: 9px;
    }
  }

  td {
    padding: 11px 12px;
    border-right: 1px solid #e6dfd4;
    border-bottom: 1px solid #e6dfd4;
    background-color: #ffffff;
    vertical-align: middle;

    &:first-child {
      border-left: 1px solid #e6dfd4;
    }
  }

  tbody tr {
    transition: background-color 0.15s ease;

    &:hover td {
      background-color: #faf7f2;
    }

    &:last-child td:first-child {
      border-bottom-left-radius: 9px;
    }

    &:last-child td:last-child {
      border-bottom-right-radius: 9px;
    }
  }

  .text-right {
    text-align: right;
  }

  .num-cell {
    font-variant-numeric: tabular-nums;
    white-space: nowrap;
  }

  .code-txt {
    color: #1f2421;
    font-weight: 700;
    font-size: 0.84rem;
    text-decoration: underline;
    text-underline-offset: 3px;
  }

  .cell-primary {
    font-weight: 600;
    color: #1f2421;
  }

  .cell-money {
    font-weight: 700;
    color: #c42b2b;
  }

  .cell-secondary {
    font-size: 0.75rem;
    color: #8c8880;
  }

  .cell-paid {
    font-size: 0.75rem;
    color: #1f6d3b;
    font-weight: 500;
  }
}

.st-pill {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 4px 10px;
  border-radius: 99px;
  font-size: 0.74rem;
  font-weight: 600;
  white-space: nowrap;

  .st-dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    background: currentColor;
  }

  &.st-pending { background: #fef5e7; color: #a35d0c; }
  &.st-confirmed { background: #eaf1fd; color: #2456a6; }
  &.st-in_progress { background: #f3edfc; color: #673ab7; }
  &.st-completed { background: #eaf7ee; color: #1d703b; }
  &.st-cancelled { background: #fdecec; color: #b42828; }
}
</style>
