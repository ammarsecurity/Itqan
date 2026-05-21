<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg, uploadFile } from '../services/api'
import { fileUrl } from '../config'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const booklets = ref([])
const grades = ref([])
const loading = ref(true)
const showModal = ref(false)
const form = ref({})
const saving = ref(false)
const upImg = ref(false)
const upFile = ref(false)
const imgInput = ref(null)
const fileInput = ref(null)

onMounted(async () => { grades.value = (await api.get('/grades')).data; await load() })
async function load() {
  loading.value = true
  try { booklets.value = (await api.get('/booklets')).data } finally { loading.value = false }
}
function openAdd() { form.value = { title: '', subjectName: '', grade: 1, imageUrl: '', fileUrl: '', requiresSubscription: true }; showModal.value = true }
async function pickImg(e) { const f = e.target.files?.[0]; if (!f) return; upImg.value = true; try { form.value.imageUrl = await uploadFile(f, 'booklets'); ui.success('تم رفع الصورة') } catch { ui.error('فشل الرفع') } finally { upImg.value = false } }
async function pickFile(e) { const f = e.target.files?.[0]; if (!f) return; upFile.value = true; try { form.value.fileUrl = await uploadFile(f, 'booklets'); ui.success('تم رفع الملف') } catch { ui.error('فشل الرفع') } finally { upFile.value = false } }
async function save() {
  if (!form.value.title || !form.value.subjectName) return ui.error('العنوان والمادة مطلوبان')
  saving.value = true
  try { await api.post('/admin/booklets', { ...form.value, grade: Number(form.value.grade) }); ui.success('تمت إضافة الملزمة'); showModal.value = false; await load() }
  catch (e) { ui.error(errMsg(e)) } finally { saving.value = false }
}
async function remove(b) {
  if (!confirm(`حذف ${b.title}؟`)) return
  try { await api.delete(`/admin/booklets/${b.id}`); booklets.value = booklets.value.filter((x) => x.id !== b.id); ui.success('تم الحذف') }
  catch { ui.error('تعذّر الحذف') }
}
</script>

<template>
  <div>
    <div class="page-head">
      <div><h3>إدارة الملازم</h3><div class="sub">{{ booklets.length }} ملزمة</div></div>
      <button class="btn btn-primary" @click="openAdd"><Icon name="plus" :size="16" /> رفع ملزمة</button>
    </div>
    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="grid" style="grid-template-columns:repeat(auto-fill,minmax(220px,1fr))">
      <div v-for="b in booklets" :key="b.id" class="card bk">
        <div class="bk-cover" :style="b.imageUrl ? { backgroundImage:`url(${fileUrl(b.imageUrl)})` } : {}">
          <Icon v-if="!b.imageUrl" name="book" :size="32" />
        </div>
        <b>{{ b.title }}</b>
        <div class="row" style="justify-content:space-between">
          <span class="badge badge-grade">{{ b.gradeName }}</span>
          <span class="muted" style="font-size:.8rem">{{ b.subjectName }}</span>
        </div>
        <div class="t-actions">
          <a v-if="b.fileUrl" :href="fileUrl(b.fileUrl)" target="_blank" class="btn-icon btn-ghost"><Icon name="eye" :size="15" /></a>
          <button class="btn-icon btn-danger" @click="remove(b)"><Icon name="trash" :size="15" /></button>
        </div>
      </div>
      <div v-if="!booklets.length" class="empty">لا توجد ملازم</div>
    </div>

    <Modal v-if="showModal" title="رفع ملزمة" @close="showModal=false">
      <div class="form-grid">
        <div class="field"><label>اسم الملزمة</label><input v-model="form.title" class="input" placeholder="ملزمة الفيزياء" /></div>
        <div class="field"><label>المادة</label><input v-model="form.subjectName" class="input" placeholder="الفيزياء" /></div>
      </div>
      <div class="field"><label>المرحلة</label><select v-model="form.grade" class="select"><option v-for="g in grades" :key="g.value" :value="g.value">{{ g.name }}</option></select></div>
      <div class="form-grid">
        <div class="field">
          <label>صورة الغلاف</label>
          <input ref="imgInput" type="file" accept="image/*" hidden @change="pickImg" />
          <button class="btn btn-ghost" style="width:100%" :disabled="upImg" @click="imgInput.click()"><Icon name="upload" :size="15" /> {{ upImg ? '...' : (form.imageUrl ? 'تم ✓' : 'رفع صورة') }}</button>
        </div>
        <div class="field">
          <label>ملف الملزمة (PDF)</label>
          <input ref="fileInput" type="file" accept=".pdf,.doc,.docx" hidden @change="pickFile" />
          <button class="btn btn-ghost" style="width:100%" :disabled="upFile" @click="fileInput.click()"><Icon name="upload" :size="15" /> {{ upFile ? '...' : (form.fileUrl ? 'تم ✓' : 'رفع ملف') }}</button>
        </div>
      </div>
      <label class="row" style="gap:8px;cursor:pointer;margin-bottom:14px">
        <input type="checkbox" v-model="form.requiresSubscription" /> <span>تتطلب اشتراكاً للتحميل</span>
      </label>
      <div class="modal-actions">
        <button class="btn btn-outline" @click="showModal=false">إلغاء</button>
        <button class="btn btn-primary" :disabled="saving" @click="save">حفظ</button>
      </div>
    </Modal>
  </div>
</template>

<style scoped>
.bk { display: flex; flex-direction: column; gap: 8px; }
.bk-cover { height: 130px; border-radius: 12px; background: var(--primary-50) center/cover no-repeat; display: grid; place-items: center; color: var(--primary-300); }
.bk b { font-size: .92rem; }
</style>
