<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import api from '../services/api'
import Icon from '../components/Icon.vue'

const router = useRouter()
const stats = ref(null)
const loading = ref(true)

const cards = [
  { key: 'students', label: 'الطلاب', icon: 'students', color: '#7a2c8e', to: '/students' },
  { key: 'teachers', label: 'الأساتذة', icon: 'teacher', color: '#2e9e6b', to: '/teachers' },
  { key: 'lectures', label: 'المحاضرات', icon: 'play', color: '#e8901a', to: '/lectures' },
  { key: 'booklets', label: 'الملازم', icon: 'book', color: '#3b7dd8', to: '/booklets' },
  { key: 'packages', label: 'الباقات', icon: 'crown', color: '#c0398e', to: '/packages' },
  { key: 'activeSubscriptions', label: 'اشتراكات فعّالة', icon: 'check', color: '#1f9d6b', to: '/codes' },
  { key: 'pendingPayments', label: 'مدفوعات بالانتظار', icon: 'card', color: '#e0463e', to: '/payments' },
  { key: 'unusedCodes', label: 'أكواد غير مستخدمة', icon: 'key', color: '#6a4cd8', to: '/codes' }
]

onMounted(async () => {
  try { stats.value = (await api.get('/admin/stats')).data } finally { loading.value = false }
})
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>نظرة عامة</h3><div class="sub">ملخص نشاط منصة النور التعليمية</div></div>
    </div>

    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>

    <template v-else>
      <div class="grid stat-grid">
        <div v-for="c in cards" :key="c.key" class="stat-card" style="cursor:pointer" @click="router.push(c.to)">
          <div class="stat-ico" :style="{ background: c.color }"><Icon :name="c.icon" :size="26" /></div>
          <div>
            <div class="num">{{ stats[c.key] ?? 0 }}</div>
            <div class="lbl">{{ c.label }}</div>
          </div>
        </div>
      </div>

      <div class="card" style="margin-top:22px">
        <h3 style="font-weight:800;margin-bottom:14px">إجراءات سريعة</h3>
        <div class="row" style="flex-wrap:wrap;gap:10px">
          <button class="btn btn-ghost" @click="router.push('/teachers')"><Icon name="plus" :size="16" /> إضافة أستاذ</button>
          <button class="btn btn-ghost" @click="router.push('/lectures')"><Icon name="plus" :size="16" /> رفع محاضرة</button>
          <button class="btn btn-ghost" @click="router.push('/booklets')"><Icon name="plus" :size="16" /> رفع ملزمة</button>
          <button class="btn btn-ghost" @click="router.push('/codes')"><Icon name="key" :size="16" /> إنشاء أكواد</button>
          <button class="btn btn-accent" @click="router.push('/payments')"><Icon name="card" :size="16" /> مراجعة المدفوعات</button>
        </div>
      </div>
    </template>
  </div>
</template>
