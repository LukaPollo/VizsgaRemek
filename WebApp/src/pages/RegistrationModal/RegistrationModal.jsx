import { useEffect, useState } from 'react'
import './RegistrationModal.css'
import { apiPost } from '../../api/api'

export default function RegistrationModal({ institutionCode, onClose }) {
  // access request form data
  const [form, setForm] = useState({
    name: '',
    email: '',
    phone: '',
    message: ''
  })

  // form validation
  const [errors, setErrors] = useState({})
  const [loading, setLoading] = useState(false)
  const [serverError, setServerError] = useState('')
  const [sent, setSent] = useState(false)

  // close modal when escape key is pressed
  useEffect(() => {
    const onKey = (e) => e.key === 'Escape' && onClose()
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [onClose])

  // update form values when an input changes
  const handleChange = (e) => {
    const { name, value } = e.target
    setForm(prev => ({ ...prev, [name]: value }))
    setErrors(prev => ({ ...prev, [name]: '' }))
    setServerError('')
  }

  // validate form and submit access request
  const handleSubmit = async (e) => {
    e.preventDefault()

    // check required fields
    const newErrors = {}
    if (!form.name.trim()) newErrors.name = 'A név megadása kötelező.'

    if (!form.email.trim()) {
      newErrors.email = 'Az e-mail-cím megadása kötelező.'
    } else if (!/^\S+@\S+\.\S+$/.test(form.email)) {
      newErrors.email = 'Érvénytelen e-mail-cím.'
    }

    setErrors(newErrors)
    if (Object.keys(newErrors).length) return

    setLoading(true)
    setServerError('')

    try {
      // send access request to the backend
      await apiPost('/access-requests', { ...form, institutionCode })

      setSent(true)
    } catch (err) {
      setServerError(err.message)
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-card" onClick={(e) => e.stopPropagation()}>
        {/* close modal button */}
        <button className="modal-close" onClick={onClose} aria-label="Bezárás">
          <i className="bi bi-x-lg" />
        </button>
        {sent ? (
          <div className="modal-success">
            <h3>Elküldve!</h3>
            <p>A kérésed megérkezett a rendszergazdához. Jóváhagyás után e-mailben kapod meg a belépési adataidat.</p>
            <button type="button" className="btn-primary" onClick={onClose}>Rendben</button>
          </div>
        ) : (
          <>
            <header className="modal-header">
              <h3>Hozzáférés igénylése</h3>
              <p>Töltsd ki az adataidat, az iskola rendszergazdája bírálja el a kérésed.</p>
            </header>
            {serverError && (
              <div className="alert alert-error" role="alert">
                {serverError}
              </div>
            )}

            {/* access request form */}
            <form onSubmit={handleSubmit} className="login-form" noValidate>
              <div className="form-group">
                <label htmlFor="reqName">Teljes név</label>
                <input
                  id="reqName"
                  name="name"
                  type="text"
                  value={form.name}
                  onChange={handleChange}
                  className={errors.name ? 'input-error' : ''}
                />
                {errors.name && <span className="field-error">{errors.name}</span>}
              </div>

              <div className="form-group">
                <label htmlFor="reqEmail">Iskolai e-mail-cím</label>
                <input
                  id="reqEmail"
                  name="email"
                  type="email"
                  value={form.email}
                  onChange={handleChange}
                  className={errors.email ? 'input-error' : ''}
                />
                {errors.email && <span className="field-error">{errors.email}</span>}
              </div>

              <div className="form-group">
                <label htmlFor="reqPhone">Telefonszám (opcionális)</label>
                <input
                  id="reqPhone"
                  name="phone"
                  type="tel"
                  value={form.phone}
                  onChange={handleChange}
                />
              </div>

              <div className="form-group">
                <label htmlFor="reqMessage">Megjegyzés (opcionális)</label>
                <textarea
                  id="reqMessage"
                  name="message"
                  rows={3}
                  value={form.message}
                  onChange={handleChange}
                />
              </div>

              {/* submit access request */}
              <button type="submit" className="btn-primary" disabled={loading}>
                {loading ? <span className="spinner" /> : 'Kérés elküldése'}
              </button>
            </form>
          </>
        )}
      </div>
    </div>
  )
}
