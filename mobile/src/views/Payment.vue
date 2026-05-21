<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import api, { errMsg } from '../services/api'
import { API_URL, fileUrl } from '../config'
import { useUI } from '../stores/ui'
import PageHeader from '../components/PageHeader.vue'
import Icon from '../components/Icon.vue'

const route = useRoute()
const router = useRouter()
const ui = useUI()

const pkg = ref(null)
const method = ref(1) // 1 = إلكتروني, 2 = تحويل
const receiptUrl = ref('')
const uploading = ref(false)
const submitting = ref(false)
const done = ref(false)
const fileInput = ref(null)

onMounted(async () => {
  try { pkg.value = (await api.get(`/packages/${route.params.packageId}`)).data }
  catch { ui.error('تعذّر تحميل بيانات الباقة') }
})

const fmt = (n) => new Intl.NumberFormat('ar-IQ').format(n)

async function pickFile(e) {
  const file = e.target.files?.[0]
  if (!file) return
  uploading.value = true
  try {
    const fd = new FormData()
    fd.append('file', file)
    const token = localStorage.getItem('alnoor_token')
    const res = await fetch(`${API_URL}/files/upload?folder=receipts`, {
      method: 'POST', headers: { Authorization: `Bearer ${token}` }, body: fd
    })
    if (!res.ok) throw new Error()
    receiptUrl.value = (await res.json()).url
    ui.success('تم رفع صورة الوصل')
  } catch { ui.error('تعذّر رفع الصورة') }
  finally { uploading.value = false }
}

async function submit() {
  if (!receiptUrl.value) return ui.error('يرجى رفع صورة وصل الدفع أولاً')
  submitting.value = true
  try {
    const { data } = await api.post('/payments', { packageId: pkg.value.id, method: method.value })
    await api.post(`/payments/${data.id}/receipt`, { url: receiptUrl.value })
    done.value = true
  } catch (e) { ui.error(errMsg(e, 'تعذّر إرسال الطلب')) }
  finally { submitting.value = false }
}
</script>

<template>
  <div class="page" style="background:var(--bg)">
    <PageHeader title="إتمام الاشتراك" />
    <div class="page-scroll section" v-if="pkg">

      <!-- حالة النجاح -->
      <div v-if="done" class="success-state">
        <div class="ss-icon"><Icon name="whatsapp" :size="42" /></div>
        <h2>تم إرسال طلبك بنجاح</h2>
        <p>سيتم مراجعة وصل الدفع من قبل الإدارة، وعند التأكيد سيصلك <b>كود التفعيل</b> عبر واتساب وداخل التطبيق.</p>
        <button class="btn btn-primary" @click="router.push('/lectures')">الذهاب إلى المحاضرات</button>
        <button class="btn btn-ghost" @click="router.push('/home')">العودة للرئيسية</button>
      </div>

      <template v-else>
        <!-- ملخص الباقة -->
        <div class="card summary">
          <div class="between">
            <div>
              <strong>{{ pkg.name }}</strong>
              <div class="badge badge-grade" style="margin-top:4px">{{ pkg.gradeName }}</div>
            </div>
            <div class="price"><strong>{{ fmt(pkg.price) }}</strong><span>د.ع</span></div>
          </div>
        </div>

        <!-- طريقة الدفع -->
        <h3 class="sec-title">طريقة الدفع</h3>
        <div class="grid-2">
          <button class="method" :class="{ active: method===1 }" @click="method=1">
            <Icon name="card" :size="22" /> <span>دفع إلكتروني</span>
          </button>
          <button class="method" :class="{ active: method===2 }" @click="method=2">
            <Icon name="phone" :size="22" /> <span>تحويل</span>
          </button>
        </div>

        <!-- معلومات الدفع -->
        <div class="pay-info">
          <h3 class="sec-title">معلومات الدفع</h3>
          <div class="info-row"><span>الجهة</span><b>زين كاش / آسيا حوالة</b></div>
          <div class="info-row"><span>رقم المحفظة</span><b>0770 000 0000</b></div>
          <div class="info-row"><span>الاسم</span><b>منصة النور التعليمية</b></div>
          <div class="info-row"><span>المبلغ</span><b>{{ fmt(pkg.price) }} د.ع</b></div>
          <p class="hint">حوّل المبلغ ثم ارفع صورة الوصل في الأسفل.</p>
        </div>

        <!-- رفع الوصل -->
        <h3 class="sec-title">صورة وصل الدفع</h3>
        <input ref="fileInput" type="file" accept="image/*" hidden @change="pickFile" />
        <div class="upload-box" @click="fileInput.click()">
          <template v-if="uploading"><div class="spinner"></div><span>جارٍ الرفع...</span></template>
          <template v-else-if="receiptUrl">
            <img :src="fileUrl(receiptUrl)" class="receipt-preview" />
            <span class="muted">اضغط للتغيير</span>
          </template>
          <template v-else>
            <Icon name="upload" :size="30" />
            <span>اضغط لرفع صورة الوصل</span>
          </template>
        </div>

        <button class="btn btn-accent" :disabled="submitting" @click="submit" style="margin-top:18px">
          <span v-if="!submitting">إرسال الطلب وتأكيد الدفع</span>
          <span v-else class="spinner" style="width:20px;height:20px;border-width:2px"></span>
        </button>
      </template>
    </div>
    <div v-else class="loading-wrap"><div class="spinner"></div></div>
  </div>
</template>

<style scoped>
.summary { margin-bottom:18px; }
.summary strong { font-size:1.05rem; }
.price { text-align:center; }
.price strong { font-size:1.2rem; color:var(--primary); display:block; line-height:1; }
.price span { font-size:.72rem; color:var(--muted); }
.sec-title { font-size:.95rem; font-weight:800; margin:6px 2px 10px; }
.method { background:var(--surface); border:1.8px solid var(--line); border-radius:16px; padding:18px; display:flex; flex-direction:column; align-items:center; gap:8px; font-weight:800; font-size:.9rem; color:#5b5066; transition:.2s; }
.method.active { border-color:var(--primary); background:var(--primary-50); color:var(--primary); }
.pay-info { background:var(--surface); border-radius:var(--radius); padding:16px; box-shadow:var(--shadow-sm); margin:18px 0; }
.info-row { display:flex; justify-content:space-between; padding:9px 0; border-bottom:1px dashed var(--line); font-size:.88rem; }
.info-row:last-of-type { border-bottom:none; }
.info-row span { color:var(--muted); }
.hint { font-size:.78rem; color:var(--accent-600); margin-top:10px; background:#fdf6ea; padding:8px 10px; border-radius:10px; }
.upload-box { background:var(--surface); border:2px dashed var(--primary-300); border-radius:16px; min-height:150px; display:flex; flex-direction:column; align-items:center; justify-content:center; gap:8px; color:var(--primary); font-weight:700; font-size:.86rem; cursor:pointer; padding:14px; }
.receipt-preview { max-height:200px; border-radius:12px; }
.success-state { text-align:center; padding:30px 16px; display:flex; flex-direction:column; gap:12px; align-items:center; }
.ss-icon { width:88px; height:88px; border-radius:28px; background:linear-gradient(135deg,#25d366,#1da851); color:#fff; display:grid; place-items:center; box-shadow:0 16px 36px rgba(37,211,102,.4); margin-bottom:6px; }
.success-state h2 { font-size:1.3rem; font-weight:900; }
.success-state p { color:var(--muted); font-size:.9rem; line-height:1.7; max-width:320px; }
.success-state .btn { max-width:300px; }
</style>
