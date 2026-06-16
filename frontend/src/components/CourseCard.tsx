import { Link } from 'react-router-dom'
import type { CourseListItemDto } from '../api/types'
import { formatLei } from '../lib/labels'
import { Badge } from './Badge'
import { SeatBadge } from './SeatBadge'

interface CourseCardProps {
  course: CourseListItemDto
}

export function CourseCard({ course }: CourseCardProps) {
  return (
    <div className="bg-white rounded-lg shadow hover:shadow-md transition-shadow p-5 flex flex-col">
      <div className="flex flex-wrap gap-2 mb-3">
        <Badge variant="info">{course.domainLabel}</Badge>
        <Badge variant="default">{course.programTypeLabel}</Badge>
      </div>
      <h3 className="text-base font-semibold text-gray-900 mb-2 flex-1">{course.name}</h3>
      <p className="text-sm text-gray-500 mb-4 line-clamp-2">{course.shortDescription}</p>
      <div className="space-y-1 text-sm text-gray-600 mb-4">
        <div>Durată: <span className="font-medium">{course.durationLabel}</span></div>
        <div>Studii minime: <span className="font-medium">{course.studyRequirementLabel}</span></div>
        {course.openSeriesCount > 0 && (
          <div className="flex items-center gap-2">
            <SeatBadge seatsAvailable={course.minAvailableSeats} />
            <span className="text-gray-400">({course.openSeriesCount} serii)</span>
          </div>
        )}
      </div>
      <div className="flex items-center justify-between mt-auto pt-3 border-t border-gray-100">
        <div>
          <span className="text-brand font-bold text-lg">{formatLei(course.price)}</span>
          {course.installmentCount > 0 && (
            <div className="text-xs text-gray-400">
              Avans: {formatLei(course.downPayment)} + {course.installmentCount} rate
            </div>
          )}
        </div>
        <Link
          to={`/cursuri/${course.slug}`}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark transition-colors"
        >
          Detalii
        </Link>
      </div>
    </div>
  )
}
