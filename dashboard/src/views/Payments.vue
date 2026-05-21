<script setup>
import { ref, onMounted } from 'vue'
import api, { errMsg } from '../services/api'
import { fileUrl } from '../config'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Modal from '../components/Modal.vue'

const ui = useUI()
const payments = ref([])
const loading = ref(true)
const filter = ref('') // '' = الكل
const viewing = ref(null)
const codeResult = ref(null)

onMounted(load)
async function load() {
  loading.value = true
  try {
    const params = filter.value !== '' ? { status: filter.value } : {}
    payments.value = (await api.get('/admin/payments', { params })).data
  } finally { loading.value = false }
}
function setFilter(v) { filter.value = v; load() }

async function approve(p) {
  if (!confirm(`الموافقة على دفعة ${p.studentName}؟ سيتم توليد كود تفعيل.`)) return
  try {
    const { data } = await api.post(`/admin/payments/${p.id}/approve`)
    codeResult.value = { ...data, studentName: p.studentName, packageName: p.packageName }
    await load()
  } catch (e) { ui.error(errMsg(e)) }
}
async function reject(p) {
  const note = prompt('سبب الرفض (اختياري):') ?? ''
  try { await api.post(`/admin/payments/${p.id}/reject`, { note }); ui.info('تم رفض الدفعة'); await load() }
  catch (e) { ui.error(errMsg(e)) }
}
function waLink(phone, code, pkg) {
  const num = String(phone).replace(/[^0-9]/g, '').replace(/^0/, '964')
  const msg = encodeURIComponent(`مرحباً، تم تفعيل اشتراكك في منصة النور (${pkg}).\nكود التفعيل: ${code}`)
  return `https://wa.me/${num}?text=${msg}`
}
const sClass = { 0: 'badge-warning', 1: 'badge-success', 2: 'badge-danger' }
const fmt = (d) => new Date(d).toLocaleString('ar-IQ', { dateStyle: 'short', timeStyle: 'short' })
</script>

<template>
  <div>
    <div class="page-head"><div><h3>مراجعة المدفوعات</h3><div class="sub">تأكيد وصولات الدفع وإرسال أكواد التفعيل</div></div></div>
    <div class="toolbar">
      <button class="btn btn-sm" :class="filter===''?'btn-primary':'btn-ghost'" @click="setFilter('')">الكل</button>
      <button class="btn btn-sm" :class="filter===0?'btn-primary':'btn-ghost'" @click="setFilter(0)">قيد المراجعة</button>
      <button class="btn btn-sm" :class="filter===1?'btn-primary':'btn-ghost'" @click="setFilter(1)">مقبولة</button>
      <button class="btn btn-sm" :class="filter===2?'btn-primary':'btn-ghost'" @click="setFilter(2)">مرفوضة</button>
    </div>

    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="table-wrap">
      <table>
        <thead><tr><th>الطالب</th><th>الهاتف</th><th>الباقة</th><th>الطريقة</th><th>الوصل</th><th>التاريخ</th><th>الحالة</th><th>إجراءات</th></tr></thead>
        <tbody>
          <tr v-for="p in payments" :key="p.id">
            <td><b>{{ p.studentName }}</b></td>
            <td>{{ p.studentPhone }}</td>
            <td>{{ p.packageName }}</td>
            <td>{{ p.methodName }}</td>
            <td><button v-if="p.receiptImageUrl" class="btn-icon btn-ghost" @click="viewing=p"><Icon name="eye" :size="16" /></button><span v-else class="muted">—</span></td>
            <td style="white-space:nowrap;font-size:.8rem">{{ fmt(p.createdAt) }}</td>
            <td><span class="badge" :class="sClass[p.status]">{{ p.statusName }}</span></td>
            <td>
              <div class="t-actions" v-if="p.status===0">
                <button class="btn btn-success btn-sm" @click="approve(p)"><Icon name="check" :size="14" /> قبول</button>
                <button class="btn btn-danger btn-sm" @click="reject(p)"><Icon name="close" :size="14" /> رفض</button>
              </div>
              <span v-else class="muted">—</span>
            </td>
          </tr>
          <tr v-if="!payments.length"><td colspan="8" class="empty">لا توجد مدفوعات</td></tr>
        </tbody>
      </table>
    </div>

    <!-- معاينة الوصل -->
    <Modal v-if="viewing" title="صورة وصل الدفع" @close="viewing=null">
      <img :src="fileUrl(viewing.receiptImageUrl)" style="width:100%;border-radius:12px" />
      <div class="modal-actions">
        <button v-if="viewing.status===0" class="btn btn-success" @click="approve(viewing); viewing=null"><Icon name="check" :size="16" /> قبول</button>
        <button v-if="viewing.status===0" class="btn btn-danger" @click="reject(viewing); viewing=null">رفض</button>
        <button v-if="viewing.status!==0" class="btn btn-outline" @click="viewing=null">إغلاق</button>
      </div>
    </Modal>

    <!-- نتيجة الكود بعد القبول -->
    <Modal v-if="codeResult" title="تم تأكيد الدفع ✓" @close="codeResult=null">
      <p class="muted">تم توليد كود التفعيل للطالب <b>{{ codeResult.studentName }}</b>:</p>
      <div class="code-box">{{ codeResult.activationCode }}</div>
      <p class="muted" style="font-size:.84rem">أرسل الكود للطالب عبر واتساب:</p>
      <a class="btn btn-success" :href="waLink(codeResult.studentPhone, codeResult.activationCode, codeResult.packageName)" target="_blank">
        <Icon name="whatsapp" :size="18" /> إرسال عبر واتساب
      </a>
      <button class="btn btn-outline" style="margin-top:8px;width:100%" @click="codeResult=null">تم</button>
    </Modal>
  </div>
</template>

<style scoped>
.code-box { background: var(--primary-50); color: var(--primary); font-size: 1.4rem; font-weight: 900; letter-spacing: 2px; text-align: center; padding: 16px; border-radius: 14px; margin: 12px 0; border: 2px dashed var(--primary-300); }
</style>
