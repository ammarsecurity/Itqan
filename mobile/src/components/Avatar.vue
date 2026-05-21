<script setup>
import { computed } from 'vue'
import { fileUrl } from '../config'
const props = defineProps({
  src: String,
  name: { type: String, default: '' },
  size: { type: Number, default: 56 }
})
const initials = computed(() => {
  const parts = (props.name || '').trim().split(' ').filter(Boolean)
  return (parts[0]?.[0] || '') + (parts[1]?.[0] || '')
})
const full = computed(() => fileUrl(props.src))
const broken = computed(() => ({ value: false }))
</script>

<template>
  <img v-if="full" :src="full" class="avatar" :style="{ width: size+'px', height: size+'px' }"
       @error="$event.target.style.display='none'; $event.target.nextElementSibling.style.display='grid'" />
  <div class="avatar avatar-initials" :style="{ width: size+'px', height: size+'px', display: full ? 'none':'grid', fontSize: (size*0.36)+'px' }">
    {{ initials || '؟' }}
  </div>
</template>
