// API-клиент: реальный fetch к backend, JWT в заголовке Authorization

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export class ApiError extends Error {
  constructor(message, status = null) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

function getToken() {
  return localStorage.getItem('token')
}

function authHeaders(extra = {}) {
  const headers = { ...extra }
  const token = getToken()
  if (token) headers['Authorization'] = `Bearer ${token}`
  return headers
}

async function request(path, options = {}) {
  let response
  try {
    response = await fetch(`${baseUrl}${path}`, {
      ...options,
      headers: authHeaders(options.headers || {})
    })
  } catch {
    throw new ApiError('Нет связи с сервером', null)
  }
  if (!response.ok) {
    let detail = ''
    try {
      const body = await response.json()
      detail = body.error || body.title || ''
    } catch { /* тело не JSON */ }
    throw new ApiError(detail || `HTTP ${response.status}`, response.status)
  }
  if (response.status === 204) return null
  return response.json()
}

export async function login(loginName, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ login: loginName, password })
  })
  if (!response.ok) {
    throw new ApiError('Неверный логин или пароль', response.status)
  }
  const data = await response.json()
  localStorage.setItem('token', data.token)
  localStorage.setItem('login', data.login)
  localStorage.setItem('role', data.role)
  return data
}

export function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('login')
  localStorage.removeItem('role')
}

export function isAuthenticated() {
  return !!getToken()
}

export async function getTickets() {
  return request('/api/tickets')
}

export async function getTicket(id) {
  return request(`/api/tickets/${id}`)
}

export async function createTicket(body) {
  return request('/api/tickets', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })
}

export function errorMessage(err) {
  if (!(err instanceof ApiError)) return 'Непредвиденная ошибка'
  if (err.status === 400) return err.message || 'Проверьте поля'
  if (err.status === 401) return 'Требуется вход'
  if (err.status === 403) return 'Недостаточно прав'
  if (err.status === 404) return 'Не найдено'
  if (err.status === 409) return err.message || 'Действие противоречит состоянию'
  if (err.status === 500) return 'Сервер не смог обработать запрос'
  if (err.status === null) return 'Нет связи с сервером'
  return `Не удалось выполнить запрос (код ${err.status})`
}