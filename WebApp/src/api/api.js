// Api helper

const BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:3000/api/v1'

// request skeleton
async function request(path, options = {}) {
  const res = await fetch(BASE_URL + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options.headers
    }
  })

  const data = await res.json().catch(() => null)

  //error handling
  if (!res.ok) {
    const message = typeof data?.error === 'string' ? data.error : data?.error?.message
    throw new Error(message || 'Hiba történt a kérés során.')
  }

  return data
}

// Handles get requests
export function apiGet(path) {
  return request(path)
}

// Handles post requests
export function apiPost(path, body) {
  return request(path, {
    method: 'POST',
    body: JSON.stringify(body)
  })
}