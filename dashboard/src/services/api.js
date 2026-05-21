import axios from 'axios'
import { API_URL } from '../config'

const api = axios.create({ baseURL: API_URL })

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('alnoor_admin_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('alnoor_admin_token')
      localStorage.removeItem('alnoor_admin')
      if (!location.hash.includes('/login')) location.hash = '#/login'
    }
    return Promise.reject(err)
  }
)

export function errMsg(err, fallback = 'حدث خطأ، حاول مرة أخرى') {
  return err?.response?.data?.message || fallback
}

export async function uploadFile(file, folder = 'general') {
  const fd = new FormData()
  fd.append('file', file)
  const token = localStorage.getItem('alnoor_admin_token')
  const res = await fetch(`${API_URL}/files/upload?folder=${folder}`, {
    method: 'POST', headers: { Authorization: `Bearer ${token}` }, body: fd
  })
  if (!res.ok) throw new Error('upload failed')
  return (await res.json()).url
}

export default api
