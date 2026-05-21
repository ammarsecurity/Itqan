<script setup>
import { ref, onMounted } from 'vue'
import api from '../services/api'
import PageHeader from '../components/PageHeader.vue'
import Avatar from '../components/Avatar.vue'
import BottomNav from '../components/BottomNav.vue'
const teachers = ref([])
const loading = ref(true)
onMounted(async () => {
  try { teachers.value = (await api.get('/teachers')).data } finally { loading.value = false }
})
</script>

<template>
  <div class="page">
    <PageHeader title="الأساتذة" sub="نخبة من المدرّسين المتميزين" />
    <div class="page-scroll section">
      <div v-if="loading" class="loading-wrap"><div class="spinner"></div></div>
      <div v-else class="list">
        <div v-for="t in teachers" :key="t.id" class="card row teacher-row">
          <Avatar :src="t.imageUrl" :name="t.name" :size="60" />
          <div style="flex:1">
            <strong>{{ t.name }}</strong>
            <div class="badge badge-grade" style="margin-top:4px">{{ t.specialization }}</div>
            <p v-if="t.bio" class="muted bio">{{ t.bio }}</p>
          </div>
        </div>
        <div v-if="!teachers.length" class="empty">لا يوجد أساتذة بعد</div>
      </div>
    </div>
    <BottomNav />
  </div>
</template>

<style scoped>
.list { display:flex; flex-direction:column; gap:12px; }
.teacher-row { align-items:flex-start; }
.teacher-row strong { font-size:1rem; }
.bio { font-size:.8rem; margin-top:6px; line-height:1.6; }
</style>
