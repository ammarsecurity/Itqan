<script setup>
import { ref, onMounted, computed } from 'vue'
import api from '../services/api'
import { fileUrl } from '../config'
import { useUI } from '../stores/ui'
import { useAuth } from '../stores/auth'
import PageHeader from '../components/PageHeader.vue'
import BottomNav from '../components/BottomNav.vue'
import Icon from '../components/Icon.vue'

const ui = useUI()
const auth = useAuth()
const booklets = ref([])
const grades = ref([])
const activeGrade = ref(null)
const loading = ref(true)

onMounted(async () => {
  try {
    const [b, g] = await Promise.all([api.get('/booklets'), api.get('/grades')])
    booklets.value = b.data
    grades.value = g.data
  } finally { loading.value = false }
})

const filtered = computed(() =>
  activeGrade.value ? booklets.value.filter((b) => b.grade === activeGrade.value) : booklets.value
)

function open(b) {
  if (b.requiresSubscription && !auth.isSubscribed) {
    return ui.error('هذه الملزمة تتطلب اشتراكاً فعّالاً')
  }
  if (b.fileUrl) window.open(fileUrl(b.fileUrl), '_blank')
  else ui.info('الملف غير متوفر حالياً')
}
</script>

<template>
  <div class="page">
    <PageHeader title="الملازم" sub="ملازم دراسية لكل المراحل" />
    <div class="page-scroll">
      <div class="scroll-x" style="padding-top:12px">
        <button class="chip" :class="{ active: !activeGrade }" @click="activeGrade = null">الكل</button>
        <button v-for="g in grades" :key="g.value" class="chip" :class="{ active: activeGrade === g.value }"
          @click="activeGrade = g.value">{{ g.name }}</button>
      </div>

      <div class="section">
        <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
        <div v-else class="bk-grid">
          <div v-for="b in filtered" :key="b.id" class="booklet-card">
            <div class="bk-cover" :style="b.imageUrl ? { backgroundImage:`url(${fileUrl(b.imageUrl)})` } : {}">
              <Icon v-if="!b.imageUrl" name="book" :size="36" />
              <span v-if="b.requiresSubscription && !auth.isSubscribed" class="lock-badge"><Icon name="lock" :size="13" /></span>
            </div>
            <div class="bk-info">
              <strong>{{ b.title }}</strong>
              <span class="muted">{{ b.subjectName }}</span>
              <span class="badge badge-grade">{{ b.gradeName }}</span>
            </div>
            <button class="btn btn-ghost btn-sm btn-block" @click="open(b)">
              <Icon name="download" :size="16" /> عرض / تحميل
            </button>
          </div>
        </div>
        <div v-if="!loading && !filtered.length" class="empty">لا توجد ملازم في هذه المرحلة</div>
      </div>
    </div>
    <BottomNav />
  </div>
</template>

<style scoped>
.bk-grid { display:grid; grid-template-columns:1fr 1fr; gap:12px; }
.booklet-card { background:var(--surface); border-radius:var(--radius); padding:10px; box-shadow:var(--shadow-sm); display:flex; flex-direction:column; gap:8px; }
.bk-cover { height:120px; border-radius:13px; background: var(--primary-50) center/cover no-repeat; display:grid; place-items:center; color:var(--primary-300); position:relative; }
.lock-badge { position:absolute; top:8px; inset-inline-end:8px; width:26px; height:26px; border-radius:8px; background:rgba(0,0,0,.55); color:#fff; display:grid; place-items:center; }
.bk-info { display:flex; flex-direction:column; gap:4px; }
.bk-info strong { font-size:.88rem; }
.bk-info .muted { font-size:.76rem; }
.bk-info .badge { align-self:flex-start; }
</style>
