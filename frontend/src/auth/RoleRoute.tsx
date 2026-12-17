import type { ReactNode } from 'react'
import { useAuth } from './AuthContext'
export function RoleRoute({ role, children }: { role: string; children: ReactNode }) { return useAuth().atLeast(role) ? children : <section className="rounded-xl bg-white p-10"><h1 className="text-3xl font-bold text-slate-900">Forbidden</h1><p className="mt-2 text-slate-500">You do not have permission to view this page.</p></section> }
