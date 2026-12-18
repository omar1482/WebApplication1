import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { CartesianGrid, Line, LineChart, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { buildQueryString, request } from '../api/client'
import type { MachineTelemetryItemDto, PagedMachineTelemetryResponseDto } from '../api/types'
import { StatusBadge } from './Badges'
import { ErrorState, LoadingState } from './AsyncStates'

const windowDurations = {
  '1h': 60 * 60 * 1000,
  '6h': 6 * 60 * 60 * 1000,
  '24h': 24 * 60 * 60 * 1000,
} as const

type TelemetryWindow = keyof typeof windowDurations

export function MachineTelemetryPanel({ machineId }: { machineId: number }) {
  const [selectedWindow, setSelectedWindow] = useState<TelemetryWindow>('1h')
  const query = useQuery({
    queryKey: ['machine-telemetry', machineId, selectedWindow],
    queryFn: async () => {
      const to = new Date()
      const from = new Date(to.getTime() - windowDurations[selectedWindow])
      const queryString = (page: number) => buildQueryString({
        from: from.toISOString(),
        to: to.toISOString(),
        page,
        pageSize: 200,
      })
      const firstPage = await request<PagedMachineTelemetryResponseDto>(
        `/api/Machines/${machineId}/telemetry${queryString(1)}`,
      )
      const pageCount = Math.ceil(firstPage.totalCount / firstPage.pageSize)
      const remainingPages = await Promise.all(
        Array.from({ length: Math.max(0, pageCount - 1) }, (_, index) =>
          request<PagedMachineTelemetryResponseDto>(
            `/api/Machines/${machineId}/telemetry${queryString(index + 2)}`,
          ),
        ),
      )
      const itemsById = new Map<number, MachineTelemetryItemDto>(
        [firstPage, ...remainingPages].flatMap(page => page.items).map(item => [item.id, item]),
      )
      const items = [...itemsById.values()].sort((left, right) =>
        right.recordedAt.localeCompare(left.recordedAt) || right.id - left.id,
      )
      return { ...firstPage, items }
    },
    refetchInterval: 5000,
  })
  const latest = query.data?.items[0]

  return (
    <section className="space-y-5 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className="text-lg font-bold text-slate-900">Temperature telemetry</h2>
          <p className="text-sm text-slate-500">PLC readings, refreshed every 5 seconds</p>
        </div>
        <div className="flex gap-2" aria-label="Telemetry time range">
          {(Object.keys(windowDurations) as TelemetryWindow[]).map(timeWindow => (
            <button
              key={timeWindow}
              type="button"
              aria-pressed={selectedWindow === timeWindow}
              className={`rounded-lg px-3 py-2 text-sm font-bold ${selectedWindow === timeWindow ? 'bg-blue-700 text-white' : 'border border-slate-300 text-slate-600'}`}
              onClick={() => setSelectedWindow(timeWindow)}
            >
              Last {timeWindow}
            </button>
          ))}
        </div>
      </div>

      {query.isLoading && <LoadingState rows={2} />}
      {query.isError && <ErrorState message="Unable to load machine telemetry." retry={() => void query.refetch()} />}
      {query.data && latest && (
        <div className="flex flex-wrap items-center gap-4 rounded-lg bg-slate-50 p-4">
          <div>
            <p className="text-xs font-semibold uppercase text-slate-500">Latest temperature</p>
            <p className="mt-1 text-2xl font-bold text-slate-900">{latest.temperature.toFixed(1)} {'\u00B0'}C</p>
          </div>
          <div>
            <p className="mb-1 text-xs font-semibold uppercase text-slate-500">Latest status</p>
            <StatusBadge status={latest.status} />
          </div>
          <p className="ml-auto text-sm text-slate-500">{new Date(latest.recordedAt).toLocaleString()}</p>
        </div>
      )}
      {query.data?.items.length === 0 && (
        <p className="rounded-lg border border-dashed border-slate-300 p-10 text-center text-slate-500">
          No telemetry recorded in this time range.
        </p>
      )}
      {query.data && query.data.items.length > 0 && (
        <div className="h-80 w-full" role="img" aria-label="Machine temperature over time">
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={[...query.data.items].reverse()} margin={{ top: 8, right: 16, bottom: 8, left: 0 }}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis
                dataKey="recordedAt"
                tickFormatter={value => new Date(String(value)).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}
              />
              <YAxis unit={'\u00B0C'} width={64} />
              <Tooltip
                labelFormatter={value => new Date(String(value)).toLocaleString()}
                formatter={value => [`${Number(value).toFixed(1)} \u00B0C`, 'Temperature']}
              />
              <Line type="monotone" dataKey="temperature" stroke="#1d4ed8" strokeWidth={2} dot={false} />
            </LineChart>
          </ResponsiveContainer>
        </div>
      )}
    </section>
  )
}
