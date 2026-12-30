import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { apiGet, apiPost } from '../api/api'

function getError(err) {
  if (err.status === 429)
  {
    return 'Túl sok próbálkozás, próbálja újra pár perc múlva.'
  }
  if (err.status)
  {
    return err.message
  }
  return 'Nem sikerült elérni a szervert. Próbálja újra később.'
}

export default function ForgotPasswordPage() {
  const [step, setStep] = useState(1)
  const [done, setDone] = useState(false)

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
  const [code, setCode] = useState('')
  const [password, setPassword] = useState('')
  const [again, setAgain] = useState('')

  const [error, setError] = useState('')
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

  async function handleSend(e) {
    e.preventDefault()
    setError('')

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

    setBusy(true)

    try {
      await apiPost('/auth/forgot-password', {
        institutionCode: school,
        email: email.trim(),
      })
      setStep(2)
    } catch (err) {
      setError(getError(err))
    } finally {
      setBusy(false)
    }
  }

  async function handleReset(e) {
    e.preventDefault()
    setError('')

    if (!/^\d{6}$/.test(code.trim()))
    {
      setError('A kód 6 számjegy.')
      return
    }
    if (password.length < 8)
    {
      setError('A jelszó legalább 8 karakter legyen.')
      return
    }
    if (password !== again)
    {
      setError('A két jelszó nem egyezik.')
      return
    }

    setBusy(true)

    try {
      await apiPost('/auth/reset-password', {
        institutionCode: school,
        email: email.trim(),
        code: code.trim(),
        password,
      })
      setDone(true)
    } catch (err) {
      setError(getError(err))
    } finally {
      setBusy(false)
    }
  }

  function back() {
    setStep(1)
    setError('')
    setCode('')
    setPassword('')
    setAgain('')
  }

  if (done)
  {
    return (
      <section className="auth soft">
        <div className="container">
          <div className="row row-cols-1 row-cols-lg-2 g-4 g-lg-5 align-items-start">
            <div>
              <h1 className="fs-1">Elfelejtett jelszó</h1>
              <p className="sub text-body-secondary">
                Kódot küldünk az e-mail címedre, azzal adhatsz meg új jelszót.
              </p>
            </div>

            <div className="card box w-100 p-4">
              <div className="alert alert-success rounded-3 mb-0" role="status">
                <b>A jelszavad megváltozott.</b>
                <br />
                <Link className="alert-link" to="/tanar/belepes">
                  Belépés
                </Link>
              </div>
            </div>
          </div>
        </div>
      </section>
    )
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

  let errMsg = null
  if (error)
  {
    errMsg = (
      <p className="text-danger-emphasis small mb-0" role="alert">
        {error}
      </p>
    )
  }

  let c1 = 'step'
  if (step === 1)
  {
    c1 = 'step on'
  }

  let c2 = 'step'
  if (step === 2)
  {
    c2 = 'step on'
  }

  let sendText = 'Kód küldése'
  if (busy)
  {
    sendText = 'Küldés…'
  }

  let saveText = 'Jelszó módosítása'
  if (busy)
  {
    saveText = 'Módosítás…'
  }

  let form = null
  if (step === 1)
  {
    form = (
      <form className="d-grid gap-3" onSubmit={handleSend} noValidate>
        <div>
          <label className="form-label small fw-semibold" htmlFor="forgot-institution">
            Iskola
          </label>
          <select
            id="forgot-institution"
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
          <label className="form-label small fw-semibold" htmlFor="forgot-email">
            E-mail cím
          </label>
          <input
            id="forgot-email"
            className="form-control"
            type="email"
            autoComplete="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </div>

        {errMsg}

        <button className="btn btn-primary w-100" type="submit" disabled={busy || !school}>
          {sendText}
        </button>
      </form>
    )
  }
  else
  {
    form = (
      <form className="d-grid gap-3" onSubmit={handleReset} noValidate>
        <p className="text-body-secondary mb-0">
          Ha a cím létezik, 6 jegyű kódot küldtünk rá. 15 percig érvényes.
        </p>

        <div>
          <label className="form-label small fw-semibold" htmlFor="reset-code">
            Kód
          </label>
          <input
            id="reset-code"
            className="form-control"
            inputMode="numeric"
            maxLength={6}
            placeholder="6 számjegy"
            value={code}
            onChange={(e) => setCode(e.target.value)}
          />
        </div>

        <div>
          <label className="form-label small fw-semibold" htmlFor="new-password">
            Új jelszó{' '}
            <small className="fw-normal text-body-secondary">Legalább 8 karakter.</small>
          </label>
          <input
            id="new-password"
            className="form-control"
            type="password"
            autoComplete="new-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>

        <div>
          <label className="form-label small fw-semibold" htmlFor="password-again">
            Új jelszó még egyszer
          </label>
          <input
            id="password-again"
            className="form-control"
            type="password"
            autoComplete="new-password"
            value={again}
            onChange={(e) => setAgain(e.target.value)}
          />
        </div>

        {errMsg}

        <button className="btn btn-primary w-100" type="submit" disabled={busy}>
          {saveText}
        </button>

        <div>
          <button type="button" className="linkbtn" onClick={back}>
            Vissza az e-mail megadásához
          </button>
        </div>
      </form>
    )
  }

  return (
    <section className="auth soft">
      <div className="container">
        <div className="row row-cols-1 row-cols-lg-2 g-4 g-lg-5 align-items-start">
          <div>
            <h1 className="fs-1">Elfelejtett jelszó</h1>
            <p className="sub text-body-secondary">
              Kódot küldünk az e-mail címedre, azzal adhatsz meg új jelszót.
            </p>
          </div>

          <div className="card box w-100 p-4">
            <div className="d-flex flex-wrap gap-2 mb-3">
              <span className={c1}>1. E-mail</span>
              <span className={c2}>2. Kód és új jelszó</span>
            </div>

            {form}

            <p className="mt-3 mb-0 small">
              <Link to="/tanar/belepes">Vissza a belépéshez</Link>
            </p>
          </div>
        </div>
      </div>
    </section>
  )
}
