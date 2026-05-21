export const API_BASE = import.meta.env.VITE_API_BASE || 'http://localhost:5080'
export const API_URL = `${API_BASE}/api`
export const HUB_URL = `${API_BASE}/hubs/realtime`
export function fileUrl(path) {
  if (!path) return ''
  return path.startsWith('http') ? path : `${API_BASE}${path}`
}
