import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { getUser, clearSession } from '../api/auth'
import './AppLayout.css'

function initials(name) {
  if (!name) {
    return ''
  }

  const parts = name.split(' ')
  let result = ''

  for (const part of parts) {
    if (part && result.length < 2) {
      result = result + part[0]
    }
  }

  return result.toUpperCase()
}

export default function AppLayout() {
  const navigate = useNavigate()
  const session = getUser()

  let user = null
  let institution = null
  if (session) {
    user = session.user
    institution = session.institution
  }

  let institutionName = 'Oktatási Pénzügykezelő'
  let institutionShortName = 'Tanári felület'
  if (institution) {
    if (institution.name) {
      institutionName = institution.name
    }
    if (institution.shortName) {
      institutionShortName = institution.shortName
    }
  }

  let userName = 'Tanár'
  let userEmail = ''
  let userInitials = ''
  let schoolYear = ''

  if (user) {
    if (user.name) {
      userName = user.name
      userInitials = initials(user.name)
    }
    if (user.email) {
      userEmail = user.email
    }
  }

  if (session && session.schoolYear) {
    schoolYear = session.schoolYear
  }

  let emailLine = null
  if (userEmail) {
    emailLine = <span className="d-block text-body-secondary">{userEmail}</span>
  }

  let schoolYearLine = null
  if (schoolYear) {
    schoolYearLine = <span className="d-block text-body-secondary">{schoolYear}</span>
  }

  function handleLogout() {
    clearSession()
    navigate('/tanar/belepes', { replace: true })
  }

  return (
    <div className="app d-flex min-vh-100 bg-soft">
      <nav className="side d-flex" aria-label="Tanári menü">
        <NavLink
          className="logo mx-1 mb-3 p-0 fw-bold text-reset text-decoration-none"
          to="/tanar/app"
        >
          <i>OP</i>
          <span>
            Tanári felület
            <small>{institutionName}</small>
          </span>
        </NavLink>

        <div className="nav nav-pills gap-1">
          <NavLink to="/tanar/app" end className="nav-link d-flex align-items-center gap-2 px-3">
            <i className="bi bi-grid" aria-hidden="true"></i>
            Áttekintés
          </NavLink>
          <NavLink to="/tanar/app/kerelmek" className="nav-link d-flex align-items-center gap-2 px-3">
            <i className="bi bi-file-earmark-text" aria-hidden="true"></i>
            Kérelmek
          </NavLink>
          <NavLink
            to="/tanar/app/rendelesek"
            className="nav-link d-flex align-items-center gap-2 px-3"
          >
            <i className="bi bi-bag" aria-hidden="true"></i>
            Rendelések
          </NavLink>
          <NavLink to="/tanar/app/targyak" className="nav-link d-flex align-items-center gap-2 px-3">
            <i className="bi bi-box-seam" aria-hidden="true"></i>
            Tárgyak
          </NavLink>
          <NavLink to="/tanar/app/penz" className="nav-link d-flex align-items-center gap-2 px-3">
            <i className="bi bi-cash" aria-hidden="true"></i>
            Nálam lévő pénz
          </NavLink>
          <NavLink
            to="/tanar/app/atvetelek"
            className="nav-link d-flex align-items-center gap-2 px-3"
          >
            <i className="bi bi-clipboard-check" aria-hidden="true"></i>
            Átvételeim
          </NavLink>
          <NavLink
            to="/tanar/app/diakok"
            className="nav-link d-flex align-items-center gap-2 px-3"
          >
            <i className="bi bi-people" aria-hidden="true"></i>
            Diákjaim
          </NavLink>
          <NavLink
            to="/tanar/app/statisztika"
            className="nav-link d-flex align-items-center gap-2 px-3"
          >
            <i className="bi bi-bar-chart" aria-hidden="true"></i>
            Statisztika
          </NavLink>

          <div className="side-sep border-top mx-1 my-1"></div>

          <NavLink
            to="/tanar/app/javaslat"
            className="nav-link d-flex align-items-center gap-2 px-3"
          >
            <i className="bi bi-lightbulb" aria-hidden="true"></i>
            Kérelem javaslata
          </NavLink>
          <NavLink
            to="/tanar/app/ertesitesek"
            className="nav-link d-flex align-items-center gap-2 px-3"
          >
            <i className="bi bi-bell" aria-hidden="true"></i>
            Értesítések
          </NavLink>
          <NavLink to="/tanar/app/profil" className="nav-link d-flex align-items-center gap-2 px-3">
            <i className="bi bi-person" aria-hidden="true"></i>
            Profil
          </NavLink>
        </div>

        <div className="who mt-auto border-top pt-3 px-2 small">
          <b className="d-block">{userName}</b>
          {emailLine}
          {schoolYearLine}
        </div>
      </nav>

      <div className="cnt">
        <div className="abar d-flex flex-wrap gap-2 align-items-center justify-content-end bg-card border-bottom">
          <span className="abar-title d-none d-sm-inline me-auto text-body-secondary fw-semibold">
            {institutionShortName}
          </span>

          <NavLink className="bell btn px-0" to="/tanar/app/ertesitesek" aria-label="Értesítések">
            <i className="bi bi-bell" aria-hidden="true"></i>
          </NavLink>

          <NavLink
            className="avatar small rounded-circle bg-primary text-white fw-bold d-flex align-items-center justify-content-center text-decoration-none flex-shrink-0"
            to="/tanar/app/profil"
            aria-label="Profil"
          >
            {userInitials}
          </NavLink>

          <button
            type="button"
            className="btn px-3 py-1"
            aria-label="Kijelentkezés"
            onClick={handleLogout}
          >
            <i className="bi bi-box-arrow-right" aria-hidden="true"></i>
            <span className="logout-text d-none d-sm-inline">Kijelentkezés</span>
          </button>
        </div>

        <div className="inner">
          <Outlet />
        </div>
      </div>
    </div>
  )
}
