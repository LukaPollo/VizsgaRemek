const TOKEN_KEY = 'op_access_token'
const USER_KEY = 'op_user'
const LEGACY_REFRESH_KEY = 'op_refresh_token'

function clearStorage(storage) {
  storage.removeItem(TOKEN_KEY)
  storage.removeItem(USER_KEY)
  storage.removeItem(LEGACY_REFRESH_KEY)
}

export function saveSession(data, remember = true) {
  if (!data || typeof data.token !== 'string' || !data.token)
  {
    throw new Error('A belépési válasz nem tartalmaz érvényes tokent.')
  }

  clearSession()

  let storage = sessionStorage
  if (remember)
  {
    storage = localStorage
  }

  storage.setItem(TOKEN_KEY, data.token)
  storage.setItem(
    USER_KEY,
    JSON.stringify({
      user: data.user,
      institution: data.institution,
      schoolYear: data.schoolYear,
    }),
  )
}

export function getAccessToken() {
  let token = localStorage.getItem(TOKEN_KEY)
  if (!token)
  {
    token = sessionStorage.getItem(TOKEN_KEY)
  }
  if (!token || token === 'undefined' || token === 'null')
  {
    return null
  }
  return token
}

// returns { user, institution, schoolYear }
export function getUser() {
  let raw = localStorage.getItem(USER_KEY)
  if (!raw)
  {
    raw = sessionStorage.getItem(USER_KEY)
  }
  if (!raw)
  {
    return null
  }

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
  if (getAccessToken())
  {
    return true
  }
  return false
}
