<script setup>
import { ref, onMounted, onUnmounted, nextTick } from 'vue'
import api from '../services/api'
import { getConnection } from '../services/realtime'
import { useUI } from '../stores/ui'
import Icon from '../components/Icon.vue'
import Avatar from '../components/Avatar.vue'

const ui = useUI()
const conversations = ref([])
const active = ref(null)
const messages = ref([])
const text = ref('')
const loading = ref(true)
const listEl = ref(null)
let handler = null

onMounted(async () => {
  await loadConversations()
  loading.value = false
  const conn = getConnection()
  if (conn) {
    handler = (m) => {
      if (active.value && m.studentId === active.value.studentId) { messages.value.push(m); scroll() }
      loadConversations()
    }
    conn.on('ReceiveMessage', handler)
  }
})
onUnmounted(() => { const c = getConnection(); if (c && handler) c.off('ReceiveMessage', handler) })

async function loadConversations() {
  try { conversations.value = (await api.get('/chat/conversations')).data } catch { /* ignore */ }
}
async function openConvo(c) {
  active.value = c
  messages.value = (await api.get(`/chat/history/${c.studentId}`)).data
  scroll()
}
async function send() {
  const content = text.value.trim()
  if (!content || !active.value) return
  text.value = ''
  messages.value.push({ id: Date.now(), senderRole: 1, content, createdAt: new Date().toISOString() })
  scroll()
  try { await api.post('/chat/send', { content, studentId: active.value.studentId }) }
  catch { ui.error('تعذّر الإرسال') }
}
function scroll() { nextTick(() => { if (listEl.value) listEl.value.scrollTop = listEl.value.scrollHeight }) }
const time = (d) => new Date(d).toLocaleTimeString('ar-IQ', { hour: '2-digit', minute: '2-digit' })
</script>

<template>
  <div>
    <div class="page-head"><div><h3>الدردشة المباشرة</h3><div class="sub">الرد على استفسارات الطلاب</div></div></div>
    <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
    <div v-else class="chat-layout">
      <!-- قائمة المحادثات -->
      <div class="convos card">
        <div v-for="c in conversations" :key="c.studentId" class="convo" :class="{ active: active?.studentId===c.studentId }" @click="openConvo(c)">
          <Avatar :name="c.studentName" :size="44" />
          <div style="flex:1;min-width:0">
            <div class="row" style="justify-content:space-between"><b>{{ c.studentName }}</b><span v-if="c.unread" class="badge-count">{{ c.unread }}</span></div>
            <div class="last">{{ c.lastMessage }}</div>
          </div>
        </div>
        <div v-if="!conversations.length" class="empty">لا توجد محادثات</div>
      </div>

      <!-- نافذة المحادثة -->
      <div class="chat-window card">
        <template v-if="active">
          <div class="cw-head"><Avatar :name="active.studentName" :size="40" /><div><b>{{ active.studentName }}</b><div class="muted" style="font-size:.78rem">{{ active.studentPhone }}</div></div></div>
          <div class="cw-body" ref="listEl">
            <div v-for="m in messages" :key="m.id" class="bubble-row" :class="m.senderRole===1 ? 'me' : 'them'">
              <div class="bubble">{{ m.content }}<span class="time">{{ time(m.createdAt) }}</span></div>
            </div>
          </div>
          <div class="cw-input">
            <input v-model="text" class="input" placeholder="اكتب ردك..." @keyup.enter="send" />
            <button class="btn btn-primary btn-icon" @click="send"><Icon name="send" :size="18" /></button>
          </div>
        </template>
        <div v-else class="empty" style="margin:auto"><Icon name="chat" :size="44" /><p>اختر محادثة للبدء</p></div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.chat-layout { display: grid; grid-template-columns: 320px 1fr; gap: 16px; height: calc(100vh - 180px); }
.convos { overflow-y: auto; padding: 8px; }
.convo { display: flex; gap: 10px; padding: 12px; border-radius: 12px; cursor: pointer; align-items: center; }
.convo:hover { background: var(--surface-2); }
.convo.active { background: var(--primary-50); }
.convo b { font-size: .9rem; }
.last { font-size: .78rem; color: var(--muted); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.badge-count { background: var(--accent); color: #4a2d00; font-size: .68rem; font-weight: 800; padding: 1px 7px; border-radius: 999px; }
.chat-window { display: flex; flex-direction: column; padding: 0; }
.cw-head { display: flex; align-items: center; gap: 10px; padding: 14px 18px; border-bottom: 1px solid var(--line); }
.cw-body { flex: 1; overflow-y: auto; padding: 18px; display: flex; flex-direction: column; gap: 10px; background: var(--bg); }
.bubble-row { display: flex; }
.bubble-row.me { justify-content: flex-end; }
.bubble-row.them { justify-content: flex-start; }
.bubble { max-width: 70%; padding: 10px 14px 16px; border-radius: 16px; font-size: .9rem; position: relative; line-height: 1.5; }
.me .bubble { background: var(--grad); color: #fff; border-end-end-radius: 5px; }
.them .bubble { background: var(--surface); box-shadow: var(--shadow-sm); border-end-start-radius: 5px; }
.time { position: absolute; bottom: 3px; inset-inline-end: 12px; font-size: .62rem; opacity: .7; }
.cw-input { display: flex; gap: 8px; padding: 12px 16px; border-top: 1px solid var(--line); }
.cw-input .input { flex: 1; }
.cw-input .btn-icon { width: 46px; height: 46px; }
</style>
