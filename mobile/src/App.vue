<script setup>
import { onMounted } from 'vue'
import { useAuth } from './stores/auth'
import { useUI } from './stores/ui'

const auth = useAuth()
const ui = useUI()

onMounted(() => {
  if (auth.isLoggedIn) {
    auth.refreshSubscription()
    auth.loadNotifications()
    auth.connectRealtime({
      onNotification: (n) => ui.info(n.title),
      onSubscriptionUpdated: () => ui.success('تم تحديث حالة اشتراكك')
    })
  }
})
</script>

<template>
  <div class="toast-wrap">
    <div v-for="t in ui.toasts" :key="t.id" class="toast" :class="t.type" @click="ui.dismiss(t.id)">
      {{ t.message }}
    </div>
  </div>
  <router-view v-slot="{ Component }">
    <transition name="slide" mode="out-in">
      <component :is="Component" />
    </transition>
  </router-view>
</template>

<style>
.slide-enter-active, .slide-leave-active { transition: opacity .22s ease, transform .22s ease; }
.slide-enter-from { opacity: 0; transform: translateX(-12px); }
.slide-leave-to { opacity: 0; transform: translateX(12px); }
</style>
