import { useState } from 'react'
import { Link } from 'react-router-dom'
import { useDiplomas, useBranches } from '../../api/hooks'
import { Spinner } from '../../components/Spinner'
import { EmptyState } from '../../components/EmptyState'
import { formatDate } from '../../lib/labels'

export function Diplomas() {
  const [search, setSearch] = useState('')
  const [query, setQuery] = useState('')
  const [branch, setBranch] = useState('')

  const { data: branches = [] } = useBranches()
  const { data: diplomas, isLoading } = useDiplomas({
    q: query || undefined,
    branch: branch ? parseInt(branch) : undefined,
  })

  function handleSearch(e: React.FormEvent) {
    e.preventDefault()
    setQuery(search.trim())
  }

  return (
    <div>
      <h1 className="text-2xl font-bold text-brand mb-1">Registru Diplome ANC</h1>
      <p className="text-sm text-gray-500 mb-6">
        Numerotare centralizată per sucursală și an. Fiecare diplomă are un cod public de verificare.
      </p>

      <div className="bg-white rounded-lg shadow p-4 mb-6 flex flex-wrap gap-3 items-end">
        <form onSubmit={handleSearch} className="flex gap-2">
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Caută nume, CNP sau nr. diplomă..."
            className="border border-gray-300 rounded px-3 py-2 text-sm w-64 focus:outline-none focus:border-brand"
          />
          <button type="submit" className="bg-brand text-white px-4 py-2 rounded text-sm font-medium hover:bg-brand-dark">
            Caută
          </button>
        </form>
        <select
          value={branch}
          onChange={(e) => setBranch(e.target.value)}
          className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
        >
          <option value="">Toate sucursalele</option>
          {branches.map((b) => (
            <option key={b.id} value={String(b.id)}>{b.name}</option>
          ))}
        </select>
      </div>

      {isLoading && <Spinner />}

      {!isLoading && diplomas && (
        diplomas.length === 0 ? (
          <EmptyState
            title="Nicio diplomă emisă"
            description="Diplomele apar aici după ce un cursant promovează examenul final."
          />
        ) : (
          <div className="bg-white rounded-lg shadow overflow-hidden">
            <table className="w-full text-sm">
              <thead className="bg-gray-50 text-gray-600 text-xs uppercase">
                <tr>
                  <th className="text-left px-4 py-3">Nr. diplomă</th>
                  <th className="text-left px-4 py-3">Titular</th>
                  <th className="text-left px-4 py-3">Curs</th>
                  <th className="text-left px-4 py-3">Sucursală</th>
                  <th className="text-left px-4 py-3">Emisă</th>
                  <th className="text-left px-4 py-3">Cod verificare</th>
                  <th className="text-left px-4 py-3"></th>
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-100">
                {diplomas.map((d) => (
                  <tr key={d.id} className="hover:bg-gray-50">
                    <td className="px-4 py-3 font-mono font-medium text-brand">{d.number}</td>
                    <td className="px-4 py-3 font-medium text-gray-900">{d.studentName}</td>
                    <td className="px-4 py-3 text-gray-600">{d.courseName}</td>
                    <td className="px-4 py-3 text-gray-500">{d.branchName}</td>
                    <td className="px-4 py-3 text-gray-500">{formatDate(d.issuedAt)}</td>
                    <td className="px-4 py-3 font-mono text-xs text-gray-400">{d.verificationCode}</td>
                    <td className="px-4 py-3">
                      <Link to={`/admin/diploma/${d.id}`} className="text-brand text-xs font-medium hover:underline">
                        Vezi / Tipărește →
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )
      )}
    </div>
  )
}
