import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import EquipmentForm from '../components/EquipmentForm.jsx'
import { useAuth } from '../context/AuthContext.jsx'
import { getEquipmentById, updateEquipment, getErrorMessage } from '../services/api.js'

function EditEquipment() {
  const { user } = useAuth()
  const { id } = useParams()
  const navigate = useNavigate()
  const [item, setItem] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    getEquipmentById(id)
      .then((res) => setItem(res.data))
      .catch((err) => setError(getErrorMessage(err)))
  }, [id])

  async function handleUpdate(data) {
    try {
      await updateEquipment(id, data)
      navigate('/my-listings')
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  if (item && user && item.ownerId !== user.id) {
    return <p className="error">You can only edit your own equipment.</p>
  }

  return (
    <div className="narrow">
      <h1>Edit Equipment</h1>
      {error && <p className="error">{error}</p>}
      {!item && !error && <p>Loading...</p>}
      {item && <EquipmentForm initialValues={item} buttonText="Save Changes" onSubmit={handleUpdate} />}
    </div>
  )
}

export default EditEquipment
