import { useEffect, useState } from 'react'
import { getFarmerBookings, cancelBooking, getErrorMessage } from '../services/api.js'

function MyBookings({ currentUser }) {
  const [bookings, setBookings] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  function loadBookings() {
    getFarmerBookings(currentUser.id)
      .then((res) => setBookings(res.data))
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false))
  }

  useEffect(loadBookings, [currentUser.id])

  async function handleCancel(id) {
    if (!window.confirm('Cancel this booking?')) return

    setError('')
    try {
      await cancelBooking(id, currentUser.id)
    } catch (err) {
      setError(getErrorMessage(err))
    }
    loadBookings()
  }

  return (
    <>
      <h1>My Bookings</h1>
      {error && <p className="error">{error}</p>}
      {loading && <p>Loading...</p>}
      {!loading && bookings.length === 0 && <p>You have no bookings yet.</p>}

      {bookings.map((b) => (
        <div className="row" key={b.id}>
          <div>
            <h3>{b.equipment.equipmentName}</h3>
            <p>{b.startDate} to {b.endDate} · ₹{b.totalAmount}</p>
          </div>
          <div className="actions">
            <span className={`status ${b.status}`}>{b.status}</span>
            {(b.status === 'Pending' || b.status === 'Accepted') && (
              <button className="danger" onClick={() => handleCancel(b.id)}>Cancel</button>
            )}
          </div>
        </div>
      ))}
    </>
  )
}

export default MyBookings
