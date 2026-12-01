import { useState } from 'react'
import './LoginPage.css'

const DEMO_USER = {
  email: 'demo@example.com',
  password: 'password123'
}

export default function LoginPage({ onLogin }) {
  const [form, setForm] = useState({
    email: '',
    password: '',
    remember: false
  })

  const [errors, setErrors] = useState({})
  const [showPassword, setShowPassword] = useState(false)
  const [loading, setLoading] = useState(false)
  const [serverError, setServerError] = useState('')

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target

    setForm(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value
    }))

    setErrors(prev => ({ ...prev, [name]: '' }))
    setServerError('')
  }

  const handleSubmit = async (e) => {
    e.preventDefault()

    const newErrors = {}

    if (!form.email.trim()) {
      newErrors.email = 'Az e-mail-cím megadása kötelező.'
    } else if (!/^\S+@\S+\.\S+$/.test(form.email)) {
      newErrors.email = 'Érvénytelen e-mail-cím.'
    }

    if (!form.password) {
      newErrors.password = 'A jelszó megadása kötelező.'
    } else if (form.password.length < 6) {
      newErrors.password = 'A jelszónak legalább 6 karakter hosszúnak kell lennie.'
    }

    setErrors(newErrors)

    if (Object.keys(newErrors).length) return

    setLoading(true)
    setServerError('')

    try {
      // Ide kerül majd a Node1 API hívása.
      await new Promise(resolve => setTimeout(resolve, 1000))

      if (
        form.email !== DEMO_USER.email ||
        form.password !== DEMO_USER.password
      ) {
        throw new Error('Hibás e-mail-cím vagy jelszó.')
      }

      onLogin?.({
        email: form.email,
        remember: form.remember
      })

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

          <form onSubmit={handleSubmit} className="login-form" noValidate>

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

            <div className="form-group">
              <div className="label-row">
                <label htmlFor="password">Jelszó</label>

                <button
                  type="button"
                  className="link-button"
                  onClick={() => alert('A jelszó-visszaállítás később lesz elérhető.')}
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

            <label className="checkbox-row">
              <input
                type="checkbox"
                name="remember"
                checked={form.remember}
                onChange={handleChange}
              />
              <span>Maradjak bejelentkezve</span>
            </label>

            <button type="submit" className="btn-primary" disabled={loading}>
              {loading ? <span className="spinner" /> : 'Bejelentkezés'}
            </button>

          </form>

          <p className="signup-text">
            Még nincs hozzáférésed?{' '}
            <button
              type="button"
              className="link-button"
              onClick={() => alert('A hozzáférés igényléséhez fordulj az iskola rendszergazdájához.')}
            >
              Hozzáférés igénylése
            </button>
          </p>

        </div>
      </main>
    </div>
  )
}
