import { machineStatusLabels, type MachineStatus, alarmSeverityLabels, type AlarmSeverity } from '../api/types'
const statusClasses: Record<MachineStatus, string> = { 0: 'bg-emerald-50 text-emerald-700', 1: 'bg-slate-100 text-slate-700', 2: 'bg-amber-50 text-amber-700', 3: 'bg-rose-50 text-rose-700' }
const severityClasses: Record<AlarmSeverity, string> = { 0: 'bg-blue-50 text-blue-700', 1: 'bg-amber-50 text-amber-700', 2: 'bg-rose-50 text-rose-700' }
export function StatusBadge({ status }: { status: MachineStatus | null }) { return <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-bold ${status === null ? 'bg-slate-100 text-slate-500' : statusClasses[status]}`}>{status === null ? 'N/A' : machineStatusLabels[status]}</span> }
export function SeverityBadge({ severity }: { severity: AlarmSeverity }) { return <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-bold ${severityClasses[severity]}`}>{alarmSeverityLabels[severity]}</span> }
