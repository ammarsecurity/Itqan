<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg, uploadFile } from '../services/api'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'
import Avatar from '../components/Avatar.vue'

const ui = useUI()
const teachers = ref([])
const loading = ref(true)
const showModal = ref(false)
const editing = ref(null)
const form = ref({})
const saving = ref(false)
const uploading = ref(false)
const fileInput = ref(null)

onMounted(load)
async function load() {
  loading.value = true
  try { teachers.value = (await api.get('/teachers')).data } finally { loading.value = false }
}
function openAdd() { editing.value = null; form.value = { name: '', specialization: '', imageUrl: '', bio: '' }; showModal.value = true }
function openEdit(t) { editing.value = t; form.value = { ...t }; showModal.value = true }

async function pickImage(e) {
  const file = e.target.files?.[0]; if (!file) return
  uploading.value = true
  try { form.value.imageUrl = await uploadFile(file, 'teachers'); ui.success('تم رفع الصورة') }
  catch { ui.error('تعذّر رفع الصورة') } finally { uploading.value = false }
}
async function save() {
  if (!form.value.name || !form.value.specialization) return ui.error('الاسم والاختصاص مطلوبان')
  saving.value = true
  try {
    if (editing.value) await api.put(`/admin/teachers/${editing.value.id}`, form.value)
    else await api.post('/admin/teachers', form.value)
    ui.success('تم الحفظ'); showModal.value = false; await load()
  } catch (e) { ui.error(errMsg(e)) } finally { saving.value = false }
}
async function remove(t) {
  if (!confirm(`حذف ${t.name}؟`)) return
  try { await api.delete(`/admin/teachers/${t.id}`); teachers.value = teachers.value.filter((x) => x.id !== t.id); ui.success('تم الحذف') }
  catch { ui.error('تعذّر الحذف') }
}
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>إدارة الأساتذة</h3><div class="sub">{{ teachers.length }} أستاذ</div></div>
      <button class="btn btn-primary" @click="openAdd"><Icon name="plus" :size="16" /> إضافة أستاذ</button>
    </div>

    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="grid" style="grid-template-columns:repeat(auto-fill,minmax(260px,1fr))">
      <div v-for="t in teachers" :key="t.id" class="card teacher-card">
        <Avatar :src="t.imageUrl" :name="t.name" :size="64" />
        <div style="flex:1">
          <b>{{ t.name }}</b>
          <div class="badge badge-grade" style="margin-top:4px">{{ t.specialization }}</div>
        </div>
        <div class="t-actions">
          <button class="btn-icon btn-ghost" @click="openEdit(t)"><Icon name="edit" :size="15" /></button>
          <button class="btn-icon btn-danger" @click="remove(t)"><Icon name="trash" :size="15" /></button>
        </div>
      </div>
      <div v-if="!teachers.length" class="empty">لا يوجد أساتذة</div>
    </div>

    <Modal v-if="showModal" :title="editing ? 'تعديل أستاذ' : 'إضافة أستاذ'" @close="showModal=false">
      <div class="center" style="margin-bottom:14px">
        <Avatar :src="form.imageUrl" :name="form.name" :size="80" style="margin:0 auto 10px" />
        <input ref="fileInput" type="file" accept="image/*" hidden @change="pickImage" />
        <button class="btn btn-ghost btn-sm" :disabled="uploading" @click="fileInput.click()">
          <Icon name="upload" :size="15" /> {{ uploading ? 'جارٍ الرفع...' : 'رفع صورة' }}
        </button>
      </div>
      <div class="field"><label>اسم الأستاذ</label><input v-model="form.name" class="input" placeholder="الأستاذ أحمد" /></div>
      <div class="field"><label>الاختصاص</label><input v-model="form.specialization" class="input" placeholder="أستاذ الفيزياء" /></div>
      <div class="field"><label>نبذة (اختياري)</label><textarea v-model="form.bio" class="input" rows="2"></textarea></div>
      <div class="modal-actions">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="saving" @click="save">حفظ</button>
      </div>
    </Modal>
  </div>
</template>

<style scoped>
.teacher-card { display: flex; align-items: center; gap: 12px; }
.teacher-card b { font-size: 1rem; }
</style>
