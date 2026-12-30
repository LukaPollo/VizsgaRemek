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

  if (open)
  {
    menuLabel = 'Menü bezárása'
    menuIcon = 'bi bi-x-lg'
    navClass = 'collapse navbar-collapse show'
  }

  return (
    <header className="top sticky-top">
      <div className="container">
        <nav className="navbar navbar-expand-lg px-0" aria-label="Fő menü">
          <Link className="logo" to="/" onClick={closeMenu}>
            <i>OP</i>
            <span>
              Oktatási Pénzügykezelő
              <small>iskolai pénz- és tárgykezelés</small>
            </span>
          </Link>

          <button
            type="button"
            className="navbar-toggler p-2 fs-4"
            aria-label={menuLabel}
            aria-expanded={open}
            aria-controls="public-nav"
            onClick={() => setOpen(!open)}
          >
            <i className={menuIcon} aria-hidden="true"></i>
          </button>

          <div id="public-nav" className={navClass}>
            <div className="navbar-nav">
              <NavLink className="nav-link" to="/" end onClick={closeMenu}>
                Főoldal
              </NavLink>
              <NavLink className="nav-link" to="/diak" onClick={closeMenu}>
                Diákoknak
              </NavLink>
              <NavLink className="nav-link" to="/tanar" end onClick={closeMenu}>
                Tanároknak
              </NavLink>
              <NavLink className="nav-link" to="/admin" onClick={closeMenu}>
                Iskoláknak
              </NavLink>
            </div>

            <Link className="btn btn-primary login" to="/tanar/belepes" onClick={closeMenu}>
              Tanári belépés
            </Link>
          </div>
        </nav>
      </div>
    </header>
  )
}
