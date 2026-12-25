import { useEffect, useState } from 'react'
import { getOwnerBookings, acceptBooking, rejectBooking, getErrorMessage } from '../services/api.js'

function ReceivedRequests({ currentUser }) {
  const [bookings, setBookings] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  function loadBookings() {
    getOwnerBookings(currentUser.id)
      .then((res) => setBookings(res.data))
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false))
  }

  useEffect(loadBookings, [currentUser.id])

  // action is either acceptBooking or rejectBooking
  async function handleAction(action, id) {
    setError('')
    try {
      await action(id, currentUser.id)
    } catch (err) {
      setError(getErrorMessage(err))
    }
    loadBookings()
  }

  return (
    <>
      <h1>Received Requests</h1>
      {error && <p className="error">{error}</p>}
      {loading && <p>Loading...</p>}
      {!loading && bookings.length === 0 && <p>No booking requests yet.</p>}

      {bookings.map((b) => (
        <div className="row" key={b.id}>
          <div>
            <h3>{b.equipment.equipmentName}</h3>
            <p>{b.farmer.name} ({b.farmer.email})</p>
            <p>{b.startDate} to {b.endDate} · ₹{b.totalAmount}</p>
          </div>
          <div className="actions">
            <span className={`status ${b.status}`}>{b.status}</span>
            {b.status === 'Pending' && (
              <>
                <button onClick={() => handleAction(acceptBooking, b.id)}>Accept</button>
                <button className="danger" onClick={() => handleAction(rejectBooking, b.id)}>Reject</button>
              </>
            )}
          </div>
        </div>
      ))}
    </>
  )
}

export default ReceivedRequests
