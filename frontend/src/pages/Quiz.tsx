import { useState } from 'react'
import { useParams, Link } from 'react-router-dom'
import { useQuiz, useSubmitQuiz } from '../api/quiz'
import type { QuizResultDto } from '../api/quiz'
import { Spinner } from '../components/Spinner'

export function Quiz() {
  const { slug } = useParams<{ slug: string }>()
  const { data: quiz, isLoading, isError } = useQuiz(slug ?? '')
  const { mutate: submitQuiz, isPending } = useSubmitQuiz(slug ?? '')

  // questionId -> selected option (1..4)
  const [answers, setAnswers] = useState<Record<number, number>>({})
  const [result, setResult] = useState<QuizResultDto | null>(null)
  const [error, setError] = useState('')

  if (isLoading) {
    return <div className="max-w-3xl mx-auto px-4 py-12"><Spinner /></div>
  }

  if (isError || !quiz) {
    return (
      <div className="max-w-3xl mx-auto px-4 py-12 text-center">
        <p className="text-red-600 text-lg">Testul nu a putut fi încărcat.</p>
        <Link to="/cursuri" className="text-brand underline mt-4 inline-block">
          Înapoi la catalog
        </Link>
      </div>
    )
  }

  function selectOption(questionId: number, option: number) {
    if (result) return // lock after grading
    setAnswers((prev) => ({ ...prev, [questionId]: option }))
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    setError('')

    if (!quiz) return
    if (quiz.questions.some((q) => !answers[q.id])) {
      setError('Răspundeți la toate întrebările înainte de verificare.')
      return
    }

    submitQuiz(
      {
        answers: quiz.questions.map((q) => ({ questionId: q.id, selected: answers[q.id] })),
      },
      {
        onSuccess: (data) => {
          setResult(data)
          window.scrollTo({ top: 0, behavior: 'smooth' })
        },
        onError: () => setError('A apărut o eroare la trimiterea răspunsurilor. Încercați din nou.'),
      }
    )
  }

  function handleRetry() {
    setAnswers({})
    setResult(null)
    setError('')
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const resultByQuestion = new Map(result?.results.map((r) => [r.questionId, r]) ?? [])
  const optionLetters = ['A', 'B', 'C', 'D']
  const passed = result ? result.correct >= Math.ceil(result.total / 2) : false

  return (
    <div className="max-w-3xl mx-auto px-4 py-8">
      <Link to={`/cursuri/${slug}`} className="text-brand text-sm hover:underline mb-4 inline-block">
        ← Înapoi la curs
      </Link>

      <h1 className="text-3xl font-bold text-brand mb-2">Test grilă — {quiz.courseName}</h1>
      <p className="text-gray-500 mb-8 text-sm">
        Verifică-ți cunoștințele înainte de examen. Alege un singur răspuns la fiecare întrebare, apoi apasă „Verifică răspunsurile”.
      </p>

      {quiz.questions.length === 0 ? (
        <div className="bg-amber-50 border border-amber-200 rounded-lg p-6 text-center">
          <p className="text-amber-800 font-medium">Nu există încă întrebări pentru acest curs.</p>
          <p className="text-amber-700 text-sm mt-1">Reveniți în curând — banca de întrebări va fi disponibilă în scurt timp.</p>
        </div>
      ) : (
        <>
          {result && (
            <div
              className={`rounded-lg border p-6 mb-8 ${
                passed ? 'bg-green-50 border-green-200' : 'bg-amber-50 border-amber-200'
              }`}
            >
              <div className="flex items-center gap-3">
                <span className={`text-2xl ${passed ? 'text-green-600' : 'text-amber-600'}`}>
                  {passed ? '✓' : '!'}
                </span>
                <div>
                  <div className={`text-xl font-bold ${passed ? 'text-green-800' : 'text-amber-800'}`}>
                    {result.correct}/{result.total} corecte
                  </div>
                  <div className="text-sm text-gray-600">
                    {passed ? 'Felicitări! Ai un rezultat bun.' : 'Mai exersează — răspunsurile corecte sunt marcate mai jos.'}
                  </div>
                </div>
              </div>
            </div>
          )}

          <form onSubmit={handleSubmit} className="space-y-6">
            {quiz.questions.map((q, idx) => {
              const qResult = resultByQuestion.get(q.id)
              return (
                <div key={q.id} className="bg-white border border-gray-200 rounded-lg p-5 shadow-sm">
                  <div className="font-medium text-gray-900 mb-4">
                    <span className="text-brand mr-2">{idx + 1}.</span>
                    {q.text}
                  </div>
                  <div className="space-y-2">
                    {q.options.map((opt, optIdx) => {
                      const optionNumber = optIdx + 1
                      const selected = answers[q.id] === optionNumber
                      const isCorrectAnswer = qResult?.correctOption === optionNumber
                      const isWrongSelected = qResult && selected && !qResult.isCorrect

                      let optionClass = 'border-gray-300 hover:border-brand'
                      if (qResult) {
                        if (isCorrectAnswer) optionClass = 'border-green-400 bg-green-50'
                        else if (isWrongSelected) optionClass = 'border-red-400 bg-red-50'
                        else optionClass = 'border-gray-200 opacity-70'
                      } else if (selected) {
                        optionClass = 'border-brand bg-brand/5'
                      }

                      return (
                        <label
                          key={optIdx}
                          className={`flex items-start gap-3 border rounded-lg px-4 py-2.5 transition-colors ${
                            result ? 'cursor-default' : 'cursor-pointer'
                          } ${optionClass}`}
                        >
                          <input
                            type="radio"
                            name={`q-${q.id}`}
                            value={optionNumber}
                            checked={selected}
                            disabled={!!result}
                            onChange={() => selectOption(q.id, optionNumber)}
                            className="mt-1 accent-brand"
                          />
                          <span className="text-sm text-gray-700">
                            <span className="font-medium text-gray-500 mr-1">{optionLetters[optIdx]}.</span>
                            {opt}
                          </span>
                        </label>
                      )
                    })}
                  </div>

                  {qResult && (
                    <div
                      className={`mt-3 text-sm rounded-lg px-4 py-2 ${
                        qResult.isCorrect ? 'bg-green-50 text-green-800' : 'bg-red-50 text-red-800'
                      }`}
                    >
                      <span className="font-semibold">
                        {qResult.isCorrect ? '✓ Răspuns corect. ' : '✗ Răspuns greșit. '}
                      </span>
                      {qResult.explanation && <span>{qResult.explanation}</span>}
                    </div>
                  )}
                </div>
              )
            })}

            {error && <div className="text-sm text-red-600">{error}</div>}

            <div className="flex gap-3">
              {!result ? (
                <button
                  type="submit"
                  disabled={isPending}
                  className="bg-brand text-white px-6 py-2.5 rounded-lg font-medium hover:bg-brand-dark transition-colors disabled:opacity-50"
                >
                  {isPending ? 'Se verifică...' : 'Verifică răspunsurile'}
                </button>
              ) : (
                <button
                  type="button"
                  onClick={handleRetry}
                  className="bg-brand text-white px-6 py-2.5 rounded-lg font-medium hover:bg-brand-dark transition-colors"
                >
                  Reia testul
                </button>
              )}
            </div>
          </form>
        </>
      )}
    </div>
  )
}
