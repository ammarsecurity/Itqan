import { createRouter, createWebHashHistory } from 'vue-router'
import { useAuth } from '../stores/auth'

const routes = [
  { path: '/', redirect: '/welcome' },
  { path: '/welcome', component: () => import('../views/Welcome.vue'), meta: { guest: true } },
  { path: '/login', component: () => import('../views/Login.vue'), meta: { guest: true } },
  { path: '/register', component: () => import('../views/Register.vue'), meta: { guest: true } },
  { path: '/home', component: () => import('../views/Home.vue'), meta: { auth: true } },
  { path: '/teachers', component: () => import('../views/Teachers.vue'), meta: { auth: true } },
  { path: '/booklets', component: () => import('../views/Booklets.vue'), meta: { auth: true } },
  { path: '/subscriptions', component: () => import('../views/Subscriptions.vue'), meta: { auth: true } },
  { path: '/payment/:packageId', component: () => import('../views/Payment.vue'), meta: { auth: true } },
  { path: '/lectures', component: () => import('../views/Lectures.vue'), meta: { auth: true } },
  { path: '/chat', component: () => import('../views/Chat.vue'), meta: { auth: true } },
  { path: '/notifications', component: () => import('../views/Notifications.vue'), meta: { auth: true } },
  { path: '/profile', component: () => import('../views/Profile.vue'), meta: { auth: true } }
]

const router = createRouter({
  history: createWebHashHistory(),
  routes,
  scrollBehavior: () => ({ top: 0 })
})

router.beforeEach((to) => {
  const auth = useAuth()
  if (to.meta.auth && !auth.isLoggedIn) return '/welcome'
  if (to.meta.guest && auth.isLoggedIn) return '/home'
  return true
})

export default router
