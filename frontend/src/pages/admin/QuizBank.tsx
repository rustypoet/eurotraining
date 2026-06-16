import { useState } from 'react'
import { useCourses } from '../../api/hooks'
import {
  useAdminQuizQuestions,
  useCreateQuizQuestion,
  useDeleteQuizQuestion,
} from '../../api/quiz'
import { Spinner } from '../../components/Spinner'
import { EmptyState } from '../../components/EmptyState'

const emptyForm = {
  text: '',
  optionA: '',
  optionB: '',
  optionC: '',
  optionD: '',
  correctOption: '1',
  explanation: '',
}

export function QuizBank() {
  const { data: courses = [] } = useCourses()
  const [courseId, setCourseId] = useState<number | undefined>(undefined)

  const { data: questions, isLoading } = useAdminQuizQuestions(courseId)
  const { mutate: createQuestion, isPending: creating } = useCreateQuizQuestion()
  const { mutate: deleteQuestion } = useDeleteQuizQuestion()

  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState(emptyForm)
  const [formError, setFormError] = useState('')

  function handleChange(key: keyof typeof emptyForm, value: string) {
    setForm((prev) => ({ ...prev, [key]: value }))
  }

  function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    setFormError('')

    if (!courseId) {
      setFormError('Selectați mai întâi un curs.')
      return
    }
    if (!form.text || !form.optionA || !form.optionB || !form.optionC || !form.optionD) {
      setFormError('Completați întrebarea și toate cele 4 variante.')
      return
    }

    createQuestion(
      {
        courseId,
        text: form.text,
        optionA: form.optionA,
        optionB: form.optionB,
        optionC: form.optionC,
        optionD: form.optionD,
        correctOption: parseInt(form.correctOption),
        explanation: form.explanation || null,
      },
      {
        onSuccess: () => {
          setForm(emptyForm)
          setShowForm(false)
        },
        onError: () => setFormError('Nu s-a putut salva întrebarea.'),
      }
    )
  }

  const optionLetters = ['A', 'B', 'C', 'D']

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-brand">Teste grilă</h1>
        <button
          onClick={() => setShowForm((v) => !v)}
          disabled={!courseId}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark disabled:opacity-50"
        >
          {showForm ? 'Anulează' : '+ Adaugă întrebare'}
        </button>
      </div>

      <div className="mb-6 max-w-sm">
        <label className="block text-sm font-medium text-gray-700 mb-1">Curs</label>
        <select
          value={courseId ? String(courseId) : ''}
          onChange={(e) => {
            setCourseId(e.target.value ? parseInt(e.target.value) : undefined)
            setShowForm(false)
          }}
          className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Selectați cursul</option>
          {courses.map((c) => (
            <option key={c.id} value={String(c.id)}>{c.name}</option>
          ))}
        </select>
      </div>

      {showForm && courseId && (
        <form onSubmit={handleCreate} className="bg-white rounded-lg shadow p-6 mb-6">
          <h2 className="text-lg font-semibold text-brand mb-4">Întrebare nouă</h2>

          <div className="mb-4">
            <label className="block text-sm font-medium text-gray-700 mb-1">Întrebare *</label>
            <textarea
              value={form.text}
              onChange={(e) => handleChange('text', e.target.value)}
              rows={2}
              className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
            />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {(['optionA', 'optionB', 'optionC', 'optionD'] as const).map((key, idx) => (
              <div key={key}>
                <label className="block text-sm font-medium text-gray-700 mb-1">
                  Varianta {optionLetters[idx]} *
                </label>
                <input
                  type="text"
                  value={form[key]}
                  onChange={(e) => handleChange(key, e.target.value)}
                  className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
                />
              </div>
            ))}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Răspuns corect *</label>
              <select
                value={form.correctOption}
                onChange={(e) => handleChange('correctOption', e.target.value)}
                className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
              >
                {optionLetters.map((letter, idx) => (
                  <option key={letter} value={String(idx + 1)}>Varianta {letter}</option>
                ))}
              </select>
            </div>
          </div>

          <div className="mt-4">
            <label className="block text-sm font-medium text-gray-700 mb-1">Explicație (opțional)</label>
            <textarea
              value={form.explanation}
              onChange={(e) => handleChange('explanation', e.target.value)}
              rows={2}
              className="w-full border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
            />
          </div>

          {formError && <div className="mt-3 text-sm text-red-600">{formError}</div>}

          <div className="mt-4 flex gap-2">
            <button
              type="submit"
              disabled={creating}
              className="bg-brand text-white px-6 py-2 rounded font-medium hover:bg-brand-dark disabled:opacity-50"
            >
              {creating ? 'Se salvează...' : 'Salvează întrebarea'}
            </button>
          </div>
        </form>
      )}

      {!courseId && (
        <EmptyState title="Selectați un curs" description="Alegeți un curs pentru a vedea și gestiona întrebările." />
      )}

      {courseId && isLoading && <Spinner />}

      {courseId && !isLoading && questions && (
        questions.length === 0 ? (
          <EmptyState title="Nu există întrebări" description="Adăugați prima întrebare pentru acest curs." />
        ) : (
          <div className="space-y-4">
            {questions.map((q, idx) => {
              const options = [q.optionA, q.optionB, q.optionC, q.optionD]
              return (
                <div key={q.id} className="bg-white rounded-lg shadow p-5">
                  <div className="flex justify-between items-start gap-4">
                    <div className="font-medium text-gray-900">
                      <span className="text-brand mr-2">{idx + 1}.</span>
                      {q.text}
                    </div>
                    <button
                      onClick={() => {
                        if (window.confirm('Ștergeți această întrebare?')) deleteQuestion(q.id)
                      }}
                      className="text-red-600 text-sm hover:underline shrink-0"
                    >
                      Șterge
                    </button>
                  </div>
                  <ul className="mt-3 space-y-1">
                    {options.map((opt, optIdx) => {
                      const isCorrect = q.correctOption === optIdx + 1
                      return (
                        <li
                          key={optIdx}
                          className={`text-sm flex items-start gap-2 ${
                            isCorrect ? 'text-green-700 font-medium' : 'text-gray-600'
                          }`}
                        >
                          <span className="text-gray-400">{optionLetters[optIdx]}.</span>
                          <span>{opt}</span>
                          {isCorrect && <span className="text-green-600">✓</span>}
                        </li>
                      )
                    })}
                  </ul>
                  {q.explanation && (
                    <p className="mt-3 text-xs text-gray-500 italic">Explicație: {q.explanation}</p>
                  )}
                </div>
              )
            })}
          </div>
        )
      )}
    </div>
  )
}
