import type { LoginResponseDto } from './types'

const baseUrl = (import.meta.env.VITE_API_BASE_URL as string | undefined)?.replace(/\/$/, '') ?? ''
const sessionKey = 'factory-monitoring-session'

export interface ProblemDetailsPayload {
  title?: string
  detail?: string
  status?: number
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  status: number
  title?: string
  validationErrors: Record<string, string[]>

  constructor(status: number, payload: ProblemDetailsPayload = {}) {
    const validationMessage = payload.errors
      ? Object.values(payload.errors).flat().join(' ')
      : undefined
    super(payload.detail || validationMessage || payload.title || 'The request could not be completed.')
    this.name = 'ApiError'
    this.status = status
    this.title = payload.title
    this.validationErrors = payload.errors ?? {}
  }
}

export function getSession(): LoginResponseDto | null {
  const stored = localStorage.getItem(sessionKey)
  if (!stored) return null

  try {
    return JSON.parse(stored) as LoginResponseDto
  } catch {
    localStorage.removeItem(sessionKey)
    return null
  }
}

export function setSession(session: LoginResponseDto): void {
  localStorage.setItem(sessionKey, JSON.stringify(session))
}

export function clearSession(): void {
  localStorage.removeItem(sessionKey)
}

export function buildQueryString(values: Record<string, unknown>): string {
  const params = new URLSearchParams()
  Object.entries(values).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') params.set(key, String(value))
  })
  const query = params.toString()
  return query ? `?${query}` : ''
}

export async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const token = getSession()?.accessToken
  const headers = new Headers(options.headers)
  if (options.body && !headers.has('Content-Type')) headers.set('Content-Type', 'application/json')
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(`${baseUrl}${path}`, { ...options, headers })
  if (response.status === 401 && token) {
    clearSession()
    window.location.assign('/login')
  }

  if (!response.ok) {
    let payload: ProblemDetailsPayload = {}
    try {
      payload = await response.json() as ProblemDetailsPayload
    } catch {
      // The status code still provides a useful typed error when the body is empty.
    }
    throw new ApiError(response.status, payload)
  }

  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export function login(username: string, password: string): Promise<LoginResponseDto> {
  return request<LoginResponseDto>('/api/Auth/login', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  })
}
