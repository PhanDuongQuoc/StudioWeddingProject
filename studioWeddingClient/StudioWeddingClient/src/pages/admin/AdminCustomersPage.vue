<template>
  <div class="admin-table-page">
    <AdminDataTableShell
      v-model:search="search"
      search-placeholder="Tìm theo tên khách hàng, SĐT, email..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh bạ khách hàng..."
      empty-text="Không tìm thấy khách hàng nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchCustomers"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <table class="vp-table">
        <thead>
          <tr>
            <th class="sortable" @click="toggleSort('fullName')">
              Khách Hàng <i class="fa-solid sort-ico" :class="sortIcon('fullName')"></i>
            </th>
            <th class="sortable" @click="toggleSort('phone')">
              Số Điện Thoại <i class="fa-solid sort-ico" :class="sortIcon('phone')"></i>
            </th>
            <th>Email</th>
            <th>Địa Chỉ & Ghi Chú</th>
            <th>Tài Khoản Web</th>
            <th class="sortable text-center" @click="toggleSort('totalBookings')">
              Số Đơn <i class="fa-solid sort-ico" :class="sortIcon('totalBookings')"></i>
            </th>
            <th class="sortable text-right" @click="toggleSort('totalSpent')">
              Tổng Chi Tiêu <i class="fa-solid sort-ico" :class="sortIcon('totalSpent')"></i>
            </th>
            <th class="sortable" @click="toggleSort('createdAt')">
              Ngày Tạo <i class="fa-solid sort-ico" :class="sortIcon('createdAt')"></i>
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="c in items" :key="c.customerId">
            <td><strong class="bold-txt">{{ c.fullName }}</strong></td>
            <td class="num-col">{{ c.phone }}</td>
            <td>{{ c.email || '—' }}</td>
            <td>
              <div>{{ c.address || '—' }}</div>
              <div v-if="c.note" class="sub-txt">{{ c.note }}</div>
            </td>
            <td>
              <span class="acc-pill" :class="c.userId ? 'linked' : 'guest'">
                {{ c.userId ? 'Đã liên kết User' : 'Khách vãng lai' }}
              </span>
            </td>
            <td class="text-center num-col"><strong>{{ c.totalBookings }}</strong></td>
            <td class="text-right num-col">
              <strong class="money-red">{{ formatCurrency(c.totalSpent) }}</strong>
            </td>
            <td class="num-col">{{ formatDate(c.createdAt) }}</td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import adminService from '@/services/adminService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminCustomerRow } from '@/types/admin'

const $q = useQuasar()
const isLoading = ref(false)
const search = ref('')
const page = ref(1)
const pageSize = ref(10)
const totalPages = ref(1)
const totalItems = ref(0)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminCustomerRow[]>([])

const formatCurrency = (val: number) =>
  new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(val || 0)

const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric' })

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchCustomers()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchCustomers() {
  isLoading.value = true
  try {
    const res = await adminService.getCustomers({
      search: search.value.trim() || undefined,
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
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách khách hàng.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchCustomers()
}

function changePage(next: number) {
  page.value = next
  void fetchCustomers()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchCustomers()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_DanhBa_KhachHang',
    'Khach_Hang',
    items.value.map((c) => ({
      'Họ tên': c.fullName,
      'SĐT': c.phone,
      'Email': c.email || '',
      'Địa chỉ': c.address || '',
      'Số đơn': c.totalBookings,
      'Tổng chi tiêu (VNĐ)': c.totalSpent,
      'Ngày tạo': formatDate(c.createdAt)
    }))
  )
}

onMounted(() => {
  void fetchCustomers()
})
</script>

<style scoped lang="scss">
.bold-txt { font-weight: 600; color: #1f2421; }
.sub-txt { font-size: 0.76rem; color: #8c8880; }
.money-red { color: #c42b2b; font-weight: 700; }

.acc-pill {
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.74rem;
  font-weight: 600;

  &.linked { background: #eaf7ee; color: #1d703b; }
  &.guest { background: #f3f1ed; color: #6c6860; }
}
</style>
