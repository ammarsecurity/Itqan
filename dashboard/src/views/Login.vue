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
const form = ref({ username: 'admin', password: '' })
const loading = ref(false)

async function submit() {
  if (!form.value.username || !form.value.password) return ui.error('أدخل اسم المستخدم وكلمة المرور')
  loading.value = true
  try {
    const { data } = await api.post('/auth/admin/login', form.value)
    auth.setAuth(data.token, data.user)
    ui.success('مرحباً بك في لوحة التحكم')
    router.push('/dashboard')
  } catch (e) { ui.error(errMsg(e, 'بيانات الدخول غير صحيحة')) }
  finally { loading.value = false }
}
</script>

<template>
  <div class="login-page">
    <div class="login-card">
      <img :src="logo" class="logo" />
      <h1>لوحة تحكم منصة النور</h1>
      <p class="muted">سجّل دخولك للوصول إلى لوحة الإدارة</p>
      <div class="field" style="margin-top:18px">
        <label>اسم المستخدم</label>
        <input v-model="form.username" class="input" placeholder="admin" />
      </div>
      <div class="field">
        <label>كلمة المرور</label>
        <input v-model="form.password" class="input" type="password" placeholder="••••••" @keyup.enter="submit" />
      </div>
      <button class="btn btn-primary" style="width:100%;margin-top:6px" :disabled="loading" @click="submit">
        <span v-if="!loading">دخول</span>
        <span v-else class="spinner" style="width:20px;height:20px;border-width:2px"></span>
      </button>
      <p class="hint muted">الحساب الافتراضي: admin / admin123</p>
    </div>
  </div>
</template>

<style scoped>
.login-page { min-height: 100vh; display: grid; place-items: center; background: var(--grad); padding: 20px; }
.login-card { background: #fff; border-radius: 24px; padding: 36px 30px; width: 100%; max-width: 400px; box-shadow: var(--shadow-lg); text-align: center; animation: pop .4s ease; }
.logo { width: 84px; height: 84px; margin: 0 auto 16px; background: var(--surface-2); border-radius: 22px; padding: 8px; }
.login-card h1 { font-size: 1.3rem; font-weight: 900; }
.field { text-align: start; }
.hint { font-size: .78rem; margin-top: 16px; }
</style>
