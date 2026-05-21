<script setup>
import { useRouter } from 'vue-router'
import Icon from '../components/Icon.vue'
import logo from '../assets/logo.jpeg'
const router = useRouter()
</script>

<template>
  <div class="welcome">
    <div class="bg-blob b1"></div>
    <div class="bg-blob b2"></div>
    <div class="bg-blob b3"></div>

    <div class="w-content">
      <div class="logo-card">
        <img :src="logo" alt="منصة النور" />
      </div>
      <h1>منصة النور التعليمية</h1>
      <p class="tagline">نورٌ يضيء طريق تفوّقك — محاضرات وملازم واختبارات لكل المراحل</p>

      <div class="features">
        <div class="feat"><Icon name="graduation" :size="16" /> أساتذة متميزون</div>
        <div class="feat"><Icon name="book" :size="16" /> ملازم ومحاضرات</div>
        <div class="feat"><Icon name="zap" :size="16" /> تفعيل فوري</div>
      </div>
    </div>

    <div class="w-actions">
      <button class="btn btn-accent" @click="router.push('/register')">إنشاء حساب جديد</button>
      <button class="btn btn-outline glass" @click="router.push('/login')">تسجيل الدخول</button>
    </div>
  </div>
</template>

<style scoped>
.welcome {
  min-height: 100vh; min-height: 100dvh;
  background: var(--grad);
  color: #fff; position: relative; overflow: hidden;
  display: flex; flex-direction: column; justify-content: space-between;
  padding: 0 24px calc(34px + env(safe-area-inset-bottom));
}
.bg-blob { position: absolute; border-radius: 50%; filter: blur(8px); opacity: .35; }
.b1 { width: 240px; height: 240px; background:#c47fd6; top:-70px; inset-inline-end:-60px; }
.b2 { width: 180px; height: 180px; background:#f4a62a; bottom:120px; inset-inline-start:-70px; opacity:.25; }
.b3 { width: 130px; height: 130px; background:#ffffff; top:42%; inset-inline-end:-40px; opacity:.12; }
.w-content { flex:1; display:flex; flex-direction:column; align-items:center; justify-content:center; text-align:center; z-index:2; }
.logo-card {
  width: 150px; height: 150px; background:#fff; border-radius: 36px; padding: 16px;
  box-shadow: 0 24px 60px rgba(0,0,0,.3); margin-bottom: 26px; animation: pop .6s ease;
}
.logo-card img { width:100%; height:100%; object-fit: contain; }
.welcome h1 { font-size: 1.9rem; font-weight: 900; margin-bottom: 10px; }
.tagline { font-size: .98rem; opacity: .9; max-width: 300px; line-height:1.7; font-weight:500; }
.features { display:flex; gap:8px; margin-top: 28px; flex-wrap: wrap; justify-content:center; }
.feat {
  display: inline-flex; align-items: center; gap: 6px;
  background: rgba(255,255,255,.14); padding: 9px 14px; border-radius: 999px;
  font-size: .82rem; font-weight: 700;
}
.feat :deep(svg) { flex-shrink: 0; opacity: .95; }
.w-actions { display:flex; flex-direction:column; gap:12px; z-index:2; }
.glass { background: rgba(255,255,255,.16) !important; color:#fff !important; border: 1.5px solid rgba(255,255,255,.4) !important; }
</style>
