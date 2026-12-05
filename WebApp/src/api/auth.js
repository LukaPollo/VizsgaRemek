const TOKEN_KEY = 'op_access_token'
const REFRESH_KEY = 'op_refresh_token'
const USER_KEY = 'op_user'

// local vs session storage token for remember btn
export function saveSession({ accessToken, refreshToken, user, institution }, remember = true) {
  const storage = remember ? localStorage : sessionStorage
  storage.setItem(TOKEN_KEY, accessToken)
  storage.setItem(REFRESH_KEY, refreshToken)
  storage.setItem(USER_KEY, JSON.stringify({ user, institution }))
}

export function getAccessToken() {
  return localStorage.getItem(TOKEN_KEY) || sessionStorage.getItem(TOKEN_KEY)
}

export function getUser() {
  const raw = localStorage.getItem(USER_KEY) || sessionStorage.getItem(USER_KEY)
  return raw ? JSON.parse(raw) : null
}

export function clearSession() {
  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(REFRESH_KEY)
  localStorage.removeItem(USER_KEY)
  sessionStorage.removeItem(TOKEN_KEY)
  sessionStorage.removeItem(REFRESH_KEY)
  sessionStorage.removeItem(USER_KEY)
}

export function isLoggedIn() {
  return !!getAccessToken()
}
