import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { apiGet, apiPost } from '../api/api'
import { isLoggedIn, saveSession } from '../api/auth'

export default function LoginPage() {
  const navigate = useNavigate()
  const location = useLocation()

  const [schools, setSchools] = useState([])
  const [loading, setLoading] = useState(true)
  const [loadErr, setLoadErr] = useState('')

  let saved = localStorage.getItem('op_last_institution')
  if (!saved)
  {
    saved = ''
  }
  const [picked, setPicked] = useState(saved)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [remember, setRemember] = useState(true)

  const [error, setError] = useState('')
  const [adminErr, setAdminErr] = useState(false)
  const [busy, setBusy] = useState(false)

  function loadSchools() {
    apiGet('/institutions')
      .then((data) => {
        setSchools(data)
        setLoading(false)
      })
      .catch(() => {
        setLoadErr('Az iskolák betöltése nem sikerült.')
        setLoading(false)
      })
  }

  useEffect(() => {
    loadSchools()
  }, [])

  // stay logged in, so do not show the login page
  useEffect(() => {
    if (isLoggedIn())
    {
      navigate('/tanar/app', { replace: true })
    }
  }, [navigate])

  // if the saved school is not in the list, pick the first one
  let school = ''
  if (schools.some((item) => item.code === picked))
  {
    school = picked
  }
  else if (schools.length > 0)
  {
    school = schools[0].code
  }

  function retry() {
    setLoading(true)
    setLoadErr('')
    loadSchools()
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setAdminErr(false)

    if (!school)
    {
      if (loading)
      {
        setError('Az iskolák még töltődnek.')
      }
      else
      {
        setError('Válassz iskolát.')
      }
      return
    }
    if (!email.trim())
    {
      setError('Add meg az e-mail címed.')
      return
    }
    if (!/^\S+@\S+\.\S+$/.test(email.trim()))
    {
      setError('Adj meg egy érvényes e-mail címet.')
      return
    }
    if (!password)
    {
      setError('Add meg a jelszavad.')
      return
    }

    setBusy(true)

    try {
      const data = await apiPost('/auth/login', {
        institutionCode: school,
        email: email.trim(),
        password,
        client: 'web',
      })

      saveSession(data, remember)
      localStorage.setItem('op_last_institution', school)

      let target = '/tanar/app'
      if (location.state && location.state.from && location.state.from.startsWith('/tanar/app'))
      {
        target = location.state.from
      }

      if (data.user.mustChangePassword)
      {
        navigate('/tanar/app/profil', { replace: true })
      }
      else
      {
        navigate(target, { replace: true })
      }
    }

    // Every error code msg
    catch (err) {
      if (err.status === 401)
      {
        setError('Hibás e-mail cím vagy jelszó.')
      }
      else if (err.status === 403)
      {
        setAdminErr(true)
        setError(
          'Ez a fiók az asztali programhoz tartozik. Ha iskolai admin vagy, használd az iskolai oldalt.',
        )
      }
      else if (err.status === 423)
      {
        setError(err.message)
      }
      else if (err.status === 429)
      {
        setError('Túl sok próbálkozás, próbáld újra pár perc múlva.')
      }
      else if (err.status)
      {
        setError(err.message)
      } 
      else
      {
        setError('Nem sikerült elérni a szervert. Próbáld újra később.')
      }
    }

    finally {
      setBusy(false)
    }
  }



  let options = null
  if (loading)
  {
    options = <option value="">Iskolák betöltése…</option>
  }
  else if (schools.length === 0)
  {
    options = <option value="">Nincs elérhető iskola</option>
  }

  let loadMsg = null
  if (loadErr)
  {
    loadMsg = (
      <p className="text-danger-emphasis small mb-0" role="alert">
        {loadErr}{' '}
        <button type="button" className="linkbtn" onClick={retry}>
          Újrapróbálom
        </button>
      </p>
    )
  }

  let adminLink = null
  if (adminErr)
  {
    adminLink = <Link to="/admin">Tovább az iskolai oldalra</Link>
  }

  let errMsg = null
  if (error)
  {
    errMsg = (
      <p className="text-danger-emphasis small mb-0" role="alert">
        {error} {adminLink}
      </p>
    )
  }

  let btnText = 'Bejelentkezés'
  if (busy)
  {
    btnText = 'Belépés…'
  }

  return (
    <section className="auth soft">
      <div className="container">
        <div className="row row-cols-1 row-cols-lg-2 g-4 g-lg-5 align-items-start">
          <div>
            <h1 className="fs-1">Tanári belépés</h1>
            <p className="sub text-body-secondary">
              Az iskola által megadott e-mail címmel és a saját jelszavaddal.
            </p>
            <p className="text-body-secondary">
              Még nincs fiókod? <Link to="/tanar/hozzaferes">Hozzáférés kérése</Link>
            </p>
          </div>

          <div className="card box w-100 p-4">
            <form className="d-grid gap-3" onSubmit={handleSubmit} noValidate>
              <div>
                <label className="form-label small fw-semibold" htmlFor="institution">
                  Iskola
                </label>
                <select
                  id="institution"
                  className="form-select"
                  value={school}
                  onChange={(e) => setPicked(e.target.value)}
                  disabled={loading || schools.length === 0}
                >
                  {options}
                  {schools.map((item) => (
                    <option key={item.code} value={item.code}>
                      {item.name}
                    </option>
                  ))}
                </select>
              </div>

              {loadMsg}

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

              {errMsg}

              <button
                className="btn btn-primary w-100"
                type="submit"
                disabled={busy || !school}
              >
                {btnText}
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
