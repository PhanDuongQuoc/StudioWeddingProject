<template>
  <div class="admin-table-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm tên, SĐT, email hoặc nội dung cần tư vấn..."
      :is-loading="isLoading"
      :is-empty="items.length === 0"
      loading-text="Đang tải danh sách yêu cầu tư vấn..."
      empty-text="Chưa có yêu cầu tư vấn nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchContacts"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="NEW">Mới tiếp nhận</option>
          <option value="CONTACTED">Đã liên hệ</option>
          <option value="IN_PROGRESS">Đang tư vấn</option>
          <option value="RESOLVED">Đã giải quyết</option>
          <option value="CLOSED">Đã đóng</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th class="sortable" @click="toggleSort('name')">
              Khách Hàng <i class="fa-solid sort-ico" :class="sortIcon('name')"></i>
            </th>
            <th>Liên Hệ</th>
            <th>Chủ Đề & Nội Dung</th>
            <th class="sortable" @click="toggleSort('createdAt')">
              Ngày Gửi <i class="fa-solid sort-ico" :class="sortIcon('createdAt')"></i>
            </th>
            <th class="sortable" @click="toggleSort('handledAt')">
              Phụ Trách <i class="fa-solid sort-ico" :class="sortIcon('handledAt')"></i>
            </th>
            <th class="sortable" @click="toggleSort('status')">
              Trạng Thái <i class="fa-solid sort-ico" :class="sortIcon('status')"></i>
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="c in items" :key="c.contactRequestId">
            <td><strong class="bold-txt">{{ c.name }}</strong></td>
            <td>
              <div class="num-col">{{ c.phone || '—' }}</div>
              <div class="sub-txt">{{ c.email || '—' }}</div>
            </td>
            <td>
              <div v-if="c.subject" class="bold-txt">{{ c.subject }}</div>
              <div class="msg-txt">{{ c.message }}</div>
            </td>
            <td class="num-col">{{ formatDateTime(c.createdAt) }}</td>
            <td>
              <div v-if="c.handledByName" class="bold-txt">{{ c.handledByName }}</div>
              <div v-else class="sub-txt">Chưa có</div>
              <div v-if="c.handledAt" class="sub-txt">{{ formatDateTime(c.handledAt) }}</div>
            </td>
            <td>
              <select
                :value="c.status"
                class="status-select"
                :class="`cs-${c.status.toLowerCase()}`"
                @change="onStatusChange(c.contactRequestId, ($event.target as HTMLSelectElement).value)"
              >
                <option value="NEW">Mới tiếp nhận</option>
                <option value="CONTACTED">Đã liên hệ</option>
                <option value="IN_PROGRESS">Đang tư vấn</option>
                <option value="RESOLVED">Đã giải quyết</option>
                <option value="CLOSED">Đã đóng</option>
              </select>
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
import type { AdminContactRow } from '@/types/admin'

const emit = defineEmits<{ (e: 'refresh-badges'): void }>()
const $q = useQuasar()

const isLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalPages = ref(1)
const totalItems = ref(0)
const sortBy = ref('createdAt')
const sortDir = ref<'asc' | 'desc'>('desc')
const items = ref<AdminContactRow[]>([])

const filters = reactive({
  search: '',
  status: 'ALL'
})

const formatDateTime = (iso: string) =>
  new Date(iso).toLocaleString('vi-VN', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchContacts()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchContacts() {
  isLoading.value = true
  try {
    const res = await adminService.getContactRequests({
      search: filters.search.trim() || undefined,
      status: filters.status,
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
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách tư vấn.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchContacts()
}

function changePage(next: number) {
  page.value = next
  void fetchContacts()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchContacts()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_YeuCau_TuVan',
    'Yeu_Cau_Tu_Van',
    items.value.map((c) => ({
      'Khách hàng': c.name,
      'SĐT': c.phone || '',
      'Email': c.email || '',
      'Chủ đề': c.subject || '',
      'Nội dung': c.message,
      'Trạng thái': c.status,
      'Người phụ trách': c.handledByName || '',
      'Ngày gửi': formatDateTime(c.createdAt)
    }))
  )
}

async function onStatusChange(id: number, status: string) {
  try {
    const res = await adminService.updateContactStatus(id, status)
    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      emit('refresh-badges')
      void fetchContacts()
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Cập nhật trạng thái thất bại.', position: 'top' })
  }
}

onMounted(() => {
  void fetchContacts()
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

.bold-txt { font-weight: 600; color: #1f2421; }
.sub-txt { font-size: 0.76rem; color: #8c8880; }
.msg-txt { margin: 2px 0 0; color: #45433d; font-size: 0.84rem; max-width: 400px; white-space: pre-line; }

.status-select {
  padding: 5px 10px;
  border-radius: 99px;
  border: 1px solid transparent;
  font-size: 0.78rem;
  font-weight: 600;
  cursor: pointer;

  &.cs-new { background: #fdecec; color: #b42828; }
  &.cs-contacted { background: #eaf1fd; color: #2456a6; }
  &.cs-in_progress { background: #fef5e7; color: #a35d0c; }
  &.cs-resolved { background: #eaf7ee; color: #1d703b; }
  &.cs-closed { background: #eef1f5; color: #475569; }
}
</style>
