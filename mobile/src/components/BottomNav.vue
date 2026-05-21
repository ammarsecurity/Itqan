<script setup>
import { useRoute } from 'vue-router'
import { useAuth } from '../stores/auth'
import Icon from './Icon.vue'
const route = useRoute()
const auth = useAuth()
const items = [
  { to: '/home', icon: 'home', label: 'الرئيسية' },
  { to: '/subscriptions', icon: 'crown', label: 'الاشتراكات' },
  { to: '/lectures', icon: 'play', label: 'المحاضرات' },
  { to: '/chat', icon: 'chat', label: 'الدردشة' },
  { to: '/profile', icon: 'user', label: 'حسابي' }
]
</script>

<template>
  <nav class="bottom-nav">
    <router-link v-for="it in items" :key="it.to" :to="it.to"
      class="nav-item" :class="{ active: route.path === it.to }">
      <span class="nav-ico"><Icon :name="it.icon" :size="20" /></span>
      <span>{{ it.label }}</span>
    </router-link>
  </nav>
</template>
