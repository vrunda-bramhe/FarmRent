import { createContext, useContext, useEffect, useState } from 'react'
import { TOKEN_KEY, USER_KEY, getCurrentUser, loginUser, registerUser } from '../services/api.js'

const AuthContext = createContext(null)

export function AuthProvider({ children }) {
  const [token, setToken] = useState(() => localStorage.getItem(TOKEN_KEY))
  const [user, setUser] = useState(() => {
    try {
      const saved = localStorage.getItem(USER_KEY)
      return saved ? JSON.parse(saved) : null
    } catch {
      return null
    }
  })
  const [loading, setLoading] = useState(Boolean(localStorage.getItem(TOKEN_KEY)))

  function saveSession(newToken, newUser) {
    localStorage.setItem(TOKEN_KEY, newToken)
    localStorage.setItem(USER_KEY, JSON.stringify(newUser))
    setToken(newToken)
    setUser(newUser)
  }

  function logout() {
    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(USER_KEY)
    setToken(null)
    setUser(null)
  }

  useEffect(() => {
    function handleUnauthorized() {
      logout()
    }

    window.addEventListener('farmrent:unauthorized', handleUnauthorized)
    return () => window.removeEventListener('farmrent:unauthorized', handleUnauthorized)
  }, [])

  // Validate stored token with the server on initial load
  useEffect(() => {
    if (!token) {
      setLoading(false)
      return
    }

    let cancelled = false
    getCurrentUser()
      .then((res) => {
        if (!cancelled) {
          setUser(res.data)
          localStorage.setItem(USER_KEY, JSON.stringify(res.data))
        }
      })
      .catch(() => {
        if (!cancelled) {
          logout()
        }
      })
      .finally(() => {
        if (!cancelled) setLoading(false)
      })

    return () => {
      cancelled = true
    }
  }, [token])

  async function login(credentials) {
    const res = await loginUser(credentials)
    saveSession(res.data.token, res.data.user)
    return res.data.user
  }

  async function register(details) {
    const res = await registerUser(details)
    saveSession(res.data.token, res.data.user)
    return res.data.user
  }

  return (
    <AuthContext.Provider value={{ user, token, loading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) {
    throw new Error('useAuth must be used inside an AuthProvider.')
  }
  return ctx
}
