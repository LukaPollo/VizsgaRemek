// Api helper
import { getAccessToken } from './auth'

const BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:3000/api/v1'

// request skeleton
async function request(path, options = {}) {
  const token = getAccessToken()

  const res = await fetch(BASE_URL + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers
    }
  })

  const data = await res.json().catch(() => null)

  //error handling
if (!res.ok) {
  const message = typeof data?.error === 'string' ? data.error : data?.error?.message
  const error = new Error(message || 'Hiba történt a kérés során.')
  error.status = res.status
  throw error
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

// Handles put requests
export function apiPut(path, body) {
  return request(path, {
    method: 'PUT',
    body: JSON.stringify(body)
  })
}

// Handles delete requests
export function apiDelete(path) {
  return request(path, {
    method: 'DELETE'
  })
}