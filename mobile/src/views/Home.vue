<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import api from '../services/api'
import { useAuth } from '../stores/auth'
import { fileUrl } from '../config'
import Icon from '../components/Icon.vue'
import Avatar from '../components/Avatar.vue'
import BottomNav from '../components/BottomNav.vue'

const router = useRouter()
const auth = useAuth()
const teachers = ref([])
const booklets = ref([])
const loading = ref(true)

onMounted(async () => {
  try {
    const [t, b] = await Promise.all([api.get('/teachers'), api.get('/booklets')])
    teachers.value = t.data
    booklets.value = b.data.slice(0, 6)
  } finally { loading.value = false }
  auth.refreshSubscription()
})
</script>

<template>
  <div class="page">
    <header class="app-header">
      <img src="/logo.jpeg" class="header-logo" />
      <div>
        <h1>منصة النور</h1>
        <div class="sub">أهلاً، {{ auth.user?.fullName?.split(' ')[0] }} 👋</div>
      </div>
      <div class="spacer"></div>
      <button class="header-btn" @click="router.push('/notifications')">
        <Icon name="bell" :size="20" />
        <span v-if="auth.unread" class="nav-dot" style="inset-inline-end:8px;top:8px"></span>
      </button>
    </header>

    <div class="page-scroll">
      <!-- بانر حالة الاشتراك -->
      <div class="section" style="padding-bottom:4px">
        <div class="sub-banner" :class="auth.isSubscribed ? 'on' : 'off'">
          <div class="sb-icon"><Icon :name="auth.isSubscribed ? 'check' : 'crown'" :size="24" /></div>
          <div class="sb-text">
            <strong v-if="auth.isSubscribed">اشتراكك فعّال ✓</strong>
            <strong v-else>لا يوجد اشتراك فعّال</strong>
            <span v-if="auth.isSubscribed">{{ auth.subscription.packageName }} — متبقٍ {{ auth.subscription.daysRemaining }} يوم</span>
            <span v-else>اشترك الآن للوصول إلى المحاضرات والملازم</span>
          </div>
          <button v-if="auth.isSubscribed" class="btn-sm btn-ghost" @click="router.push('/lectures')">المحاضرات</button>
          <button v-else class="btn-sm btn-accent" @click="router.push('/subscriptions')">اشترك</button>
        </div>
      </div>

      <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>

      <template v-else>
        <!-- الأساتذة -->
        <div class="section-head" style="padding:0 16px"><h2><Icon name="teacher" :size="20" /> الأساتذة</h2>
          <span class="more" @click="router.push('/teachers')">عرض الكل</span></div>
        <div class="scroll-x">
          <div v-for="t in teachers" :key="t.id" class="teacher-card">
            <Avatar :src="t.imageUrl" :name="t.name" :size="68" />
            <strong>{{ t.name }}</strong>
            <span class="muted">{{ t.specialization }}</span>
          </div>
          <div v-if="!teachers.length" class="muted" style="padding:20px">لا يوجد أساتذة بعد</div>
        </div>

        <!-- الملازم -->
        <div class="section-head" style="padding:14px 16px 0"><h2><Icon name="book" :size="20" /> الملازم</h2>
          <span class="more" @click="router.push('/booklets')">عرض الكل</span></div>
        <div class="section" style="padding-top:12px">
          <div class="booklet-grid">
            <div v-for="b in booklets" :key="b.id" class="booklet-card">
              <div class="bk-cover" :style="b.imageUrl ? { backgroundImage:`url(${fileUrl(b.imageUrl)})` } : {}">
                <Icon v-if="!b.imageUrl" name="book" :size="34" />
              </div>
              <strong>{{ b.title }}</strong>
              <span class="badge badge-grade">{{ b.gradeName }}</span>
            </div>
          </div>
          <div v-if="!booklets.length" class="empty">لا توجد ملازم متاحة بعد</div>
        </div>
      </template>
    </div>

    <BottomNav />
  </div>
</template>

<style scoped>
.sub-banner { display:flex; align-items:center; gap:12px; padding:16px; border-radius: var(--radius-lg); color:#fff; box-shadow: var(--shadow); }
.sub-banner.on { background: linear-gradient(135deg,#2e9e6b,#1f7d52); }
.sub-banner.off { background: var(--grad); }
.sb-icon { width:46px; height:46px; border-radius:14px; background:rgba(255,255,255,.2); display:grid; place-items:center; flex-shrink:0; }
.sb-text { flex:1; display:flex; flex-direction:column; line-height:1.4; }
.sb-text strong { font-size:1rem; }
.sb-text span { font-size:.78rem; opacity:.9; }
.sub-banner .btn-sm { flex-shrink:0; }

.teacher-card { background:var(--surface); border-radius:var(--radius); padding:16px 12px; display:flex; flex-direction:column; align-items:center; gap:8px; text-align:center; min-width:124px; box-shadow:var(--shadow-sm); }
.teacher-card strong { font-size:.9rem; }
.teacher-card .muted { font-size:.74rem; }

.booklet-grid { display:grid; grid-template-columns:1fr 1fr; gap:12px; }
.booklet-card { background:var(--surface); border-radius:var(--radius); padding:10px; box-shadow:var(--shadow-sm); display:flex; flex-direction:column; gap:8px; }
.bk-cover { height:104px; border-radius:13px; background: var(--primary-50) center/cover no-repeat; display:grid; place-items:center; color:var(--primary-300); }
.booklet-card strong { font-size:.86rem; }
</style>
