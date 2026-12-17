import type { ReactNode } from 'react'
import { Navigate } from 'react-router-dom'
import { useAuth } from './AuthContext'
export function ProtectedRoute({ children }: { children: ReactNode }) { return useAuth().isAuthenticated ? children : <Navigate to="/login" replace /> }
