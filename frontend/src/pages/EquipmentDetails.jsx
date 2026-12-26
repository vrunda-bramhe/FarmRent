import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import BookingForm from '../components/BookingForm.jsx'
import { useAuth } from '../context/AuthContext.jsx'
import { getEquipmentById, getErrorMessage } from '../services/api.js'
import { showPlaceholder } from '../services/constants.js'

function EquipmentDetails() {
  const { user } = useAuth()
  const { id } = useParams()
  const [item, setItem] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    getEquipmentById(id)
      .then((res) => setItem(res.data))
      .catch((err) => setError(getErrorMessage(err)))
  }, [id])

  if (error) return <p className="error">{error}</p>
  if (!item) return <p>Loading...</p>

  return (
    <div className="details">
      <div className="panel">
        <img src={item.imageUrl || '/no-image.svg'} alt={item.equipmentName} onError={showPlaceholder} />
        <h1>{item.equipmentName}</h1>
        <p className="price">₹{item.rentPerDay} / day</p>
        <p>{item.description}</p>
        <p><b>Category:</b> {item.category}</p>
        <p><b>District:</b> {item.district}</p>
        <p><b>Taluka:</b> {item.taluka || 'Not given'}</p>
        <p><b>Village:</b> {item.village || 'Not given'}</p>
        <p><b>Owner:</b> {item.owner.name} ({item.owner.email})</p>
      </div>

      <div className="panel">
        {!user ? (
          <div>
            <h3>Book this equipment</h3>
            <p className="muted">Please log in with a Farmer account to send a booking request.</p>
            <div className="actions">
              <Link className="button" to="/login">Login</Link>
              <Link className="button secondary" to="/register">Register</Link>
            </div>
          </div>
        ) : user.role === 'Farmer' ? (
          <BookingForm equipment={item} />
        ) : (
          <p>Only Farmer accounts can book equipment. Log in with a Farmer account to send a booking request.</p>
        )}
      </div>
    </div>
  )
}

export default EquipmentDetails
