<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg } from '../services/api'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const students = ref([])
const grades = ref([])
const loading = ref(true)
const search = ref('')
const showModal = ref(false)
const editing = ref(null)
const form = ref({})
const saving = ref(false)

onMounted(async () => {
  grades.value = (await api.get('/grades')).data
  await load()
})

async function load() {
  loading.value = true
  try { students.value = (await api.get('/admin/students', { params: { q: search.value || undefined } })).data }
  finally { loading.value = false }
}

function openAdd() {
  editing.value = null
  form.value = { fullName: '', phone: '', age: 15, grade: 1, schoolName: '', password: '' }
  showModal.value = true
}
function openEdit(s) {
  editing.value = s
  form.value = { fullName: s.fullName, phone: s.phone, age: s.age, grade: s.grade, schoolName: s.schoolName, password: '' }
  showModal.value = true
}

async function save() {
  const f = form.value
  if (!f.fullName || !f.phone || !f.schoolName) return ui.error('يرجى تعبئة الحقول الأساسية')
  if (!editing.value && (!f.password || f.password.length < 4)) return ui.error('كلمة المرور 4 أحرف على الأقل')
  saving.value = true
  try {
    const payload = { ...f, age: Number(f.age), grade: Number(f.grade), password: f.password || 'temp1234' }
    if (editing.value) await api.put(`/admin/students/${editing.value.id}`, payload)
    else await api.post('/admin/students', payload)
    ui.success(editing.value ? 'تم تعديل الطالب' : 'تمت إضافة الطالب')
    showModal.value = false
    await load()
  } catch (e) { ui.error(errMsg(e)) }
  finally { saving.value = false }
}

async function toggleBlock(s) {
  try { await api.post(`/admin/students/${s.id}/block`); s.isBlocked = !s.isBlocked; ui.info(s.isBlocked ? 'تم حظر الطالب' : 'تم رفع الحظر') }
  catch { ui.error('تعذّر تنفيذ العملية') }
}
async function remove(s) {
  if (!confirm(`حذف الطالب ${s.fullName}؟`)) return
  try { await api.delete(`/admin/students/${s.id}`); students.value = students.value.filter((x) => x.id !== s.id); ui.success('تم الحذف') }
  catch { ui.error('تعذّر الحذف') }
}
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>إدارة الطلاب</h3><div class="sub">{{ students.length }} طالب مسجّل</div></div>
      <button class="btn btn-primary" @click="openAdd"><Icon name="plus" :size="16" /> إضافة طالب</button>
    </div>

    <div class="toolbar">
      <div class="search-box">
        <Icon name="search" :size="18" />
        <input v-model="search" class="input" placeholder="بحث بالاسم أو الهاتف..." @keyup.enter="load" />
      </div>
      <button class="btn btn-ghost" @click="load">بحث</button>
    </div>

    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="table-wrap">
      <table>
        <thead><tr><th>الاسم</th><th>الهاتف</th><th>العمر</th><th>المرحلة</th><th>المدرسة</th><th>الحالة</th><th>إجراءات</th></tr></thead>
        <tbody>
          <tr v-for="s in students" :key="s.id">
            <td><b>{{ s.fullName }}</b></td>
            <td>{{ s.phone }}</td>
            <td>{{ s.age }}</td>
            <td><span class="badge badge-grade">{{ s.gradeName }}</span></td>
            <td>{{ s.schoolName }}</td>
            <td><span class="badge" :class="s.isBlocked ? 'badge-danger' : 'badge-success'">{{ s.isBlocked ? 'محظور' : 'نشط' }}</span></td>
            <td>
              <div class="t-actions">
                <button class="btn-icon btn-ghost" title="تعديل" @click="openEdit(s)"><Icon name="edit" :size="16" /></button>
                <button class="btn-icon" :class="s.isBlocked ? 'btn-success' : 'btn-danger'" title="حظر" @click="toggleBlock(s)"><Icon name="block" :size="16" /></button>
                <button class="btn-icon btn-danger" title="حذف" @click="remove(s)"><Icon name="trash" :size="16" /></button>
              </div>
            </td>
          </tr>
          <tr v-if="!students.length"><td colspan="7" class="empty">لا يوجد طلاب</td></tr>
        </tbody>
      </table>
    </div>

    <Modal v-if="showModal" :title="editing ? 'تعديل بيانات طالب' : 'إضافة طالب'" @close="showModal=false">
      <div class="form-grid">
        <div class="field"><label>الاسم الثلاثي</label><input v-model="form.fullName" class="input" /></div>
        <div class="field"><label>رقم الهاتف</label><input v-model="form.phone" class="input" /></div>
        <div class="field"><label>العمر</label><input v-model="form.age" type="number" class="input" /></div>
        <div class="field"><label>المرحلة</label><select v-model="form.grade" class="select"><option v-for="g in grades" :key="g.value" :value="g.value">{{ g.name }}</option></select></div>
        <div class="field"><label>المدرسة</label><input v-model="form.schoolName" class="input" /></div>
        <div class="field"><label>كلمة المرور {{ editing ? '(اتركها فارغة لعدم التغيير)' : '' }}</label><input v-model="form.password" type="password" class="input" /></div>
      </div>
      <div class="modal-actions">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="saving" @click="save">حفظ</button>
      </div>
    </Modal>
  </div>
</template>
