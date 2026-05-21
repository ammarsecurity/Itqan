<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuth } from '../stores/auth'
import { useUI } from '../stores/ui'
import { startRealtime } from '../services/realtime'
import api from '../services/api'
import Icon from '../components/Icon.vue'
import logo from '../assets/logo.jpeg'

const route = useRoute()
const router = useRouter()
const auth = useAuth()
const ui = useUI()
const open = ref(false)
const pendingPayments = ref(0)

const links = [
  { to: '/dashboard', icon: 'dashboard', label: 'الرئيسية' },
  { to: '/students', icon: 'students', label: 'الطلاب' },
  { to: '/teachers', icon: 'teacher', label: 'الأساتذة' },
  { to: '/subjects', icon: 'subject', label: 'المواد' },
  { to: '/lectures', icon: 'play', label: 'المحاضرات' },
  { to: '/booklets', icon: 'book', label: 'الملازم' },
  { to: '/packages', icon: 'crown', label: 'الباقات' },
  { to: '/payments', icon: 'card', label: 'المدفوعات', badge: 'pending' },
  { to: '/codes', icon: 'key', label: 'أكواد التفعيل' },
  { to: '/chat', icon: 'chat', label: 'الدردشة' }
]

const title = computed(() => links.find((l) => l.to === route.path)?.label || 'لوحة التحكم')

async function loadPending() {
  try { pendingPayments.value = (await api.get('/admin/stats')).data.pendingPayments } catch { /* ignore */ }
}

onMounted(() => {
  loadPending()
  startRealtime(auth.token, {
    onNewPayment: () => { pendingPayments.value++; ui.info('طلب دفع جديد وصل') }
  })
})

function logout() { auth.logout(); router.push('/login') }
</script>

<template>
  <div class="admin">
    <aside class="sidebar" :class="{ open }">
      <div class="brand">
        <img :src="logo" />
        <div><h1>منصة النور</h1><span>لوحة التحكم</span></div>
      </div>
      <nav>
        <router-link v-for="l in links" :key="l.to" :to="l.to" class="nav-link" @click="open=false">
          <Icon :name="l.icon" :size="19" />
          <span>{{ l.label }}</span>
          <span v-if="l.badge==='pending' && pendingPayments" class="badge-count">{{ pendingPayments }}</span>
        </router-link>
      </nav>
      <button class="logout" @click="logout"><Icon name="logout" :size="18" /> تسجيل الخروج</button>
    </aside>

    <div class="main">
      <header class="topbar">
        <button class="btn-icon btn-ghost mobile-only" @click="open=!open"><Icon name="menu" :size="20" /></button>
        <h2>{{ title }}</h2>
        <div class="spacer"></div>
        <div class="admin-chip"><Icon name="user" :size="16" /> {{ auth.admin?.name || 'المدير' }}</div>
      </header>
      <main class="content"><router-view /></main>
    </div>
  </div>
</template>

<style scoped>
.mobile-only { display: none; }
@media (max-width: 880px) { .mobile-only { display: grid; } }
</style>
