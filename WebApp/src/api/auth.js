const TOKEN_KEY = 'op_access_token'
const USER_KEY = 'op_user'
const LEGACY_REFRESH_KEY = 'op_refresh_token'

function clearStorage(storage) {
  storage.removeItem(TOKEN_KEY)
  storage.removeItem(USER_KEY)
  storage.removeItem(LEGACY_REFRESH_KEY)
}

export function saveSession({ token, user, institution, schoolYear } = {}, remember = true) {
  if (typeof token !== 'string' || !token) {
    throw new Error('A belépési válasz nem tartalmaz érvényes tokent.')
  }

  clearSession()

  const storage = remember ? localStorage : sessionStorage
  storage.setItem(TOKEN_KEY, token)
  storage.setItem(USER_KEY, JSON.stringify({ user, institution, schoolYear }))
}

export function getAccessToken() {
  const token = localStorage.getItem(TOKEN_KEY) || sessionStorage.getItem(TOKEN_KEY)
  return token && token !== 'undefined' && token !== 'null' ? token : null
}

// returns { user, institution, schoolYear }
export function getUser() {
  const raw = localStorage.getItem(USER_KEY) || sessionStorage.getItem(USER_KEY)
  if (!raw) return null

  try {
    return JSON.parse(raw)
  } catch {
    return null
  }
}

export function clearSession() {
  clearStorage(localStorage)
  clearStorage(sessionStorage)
}

export function isLoggedIn() {
  return !!getAccessToken()
}
