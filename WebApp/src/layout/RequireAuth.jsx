import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { getAccessToken } from '../api/auth'

export default function RequireAuth() {
  const location = useLocation()

  if (!getAccessToken())
  {
    return <Navigate to="/tanar/belepes" 
    replace state={{ from: location.pathname }} />
  }

  return <Outlet />
}
