import { useState } from 'react'
import { Link, NavLink } from 'react-router-dom'

export default function Header() {
  const [open, setOpen] = useState(false)

  function closeMenu() {
    setOpen(false)
  }

  let menuLabel = 'Menü megnyitása'
  let menuIcon = 'bi bi-list'
  let navClass = 'collapse navbar-collapse'

  if (open) {
    menuLabel = 'Menü bezárása'
    menuIcon = 'bi bi-x-lg'
    navClass = 'collapse navbar-collapse show'
  }

  return (
    <header className="top sticky-top border-bottom">
      <div className="container">
        <nav className="navbar navbar-expand-lg px-0" aria-label="Fő menü">
          <Link
            className="logo d-flex align-items-center gap-2 me-auto p-0 fw-bold text-reset text-decoration-none"
            to="/"
            onClick={closeMenu}
          >
            <i>OP</i>
            <span>
              Oktatási Pénzügykezelő
              <small>iskolai pénz- és tárgykezelés</small>
            </span>
          </Link>

          <button
            type="button"
            className="navbar-toggler bg-card p-2 fs-4"
            aria-label={menuLabel}
            aria-expanded={open}
            aria-controls="public-nav"
            onClick={() => setOpen(!open)}
          >
            <i className={menuIcon} aria-hidden="true"></i>
          </button>

          <div id="public-nav" className={navClass}>
            <div className="navbar-nav ms-lg-auto align-items-lg-center gap-1 py-2 py-lg-0">
              <NavLink className="nav-link rounded-1" to="/" end onClick={closeMenu}>
                Főoldal
              </NavLink>
              <NavLink className="nav-link rounded-1" to="/diak" onClick={closeMenu}>
                Diákoknak
              </NavLink>
              <NavLink className="nav-link rounded-1" to="/tanar" end onClick={closeMenu}>
                Tanároknak
              </NavLink>
              <NavLink className="nav-link rounded-1" to="/admin" onClick={closeMenu}>
                Iskoláknak
              </NavLink>
            </div>

            <Link
              className="btn btn-primary align-self-start align-self-lg-center ms-lg-3 mt-2 mt-lg-0"
              to="/tanar/belepes"
              onClick={closeMenu}
            >
              Tanári belépés
            </Link>
          </div>
        </nav>
      </div>
    </header>
  )
}
