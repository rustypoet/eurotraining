import { useState } from 'react'
import {
  useExams,
  useExam,
  useCreateExam,
  useAdminSeries,
  useGradeCandidate,
  useIssueDiploma,
} from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { Badge } from '../../components/Badge'
import { EmptyState } from '../../components/EmptyState'
import { Modal } from '../../components/Modal'
import { formatDate } from '../../lib/labels'
import type { ExamCandidateDto } from '../../api/types'

function formatDateTime(iso: string): string {
  if (!iso) return ''
  const d = new Date(iso)
  const time = d.toLocaleTimeString('ro-RO', { hour: '2-digit', minute: '2-digit' })
  return `${formatDate(iso)} ${time}`
}

export function Exams() {
  const { data: exams, isLoading } = useExams()
  const { data: seriesList = [] } = useAdminSeries()
  const { mutate: createExam, isPending: creating } = useCreateExam()

  const [showForm, setShowForm] = useState(false)
  const [selectedExamId, setSelectedExamId] = useState<number | null>(null)
  const [form, setForm] = useState({ courseSeriesId: '', scheduledAt: '', location: '', commissionInfo: '' })
  const [formError, setFormError] = useState('')

  function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    setFormError('')
    if (!form.courseSeriesId || !form.scheduledAt || !form.location.trim()) {
      setFormError('Completați seria, data și locația.')
      return
    }
    createExam(
      {
        courseSeriesId: parseInt(form.courseSeriesId),
        scheduledAt: form.scheduledAt,
        location: form.location.trim(),
        commissionInfo: form.commissionInfo.trim() || undefined,
      },
      {
        onSuccess: () => {
          setShowForm(false)
          setForm({ courseSeriesId: '', scheduledAt: '', location: '', commissionInfo: '' })
        },
      }
    )
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-brand">Examene & Certificare ANC</h1>
        <button
          onClick={() => setShowForm((v) => !v)}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark"
        >
          {showForm ? 'Anulează' : '+ Programează examen'}
        </button>
      </div>

      {showForm && (
        <form onSubmit={handleCreate} className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-lg font-semibold text-brand mb-4">Programare examen final</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-gray-700 mb-1">Serie de curs *</label>
              <select
                value={form.courseSeriesId}
                onChange={(e) => setForm((p) => ({ ...p, courseSeriesId: e.target.value }))}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              >
                <option value="">Selectați seria</option>
                {seriesList.map((s) => (
                  <option key={s.id} value={String(s.id)}>
                    {s.courseName} — {s.branchName} ({formatDate(s.startDate)})
                  </option>
                ))}
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Data și ora *</label>
              <input
                type="datetime-local"
                value={form.scheduledAt}
                onChange={(e) => setForm((p) => ({ ...p, scheduledAt: e.target.value }))}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Locație *</label>
              <input
                type="text"
                value={form.location}
                onChange={(e) => setForm((p) => ({ ...p, location: e.target.value }))}
                placeholder="ex: Sediu Timișoara, Sala 2"
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-gray-700 mb-1">Comisie examinatoare</label>
              <input
                type="text"
                value={form.commissionInfo}
                onChange={(e) => setForm((p) => ({ ...p, commissionInfo: e.target.value }))}
                placeholder="ex: ing. Popescu (președinte), ing. Ionescu"
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
          </div>
          {formError && <div className="mt-3 text-sm text-red-600">{formError}</div>}
          <div className="mt-4">
            <button
              type="submit"
              disabled={creating}
              className="bg-brand text-white px-6 py-2 rounded font-medium hover:bg-brand-dark disabled:opacity-50"
            >
              {creating ? 'Se programează...' : 'Programează examenul'}
            </button>
          </div>
        </form>
      )}

      {isLoading && <Spinner />}

      {!isLoading && exams && (
        exams.length === 0 ? (
          <EmptyState title="Niciun examen programat" description="Programați un examen final pentru o serie de curs." />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Curs</th>
                  <th className="text-left px-4 py-3">Centru</th>
                  <th className="text-left px-4 py-3">Data examen</th>
                  <th className="text-left px-4 py-3">Locație</th>
                  <th className="text-left px-4 py-3">Candidați</th>
                  <th className="text-left px-4 py-3">Notați / Admiși</th>
                  <th className="text-left px-4 py-3"></th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {exams.map((ex) => (
                  <tr key={ex.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3 font-medium text-gray-900">{ex.courseName}</td>
                    <td className="px-4 py-3 text-gray-600">{ex.branchName}</td>
                    <td className="px-4 py-3 text-gray-500">{formatDateTime(ex.scheduledAt)}</td>
                    <td className="px-4 py-3 text-gray-500">{ex.location}</td>
                    <td className="px-4 py-3 text-gray-700">{ex.candidateCount}</td>
                    <td className="px-4 py-3 text-gray-700">
                      {ex.gradedCount} / <span className="text-green-600 font-medium">{ex.passedCount}</span>
                    </td>
                    <td className="px-4 py-3">
                      <button
                        onClick={() => setSelectedExamId(ex.id)}
                        className="text-brand text-xs font-medium hover:underline"
                      >
                        Catalog note →
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}

      <Modal open={selectedExamId !== null} onClose={() => setSelectedExamId(null)} title="Catalog note examen">
        {selectedExamId !== null && <ExamGradesPanel examId={selectedExamId} />}
      </Modal>
    </div>
  )
}

function ExamGradesPanel({ examId }: { examId: number }) {
  const { data: exam, isLoading } = useExam(examId)
  const { mutate: grade } = useGradeCandidate(examId)
  const { mutate: issueDiploma, isPending: issuing } = useIssueDiploma(examId)
  const [drafts, setDrafts] = useState<Record<number, { theory: string; practice: string }>>({})
  const [error, setError] = useState('')

  if (isLoading || !exam) return <Spinner />

  function draftFor(c: ExamCandidateDto) {
    return (
      drafts[c.studentId] ?? {
        theory: c.theoryGrade != null ? String(c.theoryGrade) : '',
        practice: c.practiceGrade != null ? String(c.practiceGrade) : '',
      }
    )
  }

  function setDraft(studentId: number, key: 'theory' | 'practice', value: string) {
    setDrafts((prev) => ({
      ...prev,
      [studentId]: { ...(prev[studentId] ?? { theory: '', practice: '' }), [key]: value },
    }))
  }

  function handleGrade(c: ExamCandidateDto) {
    setError('')
    const d = draftFor(c)
    const theory = parseFloat(d.theory)
    const practice = parseFloat(d.practice)
    if (Number.isNaN(theory) || Number.isNaN(practice) || theory < 1 || theory > 10 || practice < 1 || practice > 10) {
      setError('Notele trebuie să fie între 1 și 10.')
      return
    }
    grade({ studentId: c.studentId, theoryGrade: theory, practiceGrade: practice })
  }

  return (
    <div>
      <div className="mb-4 text-sm text-gray-600 border-b border-gray-100 pb-3">
        <div><span className="font-medium text-gray-800">{exam.courseName}</span> — {exam.branchName}</div>
        <div className="text-gray-500">{formatDateTime(exam.scheduledAt)} · {exam.location}</div>
        {exam.commissionInfo && <div className="text-gray-500 mt-1">Comisie: {exam.commissionInfo}</div>}
      </div>

      {error && <div className="mb-3 text-sm text-red-600">{error}</div>}

      {exam.candidates.length === 0 ? (
        <EmptyState title="Niciun candidat" description="Nu există cursanți aprobați pentru această serie." />
      ) : (
        <div className="max-h-[60vh] overflow-auto -mx-2 px-2">
          <table className="w-full text-sm">
            <thead className="text-gray-500 text-xs uppercase">
              <tr>
                <th className="text-left py-2">Cursant</th>
                <th className="text-left py-2 w-16">Teorie</th>
                <th className="text-left py-2 w-16">Practică</th>
                <th className="text-left py-2 w-20">Rezultat</th>
                <th className="text-left py-2"></th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {exam.candidates.map((c) => {
                const d = draftFor(c)
                return (
                  <tr key={c.studentId}>
                    <td className="py-2 pr-2">
                      <div className="font-medium text-gray-900">{c.studentName}</div>
                      <div className="text-xs text-gray-400 font-mono">{c.cnp}</div>
                    </td>
                    <td className="py-2 pr-1">
                      <input
                        type="number" min={1} max={10} step={0.01}
                        value={d.theory}
                        onChange={(e) => setDraft(c.studentId, 'theory', e.target.value)}
                        className="w-14 border border-gray-300 rounded px-2 py-1 text-sm"
                      />
                    </td>
                    <td className="py-2 pr-1">
                      <input
                        type="number" min={1} max={10} step={0.01}
                        value={d.practice}
                        onChange={(e) => setDraft(c.studentId, 'practice', e.target.value)}
                        className="w-14 border border-gray-300 rounded px-2 py-1 text-sm"
                      />
                    </td>
                    <td className="py-2">
                      {c.hasResult ? (
                        <Badge variant={c.passed ? 'success' : 'danger'}>
                          {c.finalGrade} · {c.passed ? 'Admis' : 'Respins'}
                        </Badge>
                      ) : (
                        <span className="text-gray-300 text-xs">—</span>
                      )}
                    </td>
                    <td className="py-2 text-right whitespace-nowrap">
                      <button
                        onClick={() => handleGrade(c)}
                        className="text-brand text-xs font-medium hover:underline mr-3"
                      >
                        Salvează
                      </button>
                      {c.hasDiploma ? (
                        <span className="text-xs text-green-600 font-mono">{c.diplomaNumber}</span>
                      ) : c.passed ? (
                        <button
                          onClick={() => issueDiploma(c.studentId)}
                          disabled={issuing}
                          className="text-green-600 text-xs font-medium hover:underline disabled:opacity-50"
                        >
                          Emite diplomă
                        </button>
                      ) : null}
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
