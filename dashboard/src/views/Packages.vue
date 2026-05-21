<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg } from '../services/api'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const packages = ref([])
const grades = ref([])
const loading = ref(true)
const showModal = ref(false)
const editing = ref(null)
const form = ref({})
const saving = ref(false)

onMounted(async () => { grades.value = (await api.get('/grades')).data; await load() })
async function load() {
  loading.value = true
  try { packages.value = (await api.get('/packages')).data } finally { loading.value = false }
}
function blank() { return { name: '', grade: 1, subjectsCount: 6, durationDays: 120, price: 25000, description: '', items: [{ subjectName: '', teacherName: '' }] } }
function openAdd() { editing.value = null; form.value = blank(); showModal.value = true }
function openEdit(p) { editing.value = p; form.value = JSON.parse(JSON.stringify({ ...p, items: p.items?.length ? p.items : [{ subjectName: '', teacherName: '' }] })); showModal.value = true }
function addItem() { form.value.items.push({ subjectName: '', teacherName: '' }) }
function removeItem(i) { form.value.items.splice(i, 1) }
const fmt = (n) => new Intl.NumberFormat('ar-IQ').format(n)

async function save() {
  if (!form.value.name) return ui.error('اسم الباقة مطلوب')
  saving.value = true
  const payload = {
    ...form.value, grade: Number(form.value.grade), subjectsCount: Number(form.value.subjectsCount),
    durationDays: Number(form.value.durationDays), price: Number(form.value.price),
    items: form.value.items.filter((i) => i.subjectName)
  }
  try {
    if (editing.value) await api.put(`/admin/packages/${editing.value.id}`, payload)
    else await api.post('/admin/packages', payload)
    ui.success('تم الحفظ'); showModal.value = false; await load()
  } catch (e) { ui.error(errMsg(e)) } finally { saving.value = false }
}
async function remove(p) {
  if (!confirm(`إخفاء باقة ${p.name}؟`)) return
  try { await api.delete(`/admin/packages/${p.id}`); await load(); ui.success('تم الإخفاء') }
  catch { ui.error('تعذّر التنفيذ') }
}
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>إدارة الباقات</h3><div class="sub">الاشتراك للمرحلة كاملة</div></div>
      <button class="btn btn-primary" @click="openAdd"><Icon name="plus" :size="16" /> باقة جديدة</button>
    </div>
    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="grid" style="grid-template-columns:repeat(auto-fill,minmax(300px,1fr))">
      <div v-for="p in packages" :key="p.id" class="card pkg">
        <div class="row" style="justify-content:space-between">
          <b style="font-size:1.05rem">{{ p.name }}</b>
          <span class="badge badge-grade">{{ p.gradeName }}</span>
        </div>
        <div class="price">{{ fmt(p.price) }} <span>د.ع</span></div>
        <div class="row muted" style="gap:14px;font-size:.84rem">
          <span><Icon name="book" :size="14" /> {{ p.subjectsCount }} مواد</span>
          <span><Icon name="clock" :size="14" /> {{ p.durationDays }} يوم</span>
        </div>
        <div v-if="p.items?.length" class="items">
          <div v-for="(it,i) in p.items" :key="i" class="item">{{ it.subjectName }} — {{ it.teacherName }}</div>
        </div>
        <div class="t-actions" style="margin-top:auto">
          <button class="btn btn-ghost btn-sm" @click="openEdit(p)"><Icon name="edit" :size="14" /> تعديل</button>
          <button class="btn btn-danger btn-sm" @click="remove(p)"><Icon name="trash" :size="14" /> إخفاء</button>
        </div>
      </div>
      <div v-if="!packages.length" class="empty">لا توجد باقات</div>
    </div>

    <Modal v-if="showModal" :title="editing ? 'تعديل باقة' : 'باقة جديدة'" @close="showModal=false">
      <div class="form-grid">
        <div class="field"><label>اسم الباقة</label><input v-model="form.name" class="input" placeholder="اشتراك الثالث المتوسط" /></div>
        <div class="field"><label>المرحلة</label><select v-model="form.grade" class="select"><option v-for="g in grades" :key="g.value" :value="g.value">{{ g.name }}</option></select></div>
        <div class="field"><label>عدد المواد</label><input v-model="form.subjectsCount" type="number" class="input" /></div>
        <div class="field"><label>المدة (أيام)</label><input v-model="form.durationDays" type="number" class="input" /></div>
        <div class="field"><label>السعر (د.ع)</label><input v-model="form.price" type="number" class="input" /></div>
      </div>
      <div class="field"><label>الوصف</label><textarea v-model="form.description" class="input" rows="2"></textarea></div>
      <label style="font-size:.85rem;font-weight:700;color:#50455c">المواد والأساتذة</label>
      <div v-for="(it,i) in form.items" :key="i" class="row" style="margin:8px 0;gap:8px">
        <input v-model="it.subjectName" class="input" placeholder="المادة (الفيزياء)" />
        <input v-model="it.teacherName" class="input" placeholder="الأستاذ (أحمد)" />
        <button class="btn-icon btn-danger" @click="removeItem(i)"><Icon name="close" :size="15" /></button>
      </div>
      <button class="btn btn-ghost btn-sm" @click="addItem"><Icon name="plus" :size="14" /> إضافة مادة</button>
      <div class="modal-actions" style="margin-top:16px">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="saving" @click="save">حفظ</button>
      </div>
    </Modal>
  </div>
</template>

<style scoped>
.pkg { display: flex; flex-direction: column; gap: 10px; }
.price { font-size: 1.4rem; font-weight: 900; color: var(--primary); }
.price span { font-size: .8rem; color: var(--muted); font-weight: 600; }
.items { background: var(--surface-2); border-radius: 12px; padding: 10px 12px; display: flex; flex-direction: column; gap: 4px; }
.item { font-size: .82rem; color: #4a4053; }
</style>
