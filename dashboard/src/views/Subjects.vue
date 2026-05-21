<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg } from '../services/api'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const subjects = ref([])
const teachers = ref([])
const grades = ref([])
const loading = ref(true)
const showModal = ref(false)
const form = ref({})
const saving = ref(false)

onMounted(async () => {
  ;[grades.value, teachers.value] = [(await api.get('/grades')).data, (await api.get('/teachers')).data]
  await load()
})
async function load() {
  loading.value = true
  try { subjects.value = (await api.get('/admin/subjects')).data } finally { loading.value = false }
}
function openAdd() { form.value = { name: '', grade: 1, teacherId: null }; showModal.value = true }
async function save() {
  if (!form.value.name) return ui.error('اسم المادة مطلوب')
  saving.value = true
  try {
    await api.post('/admin/subjects', { ...form.value, grade: Number(form.value.grade), teacherId: form.value.teacherId || null })
    ui.success('تمت إضافة المادة'); showModal.value = false; await load()
  } catch (e) { ui.error(errMsg(e)) } finally { saving.value = false }
}
async function remove(s) {
  if (!confirm(`حذف مادة ${s.name}؟`)) return
  try { await api.delete(`/admin/subjects/${s.id}`); subjects.value = subjects.value.filter((x) => x.id !== s.id); ui.success('تم الحذف') }
  catch { ui.error('تعذّر الحذف') }
}
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>إدارة المواد</h3><div class="sub">{{ subjects.length }} مادة</div></div>
      <button class="btn btn-primary" @click="openAdd"><Icon name="plus" :size="16" /> إضافة مادة</button>
    </div>
    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="table-wrap">
      <table>
        <thead><tr><th>المادة</th><th>المرحلة</th><th>الأستاذ</th><th>إجراءات</th></tr></thead>
        <tbody>
          <tr v-for="s in subjects" :key="s.id">
            <td><b>{{ s.name }}</b></td>
            <td><span class="badge badge-grade">{{ s.gradeName }}</span></td>
            <td>{{ s.teacherName || '—' }}</td>
            <td><button class="btn-icon btn-danger" @click="remove(s)"><Icon name="trash" :size="16" /></button></td>
          </tr>
          <tr v-if="!subjects.length"><td colspan="4" class="empty">لا توجد مواد</td></tr>
        </tbody>
      </table>
    </div>

    <Modal v-if="showModal" title="إضافة مادة" @close="showModal=false">
      <div class="field"><label>اسم المادة</label><input v-model="form.name" class="input" placeholder="الفيزياء" /></div>
      <div class="form-grid">
        <div class="field"><label>المرحلة</label><select v-model="form.grade" class="select"><option v-for="g in grades" :key="g.value" :value="g.value">{{ g.name }}</option></select></div>
        <div class="field"><label>الأستاذ</label><select v-model="form.teacherId" class="select"><option :value="null">— بدون —</option><option v-for="t in teachers" :key="t.id" :value="t.id">{{ t.name }}</option></select></div>
      </div>
      <div class="modal-actions">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="saving" @click="save">حفظ</button>
      </div>
    </Modal>
  </div>
</template>
