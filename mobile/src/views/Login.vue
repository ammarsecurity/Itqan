<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import api, { errMsg } from '../services/api'
import { useAuth } from '../stores/auth'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import logo from '../assets/logo.jpeg'

const router = useRouter()
const auth = useAuth()
const ui = useUI()
const form = ref({ phone: '', password: '' })
const loading = ref(false)

async function submit() {
  if (!form.value.phone || !form.value.password) return ui.error('يرجى إدخال رقم الهاتف وكلمة المرور')
  loading.value = true
  try {
    const { data } = await api.post('/auth/login', form.value)
    auth.setAuth(data.token, data.user)
    auth.connectRealtime({ onNotification: (n) => ui.info(n.title) })
    await auth.refreshSubscription()
    ui.success('مرحباً بعودتك 👋')
    router.push('/home')
  } catch (e) {
    ui.error(errMsg(e, 'تعذّر تسجيل الدخول'))
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="page auth-page">
    <div class="auth-top">
      <button class="back" @click="router.push('/welcome')"><Icon name="arrowLeft" /></button>
      <img :src="logo" class="mini-logo" />
      <h1>تسجيل الدخول</h1>
      <p>أدخل بياناتك للمتابعة إلى منصة النور</p>
    </div>

    <div class="auth-body">
      <div class="field">
        <label>رقم الهاتف</label>
        <div class="input-icon">
          <Icon name="phone" :size="19" />
          <input v-model="form.phone" class="input" type="tel" inputmode="numeric" placeholder="07XXXXXXXXX" />
        </div>
      </div>
      <div class="field">
        <label>كلمة المرور</label>
        <div class="input-icon">
          <Icon name="lock" :size="19" />
          <input v-model="form.password" class="input" type="password" placeholder="••••••" @keyup.enter="submit" />
        </div>
      </div>

      <button class="btn btn-primary" :disabled="loading" @click="submit">
        <span v-if="!loading">دخول</span>
        <span v-else class="spinner" style="width:20px;height:20px;border-width:2px"></span>
      </button>

      <p class="switch">ليس لديك حساب؟ <router-link to="/register">إنشاء حساب جديد</router-link></p>
    </div>
  </div>
</template>

<style scoped>
.auth-page { background: var(--bg); }
.auth-top { background: var(--grad); color:#fff; padding: 30px 24px 40px; border-radius: 0 0 32px 32px; position: relative; text-align:center; }
.back { position:absolute; top: 22px; inset-inline-start: 18px; width:40px; height:40px; border-radius:12px; background:rgba(255,255,255,.16); color:#fff; display:grid; place-items:center; }
.mini-logo { width:72px; height:72px; background:#fff; border-radius:20px; padding:8px; margin: 6px auto 14px; }
.auth-top h1 { font-size: 1.5rem; font-weight: 900; }
.auth-top p { opacity:.88; font-size:.9rem; margin-top:6px; }
.auth-body { padding: 26px 22px; }
.switch { text-align:center; margin-top: 20px; color: var(--muted); font-size:.9rem; }
.switch a { color: var(--primary); font-weight:800; }
</style>
