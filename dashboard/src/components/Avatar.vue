<script setup>
import { computed } from 'vue'
import { fileUrl } from '../config'
const props = defineProps({ src: String, name: { type: String, default: '' }, size: { type: Number, default: 42 } })
const initials = computed(() => {
  const p = (props.name || '').trim().split(' ').filter(Boolean)
  return (p[0]?.[0] || '') + (p[1]?.[0] || '')
})
const full = computed(() => fileUrl(props.src))
</script>
<template>
  <img v-if="full" :src="full" class="avatar" :style="{ width: size+'px', height: size+'px' }"
       @error="$event.target.style.display='none'; $event.target.nextElementSibling.style.display='grid'" />
  <div class="avatar avatar-initials" :style="{ width: size+'px', height: size+'px', display: full ? 'none':'grid', fontSize:(size*0.38)+'px' }">{{ initials || '؟' }}</div>
</template>
