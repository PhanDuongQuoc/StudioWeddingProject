import { defineStore } from 'pinia'
import type { CartItem } from '@/types/booking'

const STORAGE_KEY = 'hysu_booking_cart'

function loadCart(): CartItem[] {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    return raw ? (JSON.parse(raw) as CartItem[]) : []
  } catch {
    return []
  }
}

function saveCart(items: CartItem[]) {
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(items))
  } catch {
    // Ignore storage quota errors
  }
}

export const useBookingCartStore = defineStore('bookingCart', {
  state: () => ({
    items: loadCart()
  }),

  getters: {
    totalQuantity: (state) => state.items.reduce((sum, item) => sum + item.quantity, 0),
    subtotal: (state) => state.items.reduce((sum, item) => sum + item.price * item.quantity, 0),
    depositAmount(): number {
      return Math.round(this.subtotal * 0.3)
    },
    isEmpty: (state) => state.items.length === 0
  },

  actions: {
    addPackage(pkg: { packageId: number; name: string; slug: string; price: number; imageUrl?: string | null }) {
      const key = `PKG-${pkg.packageId}`
      const existing = this.items.find((i) => i.key === key)
      if (existing) {
        existing.quantity += 1
      } else {
        this.items.push({
          key,
          itemType: 'PACKAGE',
          packageId: pkg.packageId,
          serviceId: null,
          name: pkg.name,
          slug: pkg.slug,
          price: pkg.price,
          imageUrl: pkg.imageUrl ?? null,
          quantity: 1
        })
      }
      saveCart(this.items)
    },

    addService(svc: { serviceId: number; name: string; slug: string; price: number; imageUrl?: string | null }) {
      const key = `SVC-${svc.serviceId}`
      const existing = this.items.find((i) => i.key === key)
      if (existing) {
        existing.quantity += 1
      } else {
        this.items.push({
          key,
          itemType: 'SERVICE',
          packageId: null,
          serviceId: svc.serviceId,
          name: svc.name,
          slug: svc.slug,
          price: svc.price,
          imageUrl: svc.imageUrl ?? null,
          quantity: 1
        })
      }
      saveCart(this.items)
    },

    updateQuantity(key: string, quantity: number) {
      const item = this.items.find((i) => i.key === key)
      if (!item) return
      if (quantity <= 0) {
        this.removeItem(key)
        return
      }
      item.quantity = Math.min(50, quantity)
      saveCart(this.items)
    },

    removeItem(key: string) {
      this.items = this.items.filter((i) => i.key !== key)
      saveCart(this.items)
    },

    clearCart() {
      this.items = []
      saveCart(this.items)
    }
  }
})
