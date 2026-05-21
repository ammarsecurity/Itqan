<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg, uploadFile } from '../services/api'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const lectures = ref([])
const subjects = ref([])
const grades = ref([])
const loading = ref(true)
const showModal = ref(false)
const form = ref({})
const saving = ref(false)
const uploadingVideo = ref(false)
const uploadingFile = ref(false)
const videoInput = ref(null)
const fileInput = ref(null)

onMounted(async () => {
  ;[grades.value, subjects.value] = [(await api.get('/grades')).data, (await api.get('/admin/subjects')).data]
  await load()
})
async function load() {
  loading.value = true
  try { lectures.value = (await api.get('/admin/lectures')).data } finally { loading.value = false }
}
function openAdd() {
  form.value = { title: '', description: '', subjectId: subjects.value[0]?.id || null, grade: subjects.value[0]?.grade || 1, videoUrl: '', fileUrl: '', orderIndex: 0 }
  showModal.value = true
}
function onSubjectChange() {
  const s = subjects.value.find((x) => x.id === Number(form.value.subjectId))
  if (s) form.value.grade = s.grade
}
async function upVideo(e) {
  const f = e.target.files?.[0]; if (!f) return
  uploadingVideo.value = true
  try { form.value.videoUrl = await uploadFile(f, 'videos'); ui.success('تم رفع الفيديو') }
  catch { ui.error('تعذّر رفع الفيديو') } finally { uploadingVideo.value = false }
}
async function upFile(e) {
  const f = e.target.files?.[0]; if (!f) return
  uploadingFile.value = true
  try { form.value.fileUrl = await uploadFile(f, 'lecture-files'); ui.success('تم رفع الملف') }
  catch { ui.error('تعذّر رفع الملف') } finally { uploadingFile.value = false }
}
async function save() {
  if (!form.value.title || !form.value.subjectId) return ui.error('العنوان والمادة مطلوبان')
  saving.value = true
  try {
    await api.post('/admin/lectures', { ...form.value, subjectId: Number(form.value.subjectId), grade: Number(form.value.grade), orderIndex: Number(form.value.orderIndex) })
    ui.success('تمت إضافة المحاضرة وإشعار الطلاب'); showModal.value = false; await load()
  } catch (e) { ui.error(errMsg(e)) } finally { saving.value = false }
}
async function remove(l) {
  if (!confirm(`حذف محاضرة ${l.title}؟`)) return
  try { await api.delete(`/admin/lectures/${l.id}`); lectures.value = lectures.value.filter((x) => x.id !== l.id); ui.success('تم الحذف') }
  catch { ui.error('تعذّر الحذف') }
}
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>إدارة المحاضرات</h3><div class="sub">{{ lectures.length }} محاضرة</div></div>
      <button class="btn btn-primary" @click="openAdd"><Icon name="plus" :size="16" /> رفع محاضرة</button>
    </div>
    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="table-wrap">
      <table>
        <thead><tr><th>العنوان</th><th>المادة</th><th>المرحلة</th><th>فيديو</th><th>ملف</th><th>إجراءات</th></tr></thead>
        <tbody>
          <tr v-for="l in lectures" :key="l.id">
            <td><b>{{ l.title }}</b></td>
            <td>{{ l.subjectName }}</td>
            <td><span class="badge badge-grade">{{ l.gradeName }}</span></td>
            <td><span class="badge" :class="l.videoUrl ? 'badge-success':'badge-muted'">{{ l.videoUrl ? 'متوفر':'لا' }}</span></td>
            <td><span class="badge" :class="l.fileUrl ? 'badge-success':'badge-muted'">{{ l.fileUrl ? 'متوفر':'لا' }}</span></td>
            <td><button class="btn-icon btn-danger" @click="remove(l)"><Icon name="trash" :size="16" /></button></td>
          </tr>
          <tr v-if="!lectures.length"><td colspan="6" class="empty">لا توجد محاضرات</td></tr>
        </tbody>
      </table>
    </div>

    <Modal v-if="showModal" title="رفع محاضرة جديدة" @close="showModal=false">
      <div class="field"><label>عنوان المحاضرة</label><input v-model="form.title" class="input" /></div>
      <div class="form-grid">
        <div class="field"><label>المادة</label><select v-model="form.subjectId" class="select" @change="onSubjectChange"><option v-for="s in subjects" :key="s.id" :value="s.id">{{ s.name }} ({{ s.gradeName }})</option></select></div>
        <div class="field"><label>الترتيب</label><input v-model="form.orderIndex" type="number" class="input" /></div>
      </div>
      <div class="field"><label>الوصف</label><textarea v-model="form.description" class="input" rows="2"></textarea></div>
      <div class="form-grid">
        <div class="field">
          <label>فيديو المحاضرة</label>
          <input ref="videoInput" type="file" accept="video/*" hidden @change="upVideo" />
          <button class="btn btn-ghost btn-block" style="width:100%" :disabled="uploadingVideo" @click="videoInput.click()">
            <Icon name="upload" :size="15" /> {{ uploadingVideo ? 'جارٍ الرفع...' : (form.videoUrl ? 'تم ✓ (تغيير)' : 'رفع فيديو') }}
          </button>
        </div>
        <div class="field">
          <label>ملف تعليمي</label>
          <input ref="fileInput" type="file" accept=".pdf,.doc,.docx" hidden @change="upFile" />
          <button class="btn btn-ghost btn-block" style="width:100%" :disabled="uploadingFile" @click="fileInput.click()">
            <Icon name="upload" :size="15" /> {{ uploadingFile ? 'جارٍ الرفع...' : (form.fileUrl ? 'تم ✓ (تغيير)' : 'رفع ملف') }}
          </button>
        </div>
      </div>
      <p class="muted" style="font-size:.78rem;margin-bottom:10px">يمكنك أيضاً لصق رابط فيديو خارجي:</p>
      <div class="field"><input v-model="form.videoUrl" class="input" placeholder="https://..." /></div>
      <div class="modal-actions">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="saving" @click="save">حفظ ونشر</button>
      </div>
    </Modal>
  </div>
</template>
