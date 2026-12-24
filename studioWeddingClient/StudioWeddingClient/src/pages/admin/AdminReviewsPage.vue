<template>
  <div class="admin-table-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm khách hàng, mã đơn, tiêu đề hoặc nhận xét..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh sách đánh giá..."
      empty-text="Chưa có đánh giá nào khớp bộ lọc."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchReviews"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.approval" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái duyệt</option>
          <option value="PENDING">Đang chờ duyệt</option>
          <option value="APPROVED">Đã duyệt công khai</option>
        </select>

        <select v-model="filters.rating" class="pill-filter" @change="applyFilters">
          <option :value="null">Tất cả số sao</option>
          <option v-for="s in [5, 4, 3, 2, 1]" :key="s" :value="s">{{ s }} sao</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th class="sortable" @click="toggleSort('bookingCode')">
              Mã Đơn <i class="fa-solid sort-ico" :class="sortIcon('bookingCode')"></i>
            </th>
            <th class="sortable" @click="toggleSort('customerName')">
              Khách Hàng <i class="fa-solid sort-ico" :class="sortIcon('customerName')"></i>
            </th>
            <th class="sortable" @click="toggleSort('rating')">
              Đánh Giá <i class="fa-solid sort-ico" :class="sortIcon('rating')"></i>
            </th>
            <th>Nội Dung Nhận Xét</th>
            <th class="sortable" @click="toggleSort('createdAt')">
              Ngày Gửi <i class="fa-solid sort-ico" :class="sortIcon('createdAt')"></i>
            </th>
            <th class="sortable" @click="toggleSort('isApproved')">
              Trạng Thái <i class="fa-solid sort-ico" :class="sortIcon('isApproved')"></i>
            </th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="r in items" :key="r.reviewId">
            <td><strong class="code-txt">{{ r.bookingCode }}</strong></td>
            <td>
              <div class="bold-txt">{{ r.customerName }}</div>
              <div class="sub-txt">{{ r.customerPhone }}</div>
            </td>
            <td class="num-col">
              <span class="stars-box">
                <i v-for="s in 5" :key="s" class="fa-solid fa-star" :class="{ filled: s <= r.rating }"></i>
              </span>
              <div class="sub-txt">{{ r.rating }} / 5 sao</div>
            </td>
            <td>
              <div v-if="r.title" class="bold-txt">“{{ r.title }}”</div>
              <div class="comment-txt">{{ r.comment }}</div>
              <div v-if="r.bookedItems.length" class="sub-txt">Dịch vụ: {{ r.bookedItems.join(', ') }}</div>
            </td>
            <td class="num-col">{{ formatDateTime(r.createdAt) }}</td>
            <td>
              <span class="ap-pill" :class="r.isApproved ? 'approved' : 'pending'">
                {{ r.isApproved ? 'Đã duyệt' : 'Chờ duyệt' }}
              </span>
            </td>
            <td class="text-center">
              <div class="act-group">
                <button
                  v-if="!r.isApproved"
                  type="button"
                  class="btn-approve"
                  @click="toggleApproval(r.reviewId, true)"
                >
                  ✓ Duyệt
                </button>
                <button
                  v-else
                  type="button"
                  class="btn-hide"
                  @click="toggleApproval(r.reviewId, false)"
                >
                  Ẩn
                </button>
                <button type="button" class="btn-del" title="Xóa đánh giá" @click="confirmDelete(r.reviewId)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import adminService from '@/services/adminService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminReviewRow } from '@/types/admin'

const emit = defineEmits<{ (e: 'refresh-badges'): void }>()
const $q = useQuasar()

const isLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalPages = ref(1)
const totalItems = ref(0)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminReviewRow[]>([])

const filters = reactive<{ search: string; approval: string; rating: number | null }>({
  search: '',
  approval: 'ALL',
  rating: null
})

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchReviews()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchReviews() {
  isLoading.value = true
  try {
    const res = await adminService.getReviews({
      search: filters.search.trim() || undefined,
      approval: filters.approval,
      rating: filters.rating,
      sortBy: sortBy.value,
      sortDir: sortDir.value,
      page: page.value,
      pageSize: pageSize.value
    })
    if (res.success) {
      items.value = res.items
      totalPages.value = res.totalPages || 1
      totalItems.value = res.totalItems
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách đánh giá.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchReviews()
}

function changePage(next: number) {
  page.value = next
  void fetchReviews()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchReviews()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_DanhGia_KhachHang',
    'Danh_Gia',
    items.value.map((r) => ({
      'Mã đơn': r.bookingCode,
      'Khách hàng': r.customerName,
      'SĐT': r.customerPhone,
      'Số sao': r.rating,
      'Tiêu đề': r.title || '',
      'Nội dung': r.comment || '',
      'Trạng thái': r.isApproved ? 'Đã duyệt' : 'Chờ duyệt',
      'Ngày gửi': formatDateTime(r.createdAt)
    }))
  )
}

async function toggleApproval(reviewId: number, isApproved: boolean) {
  try {
    const res = await adminService.setReviewApproval(reviewId, isApproved)
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      emit('refresh-badges')
      void fetchReviews()
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Thao tác thất bại.', position: 'top' })
  }
}

function confirmDelete(reviewId: number) {
  $q.dialog({
    title: 'Xác nhận xóa đánh giá',
    message: 'Bạn có chắc muốn xóa vĩnh viễn đánh giá này?',
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative' }
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminService.deleteReview(reviewId)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          emit('refresh-badges')
          void fetchReviews()
        }
      } catch {
        $q.notify({ type: 'negative', message: 'Không thể xóa đánh giá.', position: 'top' })
      }
    })()
  })
}

onMounted(() => {
  void fetchReviews()
})
</script>

<style scoped lang="scss">
.pill-filter {
  height: 38px;
  padding: 0 12px;
  border: 1px solid #dfd9cf;
  border-radius: 10px;
  background: #ffffff;
  color: #242421;
  font-size: 0.85rem;
  outline: none;
  cursor: pointer;

  &:focus { border-color: var(--color-burgundy); }
}

.code-txt { color: #1f2421; text-decoration: underline; text-underline-offset: 3px; }
.bold-txt { font-weight: 600; color: #1f2421; }
.sub-txt { font-size: 0.76rem; color: #8c8880; }
.comment-txt { color: #45433d; max-width: 380px; line-height: 1.45; margin: 2px 0; }
.stars-box { color: #d8d1c5; font-size: 0.82rem; .filled { color: #d49428; } }

.ap-pill {
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.76rem;
  font-weight: 600;

  &.pending { background: #fef5e7; color: #a35d0c; }
  &.approved { background: #eaf7ee; color: #1d703b; }
}

.act-group { display: inline-flex; gap: 6px; justify-content: center; }
.btn-approve { padding: 4px 10px; border: 1px solid #1f6d3b; background: #ebf5ee; color: #1f6d3b; border-radius: 7px; font-size: 0.78rem; font-weight: 600; cursor: pointer; }
.btn-hide { padding: 4px 10px; border: 1px solid #a35d0c; background: #fef5e7; color: #a35d0c; border-radius: 7px; font-size: 0.78rem; cursor: pointer; }
.btn-del { padding: 4px 8px; border: 1px solid #e2b9b9; background: #fff; color: #b42828; border-radius: 7px; font-size: 0.78rem; cursor: pointer; }
</style>
