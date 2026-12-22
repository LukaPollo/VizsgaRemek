import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { apiGet, apiPost } from '../api/api'

function errorMessage(err) {
  if (err.status === 429) return 'Túl sok próbálkozás, próbálja újra pár perc múlva.'
  if (err.status) return err.message
  return 'Nem sikerült elérni a szervert. Próbálja újra később.'
}

export default function ForgotPasswordPage() {
  const [step, setStep] = useState(1)
  const [done, setDone] = useState(false)

  const [institutions, setInstitutions] = useState([])
  const [institutionsLoading, setInstitutionsLoading] = useState(true)
  const [institutionsError, setInstitutionsError] = useState('')

  let savedCode = localStorage.getItem('op_last_institution')
  if (!savedCode) {
    savedCode = ''
  }
  const [selectedCode, setSelectedCode] = useState(savedCode)
  const [email, setEmail] = useState('')
  const [code, setCode] = useState('')
  const [password, setPassword] = useState('')
  const [passwordAgain, setPasswordAgain] = useState('')

  const [error, setError] = useState('')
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

  let institutionCode = ''
  if (institutions.some((item) => item.code === selectedCode)) {
    institutionCode = selectedCode
  } 
  else if (institutions.length > 0) {
    institutionCode = institutions[0].code
  }

  function retryInstitutions() {
    setInstitutionsLoading(true)
    setInstitutionsError('')
    loadInstitutions()
  }

  async function handleSendCode(e) {
    e.preventDefault()
    setError('')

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

    setSubmitting(true)

    try {
      await apiPost('/auth/forgot-password', {
        institutionCode,
        email: email.trim(),
      })
      setStep(2)
    } 
    catch (err) {
      setError(errorMessage(err))
    } 
    finally {
      setSubmitting(false)
    }
  }

  async function handleResetPassword(e) {
    e.preventDefault()
    setError('')

    if (!/^\d{6}$/.test(code.trim())) {
      setError('A kód 6 számjegy.')
      return
    }
    if (password.length < 8) {
      setError('A jelszó legalább 8 karakter legyen.')
      return
    }
    if (password !== passwordAgain) {
      setError('A két jelszó nem egyezik.')
      return
    }

    setSubmitting(true)

    try {
      await apiPost('/auth/reset-password', {
        institutionCode,
        email: email.trim(),
        code: code.trim(),
        password,
      })
      setDone(true)
    } 
    catch (err) {
      setError(errorMessage(err))
    } 
    finally {
      setSubmitting(false)
    }
  }

  function backToEmail() {
    setStep(1)
    setError('')
    setCode('')
    setPassword('')
    setPasswordAgain('')
  }

  if (done) {
    return (
      <section className="auth bg-soft">
        <div className="container">
          <div className="row row-cols-1 row-cols-lg-2 g-4 g-lg-5 align-items-start">
            <div>
              <h1 className="fs-1">Elfelejtett jelszó</h1>
              <p className="auth-lead text-body-secondary">
                Kódot küldünk az e-mail címedre, azzal adhatsz meg új jelszót.
              </p>
            </div>

            <div className="card auth-card w-100 p-4">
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

  let errorText = null
  if (error) {
    errorText = (
      <p className="text-danger-emphasis small mb-0" role="alert">
        {error}
      </p>
    )
  }

  let stepOneClass = 'rounded-pill small fw-semibold px-3 py-1 bg-soft text-body-secondary'
  if (step === 1) {
    stepOneClass = 'rounded-pill small fw-semibold px-3 py-1 bg-blue-soft text-blue'
  }

  let stepTwoClass = 'rounded-pill small fw-semibold px-3 py-1 bg-soft text-body-secondary'
  if (step === 2) {
    stepTwoClass = 'rounded-pill small fw-semibold px-3 py-1 bg-blue-soft text-blue'
  }

  let sendText = 'Kód küldése'
  if (submitting) {
    sendText = 'Küldés…'
  }

  let resetText = 'Jelszó módosítása'
  if (submitting) {
    resetText = 'Módosítás…'
  }

  let form = null
  if (step === 1) {
    form = (
      <form className="d-grid gap-3" onSubmit={handleSendCode} noValidate>
        <div>
          <label className="form-label small fw-semibold" htmlFor="forgot-institution">
            Iskola
          </label>
          <select
            id="forgot-institution"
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

        {errorText}

        <button
          className="btn btn-primary w-100"
          type="submit"
          disabled={submitting || !institutionCode}
        >
          {sendText}
        </button>
      </form>
    )
  } else {
    form = (
      <form className="d-grid gap-3" onSubmit={handleResetPassword} noValidate>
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
            value={passwordAgain}
            onChange={(e) => setPasswordAgain(e.target.value)}
          />
        </div>

        {errorText}

        <button className="btn btn-primary w-100" type="submit" disabled={submitting}>
          {resetText}
        </button>

        <div>
          <button
            type="button"
            className="border-0 bg-transparent p-0 text-blue fw-semibold text-decoration-underline"
            onClick={backToEmail}
          >
            Vissza az e-mail megadásához
          </button>
        </div>
      </form>
    )
  }

  return (
    <section className="auth bg-soft">
      <div className="container">
        <div className="row row-cols-1 row-cols-lg-2 g-4 g-lg-5 align-items-start">
          <div>
            <h1 className="fs-1">Elfelejtett jelszó</h1>
            <p className="auth-lead text-body-secondary">
              Kódot küldünk az e-mail címedre, azzal adhatsz meg új jelszót.
            </p>
          </div>

          <div className="card auth-card w-100 p-4">
            <div className="d-flex flex-wrap gap-2 mb-3">
              <span className={stepOneClass}>1. E-mail</span>
              <span className={stepTwoClass}>2. Kód és új jelszó</span>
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
