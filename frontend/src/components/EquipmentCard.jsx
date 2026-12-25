import { Link } from 'react-router-dom'
import { showPlaceholder } from '../services/constants.js'

// children lets a page add its own buttons under the card
function EquipmentCard({ item, children }) {
  return (
    <div className="card">
      <img src={item.imageUrl || '/no-image.svg'} alt={item.equipmentName} onError={showPlaceholder} />
      <div className="card-body">
        <h3>{item.equipmentName}</h3>
        <p className="muted">{item.category} · {item.district}</p>
        <p className="price">₹{item.rentPerDay} / day</p>
        <div className="actions">
          <Link className="button" to={`/equipment/${item.id}`}>View Details</Link>
          {children}
        </div>
      </div>
    </div>
  )
}

export default EquipmentCard
