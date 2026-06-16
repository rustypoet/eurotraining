import { useState } from 'react'
import {
  useFinancialReport,
  useEnrollmentReport,
  downloadDiplomaExport,
  downloadFinancialExport,
} from '../../api/reports'
import { StatCard } from '../../components/StatCard'
import { Spinner } from '../../components/Spinner'
import { EmptyState } from '../../components/EmptyState'
import { formatLei } from '../../lib/labels'

export function Reports() {
  const { data: financial, isLoading: financialLoading } = useFinancialReport()
  const { data: enrollments, isLoading: enrollmentsLoading } = useEnrollmentReport()

  const [downloadingDiplomas, setDownloadingDiplomas] = useState(false)
  const [downloadingFinancial, setDownloadingFinancial] = useState(false)

  async function handleDiplomaExport() {
    setDownloadingDiplomas(true)
    try {
      await downloadDiplomaExport()
    } finally {
      setDownloadingDiplomas(false)
    }
  }

  async function handleFinancialExport() {
    setDownloadingFinancial(true)
    try {
      await downloadFinancialExport()
    } finally {
      setDownloadingFinancial(false)
    }
  }

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-6">Rapoarte</h1>

      {/* Export buttons */}
      <div className="flex flex-wrap gap-3 mb-8">
        <button
          onClick={handleDiplomaExport}
          disabled={downloadingDiplomas}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark disabled:opacity-50"
        >
          {downloadingDiplomas ? 'Se generează...' : 'Export registru diplome ANC (CSV)'}
        </button>
        <button
          onClick={handleFinancialExport}
          disabled={downloadingFinancial}
          className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark disabled:opacity-50"
        >
          {downloadingFinancial ? 'Se generează...' : 'Export situație financiară (CSV)'}
        </button>
      </div>

      {/* Financial stats */}
      {financialLoading && <Spinner />}
      {!financialLoading && financial && (
        <>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
            <StatCard title="Total încasat" value={formatLei(financial.totalCollected)} />
            <StatCard title="De încasat" value={formatLei(financial.totalOutstanding)} />
            <StatCard title="Rate plătite" value={financial.paidInstallments} />
            <StatCard title="Rate restante" value={financial.overdueInstallments} />
          </div>

          {/* Revenue by branch */}
          <div className="bg-white rounded-lg shadow overflow-hidden mb-8">
            <h2 className="text-lg font-semibold text-brand px-4 py-3 border-b border-gray-100">
              Venituri pe sucursală
            </h2>
            {financial.revenueByBranch.length === 0 ? (
              <EmptyState title="Nu există date" description="Nu s-au înregistrat venituri." />
            ) : (
              <table className="w-full text-sm">
                <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                  <tr>
                    <th className="text-left px-4 py-3">Sucursală</th>
                    <th className="text-right px-4 py-3">Încasat</th>
                    <th className="text-right px-4 py-3">De încasat</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-100">
                  {financial.revenueByBranch.map((row) => (
                    <tr key={row.branchName} className="hover:bg-gray-50">
                      <td className="px-4 py-3 font-medium text-gray-900">{row.branchName}</td>
                      <td className="px-4 py-3 text-right font-semibold text-brand">{formatLei(row.collected)}</td>
                      <td className="px-4 py-3 text-right text-gray-500">{formatLei(row.outstanding)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>

          {/* Revenue by month */}
          <div className="bg-white rounded-lg shadow overflow-hidden mb-8">
            <h2 className="text-lg font-semibold text-brand px-4 py-3 border-b border-gray-100">
              Venituri pe lună (ultimele 12 luni)
            </h2>
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Luna</th>
                  <th className="text-right px-4 py-3">Încasat</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {financial.revenueByMonth.map((row) => (
                  <tr key={row.month} className="hover:bg-gray-50">
                    <td className="px-4 py-3 text-gray-700">{row.month}</td>
                    <td className="px-4 py-3 text-right font-semibold text-brand">{formatLei(row.collected)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}

      {/* Enrollment stats */}
      {enrollmentsLoading && <Spinner />}
      {!enrollmentsLoading && enrollments && (
        <>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
            <StatCard title="Studenți totali" value={enrollments.totalStudents} />
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-8 mb-8">
            {/* By status */}
            <div className="bg-white rounded-lg shadow overflow-hidden">
              <h2 className="text-lg font-semibold text-brand px-4 py-3 border-b border-gray-100">
                Înscrieri pe status
              </h2>
              {enrollments.byStatus.length === 0 ? (
                <EmptyState title="Nu există date" />
              ) : (
                <table className="w-full text-sm">
                  <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                    <tr>
                      <th className="text-left px-4 py-3">Status</th>
                      <th className="text-right px-4 py-3">Număr</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-100">
                    {enrollments.byStatus.map((row) => (
                      <tr key={row.status} className="hover:bg-gray-50">
                        <td className="px-4 py-3 text-gray-700">{row.statusLabel}</td>
                        <td className="px-4 py-3 text-right font-semibold text-brand">{row.count}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>

            {/* By domain */}
            <div className="bg-white rounded-lg shadow overflow-hidden">
              <h2 className="text-lg font-semibold text-brand px-4 py-3 border-b border-gray-100">
                Înscrieri pe domeniu
              </h2>
              {enrollments.byDomain.length === 0 ? (
                <EmptyState title="Nu există date" />
              ) : (
                <table className="w-full text-sm">
                  <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                    <tr>
                      <th className="text-left px-4 py-3">Domeniu</th>
                      <th className="text-right px-4 py-3">Număr</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-100">
                    {enrollments.byDomain.map((row) => (
                      <tr key={row.domain} className="hover:bg-gray-50">
                        <td className="px-4 py-3 text-gray-700">{row.domainLabel}</td>
                        <td className="px-4 py-3 text-right font-semibold text-brand">{row.count}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>
          </div>
        </>
      )}
    </div>
  )
}
