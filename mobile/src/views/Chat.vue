<script setup>
import { ref, onMounted, onUnmounted, nextTick } from 'vue'
import api from '../services/api'
import { getConnection } from '../services/realtime'
import { useAuth } from '../stores/auth'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import BottomNav from '../components/BottomNav.vue'

const auth = useAuth()
const ui = useUI()
const messages = ref([])
const text = ref('')
const loading = ref(true)
const sending = ref(false)
const listEl = ref(null)
let handler = null

onMounted(async () => {
  try { messages.value = (await api.get('/chat/history')).data } finally { loading.value = false }
  scroll()
  const conn = getConnection()
  if (conn) {
    handler = (m) => {
      if (m.studentId === auth.user?.id && m.senderRole === 1) { // رسالة من الإدارة
        messages.value.push(m); scroll()
      }
    }
    conn.on('ReceiveMessage', handler)
  }
})

onUnmounted(() => {
  const conn = getConnection()
  if (conn && handler) conn.off('ReceiveMessage', handler)
})

async function send() {
  const content = text.value.trim()
  if (!content) return
  text.value = ''
  sending.value = true
  // عرض فوري
  const temp = { id: Date.now(), senderRole: 0, content, createdAt: new Date().toISOString() }
  messages.value.push(temp); scroll()
  try { await api.post('/chat/send', { content }) }
  catch { ui.error('تعذّر إرسال الرسالة') }
  finally { sending.value = false }
}

function scroll() { nextTick(() => { if (listEl.value) listEl.value.scrollTop = listEl.value.scrollHeight }) }
const time = (d) => new Date(d).toLocaleTimeString('ar-IQ', { hour: '2-digit', minute: '2-digit' })
</script>

<template>
  <div class="page">
    <header class="app-header">
      <div class="header-btn" style="background:rgba(255,255,255,.16)"><Icon name="chat" :size="20" /></div>
      <div><h1>الدردشة المباشرة</h1><div class="sub">الدعم والإدارة</div></div>
    </header>

    <div class="chat-body" ref="listEl">
      <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
      <template v-else>
        <div class="welcome-msg">
          <Icon name="chat" :size="28" />
          <p>مرحباً بك! اكتب رسالتك وسيتم الرد عليك من قبل الإدارة في أقرب وقت.</p>
        </div>
        <div v-for="m in messages" :key="m.id" class="bubble-row" :class="m.senderRole === 0 ? 'me' : 'them'">
          <div class="bubble">
            {{ m.content }}
            <span class="time">{{ time(m.createdAt) }}</span>
          </div>
        </div>
      </template>
    </div>

    <div class="chat-input">
      <input v-model="text" class="input" placeholder="اكتب رسالتك..." @keyup.enter="send" />
      <button class="send-btn" :disabled="sending" @click="send"><Icon name="send" :size="20" /></button>
    </div>

    <BottomNav />
  </div>
</template>

<style scoped>
.chat-body {
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  padding: 16px 14px;
  display: flex;
  flex-direction: column;
  gap: 10px;
  background: var(--bg);
}
.welcome-msg { text-align:center; color:var(--muted); padding:20px; display:flex; flex-direction:column; align-items:center; gap:8px; }
.welcome-msg p { font-size:.84rem; max-width:280px; }
.welcome-msg :deep(svg) { color:var(--primary-300); }
.bubble-row { display:flex; }
.bubble-row.me { justify-content:flex-start; }
.bubble-row.them { justify-content:flex-end; }
.bubble { max-width:78%; padding:11px 14px 18px; border-radius:18px; font-size:.9rem; position:relative; line-height:1.6; }
.me .bubble { background:var(--grad); color:#fff; border-end-start-radius:6px; }
.them .bubble { background:var(--surface); color:var(--text); box-shadow:var(--shadow-sm); border-end-end-radius:6px; }
.time { position:absolute; bottom:4px; inset-inline-start:12px; font-size:.62rem; opacity:.7; }
.chat-input {
  flex-shrink: 0;
  width: 100%;
  display: flex;
  gap: 8px;
  padding: 10px 14px;
  background: rgba(255, 255, 255, 0.97);
  border-top: 1px solid var(--line);
  z-index: 25;
}
.chat-input .input { flex:1; }
.send-btn { width:48px; height:48px; border-radius:14px; background:var(--grad); color:#fff; display:grid; place-items:center; flex-shrink:0; }
.send-btn:disabled { opacity:.6; }
</style>
