import { defineStore } from 'pinia'

let id = 0
export const useUI = defineStore('ui', {
  state: () => ({ toasts: [] }),
  actions: {
    toast(message, type = 'info', timeout = 3000) {
      const t = { id: ++id, message, type }
      this.toasts.push(t)
      setTimeout(() => this.dismiss(t.id), timeout)
    },
    success(m) { this.toast(m, 'success') },
    error(m) { this.toast(m, 'error', 3800) },
    info(m) { this.toast(m, 'info') },
    dismiss(tid) { this.toasts = this.toasts.filter((t) => t.id !== tid) }
  }
})
