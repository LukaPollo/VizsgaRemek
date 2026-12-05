const BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:3000/api/v1'

async function request(path, options = {}) {
  const res = await fetch(BASE_URL + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options.headers
    }
  })

  const data = await res.json().catch(() => null)

  if (!res.ok) {
    const message = typeof data?.error === 'string' ? data.error : data?.error?.message
    throw new Error(message || 'Hiba történt a kérés során.')
  }

  return data
}

export function apiGet(path) {
  return request(path)
}

export function apiPost(path, body) {
  return request(path, {
    method: 'POST',
    body: JSON.stringify(body)
  })
}