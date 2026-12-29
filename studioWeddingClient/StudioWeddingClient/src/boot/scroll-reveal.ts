import type { App, DirectiveBinding } from 'vue'

/**
 * Motion System Boot (theo motion-ref: 7.1 Scroll Reveal, 7.5 Image Reveal, 13.5 Stagger)
 * - Hỗ trợ: v-reveal / v-reveal="'fade-up'" | "'curtain'" | "'scale'" | "'slide-left'" | "'slide-right'" | "'stagger'"
 * - Tự động nhận diện scroll trong cả window lẫn các khung preview cuộn nội bộ (Editor / Demo Popup)
 * - Chỉ kích hoạt 1 lần (unobserve) để mượt mà và không nhấp nháy
 */
export default ({ app }: { app: App }) => {
  if (typeof window === 'undefined') return

  const prefersReducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches

  const applyStaggerIndices = (el: HTMLElement) => {
    const children = Array.from(el.children) as HTMLElement[]
    // Giới hạn tổng trễ <= 480ms (motion-ref 13.5: 6+ phần tử tự thu hẹp khoảng cách)
    const stepMs = children.length > 6 ? 45 : 65
    children.forEach((child, idx) => {
      const delay = Math.min(idx * stepMs, 480)
      child.style.setProperty('--stagger-delay', `${delay}ms`)
    })
  }

  const revealNow = (el: HTMLElement) => {
    el.classList.add('is-revealed')
  }

  const observerMap = new WeakMap<HTMLElement, IntersectionObserver>()

  const findScrollRoot = (el: HTMLElement): HTMLElement | null => {
    let parent = el.parentElement
    while (parent && parent !== document.body) {
      const style = window.getComputedStyle(parent)
      const overflowY = style.overflowY
      if ((overflowY === 'auto' || overflowY === 'scroll') && parent.scrollHeight > parent.clientHeight) {
        return parent
      }
      parent = parent.parentElement
    }
    return null
  }

  const createObserver = (root: HTMLElement | null) =>
    new IntersectionObserver(
      (entries, obs) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            revealNow(entry.target as HTMLElement)
            obs.unobserve(entry.target)
          }
        })
      },
      {
        root,
        threshold: 0.08,
        rootMargin: '0px 0px -28px 0px'
      }
    )

  const defaultObserver = createObserver(null)

  app.directive('reveal', {
    mounted(el: HTMLElement, binding: DirectiveBinding) {
      const mode = (binding.arg || (typeof binding.value === 'string' ? binding.value : '') || 'fade-up').trim()
      el.classList.add('reveal-on-scroll', `reveal-${mode}`)

      if (mode === 'stagger') {
        applyStaggerIndices(el)
      }

      if (prefersReducedMotion) {
        revealNow(el)
        return
      }

      const scrollRoot = findScrollRoot(el)
      const obs = scrollRoot ? createObserver(scrollRoot) : defaultObserver
      observerMap.set(el, obs)

      // Kiểm tra ngay nếu đã nằm trong viewport hiện tại
      const rect = el.getBoundingClientRect()
      const viewportH = scrollRoot ? scrollRoot.getBoundingClientRect().bottom : window.innerHeight
      if (rect.top < viewportH - 16 && rect.bottom > 0) {
        requestAnimationFrame(() => {
          setTimeout(() => revealNow(el), 60)
        })
      } else {
        obs.observe(el)
      }
    },
    updated(el: HTMLElement, binding: DirectiveBinding) {
      const mode = (binding.arg || (typeof binding.value === 'string' ? binding.value : '') || 'fade-up').trim()
      if (mode === 'stagger') {
        applyStaggerIndices(el)
      }
    },
    unmounted(el: HTMLElement) {
      const obs = observerMap.get(el)
      if (obs) {
        obs.unobserve(el)
        if (obs !== defaultObserver) {
          obs.disconnect()
        }
      }
    }
  })
}
