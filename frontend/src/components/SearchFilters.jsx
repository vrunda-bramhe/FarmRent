import { CATEGORIES, DISTRICTS } from '../services/constants.js'

function SearchFilters({ filters, onChange, onClear }) {
  // e.target.name matches a key in the filters object
  function handleChange(e) {
    onChange({ ...filters, [e.target.name]: e.target.value })
  }

  return (
    <div className="filters">
      <input name="search" placeholder="Search by name" value={filters.search} onChange={handleChange} />

      <select name="category" aria-label="Category" value={filters.category} onChange={handleChange}>
        <option value="">All categories</option>
        {CATEGORIES.map((c) => <option key={c}>{c}</option>)}
      </select>

      <select name="district" aria-label="District" value={filters.district} onChange={handleChange}>
        <option value="">All districts</option>
        {DISTRICTS.map((d) => <option key={d}>{d}</option>)}
      </select>

      <input name="minPrice" type="number" min="0" placeholder="Min ₹/day" value={filters.minPrice} onChange={handleChange} />
      <input name="maxPrice" type="number" min="0" placeholder="Max ₹/day" value={filters.maxPrice} onChange={handleChange} />

      <button type="button" className="secondary" onClick={onClear}>Clear</button>
    </div>
  )
}

export default SearchFilters
