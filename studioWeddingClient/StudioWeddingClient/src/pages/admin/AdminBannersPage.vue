<template>
  <div class="admin-cms-page">
    <AdminDataTableShell
      v-model:search="filters.search"
      search-placeholder="Tìm tiêu đề hoặc mô tả Banner..."
      :is-loading="isLoading"
      :is-empty="banners.length === 0"
      loading-text="Đang tải danh sách Banner..."
      empty-text="Chưa có Banner nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchBanners"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #header>
        <div class="cms-top-bar">
          <div>
            <h2 class="cms-heading font-serif">Banner &amp; Ảnh Hero Trang Chủ</h2>
            <p class="cms-sub">Quản lý các khối Banner hiển thị trên trang khách hàng và bộ ảnh desktop/mobile đi kèm.</p>
          </div>
          <button type="button" class="btn-primary-cms" @click="openBannerDialog(null)">
            <i class="fa-solid fa-plus"></i>
            <span>Tạo Banner Mới</span>
          </button>
        </div>
      </template>

      <template #filters>
        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="ACTIVE">Đang hiển thị</option>
          <option value="HIDDEN">Đang ẩn</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th style="width: 96px">Ảnh Mẫu</th>
            <th class="sortable" @click="toggleSort('title')">
              Tiêu Đề Banner <i class="fa-solid sort-ico" :class="sortIcon('title')"></i>
            </th>
            <th>Liên Kết (Link)</th>
            <th class="text-center">Số Ảnh</th>
            <th class="sortable text-center" @click="toggleSort('displayOrder')">
              Thứ Tự <i class="fa-solid sort-ico" :class="sortIcon('displayOrder')"></i>
            </th>
            <th class="text-center">Trạng Thái</th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="b in banners" :key="b.bannerId">
            <td>
              <div class="banner-thumb-cell">
                <img v-if="b.firstImageUrl" :src="b.firstImageUrl" :alt="b.title" class="row-thumb" />
                <span v-else class="thumb-empty"><i class="fa-regular fa-image"></i></span>
              </div>
            </td>
            <td>
              <div class="bold-txt">{{ b.title }}</div>
              <div class="sub-txt">{{ b.description || 'Không có mô tả' }}</div>
            </td>
            <td class="sub-txt">{{ b.linkUrl || '—' }}</td>
            <td class="text-center">
              <button type="button" class="photo-count-btn" @click="openBannerImages(b)">
                <i class="fa-regular fa-images"></i>
                <span>{{ b.imageCount }} ảnh</span>
              </button>
            </td>
            <td class="text-center num-col">{{ b.displayOrder }}</td>
            <td class="text-center">
              <span class="status-pill" :class="b.isActive ? 'active' : 'hidden'">
                {{ b.isActive ? 'Hiển thị' : 'Đang ẩn' }}
              </span>
            </td>
            <td class="text-center">
              <div class="act-group">
                <button type="button" class="btn-act primary" @click="openBannerImages(b)">
                  <i class="fa-solid fa-images"></i> Ảnh
                </button>
                <button type="button" class="btn-act" @click="openBannerDialog(b)">
                  <i class="fa-regular fa-pen-to-square"></i>
                </button>
                <button type="button" class="btn-act danger" @click="confirmDeleteBanner(b)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- CREATE / EDIT BANNER MODAL -->
    <q-dialog v-model="bannerDialogOpen" persistent>
      <q-card class="cms-modal-card">
        <div class="modal-head">
          <h3 class="modal-title font-serif">{{ editingBannerId ? 'Cập Nhật Banner' : 'Tạo Banner Mới' }}</h3>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="saveBanner" class="modal-form">
          <div class="field-box">
            <label class="field-lbl">Tiêu đề Banner <span class="req">*</span></label>
            <input v-model="bannerForm.title" type="text" required class="cms-input" placeholder="Ví dụ: Bộ Sưu Tập Mùa Cưới Sài Gòn 2026" />
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Đường dẫn khi bấm vào (Link URL)</label>
              <input v-model="bannerForm.linkUrl" type="text" class="cms-input" placeholder="/album hoặc /goi-cuoi" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Thứ tự hiển thị</label>
              <input v-model.number="bannerForm.displayOrder" type="number" class="cms-input" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Mô tả / Khẩu hiệu phụ</label>
            <textarea v-model="bannerForm.description" rows="2" class="cms-input" placeholder="Dòng chữ hiển thị dưới tiêu đề..."></textarea>
          </div>

          <label class="check-item">
            <input v-model="bannerForm.isActive" type="checkbox" />
            <span>Kích hoạt hiển thị Banner</span>
          </label>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="bannerDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSaving">
              {{ isSaving ? 'Đang lưu...' : 'Lưu Banner' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- BANNER IMAGES MANAGER MODAL -->
    <q-dialog v-model="imagesDialogOpen" persistent>
      <q-card class="cms-modal-card wide">
        <div class="modal-head">
          <div>
            <span class="kicker-sm">HÌNH ẢNH BANNER</span>
            <h3 class="modal-title font-serif">{{ activeBanner?.title }}</h3>
          </div>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <!-- Add New Banner Image Form -->
        <form @submit.prevent="addBannerImage" class="add-banner-img-box">
          <div class="field-box">
            <label class="field-lbl">Ảnh hiển thị chính (Desktop) <span class="req">*</span></label>
            <AdminImageUploader v-model="newImgForm.imageUrl" folder="banners" />
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Chú thích ảnh (Alt Text)</label>
              <input v-model="newImgForm.altText" type="text" class="cms-input" placeholder="Ảnh bìa Hỷ Sự Studio" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Thứ tự</label>
              <input v-model.number="newImgForm.displayOrder" type="number" class="cms-input" />
            </div>
          </div>

          <div class="add-btn-end">
            <button type="submit" class="btn-primary-cms" :disabled="isAddingImg || !newImgForm.imageUrl.trim()">
              <i class="fa-solid fa-plus"></i>
              <span>{{ isAddingImg ? 'Đang thêm...' : 'Thêm Ảnh Vào Banner' }}</span>
            </button>
          </div>
        </form>

        <div v-if="isImgsLoading" class="panel-state">Đang tải ảnh Banner...</div>
        <div v-else-if="bannerImages.length === 0" class="panel-state">Banner này chưa có ảnh nào.</div>
        <div v-else class="banner-imgs-grid">
          <div v-for="img in bannerImages" :key="img.imageBannerId" class="banner-img-item">
            <img :src="img.imageUrl" :alt="img.altText || 'Banner'" class="b-img" />
            <div class="b-img-foot">
              <span class="sub-txt">#{{ img.displayOrder }} · {{ img.altText || 'Ảnh Banner' }}</span>
              <button type="button" class="btn-act danger" @click="removeBannerImage(img)">
                <i class="fa-regular fa-trash-can"></i>
              </button>
            </div>
          </div>
        </div>
      </q-card>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import AdminImageUploader from '@/components/admin/AdminImageUploader.vue'
import adminCmsService from '@/services/adminCmsService'
import { exportSingleChartToExcel } from '@/utils/adminReportExport'
import type { AdminBannerRow, AdminImageBannerRow } from '@/types/admin'

const $q = useQuasar()

const isLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalItems = ref(0)
const totalPages = ref(1)
const sortBy = ref('displayOrder')
const sortDir = ref<'asc' | 'desc'>('asc')
const banners = ref<AdminBannerRow[]>([])

const filters = reactive({ search: '', status: 'ALL' })

const bannerDialogOpen = ref(false)
const editingBannerId = ref<number | null>(null)
const isSaving = ref(false)
const bannerForm = reactive({
  title: '',
  description: '',
  linkUrl: '',
  displayOrder: 0,
  isActive: true
})

const imagesDialogOpen = ref(false)
const activeBanner = ref<AdminBannerRow | null>(null)
const bannerImages = ref<AdminImageBannerRow[]>([])
const isImgsLoading = ref(false)
const isAddingImg = ref(false)
const newImgForm = reactive({
  imageUrl: '',
  altText: '',
  displayOrder: 0
})

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchBanners()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchBanners() {
  isLoading.value = true
  try {
    const res = await adminCmsService.getBanners({
      search: filters.search.trim() || undefined,
      status: filters.status,
      sortBy: sortBy.value,
      sortDir: sortDir.value,
      page: page.value,
      pageSize: pageSize.value
    })
    if (res.success) {
      banners.value = res.items
      totalItems.value = res.totalItems
      totalPages.value = res.totalPages || 1
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách Banner.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchBanners()
}

function changePage(next: number) {
  page.value = next
  void fetchBanners()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchBanners()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_Banner_TrangChu',
    'Banners',
    banners.value.map((b) => ({
      'Tiêu đề': b.title,
      'Mô tả': b.description || '',
      'Link': b.linkUrl || '',
      'Số ảnh': b.imageCount,
      'Thứ tự': b.displayOrder,
      'Trạng thái': b.isActive ? 'Hiển thị' : 'Ẩn'
    }))
  )
}

function openBannerDialog(row: AdminBannerRow | null) {
  if (row) {
    editingBannerId.value = row.bannerId
    bannerForm.title = row.title
    bannerForm.description = row.description || ''
    bannerForm.linkUrl = row.linkUrl || ''
    bannerForm.displayOrder = row.displayOrder
    bannerForm.isActive = row.isActive
  } else {
    editingBannerId.value = null
    bannerForm.title = ''
    bannerForm.description = ''
    bannerForm.linkUrl = ''
    bannerForm.displayOrder = 0
    bannerForm.isActive = true
  }
  bannerDialogOpen.value = true
}

async function saveBanner() {
  isSaving.value = true
  try {
    const payload = {
      title: bannerForm.title.trim(),
      description: bannerForm.description.trim() || undefined,
      linkUrl: bannerForm.linkUrl.trim() || undefined,
      displayOrder: bannerForm.displayOrder,
      isActive: bannerForm.isActive
    }
    const res = editingBannerId.value
      ? await adminCmsService.updateBanner(editingBannerId.value, payload)
      : await adminCmsService.createBanner(payload)

    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      bannerDialogOpen.value = false
      await fetchBanners()
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể lưu Banner.', position: 'top' })
  } finally {
    isSaving.value = false
  }
}

function confirmDeleteBanner(row: AdminBannerRow) {
  $q.dialog({
    title: 'Xóa Banner',
    message: `Xóa Banner "${row.title}" và toàn bộ ảnh đi kèm?`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative' },
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminCmsService.deleteBanner(row.bannerId)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          await fetchBanners()
        }
      } catch {
        $q.notify({ type: 'negative', message: 'Không thể xóa Banner.', position: 'top' })
      }
    })()
  })
}

async function openBannerImages(b: AdminBannerRow) {
  activeBanner.value = b
  imagesDialogOpen.value = true
  newImgForm.imageUrl = ''
  newImgForm.altText = ''
  newImgForm.displayOrder = 0
  await loadBannerImages(b.bannerId)
}

async function loadBannerImages(bannerId: number) {
  isImgsLoading.value = true
  try {
    const res = await adminCmsService.getBannerImages(bannerId)
    if (res.success) {
      bannerImages.value = res.items
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải ảnh Banner.', position: 'top' })
  } finally {
    isImgsLoading.value = false
  }
}

async function addBannerImage() {
  if (!activeBanner.value || !newImgForm.imageUrl.trim()) return
  isAddingImg.value = true
  try {
    const res = await adminCmsService.addBannerImage(activeBanner.value.bannerId, {
      imageUrl: newImgForm.imageUrl.trim(),
      altText: newImgForm.altText.trim() || undefined,
      displayOrder: newImgForm.displayOrder,
      isActive: true
    })
    if (res.success) {
      newImgForm.imageUrl = ''
      newImgForm.altText = ''
      newImgForm.displayOrder = 0
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      await Promise.all([loadBannerImages(activeBanner.value.bannerId), fetchBanners()])
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể thêm ảnh Banner.', position: 'top' })
  } finally {
    isAddingImg.value = false
  }
}

async function removeBannerImage(img: AdminImageBannerRow) {
  if (!activeBanner.value) return
  try {
    const res = await adminCmsService.deleteBannerImage(img.imageBannerId)
    if (res.success) {
      $q.notify({ type: 'info', message: res.message, position: 'top', timeout: 1800 })
      await Promise.all([loadBannerImages(activeBanner.value.bannerId), fetchBanners()])
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể xóa ảnh Banner.', position: 'top' })
  }
}

onMounted(() => {
  void fetchBanners()
})
</script>

<style scoped lang="scss">
.admin-cms-page {
  width: 100%;
  background: #ffffff;
}

.cms-top-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  flex-wrap: wrap;
  margin-bottom: 0;

  .cms-heading {
    margin: 0;
    font-size: 1.55rem;
    font-weight: 600;
    color: #1c1b18;
  }

  .cms-sub {
    margin: 2px 0 0;
    font-size: 0.82rem;
    color: #6b7280;
  }
}

.btn-primary-cms {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 8px 16px;
  background: #9b1d20;
  color: #ffffff;
  border: 1px solid #9b1d20;
  border-radius: 6px;
  font-size: 0.83rem;
  font-weight: 600;
  cursor: pointer;

  &:hover:not(:disabled) {
    background: #7a1417;
  }

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
}

.banner-thumb-cell {
  width: 82px;
  height: 46px;
  border-radius: 5px;
  overflow: hidden;
  border: 1px solid #e5e7eb;
  background: #f9fafb;
  display: flex;
  align-items: center;
  justify-content: center;

  .row-thumb {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }

  .thumb-empty {
    color: #9ca3af;
  }
}

.bold-txt {
  font-weight: 600;
  color: #1c1b18;
}

.sub-txt {
  font-size: 0.78rem;
  color: #6b7280;
}

.photo-count-btn {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 4px 10px;
  border: 1px solid #e5d5d6;
  background: #fdf6f6;
  color: #9b1d20;
  border-radius: 99px;
  font-size: 0.76rem;
  font-weight: 600;
  cursor: pointer;

  &:hover {
    background: #9b1d20;
    color: #ffffff;
  }
}

.status-pill {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 99px;
  font-size: 0.74rem;
  font-weight: 600;

  &.active {
    background: #eaf4ee;
    color: #1d4b46;
  }

  &.hidden {
    background: #f3f4f6;
    color: #6b7280;
  }
}

.act-group {
  display: inline-flex;
  gap: 6px;
}

.btn-act {
  padding: 5px 10px;
  border: 1px solid #d1d5db;
  background: #ffffff;
  color: #374151;
  border-radius: 5px;
  font-size: 0.76rem;
  cursor: pointer;
  display: inline-flex;
  align-items: center;
  gap: 5px;

  &:hover {
    border-color: #9b1d20;
    color: #9b1d20;
  }

  &.primary {
    border-color: #9b1d20;
    color: #9b1d20;
    font-weight: 600;

    &:hover {
      background: #9b1d20;
      color: #ffffff;
    }
  }

  &.danger:hover {
    background: #fdf3f3;
    border-color: #dc2626;
    color: #dc2626;
  }
}

.cms-modal-card {
  width: 620px;
  max-width: 95vw;
  background: #ffffff;
  border-radius: 10px;
  padding: 22px 24px;

  &.wide {
    width: 780px;
  }

  .modal-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding-bottom: 14px;
    margin-bottom: 18px;
    border-bottom: 1px solid #eef0f4;

    .kicker-sm {
      display: block;
      font-size: 0.68rem;
      letter-spacing: 0.14em;
      color: #9b1d20;
      font-weight: 600;
    }

    .modal-title {
      margin: 0;
      font-size: 1.45rem;
      font-weight: 600;
    }
  }
}

.modal-form {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.form-row-2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 14px;

  @media (max-width: 560px) {
    grid-template-columns: 1fr;
  }
}

.field-box {
  display: flex;
  flex-direction: column;
  gap: 6px;

  .field-lbl {
    font-size: 0.8rem;
    font-weight: 600;
    color: #374151;

    .req {
      color: #9b1d20;
    }
  }
}

.cms-input {
  width: 100%;
  padding: 9px 12px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 0.86rem;
  background: #ffffff;

  &:focus {
    outline: none;
    border-color: #9b1d20;
  }
}

.check-item {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  font-size: 0.84rem;
  color: #374151;
  cursor: pointer;

  input {
    accent-color: #9b1d20;
  }
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  padding-top: 12px;
  border-top: 1px solid #eef0f4;

  .btn-cancel {
    padding: 8px 16px;
    border: 1px solid #d1d5db;
    background: #ffffff;
    border-radius: 6px;
    color: #4b5563;
    font-size: 0.83rem;
    cursor: pointer;
  }
}

.add-banner-img-box {
  display: flex;
  flex-direction: column;
  gap: 12px;
  padding: 14px;
  background: #fafafa;
  border: 1px solid #e6e8ec;
  border-radius: 8px;
  margin-bottom: 18px;

  .add-btn-end {
    display: flex;
    justify-content: flex-end;
  }
}

.banner-imgs-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(220px, 1fr));
  gap: 14px;
  max-height: 42vh;
  overflow-y: auto;
}

.banner-img-item {
  border: 1px solid #e6e8ec;
  border-radius: 8px;
  overflow: hidden;
  background: #ffffff;

  .b-img {
    width: 100%;
    aspect-ratio: 16 / 9;
    object-fit: cover;
    display: block;
  }

  .b-img-foot {
    padding: 8px 10px;
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 8px;
  }
}

.panel-state {
  padding: 32px;
  text-align: center;
  color: #6b7280;
}
</style>
