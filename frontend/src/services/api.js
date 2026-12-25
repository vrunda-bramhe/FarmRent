import axios from 'axios'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5080/api',
})

// Users
export const getUsers = () => api.get('/users')

// Equipment
export const getEquipment = (ownerId) => api.get('/equipment', { params: { ownerId } })
export const getEquipmentById = (id) => api.get(`/equipment/${id}`)
export const addEquipment = (data) => api.post('/equipment', data)
export const updateEquipment = (id, data) => api.put(`/equipment/${id}`, data)
export const deleteEquipment = (id, ownerId) => api.delete(`/equipment/${id}`, { params: { ownerId } })

// Bookings
export const createBooking = (data) => api.post('/bookings', data)
export const getFarmerBookings = (farmerId) => api.get(`/bookings/farmer/${farmerId}`)
export const getOwnerBookings = (ownerId) => api.get(`/bookings/owner/${ownerId}`)
export const acceptBooking = (id, ownerId) => api.put(`/bookings/${id}/accept`, null, { params: { ownerId } })
export const rejectBooking = (id, ownerId) => api.put(`/bookings/${id}/reject`, null, { params: { ownerId } })
export const cancelBooking = (id, farmerId) => api.put(`/bookings/${id}/cancel`, null, { params: { farmerId } })

// Turns an Axios error into a readable message
export function getErrorMessage(err) {
  if (!err.response) return 'Cannot reach the server. Is the backend running?'

  const data = err.response.data
  // Validation errors from ASP.NET Core look like { errors: { Field: ['message'] } }
  if (data?.errors) return Object.values(data.errors).flat().join(' ')

  return data?.message || 'Something went wrong. Please try again.'
}

export default api
