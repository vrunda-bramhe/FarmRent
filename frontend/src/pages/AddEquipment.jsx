import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import EquipmentForm from '../components/EquipmentForm.jsx'
import { addEquipment, getErrorMessage } from '../services/api.js'

function AddEquipment({ currentUser }) {
  const [error, setError] = useState('')
  const navigate = useNavigate()

  async function handleAdd(data) {
    try {
      await addEquipment({ ...data, ownerId: currentUser.id })
      navigate('/my-listings')
    } catch (err) {
      setError(getErrorMessage(err))
    }
  }

  return (
    <div className="narrow">
      <h1>Add Equipment</h1>
      {error && <p className="error">{error}</p>}
      <EquipmentForm buttonText="Add Equipment" onSubmit={handleAdd} />
    </div>
  )
}

export default AddEquipment
