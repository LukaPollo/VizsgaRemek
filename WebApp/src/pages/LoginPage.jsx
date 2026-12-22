import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { apiGet, apiPost } from '../api/api'
import { isLoggedIn, saveSession } from '../api/auth'

export default function LoginPage() {
  const navigate = useNavigate()
  const location = useLocation()

  const [institutions, setInstitutions] = useState([])
  const [institutionsLoading, setInstitutionsLoading] = useState(true)
  const [institutionsError, setInstitutionsError] = useState('')

  let savedCode = localStorage.getItem('op_last_institution')
  if (!savedCode) {
    savedCode = ''
  }
  const [selectedCode, setSelectedCode] = useState(savedCode)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [remember, setRemember] = useState(true)

  const [error, setError] = useState('')
  const [adminError, setAdminError] = useState(false)
  const [submitting, setSubmitting] = useState(false)

  function loadInstitutions() {
    apiGet('/institutions')
      .then((data) => {
        setInstitutions(data)
        setInstitutionsLoading(false)
      })
      .catch(() => {
        setInstitutionsError('Az iskolák betöltése nem sikerült.')
        setInstitutionsLoading(false)
      })
  }

  useEffect(() => {
    loadInstitutions()
  }, [])

  // stay logged in, so do not show the login page
  useEffect(() => {
    if (isLoggedIn()) {
      navigate('/tanar/app', { replace: true })
    }
  }, [navigate])

  // if the saved school is not in the list, pick the first one
  let institutionCode = ''
  if (institutions.some((item) => item.code === selectedCode)) {
    institutionCode = selectedCode
  } else if (institutions.length > 0) {
    institutionCode = institutions[0].code
  }

  function retryInstitutions() {
    setInstitutionsLoading(true)
    setInstitutionsError('')
    loadInstitutions()
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setAdminError(false)

    if (!institutionCode) {
      if (institutionsLoading) {
        setError('Az iskolák még töltődnek.')
      } 
      else {
        setError('Válassz iskolát.')
      }
      return
    }
    if (!email.trim()) {
      setError('Add meg az e-mail címed.')
      return
    }
    if (!/^\S+@\S+\.\S+$/.test(email.trim())) {
      setError('Adj meg egy érvényes e-mail címet.')
      return
    }
    if (!password) {
      setError('Add meg a jelszavad.')
      return
    }

    setSubmitting(true)

    try {
      const data = await apiPost('/auth/login', {
        institutionCode,
        email: email.trim(),
        password,
        client: 'web',
      })

      saveSession(data, remember)
      localStorage.setItem('op_last_institution', institutionCode)

      let target = '/tanar/app'
      if (
        location.state &&
        location.state.from &&
        location.state.from.startsWith('/tanar/app')
      ) {
        target = location.state.from
      }

      if (data.user.mustChangePassword) {
        navigate('/tanar/app/profil', { replace: true })
      } 
      else {
        navigate(target, { replace: true })
      }
    } 
    
    // Every error code msg
    catch (err) {
      if (err.status === 401) {
        setError('Hibás e-mail cím vagy jelszó.')
      } 
      else if (err.status === 403) {
        setAdminError(true)
        setError(
          'Ez a fiók az asztali programhoz tartozik. Ha iskolai admin vagy, használd az iskolai oldalt.',
        )
      } 
      else if (err.status === 423) {
        setError(err.message)
      } 
      else if (err.status === 429) {
        setError('Túl sok próbálkozás, próbáld újra pár perc múlva.')
      } 
      else if (err.status) {
        setError(err.message)
      } 
      else {
        setError('Nem sikerült elérni a szervert. Próbáld újra később.')
      }
    } 

    
    finally {
      setSubmitting(false)
    }
  }

  let selectOptions = null
  if (institutionsLoading) {
    selectOptions = <option value="">Iskolák betöltése…</option>
  } 
  else if (institutions.length === 0) {
    selectOptions = <option value="">Nincs elérhető iskola</option>
  }

  let institutionsErrorMessage = null
  if (institutionsError) {
    institutionsErrorMessage = (
      <p className="text-danger-emphasis small mb-0" role="alert">
        {institutionsError}{' '}
        <button
          type="button"
          className="border-0 bg-transparent p-0 text-blue fw-semibold text-decoration-underline"
          onClick={retryInstitutions}
        >
          Újrapróbálom
        </button>
      </p>
    )
  }

  let adminLink = null
  if (adminError) {
    adminLink = <Link to="/admin">Tovább az iskolai oldalra</Link>
  }

  let errorText = null
  if (error) {
    errorText = (
      <p className="text-danger-emphasis small mb-0" role="alert">
        {error} {adminLink}
      </p>
    )
  }

  let submitText = 'Bejelentkezés'
  if (submitting) {
    submitText = 'Belépés…'
  }

  return (
    <section className="auth bg-soft">
      <div className="container">
        <div className="row row-cols-1 row-cols-lg-2 g-4 g-lg-5 align-items-start">
          <div>
            <h1 className="fs-1">Tanári belépés</h1>
            <p className="auth-lead text-body-secondary">
              Az iskola által megadott e-mail címmel és a saját jelszavaddal.
            </p>
            <p className="text-body-secondary">
              Még nincs fiókod? <Link to="/tanar/hozzaferes">Hozzáférés kérése</Link>
            </p>
          </div>

          <div className="card auth-card w-100 p-4">
            <form className="d-grid gap-3" onSubmit={handleSubmit} noValidate>
              <div>
                <label className="form-label small fw-semibold" htmlFor="institution">
                  Iskola
                </label>
                <select
                  id="institution"
                  className="form-select"
                  value={institutionCode}
                  onChange={(e) => setSelectedCode(e.target.value)}
                  disabled={institutionsLoading || institutions.length === 0}
                >
                  {selectOptions}
                  {institutions.map((item) => (
                    <option key={item.code} value={item.code}>
                      {item.name}
                    </option>
                  ))}
                </select>
              </div>

              {institutionsErrorMessage}

              <div>
                <label className="form-label small fw-semibold" htmlFor="login-email">
                  E-mail cím
                </label>
                <input
                  id="login-email"
                  className="form-control"
                  type="email"
                  autoComplete="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                />
              </div>

              <div>
                <label className="form-label small fw-semibold" htmlFor="login-password">
                  Jelszó
                </label>
                <input
                  id="login-password"
                  className="form-control"
                  type="password"
                  autoComplete="current-password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                />
              </div>

              <div className="form-check">
                <input
                  id="remember"
                  className="form-check-input"
                  type="checkbox"
                  checked={remember}
                  onChange={(e) => setRemember(e.target.checked)}
                />
                <label className="form-check-label fw-medium" htmlFor="remember">
                  Maradjak bejelentkezve
                </label>
              </div>

              {errorText}

              <button
                className="btn btn-primary w-100"
                type="submit"
                disabled={submitting || !institutionCode}
              >
                {submitText}
              </button>

              <Link to="/jelszo" className="small">
                Elfelejtett jelszó?
              </Link>
            </form>
          </div>
        </div>
      </div>
    </section>
  )
}
