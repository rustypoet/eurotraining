import { useDashboard } from '../../api/hooks'
import { StatCard } from '../../components/StatCard'
import { Spinner } from '../../components/Spinner'
import { formatLei } from '../../lib/labels'
import { LeadStatusLabels } from '../../lib/labels'

export function Dashboard() {
  const { data: stats, isLoading, isError } = useDashboard()

  if (isLoading) return <Spinner />
  if (isError || !stats) {
    return <div className="text-red-600">Eroare la încărcarea datelor.</div>
  }

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Dashboard</h1>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
        <StatCard title="Cursuri active" value={stats.totalCourses} />
        <StatCard title="Serii active" value={stats.activeSeries} />
        <StatCard title="Înscrieri în așteptare" value={stats.pendingEnrollments} />
        <StatCard title="Aprobate luna aceasta" value={stats.approvedThisMonth} />
        <StatCard title="Studenți totali" value={stats.totalStudents} />
        <StatCard title="Lead-uri totale" value={stats.totalLeads} />
        <StatCard title="Rate restante" value={stats.overdueInstallments} />
        <StatCard title="Venituri luna aceasta" value={formatLei(stats.revenueThisMonth)} />
      </div>

      {/* Leads by status */}
      <div className="bg-white rounded-lg shadow p-6">
        <h2 className="text-lg font-semibold text-brand mb-4">Lead-uri pe statusuri</h2>
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
          <div className="text-center p-4 bg-blue-50 rounded-lg">
            <div className="text-2xl font-bold text-blue-700">{stats.leadsByStatus.interesat}</div>
            <div className="text-sm text-blue-600 mt-1">{LeadStatusLabels['Interesat']}</div>
          </div>
          <div className="text-center p-4 bg-yellow-50 rounded-lg">
            <div className="text-2xl font-bold text-yellow-700">{stats.leadsByStatus.contactat}</div>
            <div className="text-sm text-yellow-600 mt-1">{LeadStatusLabels['Contactat']}</div>
          </div>
          <div className="text-center p-4 bg-green-50 rounded-lg">
            <div className="text-2xl font-bold text-green-700">{stats.leadsByStatus.inscris}</div>
            <div className="text-sm text-green-600 mt-1">{LeadStatusLabels['Inscris']}</div>
          </div>
          <div className="text-center p-4 bg-gray-50 rounded-lg">
            <div className="text-2xl font-bold text-gray-700">{stats.leadsByStatus.abandonat}</div>
            <div className="text-sm text-gray-500 mt-1">{LeadStatusLabels['Abandonat']}</div>
          </div>
        </div>
      </div>
    </div>
  )
}
