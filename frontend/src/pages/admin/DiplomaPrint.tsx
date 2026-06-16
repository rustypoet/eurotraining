import { useEffect, useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import QRCode from 'qrcode'
import { useDiploma } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { formatDate } from '../../lib/labels'

export function DiplomaPrint() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const { data: diploma, isLoading } = useDiploma(id ? parseInt(id) : null)
  const [qrDataUrl, setQrDataUrl] = useState<string>('')

  useEffect(() => {
    if (!diploma) return
    const verifyUrl = `${window.location.origin}/verificare/${diploma.verificationCode}`
    QRCode.toDataURL(verifyUrl, { margin: 1, width: 220 })
      .then(setQrDataUrl)
      .catch(() => setQrDataUrl(''))
  }, [diploma])

  if (isLoading) return <Spinner />
  if (!diploma) {
    return (
      <div className="p-8 text-center text-gray-500">
        Diploma nu a fost găsită.
        <div className="mt-4">
          <button onClick={() => navigate('/admin/diplome')} className="text-brand hover:underline">← Înapoi la registru</button>
        </div>
      </div>
    )
  }

  return (
    <div className="min-h-screen bg-gray-200 py-8 print:bg-white print:py-0">
      {/* Toolbar (hidden when printing) */}
      <div className="max-w-4xl mx-auto mb-4 flex justify-between items-center px-4 print:hidden">
        <button onClick={() => navigate('/admin/diplome')} className="text-brand text-sm font-medium hover:underline">
          ← Înapoi la registru
        </button>
        <button
          onClick={() => window.print()}
          className="bg-brand text-white px-5 py-2 rounded font-medium hover:bg-brand-dark"
        >
          🖨 Tipărește / Salvează PDF
        </button>
      </div>

      {/* Certificate */}
      <div className="max-w-4xl mx-auto bg-white shadow-lg print:shadow-none">
        <div className="border-[6px] border-brand m-3 print:m-0">
          <div className="border border-amber-400 m-2 px-10 py-12 text-center">
            <div className="text-brand font-bold tracking-wide text-sm uppercase">Școala EuroTraining</div>
            <div className="text-gray-400 text-xs mt-1">
              Furnizor autorizat ANC · Diplomă recunoscută de Ministerul Muncii și Ministerul Educației
            </div>

            <div className="my-8">
              <div className="text-3xl font-bold text-brand tracking-wide">DIPLOMĂ DE ABSOLVIRE</div>
              <div className="text-gray-500 text-sm mt-2">
                Seria <span className="font-semibold">{diploma.seriesNumber}</span> ·
                Nr. <span className="font-mono font-semibold">{diploma.number}</span>
              </div>
            </div>

            <div className="text-gray-600 text-sm">Se adeverește prin prezenta că</div>
            <div className="text-2xl font-bold text-gray-900 my-3 border-b border-gray-200 inline-block px-8 pb-1">
              {diploma.studentName}
            </div>
            <div className="text-gray-600 text-sm mt-2">
              a absolvit programul de formare profesională
            </div>
            <div className="text-xl font-semibold text-brand mt-2">{diploma.courseName}</div>
            <div className="text-gray-500 text-sm mt-1">
              {diploma.programTypeLabel}
              {diploma.corCode && <> · Cod COR <span className="font-mono">{diploma.corCode}</span></>}
            </div>

            <div className="flex items-end justify-between mt-12">
              <div className="text-left text-sm text-gray-600">
                <div className="border-t border-gray-400 pt-1 w-48">Director</div>
                <div className="text-xs text-gray-400 mt-6">
                  Eliberată la {formatDate(diploma.issuedAt)} · {diploma.branchName}
                </div>
              </div>

              <div className="text-center">
                {qrDataUrl && <img src={qrDataUrl} alt="QR verificare" className="w-28 h-28 mx-auto" />}
                <div className="text-[10px] text-gray-400 mt-1 max-w-[140px]">
                  Verificați autenticitatea pe scoalaeurotraining.ro/verificare<br />
                  Cod: <span className="font-mono">{diploma.verificationCode}</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
