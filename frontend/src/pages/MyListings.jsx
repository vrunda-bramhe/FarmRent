import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import EquipmentCard from '../components/EquipmentCard.jsx'
import { getEquipment, deleteEquipment, getErrorMessage } from '../services/api.js'

function MyListings({ currentUser }) {
  const [items, setItems] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    getEquipment(currentUser.id)
      .then((res) => setItems(res.data))
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false))
  }, [currentUser.id])

  async function handleDelete(item) {
    if (!window.confirm(`Delete "${item.equipmentName}"?`)) return

    setError('')
    try {
      await deleteEquipment(item.id, currentUser.id)
      setItems(items.filter((i) => i.id !== item.id))
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <>
      <h1>My Listings</h1>
      {error && <p className="error">{error}</p>}
      {loading && <p>Loading...</p>}
      {!loading && items.length === 0 && <p>You have not added any equipment yet.</p>}

      <div className="grid">
        {items.map((item) => (
          <EquipmentCard key={item.id} item={item}>
            <Link className="button secondary" to={`/equipment/${item.id}/edit`}>Edit</Link>
            <button className="danger" onClick={() => handleDelete(item)}>Delete</button>
          </EquipmentCard>
        ))}
      </div>
    </>
  )
}

export default MyListings
