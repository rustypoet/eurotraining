import { useState } from 'react'
import { useNotifications } from '../../api/notifications'
import type { NotificationType, NotificationStatus } from '../../api/notifications'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { EmptyState } from '../../components/EmptyState'
import { formatDate } from '../../lib/labels'

const TYPE_OPTIONS: { value: NotificationType; label: string }[] = [
  { value: 'EnrollmentReceived', label: 'Înscriere primită' },
  { value: 'EnrollmentApproved', label: 'Înscriere aprobată' },
  { value: 'EnrollmentRejected', label: 'Înscriere respinsă' },
  { value: 'InstallmentPaid', label: 'Rată plătită' },
  { value: 'DiplomaIssued', label: 'Diplomă emisă' },
]

const STATUS_OPTIONS: { value: NotificationStatus; label: string }[] = [
  { value: 'Pending', label: 'În așteptare' },
  { value: 'Sent', label: 'Trimisă' },
  { value: 'Failed', label: 'Eșuată' },
]

function statusVariant(status: NotificationStatus) {
  switch (status) {
    case 'Sent': return 'success' as const
    case 'Failed': return 'danger' as const
    default: return 'warning' as const
  }
}

export function Notifications() {
  const [filterType, setFilterType] = useState<NotificationType | ''>('')
  const [filterStatus, setFilterStatus] = useState<NotificationStatus | ''>('')

  const { data: notifications, isLoading } = useNotifications({
    type: filterType || undefined,
    status: filterStatus || undefined,
  })

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Notificări</h1>

      <div className="bg-white rounded-lg shadow p-4 mb-6 flex gap-3">
        <select
          value={filterType}
          onChange={(e) => setFilterType(e.target.value as NotificationType | '')}
          className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Toate tipurile</option>
          {TYPE_OPTIONS.map((t) => (
            <option key={t.value} value={t.value}>{t.label}</option>
          ))}
        </select>
        <select
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value as NotificationStatus | '')}
          className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Toate statusurile</option>
          {STATUS_OPTIONS.map((s) => (
            <option key={s.value} value={s.value}>{s.label}</option>
          ))}
        </select>
      </div>

      {isLoading && <Spinner />}

      {!isLoading && notifications && (
        notifications.length === 0 ? (
          <EmptyState title="Nu există notificări" description="Nu s-au găsit notificări cu filtrele selectate." />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Data</th>
                  <th className="text-left px-4 py-3">Tip</th>
                  <th className="text-left px-4 py-3">Canal</th>
                  <th className="text-left px-4 py-3">Destinatar</th>
                  <th className="text-left px-4 py-3">Subiect</th>
                  <th className="text-left px-4 py-3">Status</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {notifications.map((n) => (
                  <tr key={n.id} className="hover:bg-gray-50 align-top">
                    <td className="px-4 py-3 text-gray-500 whitespace-nowrap">{formatDate(n.createdAt)}</td>
                    <td className="px-4 py-3 text-gray-700">{n.typeLabel}</td>
                    <td className="px-4 py-3 text-gray-500">{n.channel}</td>
                    <td className="px-4 py-3 text-gray-700">{n.recipient}</td>
                    <td className="px-4 py-3 text-gray-700">
                      <div className="font-medium text-gray-900">{n.subject}</div>
                      <div className="text-xs text-gray-500 mt-1">{n.body}</div>
                    </td>
                    <td className="px-4 py-3">
                      <Badge variant={statusVariant(n.status)}>{n.statusLabel}</Badge>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}
    </div>
  )
}
