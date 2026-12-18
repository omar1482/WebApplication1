export type MachineStatus = 0 | 1 | 2 | 3
export type AlarmSeverity = 0 | 1 | 2
export type UserRole = 0 | 1 | 2 | 3

export interface MachineResponseDto {
  id: number
  name: string
  description: string | null
  location: string
  status: MachineStatus
  createdAt: string
}

export interface MachineQueryParameters {
  search?: string
  status?: MachineStatus
  location?: string
  sortBy?: string
  sortDescending?: boolean
  pageNumber?: number
  pageSize?: number
}

export interface CreateMachineDto {
  name: string
  description?: string | null
  location: string
}

export type UpdateMachineDto = CreateMachineDto

export interface UpdateMachineStatusDto {
  status: MachineStatus
  reason?: string | null
}

export interface PagedMachinesResponseDto {
  items: MachineResponseDto[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
}

export interface MachineStatusHistoryQueryParameters {
  machineId?: number
  status?: MachineStatus
  pageNumber?: number
  pageSize?: number
  sortBy?: string
  sortDescending?: boolean
}

export interface MachineStatusHistoryResponseDto {
  id: number
  machineId: number
  previousStatus: MachineStatus | null
  newStatus: MachineStatus
  changedAt: string
  reason: string | null
}

export interface AlarmQueryParameters {
  machineId?: number
  severity?: AlarmSeverity
  isAcknowledged?: boolean
  from?: string
  to?: string
  sortDirection?: 'asc' | 'desc'
  pageNumber?: number
  pageSize?: number
}

export interface PagedMachineStatusHistoryResponseDto {
  items: MachineStatusHistoryResponseDto[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
}

export interface MachineTelemetryItemDto {
  id: number
  machineId: number
  temperature: number
  status: MachineStatus
  recordedAt: string
}

export interface PagedMachineTelemetryResponseDto {
  items: MachineTelemetryItemDto[]
  totalCount: number
  page: number
  pageSize: number
}

export interface PlcMachineSignalDto {
  machineId: number
  status: MachineStatus
  temperature: number
  heartbeat: number
  recordedAtUtc: string
}

export interface PlcStatusResponseDto {
  enabled: boolean
  connected: boolean
  lastSuccessfulPollUtc: string | null
  lastError: string | null
  pollIntervalSeconds: number
  machines: PlcMachineSignalDto[]
}

export interface LoginRequestDto {
  username: string
  password: string
}

export interface ChangePasswordRequestDto {
  currentPassword: string
  newPassword: string
}

export interface AlarmResponseDto {
  id: number
  alarmCode: string
  machineId: number
  machineName: string
  description: string
  severity: AlarmSeverity
  createdAt: string
  acknowledgedAt: string | null
  isAcknowledged: boolean
}

export interface CreateUserDto {
  username: string
  password: string
  role: UserRole
}

export interface UpdateUserRoleDto {
  role: UserRole
}

export interface UpdateUserActiveDto {
  isActive: boolean
}

export interface ResetPasswordDto {
  newPassword: string
}

export interface PagedAlarmsResponseDto {
  items: AlarmResponseDto[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages?: number
}

export interface MachineStatusCountDto {
  status: MachineStatus
  count: number
}

export interface AlarmSeverityCountDto {
  severity: AlarmSeverity
  count: number
}

export interface DashboardSummaryResponseDto {
  totalMachines: number
  machinesByStatus: MachineStatusCountDto[]
  activeAlarms: number
  activeAlarmsBySeverity: AlarmSeverityCountDto[]
  generatedAt: string
}

export interface MachineReliabilityResponseDto {
  machineId: number
  machineName: string
  from: string
  to: string
  observedHours: number
  runningHours: number
  stoppedHours: number
  maintenanceHours: number
  faultHours: number
  availabilityPercent: number | null
  failureCount: number
  mttrHours: number | null
  mtbfHours: number | null
  isCurrentlyFaulted: boolean
}

export interface LoginResponseDto {
  accessToken: string
  expiresAt: string
  username: string
  role: string
}

export interface CurrentUserResponseDto {
  id: number
  username: string
  role: string
}

export interface UserResponseDto {
  id: number
  username: string
  role: string
  isActive: boolean
  createdAt: string
  lastLoginAt: string | null
}

export interface PagedUsersResponseDto {
  items: UserResponseDto[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
}

export const machineStatusLabels: Record<MachineStatus, string> = {
  0: 'Running',
  1: 'Stopped',
  2: 'Maintenance',
  3: 'Fault',
}

export const machineStatusColors: Record<MachineStatus, string> = {
  0: 'status-running',
  1: 'status-stopped',
  2: 'status-maintenance',
  3: 'status-fault',
}

export const alarmSeverityLabels: Record<AlarmSeverity, string> = {
  0: 'Info',
  1: 'Warning',
  2: 'Critical',
}

export const alarmSeverityColors: Record<AlarmSeverity, string> = {
  0: 'severity-info',
  1: 'severity-warning',
  2: 'severity-critical',
}

export const roleHierarchy: Record<string, number> = {
  Viewer: 0,
  Operator: 1,
  Engineer: 2,
  Admin: 3,
}

