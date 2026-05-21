<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuth } from '../stores/auth'
import { useUI } from '../stores/ui'
import api from '../services/api'
import Icon from '../components/Icon.vue'
import Avatar from '../components/Avatar.vue'
import BottomNav from '../components/BottomNav.vue'

const router = useRouter()
const auth = useAuth()
const ui = useUI()
const payments = ref([])

onMounted(async () => {
  auth.refreshSubscription()
  try { payments.value = (await api.get('/payments/mine')).data } catch { /* ignore */ }
})

function logout() {
  auth.logout()
  ui.info('تم تسجيل الخروج')
  router.push('/welcome')
}
const statusClass = { 0: 'badge-warning', 1: 'badge-success', 2: 'badge-danger' }
</script>

<template>
  <div class="page" style="background:var(--bg)">
    <header class="app-header" style="border-radius:0 0 28px 28px">
      <img src="/logo.jpeg" class="header-logo" />
      <div><h1>حسابي</h1><div class="sub">إدارة بياناتك واشتراكك</div></div>
    </header>

    <div class="page-scroll section">
      <!-- بطاقة الملف -->
      <div class="profile-card">
        <Avatar :name="auth.user?.fullName" :size="72" />
        <h2>{{ auth.user?.fullName }}</h2>
        <span class="badge badge-grade">{{ auth.user?.gradeName }}</span>
      </div>

      <!-- معلومات -->
      <div class="card info-card">
        <div class="info-row"><Icon name="phone" :size="18" /><span>رقم الهاتف</span><b>{{ auth.user?.phone }}</b></div>
        <div class="info-row"><Icon name="school" :size="18" /><span>المدرسة</span><b>{{ auth.user?.schoolName }}</b></div>
        <div class="info-row"><Icon name="age" :size="18" /><span>العمر</span><b>{{ auth.user?.age }} سنة</b></div>
      </div>

      <!-- الاشتراك -->
      <div class="card sub-status" :class="{ active: auth.isSubscribed }">
        <Icon :name="auth.isSubscribed ? 'check' : 'crown'" :size="22" />
        <div style="flex:1">
          <strong v-if="auth.isSubscribed">اشتراك فعّال — {{ auth.subscription.packageName }}</strong>
          <strong v-else>لا يوجد اشتراك فعّال</strong>
          <span v-if="auth.isSubscribed" class="muted">متبقٍ {{ auth.subscription.daysRemaining }} يوم</span>
        </div>
        <button v-if="!auth.isSubscribed" class="btn-sm btn-accent" @click="router.push('/subscriptions')">اشترك</button>
      </div>

      <!-- سجل الطلبات -->
      <div class="section-head" style="padding:8px 2px 8px"><h2 style="font-size:.95rem">طلبات الاشتراك</h2></div>
      <div v-if="payments.length" class="list">
        <div v-for="p in payments" :key="p.id" class="card pay-row">
          <div style="flex:1"><strong>{{ p.packageName }}</strong><div class="muted" style="font-size:.76rem">{{ p.methodName }}</div></div>
          <span class="badge" :class="statusClass[p.status]">{{ p.statusName }}</span>
        </div>
      </div>
      <div v-else class="muted center" style="padding:10px">لا توجد طلبات</div>

      <button class="btn btn-danger" style="margin-top:20px" @click="logout">
        <Icon name="logout" :size="18" /> تسجيل الخروج
      </button>
    </div>
    <BottomNav />
  </div>
</template>

<style scoped>
.profile-card { text-align:center; display:flex; flex-direction:column; align-items:center; gap:8px; padding:16px 0 20px; }
.profile-card h2 { font-size:1.2rem; font-weight:900; }
.info-card { display:flex; flex-direction:column; gap:2px; margin-bottom:14px; }
.info-row { display:flex; align-items:center; gap:10px; padding:11px 0; border-bottom:1px dashed var(--line); font-size:.88rem; }
.info-row:last-child { border-bottom:none; }
.info-row :deep(svg) { color:var(--primary); }
.info-row span { color:var(--muted); flex:1; }
.sub-status { display:flex; align-items:center; gap:12px; margin-bottom:8px; }
.sub-status :deep(svg) { color:var(--muted); }
.sub-status.active { background:#e6f6ee; }
.sub-status.active :deep(svg) { color:var(--success); }
.sub-status strong { font-size:.92rem; display:block; }
.sub-status .muted { font-size:.78rem; }
.list { display:flex; flex-direction:column; gap:10px; }
.pay-row { display:flex; align-items:center; gap:10px; }
</style>
