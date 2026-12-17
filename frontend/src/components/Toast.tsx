import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from 'react'
type ToastKind = 'success' | 'error' | 'info'
interface Toast { id: number; kind: ToastKind; message: string }
interface ToastContextValue { show: (kind: ToastKind, message: string) => void }
const ToastContext = createContext<ToastContextValue | undefined>(undefined)
export function ToastProvider({ children }: { children: ReactNode }) { const [toasts, setToasts] = useState<Toast[]>([]); const show = useCallback((kind: ToastKind, message: string) => { const id = Date.now() + Math.random(); setToasts(current => [...current, { id, kind, message }]); window.setTimeout(() => setToasts(current => current.filter(toast => toast.id !== id)), 4500) }, []); const value = useMemo(() => ({ show }), [show]); return <ToastContext.Provider value={value}><div className="fixed right-4 top-4 z-50 grid max-w-sm gap-2" aria-live="polite">{toasts.map(toast => <div key={toast.id} className={`rounded-lg px-4 py-3 text-sm font-semibold text-white shadow-lg ${toast.kind === 'success' ? 'bg-emerald-700' : toast.kind === 'info' ? 'bg-blue-700' : 'bg-rose-700'}`}>{toast.message}</div>)}</div>{children}</ToastContext.Provider> }
export function useToast(): ToastContextValue { const value = useContext(ToastContext); if (!value) throw new Error('useToast must be used inside ToastProvider'); return value }
