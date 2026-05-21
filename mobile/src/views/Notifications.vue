<script setup>
import { onMounted } from 'vue'
import { useAuth } from '../stores/auth'
import PageHeader from '../components/PageHeader.vue'
import Icon from '../components/Icon.vue'
import BottomNav from '../components/BottomNav.vue'

const auth = useAuth()
onMounted(async () => {
  await auth.loadNotifications()
  setTimeout(() => auth.markAllRead(), 1200)
})

const icons = { 0: 'bell', 1: 'check', 2: 'play', 3: 'crown', 4: 'card' }
const when = (d) => {
  const diff = (Date.now() - new Date(d)) / 60000
  if (diff < 1) return 'الآن'
  if (diff < 60) return `قبل ${Math.floor(diff)} دقيقة`
  if (diff < 1440) return `قبل ${Math.floor(diff / 60)} ساعة`
  return new Date(d).toLocaleDateString('ar-IQ')
}
</script>

<template>
  <div class="page" style="background:var(--bg)">
    <PageHeader title="الإشعارات" />
    <div class="page-scroll section">
      <div v-if="!auth.notifications.length" class="empty">
        <Icon name="bell" :size="44" /><p>لا توجد إشعارات بعد</p>
      </div>
      <div v-else class="list">
        <div v-for="n in auth.notifications" :key="n.id" class="notif" :class="{ unread: !n.isRead }">
          <div class="n-ico"><Icon :name="icons[n.type] || 'bell'" :size="20" /></div>
          <div style="flex:1">
            <strong>{{ n.title }}</strong>
            <p>{{ n.body }}</p>
            <span class="muted time">{{ when(n.createdAt) }}</span>
          </div>
        </div>
      </div>
    </div>
    <BottomNav />
  </div>
</template>

<style scoped>
.list { display:flex; flex-direction:column; gap:10px; }
.notif { display:flex; gap:12px; background:var(--surface); border-radius:14px; padding:14px; box-shadow:var(--shadow-sm); }
.notif.unread { border-inline-start:3px solid var(--primary); background:var(--primary-50); }
.n-ico { width:42px; height:42px; border-radius:12px; background:var(--primary-50); color:var(--primary); display:grid; place-items:center; flex-shrink:0; }
.notif strong { font-size:.92rem; }
.notif p { font-size:.84rem; color:#5b5066; margin:3px 0; line-height:1.5; }
.time { font-size:.72rem; }
</style>
