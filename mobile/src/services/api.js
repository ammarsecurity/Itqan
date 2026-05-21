import axios from 'axios'
import { API_URL } from '../config'

const api = axios.create({ baseURL: API_URL })

// إرفاق التوكن تلقائياً
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('alnoor_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// معالجة انتهاء الجلسة
api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('alnoor_token')
      localStorage.removeItem('alnoor_user')
      if (location.hash && !location.hash.includes('/login') && !location.hash.includes('/welcome')) {
        location.hash = '#/login'
      }
    }
    return Promise.reject(err)
  }
)

// رسالة خطأ عربية موحّدة
export function errMsg(err, fallback = 'حدث خطأ، حاول مرة أخرى') {
  return err?.response?.data?.message || fallback
}

export default api
