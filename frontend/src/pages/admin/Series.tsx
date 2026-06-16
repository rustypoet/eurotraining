import { useState } from 'react'
import { useAdminSeries, useCreateSeries, useBranches, useCourses } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { EmptyState } from '../../components/EmptyState'
import { formatDate } from '../../lib/labels'
import { SeatBadge } from '../../components/SeatBadge'

export function Series() {
  const { data: seriesList, isLoading } = useAdminSeries()
  const { data: branches = [] } = useBranches()
  const { data: courses = [] } = useCourses()
  const { mutate: createSeries, isPending: creating } = useCreateSeries()

  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState({
    courseId: '',
    branchId: '',
    startDate: '',
    endDate: '',
    capacity: '20',
  })
  const [formError, setFormError] = useState('')

  function handleChange(key: string, value: string) {
    setForm((prev) => ({ ...prev, [key]: value }))
  }

  function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    setFormError('')

    if (!form.courseId || !form.branchId || !form.startDate || !form.endDate) {
      setFormError('Completați toate câmpurile obligatorii.')
      return
    }

    createSeries({
      courseId: parseInt(form.courseId),
      branchId: parseInt(form.branchId),
      startDate: form.startDate,
      endDate: form.endDate,
      capacity: parseInt(form.capacity),
    }, {
      onSuccess: () => {
        setShowForm(false)
        setForm({ courseId: '', branchId: '', startDate: '', endDate: '', capacity: '20' })
      }
    })
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-brand">Serii de curs</h1>
        <button
          onClick={() => setShowForm((v) => !v)}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark"
        >
          {showForm ? 'Anulează' : '+ Adaugă serie'}
        </button>
      </div>

      {showForm && (
        <form onSubmit={handleCreate} className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-lg font-semibold text-brand mb-4">Creare serie nouă</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Curs *</label>
              <select
                value={form.courseId}
                onChange={(e) => handleChange('courseId', e.target.value)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              >
                <option value="">Selectați cursul</option>
                {courses.map((c) => (
                  <option key={c.id} value={String(c.id)}>{c.name}</option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Centru *</label>
              <select
                value={form.branchId}
                onChange={(e) => handleChange('branchId', e.target.value)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              >
                <option value="">Selectați centrul</option>
                {branches.map((b) => (
                  <option key={b.id} value={String(b.id)}>{b.name}</option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Data start *</label>
              <input
                type="date"
                value={form.startDate}
                onChange={(e) => handleChange('startDate', e.target.value)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Data final *</label>
              <input
                type="date"
                value={form.endDate}
                onChange={(e) => handleChange('endDate', e.target.value)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Capacitate</label>
              <input
                type="number"
                value={form.capacity}
                onChange={(e) => handleChange('capacity', e.target.value)}
                min="1"
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
          </div>

          {formError && (
            <div className="mt-3 text-sm text-red-600">{formError}</div>
          )}

          <div className="mt-4 flex gap-2">
            <button
              type="submit"
              disabled={creating}
              className="bg-brand text-white px-6 py-2 rounded font-medium hover:bg-brand-dark disabled:opacity-50"
            >
              {creating ? 'Se creează...' : 'Creează seria'}
            </button>
          </div>
        </form>
      )}

      {isLoading && <Spinner />}

      {!isLoading && seriesList && (
        seriesList.length === 0 ? (
          <EmptyState title="Nu există serii" />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Curs</th>
                  <th className="text-left px-4 py-3">Centru</th>
                  <th className="text-left px-4 py-3">Perioadă</th>
                  <th className="text-left px-4 py-3">Locuri</th>
                  <th className="text-left px-4 py-3">Status</th>
                  <th className="text-left px-4 py-3">Trainer</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {seriesList.map((series) => (
                  <tr key={series.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3 font-medium text-gray-900">{series.courseName}</td>
                    <td className="px-4 py-3 text-gray-600">{series.branchName}</td>
                    <td className="px-4 py-3 text-gray-500">
                      {formatDate(series.startDate)} – {formatDate(series.endDate)}
                    </td>
                    <td className="px-4 py-3">
                      <SeatBadge seatsAvailable={series.seatsAvailable} />
                      <div className="text-xs text-gray-400 mt-1">{series.seatsTaken}/{series.capacity}</div>
                    </td>
                    <td className="px-4 py-3">
                      <Badge variant={series.status === 'Open' ? 'success' : series.status === 'Full' ? 'danger' : 'default'}>
                        {series.statusLabel}
                      </Badge>
                    </td>
                    <td className="px-4 py-3 text-gray-500">{series.trainerName ?? '—'}</td>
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
