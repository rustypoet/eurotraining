import { Link } from 'react-router-dom'
import { useDomains, useBranches, useCourses } from '../api/hooks'
import { CourseCard } from '../components/CourseCard'
import { Spinner } from '../components/Spinner'

export function Home() {
  const { data: domains } = useDomains()
  const { data: branches } = useBranches()
  const { data: courses, isLoading: coursesLoading } = useCourses()

  const featured = courses?.slice(0, 6)

  return (
    <div>
      {/* Voucher Banner */}
      <div className="bg-amber-500 text-white text-center py-3 px-4">
        <span className="font-semibold">
          🎟 Beneficiați de <strong>50% reducere</strong> cu voucherul educațional 2026!{' '}
          <Link to="/contact" className="underline hover:text-amber-100">
            Aflați mai mult
          </Link>
        </span>
      </div>

      {/* Hero */}
      <section className="bg-brand text-white py-20 px-4">
        <div className="max-w-4xl mx-auto text-center">
          <h1 className="text-4xl md:text-5xl font-bold mb-6">
            Formare profesională autorizată ANC
          </h1>
          <p className="text-xl text-blue-200 mb-8">
            28 de cursuri de calificare și perfecționare în 4 centre moderne din vestul României.
            Investiți în cariera dumneavoastră cu EuroTraining!
          </p>
          <div className="flex flex-wrap justify-center gap-4">
            <Link
              to="/cursuri"
              className="bg-amber-500 hover:bg-amber-600 text-white px-8 py-3 rounded-lg font-semibold transition-colors"
            >
              Vezi toate cursurile
            </Link>
            <Link
              to="/contact"
              className="bg-white/10 hover:bg-white/20 text-white border border-white/30 px-8 py-3 rounded-lg font-semibold transition-colors"
            >
              Contactează-ne
            </Link>
          </div>
        </div>
      </section>

      {/* Domains grid */}
      {domains && domains.length > 0 && (
        <section className="py-12 px-4 max-w-7xl mx-auto">
          <h2 className="text-2xl font-bold text-brand mb-8 text-center">Domenii de formare</h2>
          <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
            {domains.map((domain) => (
              <Link
                key={domain.value}
                to={`/cursuri?domain=${domain.value}`}
                className="bg-white rounded-lg shadow p-4 text-center hover:shadow-md transition-shadow group"
              >
                <div className="text-brand font-semibold text-sm group-hover:text-brand-light transition-colors">
                  {domain.label}
                </div>
                <div className="text-gray-400 text-xs mt-1">{domain.courseCount} cursuri</div>
              </Link>
            ))}
          </div>
        </section>
      )}

      {/* Featured courses */}
      <section className="py-12 px-4 max-w-7xl mx-auto">
        <div className="flex justify-between items-center mb-8">
          <h2 className="text-2xl font-bold text-brand">Cursuri recomandate</h2>
          <Link to="/cursuri" className="text-brand hover:text-brand-light text-sm font-medium">
            Vezi toate →
          </Link>
        </div>
        {coursesLoading ? (
          <Spinner />
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {featured?.map((course) => (
              <CourseCard key={course.id} course={course} />
            ))}
          </div>
        )}
      </section>

      {/* Branches */}
      {branches && branches.length > 0 && (
        <section className="bg-white py-12 px-4">
          <div className="max-w-7xl mx-auto">
            <h2 className="text-2xl font-bold text-brand mb-8 text-center">
              Centrele noastre de formare
            </h2>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
              {branches.map((branch) => (
                <div key={branch.id} className="bg-gray-50 rounded-lg p-5 border border-gray-100">
                  <h3 className="font-bold text-brand text-lg mb-1">
                    {branch.city}
                    {branch.isHeadquarters && (
                      <span className="ml-2 text-xs bg-amber-500 text-white px-2 py-0.5 rounded">HQ</span>
                    )}
                  </h3>
                  <p className="text-sm text-gray-600 mb-2">{branch.address}</p>
                  <p className="text-sm text-gray-600">{branch.phone}</p>
                  <p className="text-sm text-blue-600">{branch.email}</p>
                </div>
              ))}
            </div>
          </div>
        </section>
      )}

      {/* CTA */}
      <section className="bg-brand py-16 px-4">
        <div className="max-w-2xl mx-auto text-center text-white">
          <h2 className="text-3xl font-bold mb-4">Începeți acum</h2>
          <p className="text-blue-200 mb-8">
            Înscrieți-vă online în câteva minute și obțineți diplome recunoscute la nivel național.
          </p>
          <Link
            to="/cursuri"
            className="bg-amber-500 hover:bg-amber-600 text-white px-10 py-4 rounded-lg font-bold text-lg transition-colors"
          >
            Caută cursul potrivit
          </Link>
        </div>
      </section>
    </div>
  )
}
