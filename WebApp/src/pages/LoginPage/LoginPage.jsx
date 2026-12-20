import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router'
import './LoginPage.css' 
import { apiGet, apiPost } from '../../api/api'
import { saveSession } from '../../api/auth'
import RegistrationModal from "../RegistrationModal/RegistrationModal";
import ForgotPasswordModal from "../ForgotPasswordModal/ForgotPasswordModal";

export default function LoginPage() {
  const navigate = useNavigate()

  // available institutions loaded from the backend
  const [institutions, setInstitutions] = useState([])

  // login form data
  const [form, setForm] = useState({
    institutionCode: '',
    email: '',
    password: '',
    remember: false
  })

  // form validation
  const [errors, setErrors] = useState({})
  const [showPassword, setShowPassword] = useState(false)
  const [loading, setLoading] = useState(false)
  const [serverError, setServerError] = useState('')
  const [showRequestForm, setShowRequestForm] = useState(false)
  const [showForgotPassword, setShowForgotPassword] = useState(false)

  useEffect(() => {
    apiGet('/institutions')
      .then(data => setInstitutions(data.items || data || []))
      .catch(() => setInstitutions([]))
  }, [])

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target

    setForm(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value
    }))

    setErrors(prev => ({ ...prev, [name]: '' }))
    setServerError('')
  }

  // validate form and submit login request
  const handleSubmit = async (e) => {
    e.preventDefault()

    const newErrors = {}

    // check required fields
    if (!form.institutionCode) {
      newErrors.institutionCode = 'Válassz intézményt.'
    }

    if (!form.email.trim()) {
      newErrors.email = 'Az e-mail-cím megadása kötelező.'
    } else if (!/^\S+@\S+\.\S+$/.test(form.email)) {
      newErrors.email = 'Érvénytelen e-mail-cím.'
    }

    if (!form.password) {
      newErrors.password = 'A jelszó megadása kötelező.'
    }

    setErrors(newErrors)
    if (Object.keys(newErrors).length) return

    setLoading(true)
    setServerError('')

    try {
      // send login to the backend
      const data = await apiPost('/auth/login', {
        institutionCode: form.institutionCode,
        email: form.email,
        password: form.password,
        client: 'web'
      })

      // save and redirect after successful login
      saveSession(data, form.remember)
      navigate('/')
    } catch (err) {
      setServerError(err.message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="login-wrapper">
      <main className="login-form-panel">
        <div className="login-card">

          <header className="login-header">
            <h2>Üdvözlünk újra!</h2>
            <p>Jelentkezz be a tanári felület eléréséhez.</p>
          </header>

          {serverError && (
            <div className="alert alert-error" role="alert">
              {serverError}
            </div>
          )}

          {/* login form */}
          <form onSubmit={handleSubmit} className="login-form" noValidate>
            <div className="form-group">
              <label htmlFor="institutionCode">Intézmény</label>

              <select
                id="institutionCode"
                name="institutionCode"
                value={form.institutionCode}
                onChange={handleChange}
                className={errors.institutionCode ? 'input-error' : ''}
              >
                <option value="">Válassz intézményt</option>
                {institutions.map(inst => (
                  <option key={inst.code} value={inst.code}>
                    {inst.name || inst.shortName}
                  </option>
                ))}
              </select>

              {errors.institutionCode && (
                <span className="field-error">{errors.institutionCode}</span>
              )}
            </div>

            <div className="form-group">
              <label htmlFor="email">Iskolai e-mail-cím</label>

              <input
                id="email"
                name="email"
                type="email"
                placeholder="tanar@iskola.hu"
                value={form.email}
                onChange={handleChange}
                className={errors.email ? 'input-error' : ''}
                autoComplete="email"
              />

              {errors.email && (
                <span className="field-error">{errors.email}</span>
              )}
            </div>

            {/* pwd visibility toggle */}
            <div className="form-group">
              <div className="label-row">
                <label htmlFor="password">Jelszó</label>

                <button
                  type="button"
                  className="link-button"
                  onClick={() => setShowForgotPassword(true)}
                >
                  Elfelejtetted a jelszavad?
                </button>
              </div>

              <div className="password-field">
                <input
                  id="password"
                  name="password"
                  type={showPassword ? 'text' : 'password'}
                  placeholder="Add meg a jelszavad"
                  value={form.password}
                  onChange={handleChange}
                  className={errors.password ? 'input-error' : ''}
                  autoComplete="current-password"
                />

                <button
                  type="button"
                  className="toggle-password"
                  onClick={() => setShowPassword(prev => !prev)}
                  aria-label={showPassword ? 'Jelszó elrejtése' : 'Jelszó megjelenítése'}
                  title={showPassword ? 'Jelszó elrejtése' : 'Jelszó megjelenítése'}
                >
                  <i className={showPassword ? 'bi bi-eye' : 'bi bi-eye-slash'} />
                </button>
              </div>

              {errors.password && (
                <span className="field-error">{errors.password}</span>
              )}
            </div>

            {/* remember me option (local vs session storage)*/}
            <label className="checkbox-row">
              <input
                type="checkbox"
                name="remember"
                checked={form.remember}
                onChange={handleChange}
              />
              <span>Maradjak bejelentkezve</span>
            </label>

            {/* submit form btn*/}
            <button type="submit" className="btn-primary" disabled={loading}>
              {loading ? <span className="spinner" /> : 'Bejelentkezés'}
            </button>

          </form>

          {/* teacher registration modal pre-text*/}
          <p className="signup-text">
            Még nincs hozzáférésed?{' '}
            <button
              type="button"
              className="link-button"
              onClick={() => setShowRequestForm(true)}
            >
              Hozzáférés igénylése
            </button>
          </p>

        </div>
      </main>

      {/* modal form (RegistrationModal.jsx)*/}
      {showRequestForm && (
        <RegistrationModal
          institutionCode={form.institutionCode}
          onClose={() => setShowRequestForm(false)}
        />
      )}
      {/*modal from ForgotpasswordModal.jsx*/}
      {showForgotPassword && (
        <ForgotPasswordModal
          institutionCode={form.institutionCode}
          onClose={() => setShowForgotPassword(false)}
        />
      )}
    </div>
  )
}