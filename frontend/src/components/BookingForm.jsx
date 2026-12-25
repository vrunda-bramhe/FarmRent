import { useState } from 'react'
import { Link } from 'react-router-dom'
import { createBooking, getErrorMessage } from '../services/api.js'
import { getToday } from '../services/constants.js'

function BookingForm({ equipment, farmerId }) {
  const [startDate, setStartDate] = useState('')
  const [endDate, setEndDate] = useState('')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [sending, setSending] = useState(false)

  // Estimate only. The server calculates the final amount.
  let days = 0
  if (startDate && endDate && endDate >= startDate) {
    const oneDay = 1000 * 60 * 60 * 24
    days = (new Date(endDate) - new Date(startDate)) / oneDay + 1
  }

  async function handleSubmit(e) {
    e.preventDefault()
    setMessage('')
    setError('')
    setSending(true)

    try {
      await createBooking({ equipmentId: equipment.id, farmerId, startDate, endDate })
      setMessage('Booking request sent. Status: Pending.')
      setStartDate('')
      setEndDate('')
    } catch (err) {
      setError(getErrorMessage(err))
    }
    setSending(false)
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <h3>Book this equipment</h3>

      <label>Start date
        <input type="date" min={getToday()} value={startDate} onChange={(e) => setStartDate(e.target.value)} required />
      </label>

      <label>End date
        <input type="date" min={startDate || getToday()} value={endDate} onChange={(e) => setEndDate(e.target.value)} required />
      </label>

      {days > 0 && (
        <p className="price">Estimated amount: ₹{days * equipment.rentPerDay} ({days} day{days > 1 ? 's' : ''})</p>
      )}

      {error && <p className="error">{error}</p>}
      {message && <p className="success">{message} <Link to="/my-bookings">View My Bookings</Link></p>}

      <button type="submit" disabled={sending}>Send Booking Request</button>
    </form>
  )
}

export default BookingForm
