import { useEffect, useState } from 'react'
import { Routes, Route, Navigate } from 'react-router-dom'
import Navbar from './components/Navbar.jsx'
import EquipmentList from './pages/EquipmentList.jsx'
import EquipmentDetails from './pages/EquipmentDetails.jsx'
import AddEquipment from './pages/AddEquipment.jsx'
import EditEquipment from './pages/EditEquipment.jsx'
import MyListings from './pages/MyListings.jsx'
import MyBookings from './pages/MyBookings.jsx'
import ReceivedRequests from './pages/ReceivedRequests.jsx'
import { getUsers, getErrorMessage } from './services/api.js'

function App() {
  const [users, setUsers] = useState([])
  // sessionStorage only remembers WHICH demo user is selected in this tab.
  // All real data is stored in PostgreSQL.
  const [userId, setUserId] = useState(Number(sessionStorage.getItem('userId')))
  const [error, setError] = useState('')

  useEffect(() => {
    getUsers()
      .then((res) => setUsers(res.data))
      .catch((err) => setError(getErrorMessage(err)))
  }, [])

  function changeUser(id) {
    sessionStorage.setItem('userId', id)
    setUserId(id)
  }

  if (error) return <p className="container error">{error}</p>
  if (users.length === 0) return <p className="container">Loading...</p>

  const currentUser = users.find((u) => u.id === userId) || users[0]
  const isOwner = currentUser.role === 'Owner'

  return (
    <>
      <Navbar users={users} currentUser={currentUser} onChangeUser={changeUser} />

      {/* key: reload the page content when the demo user changes */}
      <main className="container" key={currentUser.id}>
        <Routes>
          <Route path="/" element={<EquipmentList />} />
          <Route path="/equipment/:id" element={<EquipmentDetails currentUser={currentUser} />} />

          {isOwner ? (
            <>
              <Route path="/equipment/new" element={<AddEquipment currentUser={currentUser} />} />
              <Route path="/equipment/:id/edit" element={<EditEquipment currentUser={currentUser} />} />
              <Route path="/my-listings" element={<MyListings currentUser={currentUser} />} />
              <Route path="/requests" element={<ReceivedRequests currentUser={currentUser} />} />
            </>
          ) : (
            <Route path="/my-bookings" element={<MyBookings currentUser={currentUser} />} />
          )}

          {/* Any other address goes back to the listing page */}
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </>
  )
}

export default App
