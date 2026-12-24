<template>
  <div class="admin-cms-page">
    <!-- Sub-Navigation Tabs -->
    <div class="cms-tabs-bar">
      <div class="cms-tabs">
        <button
          type="button"
          class="cms-tab-btn"
          :class="{ active: activeTab === 'albums' }"
          @click="activeTab = 'albums'"
        >
          <i class="fa-regular fa-images"></i>
          <span>Album Ảnh Cưới ({{ totalItems }})</span>
        </button>
        <button
          type="button"
          class="cms-tab-btn"
          :class="{ active: activeTab === 'categories' }"
          @click="activeTab = 'categories'"
        >
          <i class="fa-regular fa-folder-open"></i>
          <span>Danh Mục Album ({{ categories.length }})</span>
        </button>
      </div>

      <button
        v-if="activeTab === 'albums'"
        type="button"
        class="btn-primary-cms"
        @click="openAlbumDialog(null)"
      >
        <i class="fa-solid fa-plus"></i>
        <span>Tạo Album Mới</span>
      </button>

      <button
        v-else
        type="button"
        class="btn-primary-cms"
        @click="openCategoryDialog(null)"
      >
        <i class="fa-solid fa-plus"></i>
        <span>Thêm Danh Mục</span>
      </button>
    </div>

    <!-- TAB 1: ALBUMS TABLE -->
    <AdminDataTableShell
      v-if="activeTab === 'albums'"
      :framed="false"
      v-model:search="filters.search"
      search-placeholder="Tìm tiêu đề Album, slug hoặc danh mục..."
      :is-loading="isLoading"
      :is-empty="albums.length === 0"
      loading-text="Đang tải danh sách Album..."
      empty-text="Chưa có Album ảnh cưới nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchAlbums"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.categoryId" class="pill-filter" @change="applyFilters">
          <option :value="null">Tất cả danh mục</option>
          <option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
            {{ c.name }} ({{ c.albumCount }})
          </option>
        </select>

        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="ACTIVE">Đang hiển thị</option>
          <option value="HIDDEN">Đang ẩn</option>
          <option value="FEATURED">Nổi bật trang chủ</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th style="width: 78px">Ảnh Bìa</th>
            <th class="sortable" @click="toggleSort('title')">
              Tiêu Đề Album <i class="fa-solid sort-ico" :class="sortIcon('title')"></i>
            </th>
            <th class="sortable" @click="toggleSort('categoryName')">
              Danh Mục <i class="fa-solid sort-ico" :class="sortIcon('categoryName')"></i>
            </th>
            <th class="sortable text-center" @click="toggleSort('photoCount')">
              Số Ảnh <i class="fa-solid sort-ico" :class="sortIcon('photoCount')"></i>
            </th>
            <th class="text-center">Nổi Bật</th>
            <th class="text-center">Trạng Thái</th>
            <th class="sortable text-center" @click="toggleSort('displayOrder')">
              Thứ Tự <i class="fa-solid sort-ico" :class="sortIcon('displayOrder')"></i>
            </th>
            <th class="text-center">Thao Tác</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="a in albums" :key="a.albumId">
            <td>
              <div class="thumb-cell">
                <img v-if="a.coverImageUrl" :src="a.coverImageUrl" :alt="a.title" class="row-thumb" />
                <span v-else class="thumb-empty"><i class="fa-regular fa-image"></i></span>
              </div>
            </td>
            <td>
              <div class="bold-txt">{{ a.title }}</div>
              <div class="sub-txt">/{{ a.slug }}</div>
            </td>
            <td>
              <span class="cat-badge">{{ a.categoryName }}</span>
            </td>
            <td class="text-center">
              <button type="button" class="photo-count-btn" @click="openPhotosModal(a)">
                <i class="fa-regular fa-images"></i>
                <span>{{ a.photoCount }} ảnh</span>
              </button>
            </td>
            <td class="text-center">
              <span v-if="a.isFeatured" class="status-pill featured">Nổi bật</span>
              <span v-else class="sub-txt">—</span>
            </td>
            <td class="text-center">
              <span class="status-pill" :class="a.isActive ? 'active' : 'hidden'">
                {{ a.isActive ? 'Hiển thị' : 'Đang ẩn' }}
              </span>
            </td>
            <td class="text-center num-col">{{ a.displayOrder }}</td>
            <td class="text-center">
              <div class="act-group">
                <button type="button" class="btn-act primary" title="Quản lý hình ảnh" @click="openPhotosModal(a)">
                  <i class="fa-solid fa-images"></i> Ảnh
                </button>
                <button type="button" class="btn-act" title="Chỉnh sửa Album" @click="openAlbumDialog(a)">
                  <i class="fa-regular fa-pen-to-square"></i>
                </button>
                <button type="button" class="btn-act danger" title="Xóa Album" @click="confirmDeleteAlbum(a)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- TAB 2: CATEGORIES TABLE -->
    <div v-else class="categories-panel">
      <div v-if="isCatLoading" class="panel-state">Đang tải danh mục Album...</div>
      <div v-else-if="categories.length === 0" class="panel-state">Chưa có danh mục nào. Hãy bấm “Thêm Danh Mục”.</div>
      <div v-else class="cat-table-wrap">
        <table class="vp-table">
          <thead>
            <tr>
              <th>Tên Danh Mục</th>
              <th>Slug</th>
              <th>Mô Tả</th>
              <th class="text-center">Số Album</th>
              <th class="text-center">Thứ Tự</th>
              <th class="text-center">Trạng Thái</th>
              <th class="text-center">Thao Tác</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="c in categories" :key="c.categoryId">
              <td><strong class="bold-txt">{{ c.name }}</strong></td>
              <td class="sub-txt">/{{ c.slug }}</td>
              <td class="desc-cell">{{ c.description || '—' }}</td>
              <td class="text-center num-col"><strong>{{ c.albumCount }}</strong></td>
              <td class="text-center num-col">{{ c.displayOrder }}</td>
              <td class="text-center">
                <span class="status-pill" :class="c.isActive ? 'active' : 'hidden'">
                  {{ c.isActive ? 'Hiển thị' : 'Đang ẩn' }}
                </span>
              </td>
              <td class="text-center">
                <div class="act-group">
                  <button type="button" class="btn-act" title="Chỉnh sửa" @click="openCategoryDialog(c)">
                    <i class="fa-regular fa-pen-to-square"></i>
                  </button>
                  <button type="button" class="btn-act danger" title="Xóa" @click="confirmDeleteCategory(c)">
                    <i class="fa-regular fa-trash-can"></i>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- MODAL 1: CREATE / EDIT ALBUM -->
    <q-dialog v-model="albumDialogOpen" persistent>
      <q-card class="cms-modal-card">
        <div class="modal-head">
          <h3 class="modal-title font-serif">{{ editingAlbumId ? 'Chỉnh Sửa Album Ảnh' : 'Tạo Album Ảnh Cưới Mới' }}</h3>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="saveAlbum" class="modal-form">
          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Tiêu đề Album <span class="req">*</span></label>
              <input v-model="albumForm.title" type="text" required class="cms-input" placeholder="Ví dụ: Chuyện Tình Sài Gòn 1995" />
            </div>

            <div class="field-box">
              <label class="field-lbl">Danh mục <span class="req">*</span></label>
              <select v-model="albumForm.categoryId" required class="cms-input">
                <option :value="0" disabled>-- Chọn danh mục --</option>
                <option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
                  {{ c.name }}
                </option>
              </select>
            </div>
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Đường dẫn (Slug — để trống sẽ tự tạo)</label>
              <input v-model="albumForm.slug" type="text" class="cms-input" placeholder="chuyen-tinh-sai-gon-1995" />
            </div>

            <div class="field-box">
              <label class="field-lbl">Thứ tự hiển thị</label>
              <input v-model.number="albumForm.displayOrder" type="number" class="cms-input" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Ảnh bìa Album</label>
            <AdminImageUploader v-model="albumForm.coverImageUrl" folder="albums" />
          </div>

          <div class="field-box">
            <label class="field-lbl">Mô tả câu chuyện bộ ảnh</label>
            <textarea
              v-model="albumForm.description"
              rows="3"
              class="cms-input"
              placeholder="Ghi chú ngắn về bối cảnh, ánh sáng, cảm hứng của bộ ảnh cưới..."
            ></textarea>
          </div>

          <div class="toggle-row">
            <label class="check-item">
              <input v-model="albumForm.isActive" type="checkbox" />
              <span>Hiển thị công khai trên website</span>
            </label>
            <label class="check-item">
              <input v-model="albumForm.isFeatured" type="checkbox" />
              <span>Đưa lên mục Album Nổi Bật trang chủ</span>
            </label>
          </div>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="albumDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSavingAlbum">
              {{ isSavingAlbum ? 'Đang lưu...' : editingAlbumId ? 'Lưu Thay Đổi' : 'Tạo Album' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- MODAL 2: CREATE / EDIT CATEGORY -->
    <q-dialog v-model="catDialogOpen" persistent>
      <q-card class="cms-modal-card narrow">
        <div class="modal-head">
          <h3 class="modal-title font-serif">{{ editingCatId ? 'Cập Nhật Danh Mục' : 'Thêm Danh Mục Album' }}</h3>
          <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
        </div>

        <form @submit.prevent="saveCategory" class="modal-form">
          <div class="field-box">
            <label class="field-lbl">Tên danh mục <span class="req">*</span></label>
            <input v-model="catForm.name" type="text" required class="cms-input" placeholder="Ví dụ: Cưới Sài Gòn 90s" />
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Slug (tự tạo nếu để trống)</label>
              <input v-model="catForm.slug" type="text" class="cms-input" placeholder="cuoi-sai-gon-90s" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Thứ tự hiển thị</label>
              <input v-model.number="catForm.displayOrder" type="number" class="cms-input" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Mô tả</label>
            <textarea v-model="catForm.description" rows="2" class="cms-input" placeholder="Mô tả ngắn cho danh mục..."></textarea>
          </div>

          <label class="check-item">
            <input v-model="catForm.isActive" type="checkbox" />
            <span>Hiển thị trên website</span>
          </label>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="catDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSavingCat">
              {{ isSavingCat ? 'Đang lưu...' : 'Lưu Danh Mục' }}
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- MODAL 3: ALBUM PHOTOS MANAGER (MULTI-UPLOAD + GALLERY) -->
    <q-dialog v-model="photosDialogOpen" maximized>
      <q-card class="photos-manager-card">
        <div class="photos-topbar">
          <div>
            <span class="photos-kicker">QUẢN LÝ HÌNH ẢNH TRONG ALBUM</span>
            <h3 class="photos-title font-serif">{{ activeAlbum?.title }} ({{ albumPhotos.length }} ảnh)</h3>
          </div>
          <div class="photos-top-actions">
            <button
              type="button"
              class="btn-primary-cms"
              :disabled="isUploadingPhotos"
              @click="triggerMultiPhotoPicker"
            >
              <i class="fa-solid" :class="isUploadingPhotos ? 'fa-spinner fa-spin' : 'fa-cloud-arrow-up'"></i>
              <span>{{ isUploadingPhotos ? 'Đang tải nhiều ảnh...' : 'Tải Nhiều Ảnh Từ Máy' }}</span>
            </button>
            <input
              ref="multiPhotoInputRef"
              type="file"
              multiple
              accept="image/jpeg,image/png,image/webp,image/gif"
              style="display: none"
              @change="onMultiFilesSelected"
            />
            <q-btn icon="fa-solid fa-xmark" flat round dense v-close-popup />
          </div>
        </div>

        <div class="photos-body">
          <!-- Quick Add by URL Bar -->
          <form @submit.prevent="addPhotoByUrl" class="url-add-bar">
            <input
              v-model="newPhotoUrl"
              type="text"
              class="cms-input"
              placeholder="Hoặc dán URL hình ảnh (https://...) để thêm nhanh vào Album"
            />
            <input
              v-model="newPhotoCaption"
              type="text"
              class="cms-input caption-in"
              placeholder="Chú thích khung hình (không bắt buộc)"
            />
            <button type="submit" class="btn-outline-cms" :disabled="isAddingPhotoUrl || !newPhotoUrl.trim()">
              <i class="fa-solid fa-plus"></i> Thêm URL
            </button>
          </form>

          <div v-if="isPhotosLoading" class="panel-state">Đang tải bộ ảnh...</div>
          <div v-else-if="albumPhotos.length === 0" class="panel-state">
            Album này chưa có ảnh nào. Hãy bấm <strong>“Tải Nhiều Ảnh Từ Máy”</strong> hoặc dán URL ở trên!
          </div>

          <div v-else class="photos-gallery-grid">
            <div v-for="p in albumPhotos" :key="p.photoId" class="photo-item-card">
              <div class="photo-thumb-wrap">
                <img :src="p.thumbnailUrl || p.imageUrl" :alt="p.caption || 'Ảnh cưới'" class="photo-thumb-img" />
                <span class="photo-order-tag">#{{ p.displayOrder }}</span>
                <span v-if="activeAlbum?.coverImageUrl === p.imageUrl" class="cover-ribbon">Ảnh bìa</span>
              </div>

              <div class="photo-item-body">
                <input
                  v-model="p.caption"
                  type="text"
                  class="mini-input"
                  placeholder="Nhập chú thích ảnh..."
                  @blur="savePhotoInline(p)"
                />
                <div class="photo-meta-row">
                  <label class="mini-order">
                    <span>Thứ tự</span>
                    <input v-model.number="p.displayOrder" type="number" class="order-in" @change="savePhotoInline(p)" />
                  </label>
                  <label class="mini-check">
                    <input v-model="p.isActive" type="checkbox" @change="savePhotoInline(p)" />
                    <span>Hiện</span>
                  </label>
                </div>
                <div class="photo-card-actions">
                  <button
                    type="button"
                    class="btn-mini-cover"
                    :disabled="activeAlbum?.coverImageUrl === p.imageUrl"
                    @click="setAsAlbumCover(p)"
                  >
                    <i class="fa-regular fa-star"></i> Đặt ảnh bìa
                  </button>
                  <button type="button" class="btn-mini-del" title="Xóa ảnh" @click="deletePhotoItem(p)">
                    <i class="fa-regular fa-trash-can"></i>
                  </button>
                </div>
              </div>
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
import type { AdminAlbumRow, AdminPhotoRow, AdminPortfolioCategoryRow } from '@/types/admin'

const $q = useQuasar()

const activeTab = ref<'albums' | 'categories'>('albums')
const isLoading = ref(false)
const isCatLoading = ref(false)
const page = ref(1)
const pageSize = ref(10)
const totalPages = ref(1)
const totalItems = ref(0)
const sortBy = ref('displayOrder')
const sortDir = ref<'asc' | 'desc'>('asc')

const albums = ref<AdminAlbumRow[]>([])
const categories = ref<AdminPortfolioCategoryRow[]>([])

const filters = reactive<{ search: string; categoryId: number | null; status: string }>({
  search: '',
  categoryId: null,
  status: 'ALL'
})

// Album Modal
const albumDialogOpen = ref(false)
const editingAlbumId = ref<number | null>(null)
const isSavingAlbum = ref(false)
const albumForm = reactive({
  title: '',
  slug: '',
  categoryId: 0,
  description: '',
  coverImageUrl: '',
  isFeatured: false,
  isActive: true,
  displayOrder: 0
})

// Category Modal
const catDialogOpen = ref(false)
const editingCatId = ref<number | null>(null)
const isSavingCat = ref(false)
const catForm = reactive({
  name: '',
  slug: '',
  description: '',
  isActive: true,
  displayOrder: 0
})

// Photos Manager Modal
const photosDialogOpen = ref(false)
const activeAlbum = ref<AdminAlbumRow | null>(null)
const albumPhotos = ref<AdminPhotoRow[]>([])
const isPhotosLoading = ref(false)
const isUploadingPhotos = ref(false)
const isAddingPhotoUrl = ref(false)
const newPhotoUrl = ref('')
const newPhotoCaption = ref('')
const multiPhotoInputRef = ref<HTMLInputElement | null>(null)

function toggleSort(col: string) {
  if (sortBy.value === col) {
    sortDir.value = sortDir.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortBy.value = col
    sortDir.value = 'asc'
  }
  page.value = 1
  void fetchAlbums()
}

function sortIcon(col: string) {
  if (sortBy.value !== col) return 'fa-sort'
  return sortDir.value === 'asc' ? 'fa-sort-up active' : 'fa-sort-down active'
}

async function fetchCategories() {
  isCatLoading.value = true
  try {
    const res = await adminCmsService.getCategories()
    if (res.success) {
      categories.value = res.items
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh mục Album.', position: 'top' })
  } finally {
    isCatLoading.value = false
  }
}

async function fetchAlbums() {
  isLoading.value = true
  try {
    const res = await adminCmsService.getAlbums({
      search: filters.search.trim() || undefined,
      categoryId: filters.categoryId,
      status: filters.status,
      sortBy: sortBy.value,
      sortDir: sortDir.value,
      page: page.value,
      pageSize: pageSize.value
    })
    if (res.success) {
      albums.value = res.items
      totalItems.value = res.totalItems
      totalPages.value = res.totalPages || 1
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách Album.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

function applyFilters() {
  page.value = 1
  void fetchAlbums()
}

function changePage(next: number) {
  page.value = next
  void fetchAlbums()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchAlbums()
}

function handleExportExcel() {
  exportSingleChartToExcel(
    'HySu_Album_AnhCuoi',
    'Albums',
    albums.value.map((a) => ({
      'Tiêu đề': a.title,
      'Slug': a.slug,
      'Danh mục': a.categoryName,
      'Số lượng ảnh': a.photoCount,
      'Nổi bật': a.isFeatured ? 'Có' : 'Không',
      'Trạng thái': a.isActive ? 'Hiển thị' : 'Ẩn',
      'Thứ tự': a.displayOrder
    }))
  )
}

// ==================== ALBUM CRUD ====================
function openAlbumDialog(row: AdminAlbumRow | null) {
  if (row) {
    editingAlbumId.value = row.albumId
    albumForm.title = row.title
    albumForm.slug = row.slug
    albumForm.categoryId = row.categoryId
    albumForm.description = row.description || ''
    albumForm.coverImageUrl = row.coverImageUrl || ''
    albumForm.isFeatured = row.isFeatured
    albumForm.isActive = row.isActive
    albumForm.displayOrder = row.displayOrder
  } else {
    editingAlbumId.value = null
    albumForm.title = ''
    albumForm.slug = ''
    albumForm.categoryId = categories.value[0]?.categoryId || 0
    albumForm.description = ''
    albumForm.coverImageUrl = ''
    albumForm.isFeatured = false
    albumForm.isActive = true
    albumForm.displayOrder = 0
  }
  albumDialogOpen.value = true
}

async function saveAlbum() {
  if (!albumForm.categoryId) {
    $q.notify({ type: 'warning', message: 'Vui lòng tạo hoặc chọn Danh mục Album trước.', position: 'top' })
    return
  }

  isSavingAlbum.value = true
  try {
    const payload = {
      categoryId: albumForm.categoryId,
      title: albumForm.title.trim(),
      slug: albumForm.slug.trim() || undefined,
      description: albumForm.description.trim() || undefined,
      coverImageUrl: albumForm.coverImageUrl.trim() || undefined,
      isFeatured: albumForm.isFeatured,
      isActive: albumForm.isActive,
      displayOrder: albumForm.displayOrder
    }

    const res = editingAlbumId.value
      ? await adminCmsService.updateAlbum(editingAlbumId.value, payload)
      : await adminCmsService.createAlbum(payload)

    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      albumDialogOpen.value = false
      await Promise.all([fetchAlbums(), fetchCategories()])
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Lưu Album thất bại.', position: 'top' })
  } finally {
    isSavingAlbum.value = false
  }
}

function confirmDeleteAlbum(row: AdminAlbumRow) {
  $q.dialog({
    title: 'Xóa Album Ảnh Cưới',
    message: `Xóa Album "${row.title}" và toàn bộ ${row.photoCount} ảnh bên trong? Hành động này không thể hoàn tác.`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa Album', color: 'negative' },
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminCmsService.deleteAlbum(row.albumId)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          await Promise.all([fetchAlbums(), fetchCategories()])
        }
      } catch {
        $q.notify({ type: 'negative', message: 'Không thể xóa Album.', position: 'top' })
      }
    })()
  })
}

// ==================== CATEGORY CRUD ====================
function openCategoryDialog(row: AdminPortfolioCategoryRow | null) {
  if (row) {
    editingCatId.value = row.categoryId
    catForm.name = row.name
    catForm.slug = row.slug
    catForm.description = row.description || ''
    catForm.isActive = row.isActive
    catForm.displayOrder = row.displayOrder
  } else {
    editingCatId.value = null
    catForm.name = ''
    catForm.slug = ''
    catForm.description = ''
    catForm.isActive = true
    catForm.displayOrder = 0
  }
  catDialogOpen.value = true
}

async function saveCategory() {
  isSavingCat.value = true
  try {
    const payload = {
      name: catForm.name.trim(),
      slug: catForm.slug.trim() || undefined,
      description: catForm.description.trim() || undefined,
      isActive: catForm.isActive,
      displayOrder: catForm.displayOrder
    }

    const res = editingCatId.value
      ? await adminCmsService.updateCategory(editingCatId.value, payload)
      : await adminCmsService.createCategory(payload)

    if (res.success) {
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      catDialogOpen.value = false
      await fetchCategories()
    } else {
      $q.notify({ type: 'negative', message: res.message, position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Lưu danh mục thất bại.', position: 'top' })
  } finally {
    isSavingCat.value = false
  }
}

function confirmDeleteCategory(row: AdminPortfolioCategoryRow) {
  $q.dialog({
    title: 'Xóa Danh Mục Album',
    message: `Bạn có chắc muốn xóa danh mục "${row.name}"?`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative' },
    persistent: true
  }).onOk(() => {
    void (async () => {
      try {
        const res = await adminCmsService.deleteCategory(row.categoryId)
        if (res.success) {
          $q.notify({ type: 'positive', message: res.message, position: 'top' })
          await fetchCategories()
        } else {
          $q.notify({ type: 'negative', message: res.message, position: 'top' })
        }
      } catch (err: unknown) {
        const e = err as { response?: { data?: { message?: string } } }
        $q.notify({ type: 'negative', message: e.response?.data?.message || 'Không thể xóa danh mục.', position: 'top' })
      }
    })()
  })
}

// ==================== ALBUM PHOTOS MANAGER ====================
async function openPhotosModal(album: AdminAlbumRow) {
  activeAlbum.value = album
  photosDialogOpen.value = true
  newPhotoUrl.value = ''
  newPhotoCaption.value = ''
  await loadAlbumPhotos(album.albumId)
}

async function loadAlbumPhotos(albumId: number) {
  isPhotosLoading.value = true
  try {
    const res = await adminCmsService.getAlbumPhotos(albumId)
    if (res.success) {
      albumPhotos.value = res.items
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách ảnh.', position: 'top' })
  } finally {
    isPhotosLoading.value = false
  }
}

function triggerMultiPhotoPicker() {
  multiPhotoInputRef.value?.click()
}

async function onMultiFilesSelected(event: Event) {
  const input = event.target as HTMLInputElement
  const files = input.files ? Array.from(input.files) : []
  if (files.length === 0 || !activeAlbum.value) return

  isUploadingPhotos.value = true
  try {
    const uploadRes = await adminCmsService.uploadMultipleImages(files, 'photos')
    if (uploadRes.success && uploadRes.urls.length > 0) {
      const bulkRes = await adminCmsService.bulkAddPhotos(
        activeAlbum.value.albumId,
        uploadRes.urls.map((url) => ({ imageUrl: url, isActive: true }))
      )
      if (bulkRes.success) {
        $q.notify({ type: 'positive', message: bulkRes.message, position: 'top' })
        await Promise.all([loadAlbumPhotos(activeAlbum.value.albumId), fetchAlbums()])
      }
    } else {
      $q.notify({ type: 'negative', message: uploadRes.message || 'Tải ảnh thất bại.', position: 'top' })
    }
  } catch (err: unknown) {
    const e = err as { response?: { data?: { message?: string } } }
    $q.notify({ type: 'negative', message: e.response?.data?.message || 'Lỗi khi tải nhiều ảnh lên.', position: 'top' })
  } finally {
    isUploadingPhotos.value = false
    input.value = ''
  }
}

async function addPhotoByUrl() {
  if (!activeAlbum.value || !newPhotoUrl.value.trim()) return
  isAddingPhotoUrl.value = true
  try {
    const res = await adminCmsService.addPhoto(activeAlbum.value.albumId, {
      imageUrl: newPhotoUrl.value.trim(),
      caption: newPhotoCaption.value.trim() || undefined,
      displayOrder: 0,
      isActive: true
    })
    if (res.success) {
      newPhotoUrl.value = ''
      newPhotoCaption.value = ''
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      await Promise.all([loadAlbumPhotos(activeAlbum.value.albumId), fetchAlbums()])
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể thêm ảnh.', position: 'top' })
  } finally {
    isAddingPhotoUrl.value = false
  }
}

async function savePhotoInline(p: AdminPhotoRow) {
  try {
    await adminCmsService.updatePhoto(p.photoId, {
      caption: p.caption || '',
      displayOrder: p.displayOrder,
      isActive: p.isActive
    })
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể cập nhật thông tin ảnh.', position: 'top' })
  }
}

async function setAsAlbumCover(p: AdminPhotoRow) {
  if (!activeAlbum.value) return
  try {
    const res = await adminCmsService.setAlbumCoverFromPhoto(activeAlbum.value.albumId, p.photoId)
    if (res.success) {
      activeAlbum.value.coverImageUrl = p.imageUrl
      $q.notify({ type: 'positive', message: res.message, position: 'top' })
      await fetchAlbums()
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể đặt ảnh bìa.', position: 'top' })
  }
}

async function deletePhotoItem(p: AdminPhotoRow) {
  if (!activeAlbum.value) return
  try {
    const res = await adminCmsService.deletePhoto(p.photoId)
    if (res.success) {
      $q.notify({ type: 'info', message: res.message, position: 'top', timeout: 1800 })
      await Promise.all([loadAlbumPhotos(activeAlbum.value.albumId), fetchAlbums()])
    }
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể xóa ảnh.', position: 'top' })
  }
}

onMounted(() => {
  void Promise.all([fetchCategories(), fetchAlbums()])
})
</script>

<style scoped lang="scss">
.admin-cms-page {
  width: 100%;
  height: calc(100vh - 102px);
  min-height: 460px;
  background: #ffffff;
  border: 1px solid #dfd8cd;
  border-radius: 14px;
  padding: 16px 18px 12px;
  box-shadow: 0 4px 20px rgba(24, 35, 34, 0.045);
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.cms-tabs-bar {
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  flex-wrap: wrap;
  margin-bottom: 12px;
  padding-bottom: 12px;
  border-bottom: 1px solid #efeae2;
}

.cms-tabs {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.cms-tab-btn {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 8px 16px;
  border: 1px solid #e0e3e8;
  border-radius: 6px;
  background: #ffffff;
  color: #4b5563;
  font-size: 0.84rem;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s ease;

  &:hover {
    border-color: #9b1d20;
    color: #9b1d20;
  }

  &.active {
    background: #fdf3f3;
    border-color: #9b1d20;
    color: #9b1d20;
    font-weight: 600;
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
  transition: background-color 0.2s ease;

  &:hover:not(:disabled) {
    background: #7a1417;
  }

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
}

.btn-outline-cms {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 8px 14px;
  background: #ffffff;
  color: #9b1d20;
  border: 1px solid #9b1d20;
  border-radius: 6px;
  font-size: 0.82rem;
  font-weight: 600;
  cursor: pointer;
  white-space: nowrap;

  &:hover:not(:disabled) {
    background: #fdf3f3;
  }

  &:disabled {
    opacity: 0.5;
    cursor: not-allowed;
  }
}

.thumb-cell {
  width: 60px;
  height: 44px;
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
  font-size: 0.76rem;
  color: #6b7280;
}

.desc-cell {
  max-width: 280px;
  font-size: 0.82rem;
  color: #4b5563;
}

.cat-badge {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 99px;
  background: #f3f4f6;
  color: #374151;
  font-size: 0.76rem;
  font-weight: 500;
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

  &.featured {
    background: #fdf3e7;
    color: #9a5b13;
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

.categories-panel {
  flex: 1;
  min-height: 0;
  background: #ffffff;
  display: flex;
  flex-direction: column;
  overflow: hidden;

  .cat-table-wrap {
    flex: 1;
    overflow: auto;
    border-radius: 10px;
  }

  .vp-table {
    width: 100%;
    border-collapse: separate;
    border-spacing: 0;

    th {
      background: #9b1d20;
      color: #ffffff;
      font-size: 0.74rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      padding: 13px 14px;
      text-align: left;
      white-space: nowrap;
      border-top: 1px solid #84171a;
      border-bottom: 1px solid #84171a;
      border-right: 1px solid rgba(255, 255, 255, 0.24);

      &:first-child {
        border-left: 1px solid #84171a;
        border-top-left-radius: 10px;
      }

      &:last-child {
        border-right: 1px solid #84171a;
        border-top-right-radius: 10px;
      }
    }

    td {
      padding: 13px 14px;
      border-right: 1px solid #e6dfd4;
      border-bottom: 1px solid #e6dfd4;
      background: #ffffff;
      font-size: 0.85rem;

      &:first-child {
        border-left: 1px solid #e6dfd4;
      }
    }

    tbody tr {
      &:hover td {
        background-color: #faf7f2;
      }

      &:last-child td:first-child {
        border-bottom-left-radius: 10px;
      }

      &:last-child td:last-child {
        border-bottom-right-radius: 10px;
      }
    }
  }
}

.panel-state {
  padding: 48px 20px;
  text-align: center;
  color: #6b7280;
  font-size: 0.9rem;
}

// Modals
.cms-modal-card {
  width: 680px;
  max-width: 95vw;
  background: #ffffff;
  border-radius: 10px;
  padding: 22px 24px;

  &.narrow {
    width: 520px;
  }

  .modal-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding-bottom: 14px;
    margin-bottom: 18px;
    border-bottom: 1px solid #eef0f4;

    .modal-title {
      margin: 0;
      font-size: 1.5rem;
      font-weight: 600;
      color: #1c1b18;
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
  border: 1px solid #dfd9cf;
  border-radius: 8px;
  font-family: var(--font-sans);
  font-size: 0.86rem;
  color: #1c1b18;
  background: #ffffff;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;

  &:focus {
    outline: none;
    border-color: #9b1d20;
    box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.08);
  }
}

select.cms-input {
  appearance: none;
  -webkit-appearance: none;
  padding-right: 32px;
  cursor: pointer;
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 12 12' fill='none'%3E%3Cpath d='M2.5 4.25L6 7.75L9.5 4.25' stroke='%236B655D' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E");
  background-repeat: no-repeat;
  background-position: right 11px center;
  background-size: 12px 12px;
}

.toggle-row {
  display: flex;
  gap: 22px;
  flex-wrap: wrap;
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

// Fullscreen Photos Manager
.photos-manager-card {
  display: flex;
  flex-direction: column;
  background: #ffffff;
}

.photos-topbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  padding: 16px 24px;
  border-bottom: 1px solid #e6e8ec;
  background: #ffffff;

  .photos-kicker {
    display: block;
    font-size: 0.68rem;
    letter-spacing: 0.14em;
    color: #9b1d20;
    font-weight: 600;
  }

  .photos-title {
    margin: 2px 0 0;
    font-size: 1.5rem;
    color: #1c1b18;
  }

  .photos-top-actions {
    display: flex;
    align-items: center;
    gap: 12px;
  }
}

.photos-body {
  flex: 1;
  overflow-y: auto;
  padding: 20px 24px 40px;
  background: #fafafa;
}

.url-add-bar {
  display: flex;
  gap: 10px;
  margin-bottom: 22px;
  background: #ffffff;
  padding: 14px;
  border: 1px solid #e6e8ec;
  border-radius: 8px;

  @media (max-width: 760px) {
    flex-direction: column;
  }

  .caption-in {
    max-width: 280px;

    @media (max-width: 760px) {
      max-width: none;
    }
  }
}

.photos-gallery-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(230px, 1fr));
  gap: 16px;
}

.photo-item-card {
  background: #ffffff;
  border: 1px solid #e6e8ec;
  border-radius: 8px;
  overflow: hidden;
  display: flex;
  flex-direction: column;

  .photo-thumb-wrap {
    position: relative;
    aspect-ratio: 4 / 3;
    background: #f3f4f6;

    .photo-thumb-img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      display: block;
    }

    .photo-order-tag {
      position: absolute;
      top: 8px;
      left: 8px;
      padding: 2px 7px;
      border-radius: 4px;
      background: rgba(28, 27, 24, 0.78);
      color: #ffffff;
      font-size: 0.7rem;
      font-weight: 600;
    }

    .cover-ribbon {
      position: absolute;
      top: 8px;
      right: 8px;
      padding: 2px 8px;
      border-radius: 4px;
      background: #9b1d20;
      color: #ffffff;
      font-size: 0.7rem;
      font-weight: 600;
    }
  }

  .photo-item-body {
    padding: 10px;
    display: flex;
    flex-direction: column;
    gap: 8px;

    .mini-input {
      width: 100%;
      padding: 6px 8px;
      border: 1px solid #e5e7eb;
      border-radius: 5px;
      font-size: 0.78rem;
    }

    .photo-meta-row {
      display: flex;
      align-items: center;
      justify-content: space-between;
      font-size: 0.76rem;
      color: #4b5563;

      .mini-order {
        display: inline-flex;
        align-items: center;
        gap: 6px;

        .order-in {
          width: 54px;
          padding: 3px 6px;
          border: 1px solid #e5e7eb;
          border-radius: 4px;
          font-size: 0.76rem;
        }
      }

      .mini-check {
        display: inline-flex;
        align-items: center;
        gap: 4px;
        cursor: pointer;

        input {
          accent-color: #9b1d20;
        }
      }
    }

    .photo-card-actions {
      display: flex;
      gap: 6px;
      padding-top: 6px;
      border-top: 1px solid #f1f2f5;

      .btn-mini-cover {
        flex: 1;
        padding: 5px 8px;
        border: 1px solid #d1d5db;
        background: #ffffff;
        border-radius: 5px;
        font-size: 0.74rem;
        color: #374151;
        cursor: pointer;

        &:hover:not(:disabled) {
          border-color: #9b1d20;
          color: #9b1d20;
        }

        &:disabled {
          background: #f9fafb;
          color: #9ca3af;
          cursor: default;
        }
      }

      .btn-mini-del {
        padding: 5px 9px;
        border: 1px solid #f3d0d1;
        background: #fdf3f3;
        color: #9b1d20;
        border-radius: 5px;
        cursor: pointer;

        &:hover {
          background: #9b1d20;
          color: #ffffff;
        }
      }
    }
  }
}
</style>
