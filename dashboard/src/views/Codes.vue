<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg } from '../services/api'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const codes = ref([])
const packages = ref([])
const loading = ref(true)
const showModal = ref(false)
const form = ref({ packageId: null, count: 10, durationDays: null })
const generating = ref(false)

onMounted(async () => {
  packages.value = (await api.get('/packages')).data
  if (packages.value[0]) form.value.packageId = packages.value[0].id
  await load()
})
async function load() {
  loading.value = true
  try { codes.value = (await api.get('/admin/codes')).data } finally { loading.value = false }
}
async function generate() {
  if (!form.value.packageId) return ui.error('اختر الباقة')
  generating.value = true
  try {
    const payload = { packageId: Number(form.value.packageId), count: Number(form.value.count), durationDays: form.value.durationDays ? Number(form.value.durationDays) : null }
    const { data } = await api.post('/admin/codes/generate', payload)
    ui.success(`تم توليد ${data.length} كود`)
    showModal.value = false
    await load()
  } catch (e) { ui.error(errMsg(e)) } finally { generating.value = false }
}
function copy(code) { navigator.clipboard?.writeText(code); ui.info('تم نسخ الكود') }
const fmt = (d) => new Date(d).toLocaleDateString('ar-IQ')
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>أكواد التفعيل</h3><div class="sub">{{ codes.filter(c=>!c.isUsed).length }} كود غير مستخدم</div></div>
      <button class="btn btn-primary" @click="showModal=true"><Icon name="key" :size="16" /> إنشاء أكواد</button>
    </div>

    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="table-wrap">
      <table>
        <thead><tr><th>الكود</th><th>الباقة</th><th>المدة</th><th>الحالة</th><th>تاريخ الإنشاء</th><th>نسخ</th></tr></thead>
        <tbody>
          <tr v-for="c in codes" :key="c.id">
            <td><span class="code-cell">{{ c.code }}</span></td>
            <td>{{ c.packageName }}</td>
            <td>{{ c.durationDays }} يوم</td>
            <td><span class="badge" :class="c.isUsed ? 'badge-muted' : 'badge-success'">{{ c.isUsed ? 'مستخدم' : 'متاح' }}</span></td>
            <td>{{ fmt(c.createdAt) }}</td>
            <td><button class="btn-icon btn-ghost" @click="copy(c.code)"><Icon name="copy" :size="15" /></button></td>
          </tr>
          <tr v-if="!codes.length"><td colspan="6" class="empty">لا توجد أكواد</td></tr>
        </tbody>
      </table>
    </div>

    <Modal v-if="showModal" title="إنشاء أكواد تفعيل" @close="showModal=false">
      <div class="field"><label>الباقة</label><select v-model="form.packageId" class="select"><option v-for="p in packages" :key="p.id" :value="p.id">{{ p.name }} ({{ p.gradeName }})</option></select></div>
      <div class="form-grid">
        <div class="field"><label>عدد الأكواد</label><input v-model="form.count" type="number" min="1" max="500" class="input" /></div>
        <div class="field"><label>المدة (أيام) — اختياري</label><input v-model="form.durationDays" type="number" class="input" placeholder="حسب الباقة" /></div>
      </div>
      <p class="muted" style="font-size:.8rem">سيتم تحديد مدة كل اشتراك تلقائياً من الباقة ما لم تُحدد قيمة هنا.</p>
      <div class="modal-actions">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="generating" @click="generate">توليد</button>
      </div>
    </Modal>
  </div>
</template>

<style scoped>
.code-cell { font-weight: 800; letter-spacing: 1px; color: var(--primary); background: var(--primary-50); padding: 4px 10px; border-radius: 8px; }
</style>
