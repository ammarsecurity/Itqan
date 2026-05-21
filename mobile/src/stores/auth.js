import { defineStore } from 'pinia'
import api from '../services/api'
import { startRealtime, stopRealtime } from '../services/realtime'

export const useAuth = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('alnoor_token') || '',
    user: JSON.parse(localStorage.getItem('alnoor_user') || 'null'),
    subscription: null,
    notifications: [],
    unread: 0
  }),
  getters: {
    isLoggedIn: (s) => !!s.token,
    isSubscribed: (s) => !!s.subscription?.isActive
  },
  actions: {
    setAuth(token, user) {
      this.token = token
      this.user = user
      localStorage.setItem('alnoor_token', token)
      localStorage.setItem('alnoor_user', JSON.stringify(user))
    },
    logout() {
      this.token = ''
      this.user = null
      this.subscription = null
      this.notifications = []
      this.unread = 0
      localStorage.removeItem('alnoor_token')
      localStorage.removeItem('alnoor_user')
      stopRealtime()
    },
    async refreshSubscription() {
      try {
        const { data } = await api.get('/subscriptions/status')
        this.subscription = data
      } catch { /* ignore */ }
    },
    async loadNotifications() {
      try {
        const { data } = await api.get('/notifications')
        this.notifications = data
        this.unread = data.filter((n) => !n.isRead).length
      } catch { /* ignore */ }
    },
    async markAllRead() {
      try {
        await api.post('/notifications/read-all')
        this.notifications = this.notifications.map((n) => ({ ...n, isRead: true }))
        this.unread = 0
      } catch { /* ignore */ }
    },
    connectRealtime(handlers = {}) {
      if (!this.token) return
      startRealtime(this.token, {
        onNotification: (n) => {
          this.notifications.unshift(n)
          this.unread++
          handlers.onNotification?.(n)
        },
        onSubscriptionUpdated: (s) => {
          this.subscription = s
          handlers.onSubscriptionUpdated?.(s)
        },
        onMessage: (m) => handlers.onMessage?.(m)
      })
    }
  }
})
