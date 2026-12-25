import { NavLink, useNavigate } from 'react-router-dom'

function Navbar({ users, currentUser, onChangeUser }) {
  const navigate = useNavigate()

  function handleChange(e) {
    onChangeUser(Number(e.target.value))
    navigate('/')
  }

  return (
    <nav className="navbar">
      <span className="logo">FarmRent</span>

      <div className="nav-links">
        <NavLink to="/" end>Equipment</NavLink>
        {currentUser.role === 'Owner' ? (
          <>
            <NavLink to="/equipment/new">Add Equipment</NavLink>
            <NavLink to="/my-listings">My Listings</NavLink>
            <NavLink to="/requests">Received Requests</NavLink>
          </>
        ) : (
          <NavLink to="/my-bookings">My Bookings</NavLink>
        )}
      </div>

      <label className="user-select">
        Demo user
        <select value={currentUser.id} onChange={handleChange}>
          {users.map((u) => (
            <option key={u.id} value={u.id}>{u.name} ({u.role})</option>
          ))}
        </select>
      </label>
    </nav>
  )
}

export default Navbar
