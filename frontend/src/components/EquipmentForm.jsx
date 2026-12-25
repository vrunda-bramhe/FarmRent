import { useState } from 'react'
import { CATEGORIES, DISTRICTS } from '../services/constants.js'

const emptyForm = {
  equipmentName: '',
  category: '',
  description: '',
  rentPerDay: '',
  district: '',
  taluka: '',
  village: '',
  imageUrl: '',
}

// Used by both the Add page and the Edit page
function EquipmentForm({ initialValues, buttonText, onSubmit }) {
  // Optional fields arrive from the database as null, so change null to ''
  const [form, setForm] = useState(() => {
    const values = { ...emptyForm }
    for (const key in values) {
      values[key] = initialValues?.[key] ?? ''
    }
    return values
  })

  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value })
  }

  function handleSubmit(e) {
    e.preventDefault()
    onSubmit({ ...form, rentPerDay: Number(form.rentPerDay) })
  }

  return (
    <form className="form" onSubmit={handleSubmit}>
      <label>Equipment name *
        <input name="equipmentName" value={form.equipmentName} onChange={handleChange} maxLength="100" required />
      </label>

      <label>Category *
        <select name="category" value={form.category} onChange={handleChange} required>
          <option value="">Select category</option>
          {CATEGORIES.map((c) => <option key={c}>{c}</option>)}
        </select>
      </label>

      <label>Description *
        <textarea name="description" rows="3" value={form.description} onChange={handleChange} maxLength="1000" required />
      </label>

      <label>Rent per day (₹) *
        <input name="rentPerDay" type="number" min="1" max="1000000" step="0.01" value={form.rentPerDay} onChange={handleChange} required />
      </label>

      <label>District *
        <select name="district" value={form.district} onChange={handleChange} required>
          <option value="">Select district</option>
          {DISTRICTS.map((d) => <option key={d}>{d}</option>)}
        </select>
      </label>

      <label>Taluka
        <input name="taluka" value={form.taluka} onChange={handleChange} maxLength="50" />
      </label>

      <label>Village
        <input name="village" value={form.village} onChange={handleChange} maxLength="50" />
      </label>

      <label>Image URL
        <input name="imageUrl" type="url" value={form.imageUrl} onChange={handleChange} maxLength="500" placeholder="https://..." />
      </label>

      <button type="submit">{buttonText}</button>
    </form>
  )
}

export default EquipmentForm
