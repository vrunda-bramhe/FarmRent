import { NavLink, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext.jsx'

function Navbar() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  function handleLogout() {
    logout()
    navigate('/login')
  }

  return (
    <nav className="navbar">
      <NavLink to="/" className="logo">FarmRent</NavLink>

      <div className="nav-links">
        <NavLink to="/" end>Equipment</NavLink>
        {user?.role === 'Owner' && (
          <>
            <NavLink to="/equipment/new">Add Equipment</NavLink>
            <NavLink to="/my-listings">My Listings</NavLink>
            <NavLink to="/requests">Received Requests</NavLink>
          </>
        )}
        {user?.role === 'Farmer' && (
          <NavLink to="/my-bookings">My Bookings</NavLink>
        )}
      </div>

      {user ? (
        <div className="user-info">
          <span className="user-name">{user.name}</span>
          <span className="role-badge">{user.role}</span>
          <button type="button" className="secondary nav-logout" onClick={handleLogout}>
            Logout
          </button>
        </div>
      ) : (
        <div className="auth-links">
          <NavLink to="/login">Login</NavLink>
          <NavLink to="/register" className="button nav-register">Register</NavLink>
        </div>
      )}
    </nav>
  )
}

export default Navbar
