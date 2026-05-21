import { createRouter, createWebHashHistory } from 'vue-router'
import { useAuth } from '../stores/auth'

const routes = [
  { path: '/', redirect: '/dashboard' },
  { path: '/login', component: () => import('../views/Login.vue'), meta: { guest: true } },
  {
    path: '/',
    component: () => import('../layouts/AdminLayout.vue'),
    meta: { auth: true },
    children: [
      { path: 'dashboard', component: () => import('../views/Dashboard.vue') },
      { path: 'students', component: () => import('../views/Students.vue') },
      { path: 'teachers', component: () => import('../views/Teachers.vue') },
      { path: 'subjects', component: () => import('../views/Subjects.vue') },
      { path: 'lectures', component: () => import('../views/Lectures.vue') },
      { path: 'booklets', component: () => import('../views/Booklets.vue') },
      { path: 'packages', component: () => import('../views/Packages.vue') },
      { path: 'payments', component: () => import('../views/Payments.vue') },
      { path: 'codes', component: () => import('../views/Codes.vue') },
      { path: 'chat', component: () => import('../views/Chat.vue') }
    ]
  }
]

const router = createRouter({ history: createWebHashHistory(), routes, scrollBehavior: () => ({ top: 0 }) })

router.beforeEach((to) => {
  const auth = useAuth()
  if (to.meta.auth && !auth.isLoggedIn) return '/login'
  if (to.meta.guest && auth.isLoggedIn) return '/dashboard'
  return true
})

export default router
