import { useState } from 'react'
import { useAdminEnrollments, useApproveEnrollment, useRejectEnrollment } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { Modal } from '../../components/Modal'
import { EmptyState } from '../../components/EmptyState'
import { formatDate } from '../../lib/labels'
import type { EnrollmentAdminDto, EnrollmentStatus } from '../../api/types'

function enrollmentStatusVariant(status: EnrollmentStatus) {
  switch (status) {
    case 'Approved': return 'success' as const
    case 'Rejected': return 'danger' as const
    case 'Waitlisted': return 'warning' as const
    case 'Cancelled': return 'danger' as const
    default: return 'info' as const
  }
}

export function Enrollments() {
  const [filterStatus, setFilterStatus] = useState<EnrollmentStatus | ''>('')
  const [selectedEnrollment, setSelectedEnrollment] = useState<EnrollmentAdminDto | null>(null)
  const [rejectReason, setRejectReason] = useState('')
  const [showRejectModal, setShowRejectModal] = useState(false)
  const [showDetailModal, setShowDetailModal] = useState(false)

  const { data: enrollments, isLoading } = useAdminEnrollments(filterStatus || undefined)
  const { mutate: approve, isPending: approving } = useApproveEnrollment()
  const { mutate: reject, isPending: rejecting } = useRejectEnrollment()

  function handleApprove(enrollment: EnrollmentAdminDto) {
    approve(enrollment.id)
  }

  function handleRejectSubmit() {
    if (!selectedEnrollment) return
    reject({ id: selectedEnrollment.id, reason: rejectReason }, {
      onSuccess: () => {
        setShowRejectModal(false)
        setRejectReason('')
        setSelectedEnrollment(null)
      }
    })
  }

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Înscrieri</h1>

      {/* Filter */}
      <div className="bg-white rounded-lg shadow p-4 mb-6 flex gap-3">
        <select
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value as EnrollmentStatus | '')}
          className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Toate statusurile</option>
          <option value="Pending">În așteptare</option>
          <option value="Approved">Aprobat</option>
          <option value="Rejected">Respins</option>
          <option value="Waitlisted">Listă de așteptare</option>
        </select>
      </div>

      {isLoading && <Spinner />}

      {!isLoading && enrollments && (
        enrollments.length === 0 ? (
          <EmptyState title="Nu există înscrieri" description="Nu s-au găsit înscrieri cu filtrul selectat." />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Student</th>
                  <th className="text-left px-4 py-3">Curs</th>
                  <th className="text-left px-4 py-3">Centru</th>
                  <th className="text-left px-4 py-3">Data</th>
                  <th className="text-left px-4 py-3">Status</th>
                  <th className="text-left px-4 py-3">Acțiuni</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {enrollments.map((enrollment) => (
                  <tr key={enrollment.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3">
                      <div className="font-medium text-gray-900">{enrollment.student.fullName}</div>
                      <div className="text-gray-400 text-xs">{enrollment.student.email}</div>
                    </td>
                    <td className="px-4 py-3 text-gray-700">{enrollment.courseName}</td>
                    <td className="px-4 py-3 text-gray-500">{enrollment.branchName}</td>
                    <td className="px-4 py-3 text-gray-500">{formatDate(enrollment.createdAt)}</td>
                    <td className="px-4 py-3">
                      <Badge variant={enrollmentStatusVariant(enrollment.status)}>
                        {enrollment.statusLabel}
                      </Badge>
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex gap-2">
                        <button
                          onClick={() => { setSelectedEnrollment(enrollment); setShowDetailModal(true) }}
                          className="text-brand text-xs hover:underline"
                        >
                          Detalii
                        </button>
                        {enrollment.status === 'Pending' && (
                          <>
                            <button
                              onClick={() => handleApprove(enrollment)}
                              disabled={approving}
                              className="text-green-600 text-xs hover:underline disabled:opacity-50"
                            >
                              Aprobă
                            </button>
                            <button
                              onClick={() => { setSelectedEnrollment(enrollment); setShowRejectModal(true) }}
                              className="text-red-600 text-xs hover:underline"
                            >
                              Respinge
                            </button>
                          </>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}

      {/* Detail Modal */}
      <Modal
        open={showDetailModal}
        onClose={() => setShowDetailModal(false)}
        title="Detalii înscriere"
      >
        {selectedEnrollment && (
          <div className="space-y-3 text-sm">
            <div><span className="font-medium">Student:</span> {selectedEnrollment.student.fullName}</div>
            <div><span className="font-medium">CNP:</span> {selectedEnrollment.student.cnp}</div>
            <div><span className="font-medium">Email:</span> {selectedEnrollment.student.email}</div>
            <div><span className="font-medium">Telefon:</span> {selectedEnrollment.student.phone}</div>
            <div><span className="font-medium">Studii:</span> {selectedEnrollment.student.educationLevelLabel}</div>
            <div><span className="font-medium">Curs:</span> {selectedEnrollment.courseName}</div>
            <div><span className="font-medium">Centru:</span> {selectedEnrollment.branchName}</div>
            <div><span className="font-medium">Ref:</span> <span className="font-mono">{selectedEnrollment.publicRef}</span></div>
            {selectedEnrollment.documents.length > 0 && (
              <div>
                <span className="font-medium">Documente:</span>
                <ul className="mt-2 space-y-1">
                  {selectedEnrollment.documents.map((doc) => (
                    <li key={doc.id} className="flex items-center gap-2 text-gray-600">
                      <span>{doc.fileName}</span>
                      <Badge variant={doc.status === 'Approved' ? 'success' : doc.status === 'Rejected' ? 'danger' : 'warning'}>
                        {doc.status}
                      </Badge>
                    </li>
                  ))}
                </ul>
              </div>
            )}
          </div>
        )}
      </Modal>

      {/* Reject Modal */}
      <Modal
        open={showRejectModal}
        onClose={() => { setShowRejectModal(false); setRejectReason('') }}
        title="Respingere înscriere"
      >
        <div>
          <p className="text-sm text-gray-600 mb-3">
            Introduceți motivul respingerii înscrierii lui{' '}
            <strong>{selectedEnrollment?.student.fullName}</strong>:
          </p>
          <textarea
            value={rejectReason}
            onChange={(e) => setRejectReason(e.target.value)}
            rows={3}
            className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
            placeholder="Motiv respingere..."
          />
          <div className="flex gap-2 mt-4">
            <button
              onClick={handleRejectSubmit}
              disabled={rejecting || !rejectReason.trim()}
              className="flex-1 bg-red-600 text-white py-2 rounded font-medium hover:bg-red-700 disabled:opacity-50"
            >
              {rejecting ? 'Se procesează...' : 'Confirmă respingerea'}
            </button>
            <button
              onClick={() => { setShowRejectModal(false); setRejectReason('') }}
              className="px-4 py-2 border border-gray-300 rounded text-gray-700 hover:bg-gray-50"
            >
              Anulează
            </button>
          </div>
        </div>
      </Modal>
    </div>
  )
}
