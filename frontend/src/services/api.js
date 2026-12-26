import axios from 'axios'

const TOKEN_KEY = 'farmrent_token'
const USER_KEY = 'farmrent_user'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5080/api',
})

// Attach JWT token automatically to every outgoing request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY)
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Clear expired/invalid session on 401 from protected endpoints
api.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error.response?.status
    const url = error.config?.url || ''
    const isAuthRequest = url.includes('/auth/login') || url.includes('/auth/register')

    if (status === 401 && !isAuthRequest && localStorage.getItem(TOKEN_KEY)) {
      localStorage.removeItem(TOKEN_KEY)
      localStorage.removeItem(USER_KEY)
      window.dispatchEvent(new Event('farmrent:unauthorized'))
    }

    return Promise.reject(error)
  },
)

export { TOKEN_KEY, USER_KEY }

// Auth
export const registerUser = (data) => api.post('/auth/register', data)
export const loginUser = (data) => api.post('/auth/login', data)
export const getCurrentUser = () => api.get('/auth/me')

// Users
export const getUsers = () => api.get('/users')

// Equipment
export const getEquipment = () => api.get('/equipment')
export const getMyEquipment = () => api.get('/equipment/mine')
export const getEquipmentById = (id) => api.get(`/equipment/${id}`)
export const addEquipment = (data) => api.post('/equipment', data)
export const updateEquipment = (id, data) => api.put(`/equipment/${id}`, data)
export const deleteEquipment = (id) => api.delete(`/equipment/${id}`)

// Bookings (user identity is read from the JWT on the backend)
export const createBooking = (data) => api.post('/bookings', data)
export const getFarmerBookings = () => api.get('/bookings/farmer')
export const getOwnerBookings = () => api.get('/bookings/owner')
export const acceptBooking = (id) => api.put(`/bookings/${id}/accept`)
export const rejectBooking = (id) => api.put(`/bookings/${id}/reject`)
export const cancelBooking = (id) => api.put(`/bookings/${id}/cancel`)

// Turns an Axios error into a readable message
export function getErrorMessage(err) {
  if (!err.response) return 'Cannot reach the server. Is the backend running?'

  const data = err.response.data
  // Validation errors from ASP.NET Core look like { errors: { Field: ['message'] } }
  if (data?.errors) return Object.values(data.errors).flat().join(' ')

  return data?.message || 'Something went wrong. Please try again.'
}

export default api
