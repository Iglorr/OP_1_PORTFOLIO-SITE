export function formatDate(value) {
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return ''
  return date.toLocaleDateString('nl-NL', { day: 'numeric', month: 'long', year: 'numeric' })
}

export function webLink(value) {
  if (!value) return null
  try {
    const url = new URL(value)
    if (url.protocol === 'https:' || url.protocol === 'http:') return url.href
  } catch {
    return null
  }
  return null
}

export function imageLink(value) {
  if (!value) return null
  const external = webLink(value)
  if (external) return external
  if (value.includes(':') || value.startsWith('//')) return null
  return import.meta.env.BASE_URL + value.replace(/^\/+/, '')
}
