import { useState } from 'react'
import { useInstallments, usePayInstallment } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { EmptyState } from '../../components/EmptyState'
import { Modal } from '../../components/Modal'
import { formatLei, formatDate } from '../../lib/labels'
import type { InstallmentRowDto, InstallmentStatus, PaymentMethod } from '../../api/types'

const PAYMENT_METHODS: { value: PaymentMethod; label: string }[] = [
  { value: 'Card', label: 'Card' },
  { value: 'Transfer', label: 'Transfer bancar' },
  { value: 'Numerar', label: 'Numerar' },
  { value: 'Voucher', label: 'Voucher' },
]

function statusVariant(status: InstallmentStatus) {
  switch (status) {
    case 'Paid': return 'success' as const
    case 'Overdue': return 'danger' as const
    default: return 'warning' as const
  }
}

export function Financial() {
  const [filterStatus, setFilterStatus] = useState<InstallmentStatus | ''>('')
  const [selectedInstallment, setSelectedInstallment] = useState<InstallmentRowDto | null>(null)
  const [paymentMethod, setPaymentMethod] = useState<PaymentMethod>('Transfer')

  const { data: installments, isLoading } = useInstallments(filterStatus || undefined)
  const { mutate: payInstallment, isPending: paying } = usePayInstallment()

  function handlePay() {
    if (!selectedInstallment) return
    payInstallment({ id: selectedInstallment.id, method: paymentMethod }, {
      onSuccess: () => {
        setSelectedInstallment(null)
      }
    })
  }

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Financiar — Rate</h1>

      <div className="bg-white rounded-lg shadow p-4 mb-6 flex gap-3">
        <select
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value as InstallmentStatus | '')}
          className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Toate statusurile</option>
          <option value="Pending">De plată</option>
          <option value="Overdue">Restante</option>
          <option value="Paid">Plătite</option>
        </select>
      </div>

      {isLoading && <Spinner />}

      {!isLoading && installments && (
        installments.length === 0 ? (
          <EmptyState title="Nu există rate" description="Nu s-au găsit rate cu filtrul selectat." />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Student</th>
                  <th className="text-left px-4 py-3">Curs</th>
                  <th className="text-left px-4 py-3">Centru</th>
                  <th className="text-left px-4 py-3">Rata</th>
                  <th className="text-left px-4 py-3">Sumă</th>
                  <th className="text-left px-4 py-3">Scadent</th>
                  <th className="text-left px-4 py-3">Status</th>
                  <th className="text-left px-4 py-3">Acțiuni</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {installments.map((inst) => (
                  <tr key={inst.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3 font-medium text-gray-900">{inst.studentName}</td>
                    <td className="px-4 py-3 text-gray-700">{inst.courseName}</td>
                    <td className="px-4 py-3 text-gray-500">{inst.branchName}</td>
                    <td className="px-4 py-3 text-gray-500">
                      {inst.sequence === 0 ? 'Avans' : `Rata ${inst.sequence}`}
                    </td>
                    <td className="px-4 py-3 font-semibold text-brand">{formatLei(inst.amount)}</td>
                    <td className="px-4 py-3 text-gray-500">{formatDate(inst.dueDate)}</td>
                    <td className="px-4 py-3">
                      <Badge variant={statusVariant(inst.status)}>{inst.statusLabel}</Badge>
                      {inst.paidAt && (
                        <div className="text-xs text-gray-400 mt-1">Plătit: {formatDate(inst.paidAt)}</div>
                      )}
                    </td>
                    <td className="px-4 py-3">
                      {inst.status !== 'Paid' && (
                        <button
                          onClick={() => setSelectedInstallment(inst)}
                          className="text-green-600 text-xs hover:underline"
                        >
                          Marchează plătit
                        </button>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}

      {/* Pay modal */}
      <Modal
        open={!!selectedInstallment}
        onClose={() => setSelectedInstallment(null)}
        title="Înregistrare plată"
      >
        {selectedInstallment && (
          <div>
            <div className="mb-4 text-sm text-gray-700">
              <div><span className="font-medium">Student:</span> {selectedInstallment.studentName}</div>
              <div><span className="font-medium">Curs:</span> {selectedInstallment.courseName}</div>
              <div><span className="font-medium">Sumă:</span> {formatLei(selectedInstallment.amount)}</div>
              <div><span className="font-medium">Scadent:</span> {formatDate(selectedInstallment.dueDate)}</div>
            </div>
            <div className="mb-4">
              <label className="block text-sm font-medium text-gray-700 mb-1">Metodă plată</label>
              <select
                value={paymentMethod}
                onChange={(e) => setPaymentMethod(e.target.value as PaymentMethod)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm"
              >
                {PAYMENT_METHODS.map((m) => (
                  <option key={m.value} value={m.value}>{m.label}</option>
                ))}
              </select>
            </div>
            <button
              onClick={handlePay}
              disabled={paying}
              className="w-full bg-green-600 text-white py-2 rounded font-medium hover:bg-green-700 disabled:opacity-50"
            >
              {paying ? 'Se procesează...' : 'Confirmă plata'}
            </button>
          </div>
        )}
      </Modal>
    </div>
  )
}
