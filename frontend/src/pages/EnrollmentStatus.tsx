import { useParams, Link } from 'react-router-dom'
import { useEnrollmentStatus } from '../api/hooks'
import { Spinner } from '../components/Spinner'
import { Badge } from '../components/Badge'
import { formatLei, formatDate } from '../lib/labels'
import type { EnrollmentStatus } from '../api/types'

function statusVariant(status: EnrollmentStatus) {
  switch (status) {
    case 'Approved': return 'success' as const
    case 'Rejected': return 'danger' as const
    case 'Waitlisted': return 'warning' as const
    case 'Cancelled': return 'danger' as const
    default: return 'info' as const
  }
}

export function EnrollmentStatus() {
  const { publicRef } = useParams<{ publicRef: string }>()
  const { data: enrollment, isLoading, isError } = useEnrollmentStatus(publicRef ?? '')

  if (isLoading) return <div className="max-w-2xl mx-auto px-4 py-8"><Spinner /></div>

  if (isError || !enrollment) {
    return (
      <div className="max-w-2xl mx-auto px-4 py-12 text-center">
        <p className="text-red-600 text-lg">Înscrierea nu a fost găsită.</p>
        <Link to="/" className="text-brand underline mt-4 inline-block">Acasă</Link>
      </div>
    )
  }

  return (
    <div className="max-w-2xl mx-auto px-4 py-8">
      <h1 className="text-2xl font-bold text-brand mb-2">Stare înscriere</h1>
      <p className="text-gray-500 text-sm mb-6">Referință: <span className="font-mono text-gray-700">{enrollment.publicRef}</span></p>

      <div className="bg-white rounded-lg shadow p-6 mb-6">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">Detalii curs</h2>
          <Badge variant={statusVariant(enrollment.status)}>{enrollment.statusLabel}</Badge>
        </div>
        <div className="space-y-2 text-sm">
          <div className="flex gap-2"><span className="text-gray-500 w-32">Curs:</span><span className="font-medium">{enrollment.courseName}</span></div>
          <div className="flex gap-2"><span className="text-gray-500 w-32">Centru:</span><span>{enrollment.branchName}</span></div>
          <div className="flex gap-2"><span className="text-gray-500 w-32">Data startului:</span><span>{formatDate(enrollment.seriesStartDate)}</span></div>
          <div className="flex gap-2"><span className="text-gray-500 w-32">Data înscrierii:</span><span>{formatDate(enrollment.createdAt)}</span></div>
          {enrollment.discountPercent > 0 && (
            <div className="flex gap-2 items-center">
              <span className="text-gray-500 w-32">Voucher aplicat:</span>
              <Badge variant="warning">−{enrollment.discountPercent}% reducere</Badge>
            </div>
          )}
          {enrollment.rejectionReason && (
            <div className="mt-3 bg-red-50 border border-red-200 rounded p-3">
              <span className="text-red-700 font-medium">Motiv respingere: </span>
              <span className="text-red-600">{enrollment.rejectionReason}</span>
            </div>
          )}
        </div>
      </div>

      {enrollment.paymentPlan && (
        <div className="bg-white rounded-lg shadow p-6">
          <h2 className="text-lg font-semibold text-brand mb-4">Plan de plată</h2>
          <div className="mb-3 text-sm text-gray-600">
            Total: <span className="font-bold text-brand">{formatLei(enrollment.paymentPlan.totalAmount)}</span>
          </div>
          <div className="space-y-2">
            {enrollment.paymentPlan.installments.map((inst) => (
              <div key={inst.id} className="flex items-center justify-between p-3 bg-gray-50 rounded-lg">
                <div>
                  <span className="text-sm font-medium text-gray-900">
                    {inst.sequence === 0 ? 'Avans' : `Rata ${inst.sequence}`}
                  </span>
                  <div className="text-xs text-gray-500">Scadent: {formatDate(inst.dueDate)}</div>
                  {inst.paidAt && (
                    <div className="text-xs text-green-600">Plătit la: {formatDate(inst.paidAt)}</div>
                  )}
                </div>
                <div className="text-right">
                  <div className="font-semibold text-gray-900">{formatLei(inst.amount)}</div>
                  <Badge variant={inst.status === 'Paid' ? 'success' : inst.status === 'Overdue' ? 'danger' : 'warning'}>
                    {inst.statusLabel}
                  </Badge>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      <div className="mt-6 text-center">
        <Link to="/cursuri" className="text-brand hover:underline text-sm">
          ← Înapoi la cursuri
        </Link>
      </div>
    </div>
  )
}
