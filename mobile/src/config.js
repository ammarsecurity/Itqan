// عنوان الخادم — عدّله حسب بيئتك
// على المتصفح/الكمبيوتر استخدم localhost، وعلى جهاز أندرويد حقيقي استخدم IP الجهاز (مثل http://192.168.1.10:5080)
export const API_BASE = import.meta.env.VITE_API_BASE || 'http://localhost:5080'
export const API_URL = `${API_BASE}/api`
export const HUB_URL = `${API_BASE}/hubs/realtime`

// لتحويل المسارات النسبية للصور/الملفات إلى مسار كامل
export function fileUrl(path) {
  if (!path) return ''
  if (path.startsWith('http')) return path
  return `${API_BASE}${path}`
}
