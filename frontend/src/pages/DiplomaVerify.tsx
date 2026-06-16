import { useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { useVerifyDiploma } from '../api/hooks'
import { Spinner } from '../components/Spinner'
import { formatDate } from '../lib/labels'

export function DiplomaVerify() {
  const { code: paramCode } = useParams<{ code?: string }>()
  const navigate = useNavigate()

  const [inputCode, setInputCode] = useState(paramCode ?? '')
  const [activeCode, setActiveCode] = useState(paramCode ?? '')

  const { data: result, isLoading } = useVerifyDiploma(activeCode)

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    const trimmed = inputCode.trim()
    if (trimmed) {
      navigate(`/verificare/${trimmed}`)
      setActiveCode(trimmed)
    }
  }

  return (
    <div className="max-w-xl mx-auto px-4 py-12">
      <h1 className="text-3xl font-bold text-brand mb-2 text-center">Verificare Diplomă</h1>
      <p className="text-gray-500 text-center mb-8 text-sm">
        Introduceți codul de verificare de pe diplomă pentru a verifica autenticitatea.
      </p>

      <form onSubmit={handleSubmit} className="flex gap-2 mb-8">
        <input
          type="text"
          value={inputCode}
          onChange={(e) => setInputCode(e.target.value)}
          placeholder="Cod verificare..."
          className="flex-1 border border-gray-300 rounded-lg px-4 py-2.5 text-sm focus:outline-none focus:border-brand"
        />
        <button
          type="submit"
          className="bg-brand text-white px-6 py-2.5 rounded-lg font-medium hover:bg-brand-dark transition-colors"
        >
          Verifică
        </button>
      </form>

      {isLoading && <Spinner />}

      {!isLoading && result && activeCode && (
        <div>
          {result.valid ? (
            <div className="bg-green-50 border border-green-200 rounded-lg p-6">
              <div className="flex items-center gap-3 mb-4">
                <span className="text-green-600 text-2xl">✓</span>
                <h2 className="text-lg font-semibold text-green-800">Diplomă autentică</h2>
              </div>
              <div className="space-y-2 text-sm">
                <div className="flex gap-2"><span className="text-gray-500 w-36">Titular:</span><span className="font-medium">{result.studentName}</span></div>
                <div className="flex gap-2"><span className="text-gray-500 w-36">Curs:</span><span>{result.courseName}</span></div>
                <div className="flex gap-2"><span className="text-gray-500 w-36">Tip program:</span><span>{result.programTypeLabel}</span></div>
                {result.seriesNumber && (
                  <div className="flex gap-2"><span className="text-gray-500 w-36">Nr. serie:</span><span>{result.seriesNumber}</span></div>
                )}
                <div className="flex gap-2"><span className="text-gray-500 w-36">Nr. diplomă:</span><span className="font-mono">{result.number}</span></div>
                <div className="flex gap-2"><span className="text-gray-500 w-36">Data emiterii:</span><span>{result.issuedAt ? formatDate(result.issuedAt) : '-'}</span></div>
                {result.corCode && (
                  <div className="flex gap-2"><span className="text-gray-500 w-36">Cod COR:</span><span>{result.corCode}</span></div>
                )}
              </div>
            </div>
          ) : (
            <div className="bg-red-50 border border-red-200 rounded-lg p-6 text-center">
              <span className="text-red-500 text-2xl block mb-2">✗</span>
              <p className="text-red-700 font-semibold">Diplomă neidentificată</p>
              <p className="text-red-600 text-sm mt-1">
                Codul introdus nu corespunde niciunei diplome emise de EuroTraining.
              </p>
            </div>
          )}
        </div>
      )}
    </div>
  )
}
