import { useState } from 'react'
import { useCourses } from '../../api/hooks'
import {
  useAdminMaterials,
  useUploadMaterial,
  useDeleteMaterial,
} from '../../api/materials'
import { Spinner } from '../../components/Spinner'
import { EmptyState } from '../../components/EmptyState'
import { formatDate } from '../../lib/labels'

function formatSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`
}

const ACCEPTED =
  '.pdf,.doc,.docx,.ppt,.pptx,application/pdf,application/msword,application/vnd.openxmlformats-officedocument.wordprocessingml.document,application/vnd.ms-powerpoint,application/vnd.openxmlformats-officedocument.presentationml.presentation'

export function Materials() {
  const { data: courses = [] } = useCourses()
  const [courseId, setCourseId] = useState<number>(0)

  const { data: materials, isLoading } = useAdminMaterials(courseId)
  const { mutate: uploadMaterial, isPending: uploading } = useUploadMaterial()
  const { mutate: deleteMaterial } = useDeleteMaterial()

  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [file, setFile] = useState<File | null>(null)
  const [formError, setFormError] = useState('')

  function resetForm() {
    setTitle('')
    setDescription('')
    setFile(null)
    setFormError('')
    const input = document.getElementById('material-file') as HTMLInputElement | null
    if (input) input.value = ''
  }

  function handleUpload(e: React.FormEvent) {
    e.preventDefault()
    setFormError('')

    if (!courseId) {
      setFormError('Selectați un curs.')
      return
    }
    if (!title.trim()) {
      setFormError('Introduceți un titlu.')
      return
    }
    if (!file) {
      setFormError('Selectați un fișier.')
      return
    }

    uploadMaterial(
      { courseId, title: title.trim(), description: description.trim() || undefined, file },
      {
        onSuccess: () => resetForm(),
        onError: () => setFormError('Încărcarea a eșuat. Verificați tipul și dimensiunea fișierului (max 20MB).'),
      }
    )
  }

  function handleDelete(id: number) {
    if (!window.confirm('Sigur ștergeți acest material?')) return
    deleteMaterial({ id, courseId })
  }

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Materiale didactice</h1>

      <div className="bg-white rounded-lg shadow p-4 mb-6">
        <label className="block text-sm font-medium text-gray-700 mb-1">Curs</label>
        <select
          value={courseId ? String(courseId) : ''}
          onChange={(e) => setCourseId(e.target.value ? parseInt(e.target.value) : 0)}
          className="w-full md:w-1/2 border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Selectați cursul</option>
          {courses.map((c) => (
            <option key={c.id} value={String(c.id)}>{c.name}</option>
          ))}
        </select>
      </div>

      {courseId > 0 && (
        <form onSubmit={handleUpload} className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-lg font-semibold text-brand mb-4">Încărcare material nou</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Titlu *</label>
              <input
                type="text"
                value={title}
                onChange={(e) => setTitle(e.target.value)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Fișier (PDF/DOC/PPT) *</label>
              <input
                id="material-file"
                type="file"
                accept={ACCEPTED}
                onChange={(e) => setFile(e.target.files?.[0] ?? null)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
            <div className="md:col-span-2">
              <label className="block text-sm font-medium text-gray-700 mb-1">Descriere</label>
              <textarea
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                rows={2}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              />
            </div>
          </div>

          {formError && <div className="mt-3 text-sm text-red-600">{formError}</div>}

          <div className="mt-4">
            <button
              type="submit"
              disabled={uploading}
              className="bg-brand text-white px-6 py-2 rounded font-medium hover:bg-brand-dark disabled:opacity-50"
            >
              {uploading ? 'Se încarcă...' : 'Încarcă material'}
            </button>
          </div>
        </form>
      )}

      {courseId > 0 && isLoading && <Spinner />}

      {courseId > 0 && !isLoading && materials && (
        materials.length === 0 ? (
          <EmptyState title="Nu există materiale" description="Nu s-au încărcat materiale pentru acest curs." />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Titlu</th>
                  <th className="text-left px-4 py-3">Fișier</th>
                  <th className="text-left px-4 py-3">Dimensiune</th>
                  <th className="text-left px-4 py-3">Încărcat</th>
                  <th className="text-left px-4 py-3">Acțiuni</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {materials.map((m) => (
                  <tr key={m.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3">
                      <div className="font-medium text-gray-900">{m.title}</div>
                      {m.description && <div className="text-xs text-gray-400 mt-1">{m.description}</div>}
                    </td>
                    <td className="px-4 py-3 text-gray-600">{m.fileName}</td>
                    <td className="px-4 py-3 text-gray-500">{formatSize(m.sizeBytes)}</td>
                    <td className="px-4 py-3 text-gray-500">{formatDate(m.uploadedAt)}</td>
                    <td className="px-4 py-3">
                      <div className="flex gap-3">
                        <a
                          href={m.downloadUrl}
                          target="_blank"
                          rel="noopener noreferrer"
                          className="text-brand text-xs hover:underline"
                        >
                          Descarcă
                        </a>
                        <button
                          onClick={() => handleDelete(m.id)}
                          className="text-red-600 text-xs hover:underline"
                        >
                          Șterge
                        </button>
                      </div>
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
