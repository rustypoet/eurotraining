import { useParams, Link, useNavigate } from 'react-router-dom'
import { useCourse } from '../api/hooks'
import { Spinner } from '../components/Spinner'
import { Badge } from '../components/Badge'
import { SeatBadge } from '../components/SeatBadge'
import { formatLei, formatDate } from '../lib/labels'

export function CourseDetail() {
  const { slug } = useParams<{ slug: string }>()
  const navigate = useNavigate()
  const { data: course, isLoading, isError } = useCourse(slug ?? '')

  if (isLoading) return <div className="max-w-4xl mx-auto px-4 py-8"><Spinner /></div>

  if (isError || !course) {
    return (
      <div className="max-w-4xl mx-auto px-4 py-12 text-center">
        <p className="text-red-600 text-lg">Cursul nu a fost găsit.</p>
        <Link to="/cursuri" className="text-brand underline mt-4 inline-block">
          Înapoi la catalog
        </Link>
      </div>
    )
  }

  const installmentAmount = course.installmentCount > 0
    ? Math.round((course.price - course.downPayment) / course.installmentCount)
    : 0

  return (
    <div className="max-w-5xl mx-auto px-4 py-8">
      <Link to="/cursuri" className="text-brand text-sm hover:underline mb-4 inline-block">
        ← Înapoi la catalog
      </Link>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
        {/* Main content */}
        <div className="lg:col-span-2">
          <div className="flex flex-wrap gap-2 mb-3">
            <Badge variant="info">{course.domainLabel}</Badge>
            <Badge variant="default">{course.programTypeLabel}</Badge>
            {course.corCode && <Badge variant="default">Cod COR: {course.corCode}</Badge>}
          </div>

          <h1 className="text-3xl font-bold text-brand mb-4">{course.name}</h1>
          <p className="text-gray-600 mb-6">{course.shortDescription}</p>

          <div className="grid grid-cols-2 gap-4 mb-6">
            <div className="bg-gray-50 rounded-lg p-4">
              <div className="text-sm text-gray-500">Durată</div>
              <div className="font-semibold text-gray-900">{course.durationLabel}</div>
            </div>
            <div className="bg-gray-50 rounded-lg p-4">
              <div className="text-sm text-gray-500">Studii minime</div>
              <div className="font-semibold text-gray-900">{course.studyRequirementLabel}</div>
            </div>
            <div className="bg-gray-50 rounded-lg p-4">
              <div className="text-sm text-gray-500">Ore teorie</div>
              <div className="font-semibold text-gray-900">{course.theoryHours}h</div>
            </div>
            <div className="bg-gray-50 rounded-lg p-4">
              <div className="text-sm text-gray-500">Ore practică</div>
              <div className="font-semibold text-gray-900">{course.practiceHours}h</div>
            </div>
          </div>

          <div className="mb-6">
            <h2 className="text-xl font-semibold text-brand mb-3">Descriere</h2>
            <p className="text-gray-700 whitespace-pre-line">{course.description}</p>
          </div>

          {course.competencies && course.competencies.length > 0 && (
            <div className="mb-6">
              <h2 className="text-xl font-semibold text-brand mb-3">Competențe dobândite</h2>
              <ul className="space-y-2">
                {course.competencies.map((c, i) => (
                  <li key={i} className="flex items-start gap-2">
                    <span className="text-brand mt-1">✓</span>
                    <span className="text-gray-700">{c}</span>
                  </li>
                ))}
              </ul>
            </div>
          )}

          {/* Series list */}
          <div>
            <h2 className="text-xl font-semibold text-brand mb-4">Serii disponibile</h2>
            {course.series && course.series.length > 0 ? (
              <div className="space-y-3">
                {course.series.map((series) => (
                  <div key={series.id} className="border border-gray-200 rounded-lg p-4 flex flex-wrap items-center gap-3 justify-between">
                    <div>
                      <div className="font-medium text-gray-900">{series.branchName}</div>
                      <div className="text-sm text-gray-500">
                        {formatDate(series.startDate)} – {formatDate(series.endDate)}
                      </div>
                      {series.trainerName && (
                        <div className="text-sm text-gray-500">Trainer: {series.trainerName}</div>
                      )}
                    </div>
                    <div className="flex items-center gap-3">
                      <SeatBadge seatsAvailable={series.seatsAvailable} />
                      {series.seatsAvailable > 0 ? (
                        <button
                          onClick={() => navigate(`/inscriere/${series.id}`)}
                          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark transition-colors"
                        >
                          Înscrie-te
                        </button>
                      ) : (
                        <button disabled className="bg-gray-200 text-gray-400 px-4 py-2 rounded text-sm cursor-not-allowed">
                          Complet
                        </button>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            ) : (
              <p className="text-gray-500">Nu există serii disponibile momentan.</p>
            )}
          </div>
        </div>

        {/* Sidebar: price + installments */}
        <div className="lg:col-span-1">
          <div className="sticky top-4">
            {/* Price box */}
            <div className="bg-brand text-white rounded-lg p-6 mb-4">
              <div className="text-3xl font-bold mb-1">{formatLei(course.price)}</div>
              <div className="text-blue-200 text-sm">Preț total curs</div>
            </div>

            {/* Installment plan */}
            {course.installmentCount > 0 && (
              <div className="bg-white border border-brand/20 rounded-lg p-5 shadow-sm">
                <h3 className="font-semibold text-brand mb-3">Plan de rate</h3>
                <div className="space-y-3">
                  <div className="flex justify-between items-center text-sm">
                    <span className="text-gray-600">Avans (la înscriere):</span>
                    <span className="font-bold text-brand">{formatLei(course.downPayment)}</span>
                  </div>
                  <div className="flex justify-between items-center text-sm">
                    <span className="text-gray-600">Număr rate:</span>
                    <span className="font-semibold">{course.installmentCount}</span>
                  </div>
                  <div className="flex justify-between items-center text-sm">
                    <span className="text-gray-600">Valoare rată:</span>
                    <span className="font-bold text-green-700">{formatLei(installmentAmount)} / lună</span>
                  </div>
                  <div className="border-t pt-3 flex justify-between items-center">
                    <span className="text-sm text-gray-500">Total:</span>
                    <span className="font-bold">{formatLei(course.price)}</span>
                  </div>
                </div>
              </div>
            )}

            <div className="mt-4 bg-amber-50 border border-amber-200 rounded-lg p-4 text-sm">
              <p className="font-semibold text-amber-800 mb-1">🎟 Voucher educațional 2026</p>
              <p className="text-amber-700">Beneficiați de 50% reducere cu voucher-ul educațional. Contactați-ne pentru detalii.</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
