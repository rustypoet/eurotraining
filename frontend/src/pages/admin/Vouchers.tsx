import { useState } from 'react'
import { useAdminVouchers, useGenerateVouchers, useDisableVoucher } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { EmptyState } from '../../components/EmptyState'
import { formatDate } from '../../lib/labels'
import type { VoucherStatus } from '../../api/types'

function statusVariant(status: VoucherStatus) {
  switch (status) {
    case 'Active': return 'success' as const
    case 'Used': return 'default' as const
    case 'Disabled': return 'danger' as const
    case 'Expired': return 'warning' as const
    default: return 'default' as const
  }
}

export function Vouchers() {
  const { data: vouchers, isLoading } = useAdminVouchers()
  const { mutate: generate, isPending: generating } = useGenerateVouchers()
  const { mutate: disable } = useDisableVoucher()

  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState({
    discountPercent: '50',
    count: '1',
    prefix: '',
    description: '',
    expiresAt: '',
    maxUses: '1',
  })
  const [formError, setFormError] = useState('')

  function handleGenerate(e: React.FormEvent) {
    e.preventDefault()
    setFormError('')
    const discountPercent = parseInt(form.discountPercent)
    if (Number.isNaN(discountPercent) || discountPercent < 1 || discountPercent > 100) {
      setFormError('Reducerea trebuie să fie între 1 și 100%.')
      return
    }
    generate(
      {
        discountPercent,
        count: parseInt(form.count) || 1,
        prefix: form.prefix.trim() || undefined,
        description: form.description.trim() || undefined,
        expiresAt: form.expiresAt || undefined,
        maxUses: parseInt(form.maxUses) || 1,
      },
      {
        onSuccess: () => {
          setShowForm(false)
          setForm({ discountPercent: '50', count: '1', prefix: '', description: '', expiresAt: '', maxUses: '1' })
        },
      }
    )
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-1">
        <h1 className="text-2xl font-bold text-brand">Vouchere & Campanii</h1>
        <button
          onClick={() => setShowForm((v) => !v)}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark"
        >
          {showForm ? 'Anulează' : '+ Generează coduri'}
        </button>
      </div>
      <p className="text-sm text-gray-500 mb-6">
        Coduri unice de reducere aplicabile la înscriere. Campania educațională 2026 oferă 50% reducere.
      </p>

      {showForm && (
        <form onSubmit={handleGenerate} className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-lg font-semibold text-brand mb-4">Generare coduri voucher</h2>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Reducere (%) *</label>
              <input
                type="number" min={1} max={100}
                value={form.discountPercent}
                onChange={(e) => setForm((p) => ({ ...p, discountPercent: e.target.value }))}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Număr coduri</label>
              <input
                type="number" min={1} max={500}
                value={form.count}
                onChange={(e) => setForm((p) => ({ ...p, count: e.target.value }))}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Utilizări / cod</label>
              <input
                type="number" min={1}
                value={form.maxUses}
                onChange={(e) => setForm((p) => ({ ...p, maxUses: e.target.value }))}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Prefix (opțional)</label>
              <input
                type="text"
                value={form.prefix}
                onChange={(e) => setForm((p) => ({ ...p, prefix: e.target.value }))}
                placeholder="ex: VARA"
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand uppercase"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Expiră la (opțional)</label>
              <input
                type="date"
                value={form.expiresAt}
                onChange={(e) => setForm((p) => ({ ...p, expiresAt: e.target.value }))}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Descriere (opțional)</label>
              <input
                type="text"
                value={form.description}
                onChange={(e) => setForm((p) => ({ ...p, description: e.target.value }))}
                placeholder="ex: Campanie vară 2026"
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
          </div>
          {formError && <div className="mt-3 text-sm text-red-600">{formError}</div>}
          <div className="mt-4">
            <button
              type="submit"
              disabled={generating}
              className="bg-brand text-white px-6 py-2 rounded font-medium hover:bg-brand-dark disabled:opacity-50"
            >
              {generating ? 'Se generează...' : 'Generează'}
            </button>
          </div>
        </form>
      )}

      {isLoading && <Spinner />}

      {!isLoading && vouchers && (
        vouchers.length === 0 ? (
          <EmptyState title="Niciun voucher" description="Generați coduri pentru o campanie." />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Cod</th>
                  <th className="text-left px-4 py-3">Reducere</th>
                  <th className="text-left px-4 py-3">Descriere</th>
                  <th className="text-left px-4 py-3">Utilizări</th>
                  <th className="text-left px-4 py-3">Expiră</th>
                  <th className="text-left px-4 py-3">Status</th>
                  <th className="text-left px-4 py-3"></th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {vouchers.map((v) => (
                  <tr key={v.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3 font-mono font-medium text-brand">{v.code}</td>
                    <td className="px-4 py-3 font-semibold text-amber-600">{v.discountPercent}%</td>
                    <td className="px-4 py-3 text-gray-500">{v.description ?? '—'}</td>
                    <td className="px-4 py-3 text-gray-700">{v.usedCount} / {v.maxUses}</td>
                    <td className="px-4 py-3 text-gray-500">{v.expiresAt ? formatDate(v.expiresAt) : '—'}</td>
                    <td className="px-4 py-3"><Badge variant={statusVariant(v.status)}>{v.statusLabel}</Badge></td>
                    <td className="px-4 py-3">
                      {v.status !== 'Disabled' && (
                        <button
                          onClick={() => disable(v.id)}
                          className="text-red-600 text-xs hover:underline"
                        >
                          Dezactivează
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
    </div>
  )
}
