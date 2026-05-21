import { defineStore } from 'pinia'
import { stopRealtime } from '../services/realtime'

export const useAuth = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('alnoor_admin_token') || '',
    admin: JSON.parse(localStorage.getItem('alnoor_admin') || 'null')
  }),
  getters: { isLoggedIn: (s) => !!s.token },
  actions: {
    setAuth(token, admin) {
      this.token = token; this.admin = admin
      localStorage.setItem('alnoor_admin_token', token)
      localStorage.setItem('alnoor_admin', JSON.stringify(admin))
    },
    logout() {
      this.token = ''; this.admin = null
      localStorage.removeItem('alnoor_admin_token')
      localStorage.removeItem('alnoor_admin')
      stopRealtime()
    }
  }
})
