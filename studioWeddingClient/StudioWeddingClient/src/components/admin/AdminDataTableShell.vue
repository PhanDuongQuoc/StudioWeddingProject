<template>
  <div class="adm-viewport-shell" :class="{ 'is-framed': framed, 'is-compact': compact }">
    <!-- Optional Page Header Slot (Title / Tabs / Primary CTA inside the unified frame) -->
    <div v-if="$slots.header" class="adm-frame-header">
      <slot name="header" />
    </div>

    <!-- Top Compact Toolbar (Search + Filters on Left; Export Excel + Refresh + Extra Actions on Right) -->
    <div class="adm-top-bar">
      <div class="adm-top-left">
        <div v-if="showSearch" class="search-pill">
          <i class="fa-solid fa-magnifying-glass search-ico"></i>
          <input
            :value="search"
            type="text"
            class="search-input"
            :placeholder="searchPlaceholder || 'Tìm kiếm...'"
            @input="emit('update:search', ($event.target as HTMLInputElement).value)"
            @keyup.enter="emit('search')"
          />
          <button
            v-if="search"
            type="button"
            class="clear-search-btn"
            aria-label="Xóa tìm kiếm"
            @click="clearSearch"
          >
            <i class="fa-solid fa-xmark"></i>
          </button>
        </div>

        <slot name="filters" />
      </div>

      <div class="adm-top-right">
        <slot name="actions" />

        <button
          v-if="showExcel"
          type="button"
          class="bar-icon-btn excel"
          title="Xuất Excel (.xlsx)"
          :disabled="isLoading || totalItems === 0"
          @click="emit('export-excel')"
        >
          <i class="fa-solid fa-file-excel"></i>
        </button>

        <button
          type="button"
          class="bar-icon-btn refresh"
          title="Làm mới dữ liệu"
          :disabled="isLoading"
          @click="emit('refresh')"
        >
          <i class="fa-solid fa-rotate" :class="{ 'fa-spin': isLoading }"></i>
        </button>
      </div>
    </div>

    <!-- Main Scrollable Table + Pinned Bottom Pagination -->
    <div class="adm-table-card" :class="{ compact: compact }">
      <!-- Internal Scrollable Table Viewport -->
      <div class="adm-table-scroll">
        <div v-if="isLoading" class="adm-state-box">
          <q-spinner-dots color="primary" size="34px" />
          <span>{{ loadingText || 'Đang tải dữ liệu...' }}</span>
        </div>

        <div v-else-if="isEmpty" class="adm-state-box">
          <i class="fa-regular fa-folder-open empty-ico"></i>
          <span>{{ emptyText || 'Không có dữ liệu phù hợp.' }}</span>
        </div>

        <slot v-else />
      </div>

      <!-- Always-Pinned Bottom Pagination Bar (Showing X-Y of Z + Prev [1][2] Next) -->
      <div class="adm-pagination-footer">
        <div class="pg-info-left">
          <span class="showing-text">
            Hiển thị <strong>{{ rangeStart }}–{{ rangeEnd }}</strong> trên tổng <strong>{{ totalItems }}</strong>
          </span>

          <div v-if="showPageSize" class="pagesize-wrap">
            <select
              :value="pageSize"
              class="pagesize-select"
              aria-label="Số dòng mỗi trang"
              @change="emit('update:pageSize', Number(($event.target as HTMLSelectElement).value))"
            >
              <option v-for="sz in pageSizeOptions" :key="sz" :value="sz">{{ sz }} / trang</option>
            </select>
          </div>
        </div>

        <div class="pg-controls-right">
          <button
            type="button"
            class="pg-nav-btn"
            :disabled="page <= 1 || isLoading"
            @click="emit('update:page', page - 1)"
          >
            Trước
          </button>

          <button
            v-for="p in visiblePages"
            :key="p"
            type="button"
            class="pg-num-btn"
            :class="{ active: p === page }"
            :disabled="isLoading"
            @click="emit('update:page', p)"
          >
            {{ p }}
          </button>

          <button
            type="button"
            class="pg-nav-btn"
            :disabled="page >= safeTotalPages || isLoading"
            @click="emit('update:page', page + 1)"
          >
            Sau
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    search?: string
    searchPlaceholder?: string
    showSearch?: boolean
    showExcel?: boolean
    showPageSize?: boolean
    compact?: boolean
    framed?: boolean
    isLoading?: boolean
    isEmpty?: boolean
    loadingText?: string
    emptyText?: string
    page: number
    pageSize: number
    totalItems: number
    totalPages: number
    pageSizeOptions?: number[]
  }>(),
  {
    search: '',
    searchPlaceholder: 'Tìm kiếm...',
    showSearch: true,
    showExcel: true,
    showPageSize: true,
    compact: false,
    framed: true,
    isLoading: false,
    isEmpty: false,
    pageSizeOptions: () => [10, 15, 25, 50]
  }
)

const emit = defineEmits<{
  (e: 'update:search', val: string): void
  (e: 'search'): void
  (e: 'refresh'): void
  (e: 'export-excel'): void
  (e: 'update:page', page: number): void
  (e: 'update:pageSize', pageSize: number): void
}>()

const safeTotalPages = computed(() => Math.max(1, props.totalPages || 1))

const rangeStart = computed(() => {
  if (props.totalItems === 0) return 0
  return (props.page - 1) * props.pageSize + 1
})

const rangeEnd = computed(() => {
  if (props.totalItems === 0) return 0
  return Math.min(props.page * props.pageSize, props.totalItems)
})

const visiblePages = computed(() => {
  const total = safeTotalPages.value
  const current = props.page
  const pages: number[] = []
  const maxButtons = 5

  let start = Math.max(1, current - Math.floor(maxButtons / 2))
  const end = Math.min(total, start + maxButtons - 1)
  start = Math.max(1, end - maxButtons + 1)

  for (let i = start; i <= end; i++) {
    pages.push(i)
  }
  return pages
})

function clearSearch() {
  emit('update:search', '')
  emit('search')
}
</script>

<style scoped lang="scss">
.adm-viewport-shell {
  width: 100%;
  display: flex;
  flex-direction: column;
  gap: 12px;
  flex: 1;
  min-height: 0;

  &.is-framed {
    height: calc(100vh - 102px);
    min-height: 460px;
    background: #ffffff;
    border: 1px solid #dfd8cd;
    border-radius: 14px;
    padding: 16px 18px 12px;
    box-shadow: 0 4px 20px rgba(24, 35, 34, 0.045);
    overflow: hidden;
  }

  &.is-compact.is-framed {
    height: 430px;
    min-height: 360px;
  }
}

.adm-frame-header {
  flex-shrink: 0;
  padding-bottom: 12px;
  border-bottom: 1px solid #efeae2;
}

// Top Bar matching Sales Analytics Table View
.adm-top-bar {
  flex-shrink: 0;
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
}

.adm-top-left {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
  flex: 1;
  min-width: 240px;
}

:slotted(.pill-filter) {
  height: 38px;
  padding: 0 12px;
  border: 1px solid #dfd9cf;
  border-radius: 10px;
  background-color: #ffffff;
  color: #1f2421;
  font-family: var(--font-sans);
  font-size: 0.85rem;
  font-weight: 500;
  line-height: 1;
  outline: none;
  cursor: pointer;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;

  &:hover {
    border-color: #c5bdb0;
  }

  &:focus {
    border-color: var(--color-burgundy);
    box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.08);
  }
}

:slotted(select.pill-filter) {
  appearance: none;
  -webkit-appearance: none;
  padding-right: 32px;
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='12' height='12' viewBox='0 0 12 12' fill='none'%3E%3Cpath d='M2.5 4.25L6 7.75L9.5 4.25' stroke='%236B655D' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E");
  background-repeat: no-repeat;
  background-position: right 11px center;
  background-size: 12px 12px;
}

.adm-top-right {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-shrink: 0;
}

.search-pill {
  position: relative;
  display: flex;
  align-items: center;
  width: 310px;
  max-width: 100%;
  background: #ffffff;
  border: 1px solid #dfd9cf;
  border-radius: 10px;
  padding: 0 12px;
  height: 38px;
  transition: border-color 0.2s, box-shadow 0.2s;

  &:focus-within {
    border-color: var(--color-burgundy);
    box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.08);
  }

  .search-ico {
    color: #969086;
    font-size: 0.85rem;
    margin-right: 8px;
  }

  .search-input {
    flex: 1;
    border: none;
    outline: none;
    background: transparent;
    font-size: 0.86rem;
    color: #1f2421;
    min-width: 0;

    &::placeholder {
      color: #9e9990;
    }
  }

  .clear-search-btn {
    border: none;
    background: none;
    color: #969086;
    cursor: pointer;
    padding: 2px 4px;

    &:hover {
      color: var(--color-burgundy);
    }
  }
}

.bar-icon-btn {
  width: 38px;
  height: 38px;
  border-radius: 10px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  font-size: 0.95rem;
  transition: all 0.2s ease;

  &.excel {
    background: #eef8f1;
    border: 1px solid #c5e3cf;
    color: #1f6d3b;

    &:hover:not(:disabled) {
      background: #1f6d3b;
      border-color: #1f6d3b;
      color: #ffffff;
    }
  }

  &.refresh {
    background: #ffffff;
    border: 1px solid #dfd9cf;
    color: #4a4842;

    &:hover:not(:disabled) {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }
  }

  &:disabled {
    opacity: 0.5;
    cursor: not-allowed;
  }
}

// Internal Flex Table Container (fills remaining frame height cleanly)
.adm-table-card {
  width: 100%;
  flex: 1;
  min-height: 0;
  background: #ffffff;
  display: flex;
  flex-direction: column;
  overflow: hidden;

  &.compact {
    min-height: 280px;
  }
}

.adm-table-scroll {
  flex: 1;
  overflow: auto;
  border-radius: 10px;

  &::-webkit-scrollbar {
    width: 6px;
    height: 6px;
  }

  &::-webkit-scrollbar-track {
    background: #f6f3ee;
    border-radius: 99px;
  }

  &::-webkit-scrollbar-thumb {
    background: #cfc6b9;
    border-radius: 99px;

    &:hover {
      background: var(--color-burgundy);
    }
  }
}

.adm-state-box {
  height: 100%;
  min-height: 260px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 10px;
  color: #8c8880;
  font-size: 0.92rem;

  .empty-ico {
    font-size: 2rem;
    color: #c9c0b2;
  }
}

// Unified Table Styling inside the Viewport (Sticky Rounded Solid Burgundy Header Bar!)
:deep(.vp-table) {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  font-size: 0.86rem;

  thead {
    position: sticky;
    top: 0;
    z-index: 3;
  }

  thead th {
    background: #9b1d20;
    color: #ffffff;
    font-weight: 600;
    font-size: 0.74rem;
    text-transform: uppercase;
    letter-spacing: 0.5px;
    padding: 13px 14px;
    text-align: left;
    white-space: nowrap;
    border-top: 1px solid #84171a;
    border-bottom: 1px solid #84171a;
    border-right: 1px solid rgba(255, 255, 255, 0.24);
    user-select: none;

    &:first-child {
      border-left: 1px solid #84171a;
      border-top-left-radius: 10px;
    }

    &:last-child {
      border-right: 1px solid #84171a;
      border-top-right-radius: 10px;
    }

    &.sortable {
      cursor: pointer;
      transition: background-color 0.15s ease;

      &:hover {
        background: #7a1417;
      }
    }

    &.text-right {
      text-align: right;
    }

    &.text-center {
      text-align: center;
    }

    .sort-ico {
      margin-left: 6px;
      font-size: 0.72rem;
      opacity: 0.75;

      &.active {
        opacity: 1;
        color: #f8d89c;
      }
    }
  }

  tbody td {
    padding: 13px 14px;
    border-right: 1px solid #e6dfd4;
    border-bottom: 1px solid #e6dfd4;
    color: #242421;
    vertical-align: middle;
    background-color: #ffffff;

    &:first-child {
      border-left: 1px solid #e6dfd4;
    }

    &.text-right {
      text-align: right;
    }

    &.text-center {
      text-align: center;
    }

    &.num-col {
      font-variant-numeric: tabular-nums;
      white-space: nowrap;
    }
  }

  tbody tr {
    transition: background-color 0.15s ease;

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

// Always-Pinned Bottom Pagination Footer
.adm-pagination-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 10px;
  padding-top: 12px;
  margin-top: 8px;
  border-top: 1px solid #efeae2;
}

.pg-info-left {
  display: flex;
  align-items: center;
  gap: 12px;

  .showing-text {
    font-size: 0.83rem;
    color: #78756e;

    strong {
      color: #1f2421;
    }
  }

  .pagesize-select {
    height: 30px;
    padding: 0 26px 0 10px;
    border: 1px solid #dfd9cf;
    border-radius: 8px;
    background-color: #ffffff;
    background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='11' height='11' viewBox='0 0 12 12' fill='none'%3E%3Cpath d='M2.5 4.25L6 7.75L9.5 4.25' stroke='%236B655D' stroke-width='1.5' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E");
    background-repeat: no-repeat;
    background-position: right 8px center;
    background-size: 11px 11px;
    appearance: none;
    -webkit-appearance: none;
    color: #45433d;
    font-family: var(--font-sans);
    font-size: 0.78rem;
    font-weight: 500;
    cursor: pointer;
    outline: none;
    transition: border-color 0.2s ease, box-shadow 0.2s ease;

    &:hover {
      border-color: #c5bdb0;
    }

    &:focus {
      border-color: var(--color-burgundy);
      box-shadow: 0 0 0 3px rgba(155, 29, 32, 0.08);
    }
  }
}

.pg-controls-right {
  display: flex;
  align-items: center;
  gap: 6px;

  .pg-nav-btn,
  .pg-num-btn {
    height: 32px;
    min-width: 32px;
    padding: 0 10px;
    border-radius: 8px;
    border: 1px solid #e2dcd2;
    background: #ffffff;
    color: #45433d;
    font-size: 0.82rem;
    font-weight: 500;
    cursor: pointer;
    transition: all 0.15s ease;

    &:hover:not(:disabled) {
      border-color: var(--color-burgundy);
      color: var(--color-burgundy);
    }

    &:disabled {
      opacity: 0.45;
      cursor: not-allowed;
    }
  }

  .pg-num-btn.active {
    background: #9b1d20;
    border-color: #9b1d20;
    color: #ffffff;
    font-weight: 700;
  }
}
</style>
