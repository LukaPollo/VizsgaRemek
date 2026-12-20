import { useEffect, useState } from 'react'
import './ForgotPasswordModal.css'
import { apiPost } from '../../api/api'

export default function ForgotPasswordModal({ institutionCode, onClose }) {
  const [step, setStep] = useState(1) 
  const [email, setEmail] = useState('')
  const [code, setCode] = useState('')
  const [password, setPassword] = useState('')
  const [passwordAgain, setPasswordAgain] = useState('')
  const [error, setError] = useState('')
  const [info, setInfo] = useState('')
  const [loading, setLoading] = useState(false)




  useEffect(() => {
    const onKey = (e) => e.key === 'Escape' && onClose()
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [onClose])

  const handleSendCode = async (e) => {
    e.preventDefault()
    setError('')

    if (!institutionCode) {
      setError('Előbb válassz intézményt a bejelentkező oldalon.')
      return
    }
    if (!email.trim()) {
      setError('Add meg az e-mail-címed.')
      return
    }

    setLoading(true)
    try {
      const data = await apiPost('/auth/forgot-password', { institutionCode, email })
      setInfo(data.message)
      setStep(2)
    } catch (err) {
      setError(err.message)
    } finally {
      setLoading(false)
    }
  }

  const handleReset = async (e) => {
    e.preventDefault()
    setError('')

    if (!code.trim()) {
      setError('Add meg a kapott kódot.')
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

    setLoading(true)
    try {
      const data = await apiPost('/auth/reset-password', { institutionCode, email, code, password })
      setInfo(data.message)
      setStep(3)
    } catch (err) {
      setError(err.message)
    } finally {
      setLoading(false)
    }
  }



  
  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal-card" onClick={(e) => e.stopPropagation()}>
        <button className="modal-close" onClick={onClose} aria-label="Bezárás">
          <i className="bi bi-x-lg" />
        </button>

        {step === 3 ? (
          <div className="modal-success">
            <h3>Jelszó megváltoztatva</h3>
            <p>{info}</p>
            <button type="button" className="btn-primary" onClick={onClose}>Rendben</button>
          </div>
        ) : step === 1 ? (
          <>
            <header className="modal-header">
              <h3>Elfelejtett jelszó</h3>
              <p>Add meg az e-mail-címed, elküldjük a visszaállító kódot.</p>
            </header>

            {error && <div className="alert alert-error" role="alert">{error}</div>}

            <form onSubmit={handleSendCode} className="login-form" noValidate>
              <div className="form-group">
                <label htmlFor="fpEmail">Iskolai e-mail-cím</label>
                <input
                  id="fpEmail"
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  autoFocus
                />
              </div>

              <button type="submit" className="btn-primary" disabled={loading}>
                {loading ? <span className="spinner" /> : 'Kód küldése'}
              </button>
            </form>
          </>
        ) : (
          <>
            <header className="modal-header">
              <h3>Add meg a kódot</h3>
              <p>{info}</p>
            </header>

            {error && <div className="alert alert-error" role="alert">{error}</div>}

            <form onSubmit={handleReset} className="login-form" noValidate>
              <div className="form-group">
                <label htmlFor="fpCode">Kód</label>
                <input
                  id="fpCode"
                  type="text"
                  value={code}
                  onChange={(e) => setCode(e.target.value)}
                  autoFocus
                />
              </div>

              <div className="form-group">
                <label htmlFor="fpPassword">Új jelszó</label>
                <input
                  id="fpPassword"
                  type="password"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  autoComplete="new-password"
                />
              </div>

              <div className="form-group">
                <label htmlFor="fpPasswordAgain">Új jelszó újra</label>
                <input
                  id="fpPasswordAgain"
                  type="password"
                  value={passwordAgain}
                  onChange={(e) => setPasswordAgain(e.target.value)}
                  autoComplete="new-password"
                />
              </div>

              <button type="submit" className="btn-primary" disabled={loading}>
                {loading ? <span className="spinner" /> : 'Jelszó megváltoztatása'}
              </button>
            </form>
          </>
        )}
      </div>
    </div>
  )
}
