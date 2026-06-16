import { useState, useEffect } from 'react'
import { useSearchParams } from 'react-router-dom'
import { useCourses, useDomains, useBranches } from '../api/hooks'
import { CourseCard } from '../components/CourseCard'
import { FilterBar } from '../components/FilterBar'
import { Spinner } from '../components/Spinner'
import { EmptyState } from '../components/EmptyState'

export function Catalog() {
  const [searchParams] = useSearchParams()

  const [filters, setFilters] = useState({
    domain: searchParams.get('domain') ?? '',
    branch: searchParams.get('branch') ?? '',
    programType: searchParams.get('programType') ?? '',
    q: searchParams.get('q') ?? '',
  })

  const { data: domains = [] } = useDomains()
  const { data: branches = [] } = useBranches()
  const { data: courses, isLoading, isError } = useCourses(
    Object.fromEntries(Object.entries(filters).filter(([, v]) => v !== '')) as {
      domain?: string
      branch?: string
      programType?: string
      q?: string
    }
  )

  useEffect(() => {
    setFilters({
      domain: searchParams.get('domain') ?? '',
      branch: searchParams.get('branch') ?? '',
      programType: searchParams.get('programType') ?? '',
      q: searchParams.get('q') ?? '',
    })
  }, [searchParams])

  function handleFilterChange(key: string, value: string) {
    setFilters((prev) => ({ ...prev, [key]: value }))
  }

  return (
    <div className="max-w-7xl mx-auto px-4 py-8">
      <h1 className="text-3xl font-bold text-brand mb-6">Catalog cursuri</h1>

      <FilterBar
        domains={domains}
        branches={branches}
        filters={filters}
        onChange={handleFilterChange}
      />

      {isLoading && <Spinner />}

      {isError && (
        <div className="text-center py-12 text-red-600">
          Eroare la încărcarea cursurilor. Încercați din nou.
        </div>
      )}

      {!isLoading && !isError && courses && (
        <>
          <p className="text-sm text-gray-500 mb-4">
            {courses.length} {courses.length === 1 ? 'curs găsit' : 'cursuri găsite'}
          </p>
          {courses.length === 0 ? (
            <EmptyState
              title="Nu s-au găsit cursuri"
              description="Modificați filtrele pentru a vedea mai multe cursuri."
            />
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              {courses.map((course) => (
                <CourseCard key={course.id} course={course} />
              ))}
            </div>
          )}
        </>
      )}
    </div>
  )
}
