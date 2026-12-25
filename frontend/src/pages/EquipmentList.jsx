import { useEffect, useState } from 'react'
import EquipmentCard from '../components/EquipmentCard.jsx'
import SearchFilters from '../components/SearchFilters.jsx'
import { getEquipment, getErrorMessage } from '../services/api.js'

const noFilters = { search: '', category: '', district: '', minPrice: '', maxPrice: '' }

function EquipmentList() {
  const [items, setItems] = useState([])
  const [filters, setFilters] = useState(noFilters)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    getEquipment()
      .then((res) => setItems(res.data))
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false))
  }, [])

  // An item is shown only if it passes ALL the filters
  const filtered = items.filter((item) => {
    if (!item.equipmentName.toLowerCase().includes(filters.search.trim().toLowerCase())) return false
    if (filters.category && item.category !== filters.category) return false
    if (filters.district && item.district !== filters.district) return false
    if (filters.minPrice && item.rentPerDay < Number(filters.minPrice)) return false
    if (filters.maxPrice && item.rentPerDay > Number(filters.maxPrice)) return false
    return true
  })

  return (
    <>
      <h1>Farm equipment for rent in Maharashtra</h1>
      <SearchFilters filters={filters} onChange={setFilters} onClear={() => setFilters(noFilters)} />

      {error && <p className="error">{error}</p>}
      {loading && <p>Loading...</p>}
      {!loading && !error && filtered.length === 0 && <p>No equipment found.</p>}

      <div className="grid">
        {filtered.map((item) => <EquipmentCard key={item.id} item={item} />)}
      </div>
    </>
  )
}

export default EquipmentList
