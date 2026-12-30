import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { getUser, clearSession } from '../api/auth'
import './AppLayout.css'

function letters(name) {
  if (!name)
  {
    return ''
  }

  const parts = name.split(' ')
  let result = ''

  for (const part of parts)
  {
    if (part && result.length < 2)
    {
      result = result + part[0]
    }
  }

  return result.toUpperCase()
}

export default function AppLayout() {
  const navigate = useNavigate()
  const session = getUser()

  let user = null
  let school = null
  if (session)
  {
    user = session.user
    school = session.institution
  }

  let schoolName = 'Oktatási Pénzügykezelő'
  let shortName = 'Tanári felület'
  if (school)
  {
    if (school.name)
    {
      schoolName = school.name
    }
    if (school.shortName)
    {
      shortName = school.shortName
    }
  }

  let name = 'Tanár'
  let email = ''
  let av = ''
  let year = ''

  if (user)
  {
    if (user.name)
    {
      name = user.name
      av = letters(user.name)
    }
    if (user.email)
    {
      email = user.email
    }
  }

  if (session && session.schoolYear)
  {
    year = session.schoolYear
  }

  let mailLine = null
  if (email)
  {
    mailLine = <span>{email}</span>
  }

  let yearLine = null
  if (year)
  {
    yearLine = <span>{year}</span>
  }

  function logout() {
    clearSession()
    navigate('/tanar/belepes', { replace: true })
  }

  return (
    <div className="app">
      <nav className="side" aria-label="Tanári menü">
        <NavLink className="logo" to="/tanar/app">
          <i>OP</i>
          <span>
            Tanári felület
            <small>{schoolName}</small>
          </span>
        </NavLink>

        <div className="nav nav-pills">
          <NavLink to="/tanar/app" end className="nav-link">
            <i className="bi bi-grid" aria-hidden="true"></i>
            Áttekintés
          </NavLink>
          <NavLink to="/tanar/app/kerelmek" className="nav-link">
            <i className="bi bi-file-earmark-text" aria-hidden="true"></i>
            Kérelmek
          </NavLink>
          <NavLink to="/tanar/app/rendelesek" className="nav-link">
            <i className="bi bi-bag" aria-hidden="true"></i>
            Rendelések
          </NavLink>
          <NavLink to="/tanar/app/targyak" className="nav-link">
            <i className="bi bi-box-seam" aria-hidden="true"></i>
            Tárgyak
          </NavLink>
          <NavLink to="/tanar/app/penz" className="nav-link">
            <i className="bi bi-cash" aria-hidden="true"></i>
            Nálam lévő pénz
          </NavLink>
          <NavLink to="/tanar/app/atvetelek" className="nav-link">
            <i className="bi bi-clipboard-check" aria-hidden="true"></i>
            Átvételeim
          </NavLink>
          <NavLink to="/tanar/app/diakok" className="nav-link">
            <i className="bi bi-people" aria-hidden="true"></i>
            Diákjaim
          </NavLink>
          <NavLink to="/tanar/app/statisztika" className="nav-link">
            <i className="bi bi-bar-chart" aria-hidden="true"></i>
            Statisztika
          </NavLink>

          <div className="sep"></div>

          <NavLink to="/tanar/app/javaslat" className="nav-link">
            <i className="bi bi-lightbulb" aria-hidden="true"></i>
            Kérelem javaslata
          </NavLink>
          <NavLink to="/tanar/app/ertesitesek" className="nav-link">
            <i className="bi bi-bell" aria-hidden="true"></i>
            Értesítések
          </NavLink>
          <NavLink to="/tanar/app/profil" className="nav-link">
            <i className="bi bi-person" aria-hidden="true"></i>
            Profil
          </NavLink>
        </div>

        <div className="who">
          <b>{name}</b>
          {mailLine}
          {yearLine}
        </div>
      </nav>

      <div className="cnt">
        <div className="abar">
          <span className="atitle">{shortName}</span>

          <NavLink className="bell btn" to="/tanar/app/ertesitesek" aria-label="Értesítések">
            <i className="bi bi-bell" aria-hidden="true"></i>
          </NavLink>

          <NavLink className="av me" to="/tanar/app/profil" aria-label="Profil">
            {av}
          </NavLink>

          <button type="button" className="btn out" aria-label="Kijelentkezés" onClick={logout}>
            <i className="bi bi-box-arrow-right" aria-hidden="true"></i>
            <span className="lbl">Kijelentkezés</span>
          </button>
        </div>

        <div className="inner">
          <Outlet />
        </div>
      </div>
    </div>
  )
}
