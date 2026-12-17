import { createContext, useContext, useMemo, useState, type ReactNode } from 'react'
import { clearSession, getSession, login as loginRequest, setSession } from '../api/client'
import type { LoginResponseDto } from '../api/types'
interface AuthContextValue { user: LoginResponseDto | null; isAuthenticated: boolean; role: string | null; login: (username: string, password: string) => Promise<void>; logout: () => void; atLeast: (role: string) => boolean }
const AuthContext = createContext<AuthContextValue | undefined>(undefined)
const hierarchy: Record<string, number> = { Viewer: 0, Operator: 1, Engineer: 2, Admin: 3 }
function isExpired(session: LoginResponseDto | null): boolean { return !session || new Date(session.expiresAt).getTime() <= Date.now() }
export function AuthProvider({ children }: { children: ReactNode }) {
  // localStorage exposes the access token to XSS; an HttpOnly cookie is the more secure alternative.
  const [user, setUser] = useState<LoginResponseDto | null>(() => { const session = getSession(); if (isExpired(session)) { clearSession(); return null } return session })
  const value = useMemo<AuthContextValue>(() => ({ user, isAuthenticated: user !== null, role: user?.role ?? null, async login(username, password) { const session = await loginRequest(username, password); setSession(session); setUser(session) }, logout() { clearSession(); setUser(null) }, atLeast(required) { return user !== null && (hierarchy[user.role] ?? -1) >= (hierarchy[required] ?? Number.MAX_SAFE_INTEGER) } }), [user])
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
export function useAuth(): AuthContextValue { const context = useContext(AuthContext); if (!context) throw new Error('useAuth must be used inside AuthProvider'); return context }
