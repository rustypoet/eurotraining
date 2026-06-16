import { useState } from 'react'
import { useAdminLeads, useUpdateLeadStatus } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { EmptyState } from '../../components/EmptyState'
import { Modal } from '../../components/Modal'
import { formatDate, LeadStatusLabels } from '../../lib/labels'
import type { LeadDto, LeadStatus } from '../../api/types'

const STATUSES: LeadStatus[] = ['Interesat', 'Contactat', 'Inscris', 'Abandonat']

function leadVariant(status: LeadStatus) {
  switch (status) {
    case 'Interesat': return 'info' as const
    case 'Contactat': return 'warning' as const
    case 'Inscris': return 'success' as const
    case 'Abandonat': return 'danger' as const
  }
}

export function Leads() {
  const { data: leads, isLoading } = useAdminLeads()
  const { mutate: updateStatus, isPending } = useUpdateLeadStatus()

  const [selectedLead, setSelectedLead] = useState<LeadDto | null>(null)
  const [newStatus, setNewStatus] = useState<LeadStatus>('Interesat')
  const [notes, setNotes] = useState('')

  function handleUpdateStatus() {
    if (!selectedLead) return
    updateStatus({ id: selectedLead.id, status: newStatus, notes: notes || undefined }, {
      onSuccess: () => {
        setSelectedLead(null)
        setNotes('')
      }
    })
  }

  if (isLoading) return <Spinner />

  const leadsByStatus: Record<LeadStatus, LeadDto[]> = {
    Interesat: [],
    Contactat: [],
    Inscris: [],
    Abandonat: [],
  }

  leads?.forEach((lead) => {
    if (lead.status in leadsByStatus) {
      leadsByStatus[lead.status as LeadStatus].push(lead)
    }
  })

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Lead-uri CRM</h1>

      {!leads || leads.length === 0 ? (
        <EmptyState title="Nu există lead-uri" />
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
          {STATUSES.map((status) => (
            <div key={status} className="bg-gray-50 rounded-lg p-4">
              <div className="flex items-center gap-2 mb-3">
                <Badge variant={leadVariant(status)}>{LeadStatusLabels[status]}</Badge>
                <span className="text-xs text-gray-400">({leadsByStatus[status].length})</span>
              </div>
              <div className="space-y-2">
                {leadsByStatus[status].map((lead) => (
                  <div
                    key={lead.id}
                    className="bg-white rounded shadow-sm p-3 cursor-pointer hover:shadow-md transition-shadow"
                    onClick={() => {
                      setSelectedLead(lead)
                      setNewStatus(lead.status)
                      setNotes(lead.notes ?? '')
                    }}
                  >
                    <div className="font-medium text-gray-900 text-sm">{lead.fullName}</div>
                    <div className="text-xs text-gray-400">{lead.phone}</div>
                    {lead.courseName && <div className="text-xs text-brand mt-1">{lead.courseName}</div>}
                    <div className="text-xs text-gray-400 mt-1">{formatDate(lead.createdAt)}</div>
                  </div>
                ))}
                {leadsByStatus[status].length === 0 && (
                  <div className="text-xs text-gray-400 text-center py-4">Niciun lead</div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Change status modal */}
      <Modal
        open={!!selectedLead}
        onClose={() => setSelectedLead(null)}
        title="Actualizare lead"
      >
        {selectedLead && (
          <div>
            <div className="mb-4 text-sm text-gray-700">
              <div className="font-semibold text-gray-900">{selectedLead.fullName}</div>
              <div>{selectedLead.email}</div>
              <div>{selectedLead.phone}</div>
              {selectedLead.message && (
                <div className="mt-2 text-gray-500 italic">"{selectedLead.message}"</div>
              )}
            </div>
            <div className="mb-3">
              <label className="block text-sm font-medium text-gray-700 mb-1">Status</label>
              <select
                value={newStatus}
                onChange={(e) => setNewStatus(e.target.value as LeadStatus)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm"
              >
                {STATUSES.map((s) => (
                  <option key={s} value={s}>{LeadStatusLabels[s]}</option>
                ))}
              </select>
            </div>
            <div className="mb-4">
              <label className="block text-sm font-medium text-gray-700 mb-1">Note interne</label>
              <textarea
                value={notes}
                onChange={(e) => setNotes(e.target.value)}
                rows={3}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm"
                placeholder="Note opționale..."
              />
            </div>
            <button
              onClick={handleUpdateStatus}
              disabled={isPending}
              className="w-full bg-brand text-white py-2 rounded font-medium hover:bg-brand-dark disabled:opacity-50"
            >
              {isPending ? 'Se salvează...' : 'Salvează'}
            </button>
          </div>
        )}
      </Modal>
    </div>
  )
}
