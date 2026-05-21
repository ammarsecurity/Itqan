<script setup>
import { useRouter } from 'vue-router'
import Icon from './Icon.vue'
defineProps({ title: String, sub: String })
const router = useRouter()
</script>

<template>
  <header class="app-header">
    <button class="header-btn" @click="router.back()"><Icon name="arrowLeft" :size="20" /></button>
    <div>
      <h1>{{ title }}</h1>
      <div v-if="sub" class="sub">{{ sub }}</div>
    </div>
    <div class="spacer"></div>
    <slot name="action" />
  </header>
</template>
