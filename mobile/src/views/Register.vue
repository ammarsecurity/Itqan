<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import api, { errMsg } from '../services/api'
import { useAuth } from '../stores/auth'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'

const router = useRouter()
const auth = useAuth()
const ui = useUI()
const grades = ref([])
const loading = ref(false)
const form = ref({ fullName: '', phone: '', age: null, grade: null, schoolName: '', password: '' })

onMounted(async () => {
  try { grades.value = (await api.get('/grades')).data } catch { /* ignore */ }
})

async function submit() {
  const f = form.value
  if (!f.fullName || !f.phone || !f.age || !f.grade || !f.schoolName || !f.password)
    return ui.error('يرجى تعبئة جميع الحقول')
  if (f.password.length < 4) return ui.error('كلمة المرور 4 أحرف على الأقل')
  loading.value = true
  try {
    const { data } = await api.post('/auth/register', { ...f, age: Number(f.age), grade: Number(f.grade) })
    auth.setAuth(data.token, data.user)
    auth.connectRealtime({ onNotification: (n) => ui.info(n.title) })
    ui.success('تم إنشاء حسابك بنجاح 🎉')
    router.push('/home')
  } catch (e) {
    ui.error(errMsg(e, 'تعذّر إنشاء الحساب'))
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="page auth-page">
    <div class="auth-top">
      <button class="back" @click="router.push('/welcome')"><Icon name="arrowLeft" /></button>
      <h1>إنشاء حساب جديد</h1>
      <p>سجّل بياناتك للانضمام إلى منصة النور</p>
    </div>

    <div class="auth-body page-scroll">
      <div class="field">
        <label>الاسم الثلاثي</label>
        <div class="input-icon"><Icon name="user" :size="19" />
          <input v-model="form.fullName" class="input" placeholder="مثال: محمد أحمد علي" />
        </div>
      </div>
      <div class="field">
        <label>رقم الهاتف</label>
        <div class="input-icon"><Icon name="phone" :size="19" />
          <input v-model="form.phone" class="input" type="tel" inputmode="numeric" placeholder="07XXXXXXXXX" />
        </div>
      </div>
      <div class="grid-2">
        <div class="field">
          <label>العمر</label>
          <div class="input-icon"><Icon name="age" :size="19" />
            <input v-model="form.age" class="input" type="number" inputmode="numeric" placeholder="15" />
          </div>
        </div>
        <div class="field">
          <label>المرحلة الدراسية</label>
          <select v-model="form.grade" class="select">
            <option :value="null" disabled>اختر المرحلة</option>
            <option v-for="g in grades" :key="g.value" :value="g.value">{{ g.name }}</option>
          </select>
        </div>
      </div>
      <div class="field">
        <label>اسم المدرسة</label>
        <div class="input-icon"><Icon name="school" :size="19" />
          <input v-model="form.schoolName" class="input" placeholder="اسم مدرستك" />
        </div>
      </div>
      <div class="field">
        <label>كلمة المرور</label>
        <div class="input-icon"><Icon name="lock" :size="19" />
          <input v-model="form.password" class="input" type="password" placeholder="••••••" />
        </div>
      </div>

      <button class="btn btn-primary" :disabled="loading" @click="submit">
        <span v-if="!loading">إنشاء الحساب</span>
        <span v-else class="spinner" style="width:20px;height:20px;border-width:2px"></span>
      </button>
      <p class="switch">لديك حساب بالفعل؟ <router-link to="/login">تسجيل الدخول</router-link></p>
    </div>
  </div>
</template>

<style scoped>
.auth-page { background: var(--bg); }
.auth-top { background: var(--grad); color:#fff; padding: 26px 24px 30px; border-radius: 0 0 32px 32px; position: relative; text-align:center; }
.back { position:absolute; top: 22px; inset-inline-start: 18px; width:40px; height:40px; border-radius:12px; background:rgba(255,255,255,.16); color:#fff; display:grid; place-items:center; }
.auth-top h1 { font-size: 1.4rem; font-weight: 900; }
.auth-top p { opacity:.88; font-size:.88rem; margin-top:6px; }
.auth-body { padding: 24px 22px 40px; }
.switch { text-align:center; margin-top: 18px; color: var(--muted); font-size:.9rem; }
.switch a { color: var(--primary); font-weight:800; }
</style>
