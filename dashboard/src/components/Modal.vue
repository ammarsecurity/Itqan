<script setup>
import Icon from './Icon.vue'
defineProps({ title: String })
const emit = defineEmits(['close'])
</script>
<template>
  <div class="modal-backdrop" @click.self="emit('close')">
    <div class="modal">
      <h3>{{ title }} <button class="modal-close" @click="emit('close')"><Icon name="close" :size="18" /></button></h3>
      <slot />
    </div>
  </div>
</template>
