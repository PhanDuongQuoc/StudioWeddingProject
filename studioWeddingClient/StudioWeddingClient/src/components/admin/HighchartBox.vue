<template>
  <div ref="containerRef" class="highchart-box" :style="{ height: height || '320px' }"></div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount, watch } from 'vue'
import Highcharts from 'highcharts'

const props = defineProps<{
  options: Highcharts.Options
  height?: string
}>()

const containerRef = ref<HTMLElement | null>(null)
let chartInstance: Highcharts.Chart | null = null
let resizeObserver: ResizeObserver | null = null

function normalizeAxisLight<T extends Highcharts.XAxisOptions | Highcharts.YAxisOptions>(
  axis: T | T[] | undefined,
  isYAxis: boolean
): T | T[] | undefined {
  if (!axis) return undefined
  const patch = (a: T): T => ({
    lineWidth: isYAxis ? 0 : 1,
    lineColor: '#ECE8E1',
    tickLength: 0,
    gridLineWidth: isYAxis ? 1 : 0,
    gridLineColor: '#F3F0EA',
    ...a,
    labels: {
      style: { color: '#78756E', fontSize: '11.5px', fontWeight: '500' },
      ...(a.labels || {})
    },
    title: {
      style: { color: '#55534B', fontWeight: '600', fontSize: '11.5px' },
      ...(a.title || {})
    }
  })
  return Array.isArray(axis) ? axis.map(patch) : patch(axis)
}

function renderChart() {
  if (!containerRef.value) return

  const mergedOptions: Highcharts.Options = {
    credits: { enabled: false },
    ...props.options,
    chart: {
      backgroundColor: '#FFFFFF',
      plotBackgroundColor: '#FFFFFF',
      plotBorderWidth: 0,
      spacingTop: 14,
      spacingRight: 14,
      spacingBottom: 10,
      spacingLeft: 10,
      styledMode: false,
      style: {
        fontFamily: "'Be Vietnam Pro', -apple-system, BlinkMacSystemFont, sans-serif",
        color: '#1C1B18'
      },
      ...props.options.chart
    },
    title: {
      text: '',
      style: { color: '#242421', fontWeight: '600' },
      ...props.options.title
    },
    subtitle: {
      style: { color: '#78756E' },
      ...props.options.subtitle
    },
    legend: {
      align: 'center',
      verticalAlign: 'bottom',
      symbolRadius: 4,
      symbolHeight: 10,
      symbolWidth: 10,
      itemDistance: 20,
      padding: 6,
      backgroundColor: '#FFFFFF',
      itemStyle: { color: '#45433D', fontWeight: '500', fontSize: '12px' },
      itemHoverStyle: { color: '#9B1D20' },
      itemHiddenStyle: { color: '#BDB7AC' },
      ...props.options.legend
    },
    tooltip: {
      backgroundColor: '#FFFFFF',
      borderColor: '#DDD6CA',
      borderWidth: 1,
      borderRadius: 10,
      padding: 12,
      shadow: {
        color: 'rgba(24, 35, 34, 0.12)',
        offsetX: 0,
        offsetY: 6,
        width: 16
      },
      style: {
        color: '#242421',
        fontSize: '12.5px',
        lineHeight: '18px'
      },
      ...props.options.tooltip
    },
    xAxis: normalizeAxisLight(props.options.xAxis, false),
    yAxis: normalizeAxisLight(props.options.yAxis, true),
    plotOptions: {
      ...props.options.plotOptions,
      pie: {
        borderColor: '#FFFFFF',
        borderWidth: 2,
        ...props.options.plotOptions?.pie,
        dataLabels: {
          style: {
            color: '#242421',
            textOutline: 'none',
            fontWeight: '600',
            fontSize: '12px'
          },
          ...(props.options.plotOptions?.pie?.dataLabels as Highcharts.SeriesPieDataLabelsOptionsObject | undefined)
        }
      },
      column: {
        borderColor: 'transparent',
        borderWidth: 0,
        borderRadius: 6,
        maxPointWidth: 42,
        ...props.options.plotOptions?.column
      },
      bar: {
        borderColor: 'transparent',
        borderWidth: 0,
        borderRadius: 6,
        maxPointWidth: 28,
        ...props.options.plotOptions?.bar
      }
    }
  }

  if (chartInstance) {
    chartInstance.destroy()
  }
  chartInstance = Highcharts.chart(containerRef.value, mergedOptions)
}

/**
 * Renders the live SVG chart onto a crisp 2x pure-white PNG DataURL for PowerPoint export.
 */
async function exportToPngDataUrl(): Promise<string | null> {
  const svgEl = containerRef.value?.querySelector('svg')
  if (!svgEl) return null

  const rect = svgEl.getBoundingClientRect()
  const width = Math.max(Math.round(rect.width), 640)
  const height = Math.max(Math.round(rect.height), 320)

  const cloned = svgEl.cloneNode(true) as SVGSVGElement
  cloned.setAttribute('xmlns', 'http://www.w3.org/2000/svg')
  cloned.setAttribute('width', String(width))
  cloned.setAttribute('height', String(height))

  const bgRect = document.createElementNS('http://www.w3.org/2000/svg', 'rect')
  bgRect.setAttribute('x', '0')
  bgRect.setAttribute('y', '0')
  bgRect.setAttribute('width', String(width))
  bgRect.setAttribute('height', String(height))
  bgRect.setAttribute('fill', '#FFFFFF')
  cloned.insertBefore(bgRect, cloned.firstChild)

  const serializer = new XMLSerializer()
  const svgString = serializer.serializeToString(cloned)
  const svgBlob = new Blob([svgString], { type: 'image/svg+xml;charset=utf-8' })
  const url = URL.createObjectURL(svgBlob)

  try {
    const img = await new Promise<HTMLImageElement>((resolve, reject) => {
      const image = new Image()
      image.onload = () => resolve(image)
      image.onerror = () => reject(new Error('Không thể chuyển biểu đồ sang hình ảnh PNG'))
      image.src = url
    })

    const scale = 2
    const canvas = document.createElement('canvas')
    canvas.width = width * scale
    canvas.height = height * scale
    const ctx = canvas.getContext('2d')
    if (!ctx) return null

    ctx.fillStyle = '#FFFFFF'
    ctx.fillRect(0, 0, canvas.width, canvas.height)
    ctx.scale(scale, scale)
    ctx.drawImage(img, 0, 0, width, height)

    return canvas.toDataURL('image/png')
  } finally {
    URL.revokeObjectURL(url)
  }
}

defineExpose({
  exportToPngDataUrl
})

onMounted(() => {
  renderChart()
  if (containerRef.value && typeof ResizeObserver !== 'undefined') {
    resizeObserver = new ResizeObserver(() => {
      chartInstance?.reflow()
    })
    resizeObserver.observe(containerRef.value)
  }
})

watch(
  () => props.options,
  () => {
    renderChart()
  },
  { deep: true }
)

onBeforeUnmount(() => {
  resizeObserver?.disconnect()
  chartInstance?.destroy()
  chartInstance = null
})
</script>

<style scoped lang="scss">
.highchart-box {
  width: 100%;
  background-color: #ffffff;
  color-scheme: light;

  :deep(.highcharts-container),
  :deep(.highcharts-background) {
    background-color: #ffffff !important;
    fill: #ffffff !important;
  }

  :deep(.highcharts-tooltip-box) {
    fill: #ffffff !important;
    stroke: #ddd6ca !important;
  }

  :deep(.highcharts-tooltip text) {
    fill: #242421 !important;
  }

  :deep(.highcharts-legend-item text) {
    fill: #45433d !important;
  }

  :deep(.highcharts-axis-labels text) {
    fill: #78756e !important;
  }

  :deep(.highcharts-axis-title) {
    fill: #55534b !important;
  }
}
</style>
