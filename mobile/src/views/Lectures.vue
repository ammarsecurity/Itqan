<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg } from '../services/api'
import { fileUrl } from '../config'
import { useAuth } from '../stores/auth'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import BottomNav from '../components/BottomNav.vue'

const auth = useAuth()
const ui = useUI()
const loading = ref(true)
const locked = ref(false)
const content = ref(null)
const code = ref('')
const activating = ref(false)
const activeVideo = ref(null)

onMounted(load)

async function load() {
  loading.value = true
  try {
    const { data } = await api.get('/lectures')
    content.value = data
    locked.value = false
  } catch (e) {
    if (e.response?.status === 403) locked.value = true
    else ui.error('تعذّر تحميل المحاضرات')
  } finally { loading.value = false }
}

async function activate() {
  if (!code.value.trim()) return ui.error('أدخل كود التفعيل')
  activating.value = true
  try {
    await api.post('/subscriptions/activate', { code: code.value.trim() })
    await auth.refreshSubscription()
    ui.success('تم تفعيل اشتراكك بنجاح 🎉')
    code.value = ''
    await load()
  } catch (e) {
    ui.error(errMsg(e, 'الكود غير صالح أو الاشتراك غير مفعل'))
  } finally { activating.value = false }
}
</script>

<template>
  <div class="page">
    <header class="app-header">
      <img src="/logo.jpeg" class="header-logo" />
      <div><h1>المحاضرات</h1><div class="sub">{{ content?.packageName || 'محتوى مرحلتك الدراسية' }}</div></div>
    </header>

    <div class="page-scroll">
      <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>

      <!-- بوابة كود التفعيل -->
      <div v-else-if="locked" class="lock-screen section">
        <div class="lock-ico"><Icon name="lock" :size="40" /></div>
        <h2>أدخل كود التفعيل</h2>
        <p class="muted">لفتح المحاضرات والملفات والاختبارات، أدخل كود التفعيل الذي وصلك بعد تأكيد الاشتراك.</p>
        <input v-model="code" class="input code-input" placeholder="NOOR-XXXX-XXXX" @keyup.enter="activate" />
        <button class="btn btn-primary" :disabled="activating" @click="activate">
          <span v-if="!activating">تفعيل الآن</span>
          <span v-else class="spinner" style="width:20px;height:20px;border-width:2px"></span>
        </button>
        <router-link to="/subscriptions" class="btn btn-ghost">لا يوجد لديك كود؟ اشترك الآن</router-link>
      </div>

      <!-- المحتوى بعد التفعيل -->
      <template v-else-if="content">
        <div class="section">
          <div class="active-pill"><Icon name="check" :size="16" /> اشتراك فعّال — {{ content.gradeName }}</div>

          <div v-for="s in content.subjects" :key="s.subjectId" class="subj-block">
            <div class="subj-title"><Icon name="play" :size="18" /> {{ s.subjectName }}</div>
            <div class="lec-list">
              <div v-for="l in s.lectures" :key="l.id" class="lec-card" @click="activeVideo = l">
                <div class="lec-thumb"><Icon name="play" :size="22" /></div>
                <div style="flex:1">
                  <strong>{{ l.title }}</strong>
                  <p v-if="l.description" class="muted">{{ l.description }}</p>
                </div>
              </div>
            </div>
          </div>

          <!-- ملازم المرحلة -->
          <div v-if="content.booklets?.length" class="subj-block">
            <div class="subj-title"><Icon name="book" :size="18" /> الملازم والملفات</div>
            <div class="lec-list">
              <a v-for="b in content.booklets" :key="b.id" class="lec-card" :href="b.fileUrl ? fileUrl(b.fileUrl) : '#'" target="_blank">
                <div class="lec-thumb file"><Icon name="doc" :size="20" /></div>
                <div style="flex:1"><strong>{{ b.title }}</strong><p class="muted">{{ b.subjectName }}</p></div>
                <Icon name="download" :size="18" />
              </a>
            </div>
          </div>

          <div v-if="!content.subjects?.length && !content.booklets?.length" class="empty">
            لم تتم إضافة محاضرات لمرحلتك بعد
          </div>
        </div>
      </template>
    </div>

    <!-- مشغّل الفيديو -->
    <div v-if="activeVideo" class="modal-backdrop" @click.self="activeVideo=null">
      <div class="modal">
        <div class="modal-handle"></div>
        <div class="between" style="margin-bottom:12px">
          <h3 style="margin:0">{{ activeVideo.title }}</h3>
          <button class="header-btn" style="background:var(--primary-50);color:var(--primary)" @click="activeVideo=null"><Icon name="close" :size="18" /></button>
        </div>
        <video v-if="activeVideo.videoUrl" :src="fileUrl(activeVideo.videoUrl)" controls autoplay class="player"></video>
        <p v-else class="empty">الفيديو غير متوفر</p>
        <p v-if="activeVideo.description" class="muted" style="margin-top:10px">{{ activeVideo.description }}</p>
        <a v-if="activeVideo.fileUrl" :href="fileUrl(activeVideo.fileUrl)" target="_blank" class="btn btn-ghost" style="margin-top:12px">
          <Icon name="download" :size="16" /> تحميل ملف المحاضرة
        </a>
      </div>
    </div>

    <BottomNav />
  </div>
</template>

<style scoped>
.lock-screen { text-align:center; display:flex; flex-direction:column; align-items:center; gap:12px; padding-top:40px; }
.lock-ico { width:90px; height:90px; border-radius:28px; background:var(--grad); color:#fff; display:grid; place-items:center; box-shadow:var(--shadow-lg); margin-bottom:6px; }
.lock-screen h2 { font-size:1.3rem; font-weight:900; }
.lock-screen p { max-width:300px; line-height:1.7; font-size:.9rem; }
.code-input { text-align:center; letter-spacing:2px; font-weight:800; font-size:1.05rem; max-width:320px; }
.lock-screen .btn { max-width:320px; }
.active-pill { display:inline-flex; align-items:center; gap:6px; background:#e6f6ee; color:var(--success); font-weight:800; font-size:.84rem; padding:8px 14px; border-radius:999px; margin-bottom:16px; }
.subj-block { margin-bottom:20px; }
.subj-title { display:flex; align-items:center; gap:8px; font-weight:800; font-size:1rem; margin-bottom:10px; color:var(--primary); }
.lec-list { display:flex; flex-direction:column; gap:10px; }
.lec-card { display:flex; align-items:center; gap:12px; background:var(--surface); border-radius:14px; padding:12px; box-shadow:var(--shadow-sm); cursor:pointer; transition:transform .12s; }
.lec-card:active { transform:scale(.98); }
.lec-thumb { width:52px; height:52px; border-radius:13px; background:var(--grad); color:#fff; display:grid; place-items:center; flex-shrink:0; }
.lec-thumb.file { background:var(--grad-accent); color:#5a3a00; }
.lec-card strong { font-size:.9rem; }
.lec-card .muted { font-size:.76rem; margin-top:2px; }
.player { width:100%; border-radius:14px; background:#000; max-height:60vh; }
</style>
