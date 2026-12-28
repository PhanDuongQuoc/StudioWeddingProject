<template>
  <div class="admin-cms-page">
    <!-- Sub-Navigation Tabs -->
    <div class="cms-tabs-bar">
      <div class="cms-tabs">
        <button
          type="button"
          class="cms-tab-btn"
          :class="{ active: activeTab === 'videos' }"
          @click="activeTab = 'videos'"
        >
          <i class="fa-solid fa-film"></i>
          <span>Video Cưới ({{ totalItems }})</span>
        </button>
        <button
          type="button"
          class="cms-tab-btn"
          :class="{ active: activeTab === 'categories' }"
          @click="activeTab = 'categories'"
        >
          <i class="fa-regular fa-folder-open"></i>
          <span>Danh Mục Video ({{ categories.length }})</span>
        </button>
      </div>

      <button
        v-if="activeTab === 'videos'"
        type="button"
        class="btn-primary-cms"
        @click="openVideoDialog(null)"
      >
        <i class="fa-solid fa-plus"></i>
        <span>Thêm Video Mới</span>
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

    <!-- TAB 1: WEDDING VIDEOS TABLE -->
    <AdminDataTableShell
      v-if="activeTab === 'videos'"
      :framed="false"
      v-model:search="filters.search"
      search-placeholder="Tìm tiêu đề video, cặp đôi, địa điểm..."
      :is-loading="isLoading"
      :is-empty="videos.length === 0"
      loading-text="Đang tải danh sách Video cưới..."
      empty-text="Chưa có video cưới nào."
      :page="page"
      :page-size="pageSize"
      :total-items="totalItems"
      :total-pages="totalPages"
      @search="applyFilters"
      @refresh="fetchVideos"
      @export-excel="handleExportExcel"
      @update:page="changePage"
      @update:page-size="changePageSize"
    >
      <template #filters>
        <select v-model="filters.categoryId" class="pill-filter" @change="applyFilters">
          <option :value="null">Tất cả danh mục</option>
          <option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
            {{ c.name }} ({{ c.videoCount }})
          </option>
        </select>

        <select v-model="filters.source" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả nguồn</option>
          <option value="YOUTUBE">YouTube</option>
          <option value="VIMEO">Vimeo</option>
          <option value="UPLOAD">MP4 trực tiếp</option>
        </select>

        <select v-model="filters.status" class="pill-filter" @change="applyFilters">
          <option value="ALL">Tất cả trạng thái</option>
          <option value="ACTIVE">Đang hiển thị</option>
          <option value="HIDDEN">Đang ẩn</option>
          <option value="FEATURED">Nổi bật</option>
        </select>
      </template>

      <table class="vp-table">
        <thead>
          <tr>
            <th style="width: 84px">Poster</th>
            <th class="sortable" @click="toggleSort('title')">
              Tiêu Đề Video <i class="fa-solid sort-ico" :class="sortIcon('title')"></i>
            </th>
            <th class="sortable" @click="toggleSort('categoryName')">
              Danh Mục <i class="fa-solid sort-ico" :class="sortIcon('categoryName')"></i>
            </th>
            <th class="text-center">Nguồn / Thời Lượng</th>
            <th class="sortable text-center" @click="toggleSort('viewCount')">
              Lượt Xem <i class="fa-solid sort-ico" :class="sortIcon('viewCount')"></i>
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
          <tr v-for="v in videos" :key="v.videoId">
            <td>
              <button type="button" class="thumb-cell play-btn" title="Xem nhanh video" @click="openPreviewModal(v)">
                <img
                  :src="resolveVideoPoster(v)"
                  :alt="v.title"
                  class="row-thumb"
                  @error="handleVideoPosterError($event, v)"
                />
                <span class="thumb-play-ico"><i class="fa-solid fa-play"></i></span>
              </button>
            </td>
            <td>
              <div class="bold-txt">{{ v.title }}</div>
              <div class="sub-txt">
                <span v-if="v.coupleName">{{ v.coupleName }}</span>
                <span v-if="v.coupleName && v.location"> · </span>
                <span v-if="v.location">{{ v.location }}</span>
                <span v-if="!v.coupleName && !v.location">/{{ v.slug }}</span>
              </div>
              <div v-if="v.albumTitle" class="linked-chip">
                <i class="fa-regular fa-images"></i>
                <span>Album: {{ v.albumTitle }}</span>
              </div>
            </td>
            <td>
              <span class="cat-badge">{{ v.categoryName }}</span>
            </td>
            <td class="text-center">
              <div class="source-pill" :class="v.videoSource.toLowerCase()">
                {{ sourceLabel(v.videoSource) }}
              </div>
              <div v-if="v.durationSeconds > 0" class="sub-txt mt-4">
                {{ formatVideoDuration(v.durationSeconds) }}
              </div>
            </td>
            <td class="text-center num-col">
              <strong>{{ v.viewCount.toLocaleString('vi-VN') }}</strong>
            </td>
            <td class="text-center">
              <span v-if="v.isFeatured" class="status-pill featured">Nổi bật</span>
              <span v-else class="sub-txt">—</span>
            </td>
            <td class="text-center">
              <span class="status-pill" :class="v.isActive ? 'active' : 'hidden'">
                {{ v.isActive ? 'Hiển thị' : 'Đang ẩn' }}
              </span>
            </td>
            <td class="text-center num-col">{{ v.displayOrder }}</td>
            <td class="text-center">
              <div class="act-group">
                <button type="button" class="btn-act primary" title="Xem phát thử" @click="openPreviewModal(v)">
                  <i class="fa-solid fa-play"></i> Xem
                </button>
                <button type="button" class="btn-act" title="Chỉnh sửa video" @click="openVideoDialog(v)">
                  <i class="fa-regular fa-pen-to-square"></i>
                </button>
                <button type="button" class="btn-act danger" title="Xóa video" @click="confirmDeleteVideo(v)">
                  <i class="fa-regular fa-trash-can"></i>
                </button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </AdminDataTableShell>

    <!-- TAB 2: VIDEO CATEGORIES TABLE -->
    <div v-else class="categories-panel">
      <div v-if="isCatLoading" class="panel-state">Đang tải danh mục Video...</div>
      <div v-else-if="categories.length === 0" class="panel-state">
        Chưa có danh mục video nào. Hãy bấm “Thêm Danh Mục”.
      </div>
      <div v-else class="cat-table-wrap">
        <table class="vp-table">
          <thead>
            <tr>
              <th>Tên Danh Mục</th>
              <th>Slug</th>
              <th>Mô Tả</th>
              <th class="text-center">Số Video</th>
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
              <td class="text-center num-col"><strong>{{ c.videoCount }}</strong></td>
              <td class="text-center num-col">{{ c.displayOrder }}</td>
              <td class="text-center">
                <span class="status-pill" :class="c.isActive ? 'active' : 'hidden'">
                  {{ c.isActive ? 'Hiển thị' : 'Đang ẩn' }}
                </span>
              </td>
              <td class="text-center">
                <div class="act-group">
                  <button type="button" class="btn-act" title="Chỉnh sửa danh mục" @click="openCategoryDialog(c)">
                    <i class="fa-regular fa-pen-to-square"></i>
                  </button>
                  <button type="button" class="btn-act danger" title="Xóa danh mục" @click="confirmDeleteCategory(c)">
                    <i class="fa-regular fa-trash-can"></i>
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- MODAL 1: CREATE / EDIT VIDEO -->
    <q-dialog v-model="videoDialogOpen" persistent>
      <q-card class="cms-modal-card wide">
        <div class="modal-head">
          <h3 class="modal-title font-serif">
            {{ editingVideoId ? 'Chỉnh Sửa Video Cưới' : 'Thêm Video Cưới Mới' }}
          </h3>
          <q-btn flat round dense icon="fa-solid fa-xmark" v-close-popup />
        </div>

        <form class="modal-form" @submit.prevent="saveVideo">
          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Tiêu đề video <span class="req">*</span></label>
              <input
                v-model="videoForm.title"
                type="text"
                class="cms-input"
                placeholder="VD: Sài Gòn Mùa Thu Ấy — Pre-wedding Film"
                required
              />
            </div>

            <div class="field-box">
              <label class="field-lbl">Danh mục <span class="req">*</span></label>
              <select v-model="videoForm.categoryId" class="cms-input" required>
                <option :value="0" disabled>-- Chọn danh mục --</option>
                <option v-for="c in categories" :key="c.categoryId" :value="c.categoryId">
                  {{ c.name }}
                </option>
              </select>
            </div>
          </div>

          <div class="form-row-3">
            <div class="field-box">
              <label class="field-lbl">Nguồn video <span class="req">*</span></label>
              <select v-model="videoForm.videoSource" class="cms-input">
                <option value="YOUTUBE">YouTube</option>
                <option value="VIMEO">Vimeo</option>
                <option value="UPLOAD">Link MP4 trực tiếp</option>
              </select>
            </div>

            <div class="field-box col-span-2">
              <label class="field-lbl">Đường dẫn video (URL) <span class="req">*</span></label>
              <input
                v-model="videoForm.videoUrl"
                type="text"
                class="cms-input"
                placeholder="https://www.youtube.com/watch?v=... hoặc https://.../video.mp4"
                required
              />
            </div>
          </div>

          <!-- Instant Live Video Preview Strip -->
          <div v-if="livePreviewUrl" class="live-preview-box">
            <span class="preview-badge">Xem trước nguồn phát</span>
            <div class="preview-frame">
              <video
                v-if="videoForm.videoSource === 'UPLOAD'"
                :src="videoForm.videoUrl"
                class="preview-media"
                controls
              ></video>
              <iframe
                v-else
                :src="livePreviewUrl"
                title="Xem trước video"
                class="preview-media"
                frameborder="0"
                allowfullscreen
              ></iframe>
            </div>
          </div>

          <div class="form-row-3">
            <div class="field-box">
              <label class="field-lbl">Tên cặp đôi</label>
              <input
                v-model="videoForm.coupleName"
                type="text"
                class="cms-input"
                placeholder="VD: Quốc Bảo & Minh Anh"
              />
            </div>

            <div class="field-box">
              <label class="field-lbl">Địa điểm quay</label>
              <input
                v-model="videoForm.location"
                type="text"
                class="cms-input"
                placeholder="VD: Đà Lạt, Sài Gòn..."
              />
            </div>

            <div class="field-box">
              <label class="field-lbl">Ngày quay / ngày cưới</label>
              <input v-model="videoForm.shootDate" type="date" class="cms-input" />
            </div>
          </div>

          <div class="form-row-3">
            <div class="field-box">
              <label class="field-lbl">Album ảnh đi kèm (tùy chọn)</label>
              <select v-model="videoForm.albumId" class="cms-input">
                <option :value="null">— Không liên kết Album —</option>
                <option v-for="al in albumOptions" :key="al.albumId" :value="al.albumId">
                  {{ al.title }}
                </option>
              </select>
            </div>

            <div class="field-box">
              <label class="field-lbl">Thời lượng (Phút : Giây)</label>
              <div class="duration-inputs">
                <input
                  v-model.number="durationMins"
                  type="number"
                  min="0"
                  max="240"
                  class="cms-input"
                  placeholder="Phút"
                />
                <span class="dur-sep">:</span>
                <input
                  v-model.number="durationSecs"
                  type="number"
                  min="0"
                  max="59"
                  class="cms-input"
                  placeholder="Giây"
                />
              </div>
            </div>

            <div class="field-box">
              <label class="field-lbl">Thứ tự hiển thị</label>
              <input v-model.number="videoForm.displayOrder" type="number" class="cms-input" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Ảnh bìa Poster (để trống sẽ tự lấy ảnh từ YouTube)</label>
            <AdminImageUploader
              v-model="videoForm.thumbnailUrl"
              folder="general"
              placeholder="Tải ảnh bìa poster hoặc để trống để tự lấy thumbnail YouTube..."
            />
          </div>

          <div class="field-box">
            <label class="field-lbl">Câu chuyện / mô tả bộ phim</label>
            <textarea
              v-model="videoForm.description"
              rows="3"
              class="cms-input"
              placeholder="Ghi chú bối cảnh, cảm xúc hoặc điểm nhấn của thước phim cưới..."
            ></textarea>
          </div>

          <div class="toggle-row">
            <label class="check-item">
              <input v-model="videoForm.isFeatured" type="checkbox" />
              <span>Ghim làm phim nổi bật đầu trang</span>
            </label>
            <label class="check-item">
              <input v-model="videoForm.isActive" type="checkbox" />
              <span>Hiển thị trên website khách hàng</span>
            </label>
          </div>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="videoDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSaving">
              <i class="fa-solid" :class="isSaving ? 'fa-spinner fa-spin' : 'fa-floppy-disk'"></i>
              <span>{{ editingVideoId ? 'Lưu Thay Đổi' : 'Thêm Video' }}</span>
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- MODAL 2: CREATE / EDIT VIDEO CATEGORY -->
    <q-dialog v-model="categoryDialogOpen" persistent>
      <q-card class="cms-modal-card narrow">
        <div class="modal-head">
          <h3 class="modal-title font-serif">
            {{ editingCategoryId ? 'Chỉnh Sửa Danh Mục Video' : 'Thêm Danh Mục Video' }}
          </h3>
          <q-btn flat round dense icon="fa-solid fa-xmark" v-close-popup />
        </div>

        <form class="modal-form" @submit.prevent="saveCategory">
          <div class="field-box">
            <label class="field-lbl">Tên danh mục <span class="req">*</span></label>
            <input
              v-model="categoryForm.name"
              type="text"
              class="cms-input"
              placeholder="VD: Pre-wedding Film"
              required
            />
          </div>

          <div class="form-row-2">
            <div class="field-box">
              <label class="field-lbl">Slug (tự tạo nếu để trống)</label>
              <input v-model="categoryForm.slug" type="text" class="cms-input" placeholder="pre-wedding-film" />
            </div>
            <div class="field-box">
              <label class="field-lbl">Thứ tự hiển thị</label>
              <input v-model.number="categoryForm.displayOrder" type="number" class="cms-input" />
            </div>
          </div>

          <div class="field-box">
            <label class="field-lbl">Mô tả</label>
            <textarea
              v-model="categoryForm.description"
              rows="2"
              class="cms-input"
              placeholder="Mô tả ngắn về thể loại phim cưới này..."
            ></textarea>
          </div>

          <div class="toggle-row">
            <label class="check-item">
              <input v-model="categoryForm.isActive" type="checkbox" />
              <span>Hiển thị danh mục</span>
            </label>
          </div>

          <div class="modal-actions">
            <button type="button" class="btn-cancel" @click="categoryDialogOpen = false">Hủy</button>
            <button type="submit" class="btn-primary-cms" :disabled="isSaving">
              <i class="fa-solid" :class="isSaving ? 'fa-spinner fa-spin' : 'fa-floppy-disk'"></i>
              <span>{{ editingCategoryId ? 'Lưu Danh Mục' : 'Tạo Danh Mục' }}</span>
            </button>
          </div>
        </form>
      </q-card>
    </q-dialog>

    <!-- MODAL 3: QUICK VIDEO PREVIEW -->
    <q-dialog v-model="previewModalOpen">
      <q-card v-if="previewVideo" class="cms-modal-card preview-card">
        <div class="modal-head">
          <div>
            <h3 class="modal-title font-serif">{{ previewVideo.title }}</h3>
            <div class="sub-txt">
              {{ previewVideo.categoryName }}
              <span v-if="previewVideo.coupleName"> · {{ previewVideo.coupleName }}</span>
            </div>
          </div>
          <q-btn flat round dense icon="fa-solid fa-xmark" v-close-popup />
        </div>

        <div class="preview-modal-stage">
          <video
            v-if="previewVideo.videoSource.toUpperCase() === 'UPLOAD'"
            :src="previewVideo.videoUrl"
            class="preview-media"
            controls
            autoplay
          ></video>
          <iframe
            v-else
            :src="resolveVideoEmbedUrl(previewVideo, true)"
            :title="previewVideo.title"
            class="preview-media"
            frameborder="0"
            allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
            allowfullscreen
          ></iframe>
        </div>
      </q-card>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import * as XLSX from 'xlsx'
import AdminDataTableShell from '@/components/admin/AdminDataTableShell.vue'
import AdminImageUploader from '@/components/admin/AdminImageUploader.vue'
import {
  createAdminVideo,
  createAdminVideoCategory,
  deleteAdminVideo,
  deleteAdminVideoCategory,
  getAdminAlbumOptions,
  getAdminVideoCategories,
  getAdminVideos,
  updateAdminVideo,
  updateAdminVideoCategory
} from '@/services/weddingVideoService'
import {
  extractVideoEmbedId,
  formatVideoDuration,
  handleVideoPosterError,
  resolveVideoEmbedUrl,
  resolveVideoPoster,
  type AdminAlbumOption,
  type AdminVideoCategoryRow,
  type AdminWeddingVideoRow
} from '@/types/weddingVideo'

const $q = useQuasar()

const activeTab = ref<'videos' | 'categories'>('videos')
const isLoading = ref(false)
const isCatLoading = ref(false)
const isSaving = ref(false)

const videos = ref<AdminWeddingVideoRow[]>([])
const categories = ref<AdminVideoCategoryRow[]>([])
const albumOptions = ref<AdminAlbumOption[]>([])

const page = ref(1)
const pageSize = ref(10)
const totalItems = ref(0)
const totalPages = ref(1)

const filters = ref<{
  search: string
  categoryId: number | null
  source: string
  status: string
  sortBy: string
  sortDir: 'asc' | 'desc'
}>({
  search: '',
  categoryId: null,
  source: 'ALL',
  status: 'ALL',
  sortBy: 'displayOrder',
  sortDir: 'asc'
})

// Modals
const videoDialogOpen = ref(false)
const editingVideoId = ref<number | null>(null)
const durationMins = ref(0)
const durationSecs = ref(0)

const videoForm = ref<{
  categoryId: number
  albumId: number | null
  title: string
  slug: string
  coupleName: string
  location: string
  shootDate: string
  description: string
  videoSource: string
  videoUrl: string
  thumbnailUrl: string
  isFeatured: boolean
  isActive: boolean
  displayOrder: number
}>({
  categoryId: 0,
  albumId: null,
  title: '',
  slug: '',
  coupleName: '',
  location: '',
  shootDate: '',
  description: '',
  videoSource: 'YOUTUBE',
  videoUrl: '',
  thumbnailUrl: '',
  isFeatured: false,
  isActive: true,
  displayOrder: 0
})

const categoryDialogOpen = ref(false)
const editingCategoryId = ref<number | null>(null)
const categoryForm = ref({
  name: '',
  slug: '',
  description: '',
  isActive: true,
  displayOrder: 0
})

const previewModalOpen = ref(false)
const previewVideo = ref<AdminWeddingVideoRow | null>(null)

const livePreviewUrl = computed(() => {
  const url = videoForm.value.videoUrl.trim()
  if (!url) return ''
  if (videoForm.value.videoSource === 'UPLOAD') return url
  const embedId = extractVideoEmbedId(videoForm.value.videoSource, url)
  if (!embedId) return ''
  return resolveVideoEmbedUrl(
    {
      videoSource: videoForm.value.videoSource,
      videoUrl: url,
      embedId
    },
    false
  )
})

function sourceLabel(src: string): string {
  const u = (src || '').toUpperCase()
  if (u === 'YOUTUBE') return 'YouTube'
  if (u === 'VIMEO') return 'Vimeo'
  return 'MP4'
}

async function fetchVideos() {
  isLoading.value = true
  try {
    const res = await getAdminVideos({
      search: filters.value.search.trim() || undefined,
      categoryId: filters.value.categoryId,
      source: filters.value.source,
      status: filters.value.status,
      sortBy: filters.value.sortBy,
      sortDir: filters.value.sortDir,
      page: page.value,
      pageSize: pageSize.value
    })
    videos.value = res.items || []
    totalItems.value = res.totalItems || 0
    totalPages.value = Math.max(1, res.totalPages || 1)
  } catch {
    $q.notify({ type: 'negative', message: 'Không thể tải danh sách video cưới.', position: 'top' })
  } finally {
    isLoading.value = false
  }
}

async function fetchCategories() {
  isCatLoading.value = true
  try {
    categories.value = await getAdminVideoCategories()
  } catch {
    categories.value = []
  } finally {
    isCatLoading.value = false
  }
}

async function fetchAlbumOptions() {
  try {
    albumOptions.value = await getAdminAlbumOptions()
  } catch {
    albumOptions.value = []
  }
}

function applyFilters() {
  page.value = 1
  void fetchVideos()
}

function changePage(nextPage: number) {
  page.value = nextPage
  void fetchVideos()
}

function changePageSize(nextSize: number) {
  pageSize.value = nextSize
  page.value = 1
  void fetchVideos()
}

function toggleSort(column: string) {
  if (filters.value.sortBy === column) {
    filters.value.sortDir = filters.value.sortDir === 'asc' ? 'desc' : 'asc'
  } else {
    filters.value.sortBy = column
    filters.value.sortDir = 'asc'
  }
  void fetchVideos()
}

function sortIcon(column: string): string {
  if (filters.value.sortBy !== column) return 'fa-sort'
  return filters.value.sortDir === 'asc' ? 'fa-sort-up' : 'fa-sort-down'
}

function openVideoDialog(row: AdminWeddingVideoRow | null) {
  if (row) {
    editingVideoId.value = row.videoId
    durationMins.value = Math.floor((row.durationSeconds || 0) / 60)
    durationSecs.value = (row.durationSeconds || 0) % 60
    videoForm.value = {
      categoryId: row.categoryId,
      albumId: row.albumId ?? null,
      title: row.title,
      slug: row.slug,
      coupleName: row.coupleName || '',
      location: row.location || '',
      shootDate: row.shootDate || '',
      description: row.description || '',
      videoSource: row.videoSource || 'YOUTUBE',
      videoUrl: row.videoUrl,
      thumbnailUrl: row.thumbnailUrl || '',
      isFeatured: row.isFeatured,
      isActive: row.isActive,
      displayOrder: row.displayOrder
    }
  } else {
    editingVideoId.value = null
    durationMins.value = 4
    durationSecs.value = 0
    videoForm.value = {
      categoryId: categories.value[0]?.categoryId || 0,
      albumId: null,
      title: '',
      slug: '',
      coupleName: '',
      location: '',
      shootDate: '',
      description: '',
      videoSource: 'YOUTUBE',
      videoUrl: '',
      thumbnailUrl: '',
      isFeatured: false,
      isActive: true,
      displayOrder: totalItems.value + 1
    }
  }
  videoDialogOpen.value = true
}

async function saveVideo() {
  if (!videoForm.value.categoryId) {
    $q.notify({ type: 'warning', message: 'Vui lòng chọn danh mục video.', position: 'top' })
    return
  }

  isSaving.value = true
  try {
    const totalSeconds = Math.max(0, (durationMins.value || 0) * 60 + (durationSecs.value || 0))
    const payload = {
      categoryId: videoForm.value.categoryId,
      albumId: videoForm.value.albumId,
      title: videoForm.value.title.trim(),
      slug: videoForm.value.slug.trim() || undefined,
      coupleName: videoForm.value.coupleName.trim() || undefined,
      location: videoForm.value.location.trim() || undefined,
      shootDate: videoForm.value.shootDate || null,
      description: videoForm.value.description.trim() || undefined,
      videoSource: videoForm.value.videoSource,
      videoUrl: videoForm.value.videoUrl.trim(),
      thumbnailUrl: videoForm.value.thumbnailUrl.trim() || undefined,
      durationSeconds: totalSeconds,
      isFeatured: videoForm.value.isFeatured,
      isActive: videoForm.value.isActive,
      displayOrder: videoForm.value.displayOrder || 0
    }

    const res = editingVideoId.value
      ? await updateAdminVideo(editingVideoId.value, payload)
      : await createAdminVideo(payload)

    $q.notify({ type: 'positive', message: res.message || 'Đã lưu video thành công.', position: 'top' })
    videoDialogOpen.value = false
    await Promise.all([fetchVideos(), fetchCategories()])
  } catch (err: unknown) {
    const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
    $q.notify({ type: 'negative', message: msg || 'Không thể lưu video cưới.', position: 'top' })
  } finally {
    isSaving.value = false
  }
}

function confirmDeleteVideo(row: AdminWeddingVideoRow) {
  $q.dialog({
    title: 'Xác nhận xóa video',
    message: `Bạn có chắc chắn muốn xóa video "${row.title}" không?`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative', unelevated: true }
  }).onOk(() => {
    void (async () => {
      try {
        const res = await deleteAdminVideo(row.videoId)
        $q.notify({ type: 'positive', message: res.message || 'Đã xóa video.', position: 'top' })
        await Promise.all([fetchVideos(), fetchCategories()])
      } catch {
        $q.notify({ type: 'negative', message: 'Không thể xóa video.', position: 'top' })
      }
    })()
  })
}

function openCategoryDialog(cat: AdminVideoCategoryRow | null) {
  if (cat) {
    editingCategoryId.value = cat.categoryId
    categoryForm.value = {
      name: cat.name,
      slug: cat.slug,
      description: cat.description || '',
      isActive: cat.isActive,
      displayOrder: cat.displayOrder
    }
  } else {
    editingCategoryId.value = null
    categoryForm.value = {
      name: '',
      slug: '',
      description: '',
      isActive: true,
      displayOrder: categories.value.length + 1
    }
  }
  categoryDialogOpen.value = true
}

async function saveCategory() {
  isSaving.value = true
  try {
    const payload = {
      name: categoryForm.value.name.trim(),
      slug: categoryForm.value.slug.trim() || undefined,
      description: categoryForm.value.description.trim() || undefined,
      isActive: categoryForm.value.isActive,
      displayOrder: categoryForm.value.displayOrder || 0
    }

    const res = editingCategoryId.value
      ? await updateAdminVideoCategory(editingCategoryId.value, payload)
      : await createAdminVideoCategory(payload)

    $q.notify({ type: 'positive', message: res.message || 'Đã lưu danh mục.', position: 'top' })
    categoryDialogOpen.value = false
    await fetchCategories()
  } catch (err: unknown) {
    const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
    $q.notify({ type: 'negative', message: msg || 'Không thể lưu danh mục.', position: 'top' })
  } finally {
    isSaving.value = false
  }
}

function confirmDeleteCategory(cat: AdminVideoCategoryRow) {
  $q.dialog({
    title: 'Xóa danh mục video',
    message: `Xóa danh mục "${cat.name}"?`,
    cancel: { label: 'Hủy', flat: true },
    ok: { label: 'Xóa', color: 'negative', unelevated: true }
  }).onOk(() => {
    void (async () => {
      try {
        const res = await deleteAdminVideoCategory(cat.categoryId)
        $q.notify({ type: 'positive', message: res.message || 'Đã xóa danh mục.', position: 'top' })
        await fetchCategories()
      } catch (err: unknown) {
        const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
        $q.notify({ type: 'negative', message: msg || 'Không thể xóa danh mục.', position: 'top' })
      }
    })()
  })
}

function openPreviewModal(row: AdminWeddingVideoRow) {
  previewVideo.value = row
  previewModalOpen.value = true
}

function handleExportExcel() {
  if (videos.value.length === 0) return
  const rows = videos.value.map((v, idx) => ({
    STT: (page.value - 1) * pageSize.value + idx + 1,
    'Tiêu đề': v.title,
    'Danh mục': v.categoryName,
    'Cặp đôi': v.coupleName || '',
    'Địa điểm': v.location || '',
    'Nguồn phát': v.videoSource,
    'Link video': v.videoUrl,
    'Thời lượng': formatVideoDuration(v.durationSeconds),
    'Lượt xem': v.viewCount,
    'Trạng thái': v.isActive ? 'Hiển thị' : 'Đang ẩn'
  }))
  const ws = XLSX.utils.json_to_sheet(rows)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, 'VideoCuoi')
  XLSX.writeFile(wb, 'DanhSachVideoCuoi.xlsx')
}

onMounted(() => {
  void Promise.all([fetchCategories(), fetchVideos(), fetchAlbumOptions()])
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
    border-color: #B82948;
    color: #B82948;
  }

  &.active {
    background: #fdf3f3;
    border-color: #B82948;
    color: #B82948;
    font-weight: 600;
  }
}

.btn-primary-cms {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 8px 16px;
  background: #B82948;
  color: #ffffff;
  border: 1px solid #B82948;
  border-radius: 6px;
  font-size: 0.83rem;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.2s ease;

  &:hover:not(:disabled) {
    background: #941E38;
  }

  &:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }
}

.thumb-cell {
  position: relative;
  width: 68px;
  height: 44px;
  padding: 0;
  border-radius: 5px;
  overflow: hidden;
  border: 1px solid #e5e7eb;
  background: #112220;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;

  .row-thumb {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }

  .thumb-play-ico {
    position: absolute;
    inset: 0;
    background: rgba(17, 22, 20, 0.35);
    color: #ffffff;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 0.72rem;
    transition: background-color 0.2s ease;
  }

  &:hover .thumb-play-ico {
    background: rgba(184, 41, 72, 0.7);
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

.mt-4 {
  margin-top: 3px;
}

.linked-chip {
  margin-top: 4px;
  display: inline-flex;
  align-items: center;
  gap: 5px;
  padding: 2px 7px;
  border-radius: 4px;
  background: #f8f5ef;
  color: #7c5c2d;
  font-size: 0.72rem;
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

.source-pill {
  display: inline-block;
  padding: 2px 9px;
  border-radius: 99px;
  font-size: 0.72rem;
  font-weight: 600;

  &.youtube {
    background: #fef2f2;
    color: #b91c1c;
  }

  &.vimeo {
    background: #eff6ff;
    color: #1d4ed8;
  }

  &.upload {
    background: #ecfdf5;
    color: #047857;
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
    border-color: #B82948;
    color: #B82948;
  }

  &.primary {
    border-color: #B82948;
    color: #B82948;
    font-weight: 600;

    &:hover {
      background: #B82948;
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
      background: #B82948;
      color: #ffffff;
      font-size: 0.74rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.5px;
      padding: 13px 14px;
      text-align: left;
      white-space: nowrap;
      border-top: 1px solid #9E223D;
      border-bottom: 1px solid #9E223D;
      border-right: 1px solid rgba(255, 255, 255, 0.24);

      &:first-child {
        border-left: 1px solid #9E223D;
        border-top-left-radius: 10px;
      }

      &:last-child {
        border-right: 1px solid #9E223D;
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

/* ==================== MODALS ==================== */
.cms-modal-card {
  width: 680px;
  max-width: 95vw;
  max-height: 92vh;
  overflow-y: auto;
  background: #ffffff;
  border-radius: 12px;
  padding: 22px 24px;

  &.wide {
    width: 780px;
  }

  &.narrow {
    width: 520px;
  }

  &.preview-card {
    width: 820px;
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
      font-size: 1.45rem;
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

.form-row-3 {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 14px;

  .col-span-2 {
    grid-column: span 2;
  }

  @media (max-width: 640px) {
    grid-template-columns: 1fr;

    .col-span-2 {
      grid-column: span 1;
    }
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
      color: #B82948;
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
    border-color: #B82948;
    box-shadow: 0 0 0 3px rgba(184, 41, 72, 0.08);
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

.duration-inputs {
  display: flex;
  align-items: center;
  gap: 6px;

  .dur-sep {
    font-weight: 700;
    color: #6b7280;
  }
}

.live-preview-box {
  background: #f9f7f3;
  border: 1px solid #e6dfd4;
  border-radius: 10px;
  padding: 12px;

  .preview-badge {
    display: inline-block;
    font-size: 0.74rem;
    font-weight: 600;
    color: #7c5c2d;
    margin-bottom: 8px;
  }

  .preview-frame {
    width: 100%;
    max-width: 440px;
    aspect-ratio: 16 / 9;
    border-radius: 8px;
    overflow: hidden;
    background: #000000;
  }
}

.preview-modal-stage {
  width: 100%;
  aspect-ratio: 16 / 9;
  border-radius: 10px;
  overflow: hidden;
  background: #000000;
}

.preview-media {
  width: 100%;
  height: 100%;
  display: block;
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
    accent-color: #B82948;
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
</style>
