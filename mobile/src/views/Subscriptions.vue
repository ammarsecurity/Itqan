<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import api from '../services/api'
import { useAuth } from '../stores/auth'
import Icon from '../components/Icon.vue'
import BottomNav from '../components/BottomNav.vue'

const router = useRouter()
const auth = useAuth()
const packages = ref([])
const loading = ref(true)

onMounted(async () => {
  try { packages.value = (await api.get('/packages')).data } finally { loading.value = false }
})

const fmt = (n) => new Intl.NumberFormat('ar-IQ').format(n)
</script>

<template>
  <div class="page">
    <header class="app-header">
      <img src="/logo.jpeg" class="header-logo" />
      <div><h1>الاشتراكات</h1><div class="sub">باقات تعليمية لكل مرحلة</div></div>
    </header>

    <div class="page-scroll section">
      <div v-if="auth.isSubscribed" class="card active-note">
        <Icon name="check" :size="20" />
        <span>أنت مشترك حالياً في <b>{{ auth.subscription.packageName }}</b> — متبقٍ {{ auth.subscription.daysRemaining }} يوم</span>
      </div>

      <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>

      <div v-else class="list">
        <div v-for="p in packages" :key="p.id" class="pkg-card">
          <div class="pkg-head">
            <div>
              <h3>{{ p.name }}</h3>
              <span class="badge badge-grade">{{ p.gradeName }}</span>
            </div>
            <div class="price">
              <strong>{{ fmt(p.price) }}</strong>
              <span>د.ع</span>
            </div>
          </div>

          <p v-if="p.description" class="muted desc">{{ p.description }}</p>

          <div class="pkg-meta">
            <div class="meta-item"><Icon name="book" :size="16" /> {{ p.subjectsCount }} مواد</div>
            <div class="meta-item"><Icon name="clock" :size="16" /> {{ p.durationDays }} يوم</div>
          </div>

          <div class="teachers-list" v-if="p.items?.length">
            <div class="tl-title">المواد والأساتذة:</div>
            <div v-for="(it, i) in p.items" :key="i" class="tl-item">
              <Icon name="check" :size="14" /> <span>{{ it.subjectName }}</span> — <b>{{ it.teacherName }}</b>
            </div>
          </div>

          <div class="note-full"><Icon name="star" :size="13" /> الاشتراك للمرحلة كاملة (لا يوجد اشتراك لمادة منفردة)</div>

          <button class="btn btn-accent" @click="router.push(`/payment/${p.id}`)">
            <Icon name="crown" :size="18" /> اشترك الآن
          </button>
        </div>
        <div v-if="!packages.length" class="empty">لا توجد باقات متاحة حالياً</div>
      </div>
    </div>
    <BottomNav />
  </div>
</template>

<style scoped>
.active-note { display:flex; align-items:center; gap:10px; background:#e6f6ee; color:var(--success); font-size:.86rem; font-weight:700; margin-bottom:14px; box-shadow:none; }
.list { display:flex; flex-direction:column; gap:16px; }
.pkg-card { background:var(--surface); border-radius:var(--radius-lg); padding:18px; box-shadow:var(--shadow); border:1.5px solid var(--line); }
.pkg-head { display:flex; justify-content:space-between; align-items:flex-start; margin-bottom:10px; }
.pkg-head h3 { font-size:1.15rem; font-weight:900; margin-bottom:6px; }
.price { text-align:center; background:var(--primary-50); border-radius:14px; padding:8px 14px; }
.price strong { font-size:1.25rem; color:var(--primary); display:block; line-height:1; }
.price span { font-size:.72rem; color:var(--muted); }
.desc { font-size:.84rem; margin-bottom:12px; line-height:1.6; }
.pkg-meta { display:flex; gap:10px; margin-bottom:14px; }
.meta-item { flex:1; display:flex; align-items:center; justify-content:center; gap:6px; background:var(--surface-2); border:1px solid var(--line); border-radius:12px; padding:9px; font-size:.82rem; font-weight:700; color:#5b5066; }
.teachers-list { background:var(--surface-2); border-radius:14px; padding:12px 14px; margin-bottom:12px; }
.tl-title { font-size:.8rem; font-weight:800; margin-bottom:8px; color:#50455c; }
.tl-item { display:flex; align-items:center; gap:6px; font-size:.84rem; color:#4a4053; padding:3px 0; }
.tl-item :deep(svg) { color:var(--success); flex-shrink:0; }
.note-full { display:flex; align-items:center; gap:6px; font-size:.74rem; color:var(--accent-600); background:#fdf6ea; border-radius:10px; padding:8px 10px; margin-bottom:14px; font-weight:700; }
</style>
