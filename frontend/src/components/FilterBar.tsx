import type { DomainDto, BranchDto } from '../api/types'
import { ProgramTypeLabels } from '../lib/labels'

interface FilterBarProps {
  domains: DomainDto[]
  branches: BranchDto[]
  filters: {
    domain: string
    branch: string
    programType: string
    q: string
  }
  onChange: (key: string, value: string) => void
}

export function FilterBar({ domains, branches, filters, onChange }: FilterBarProps) {
  return (
    <div className="bg-white rounded-lg shadow p-4 mb-6 flex flex-wrap gap-3">
      <input
        type="text"
        placeholder="Caută curs..."
        value={filters.q}
        onChange={(e) => onChange('q', e.target.value)}
        className="flex-1 min-w-[160px] border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
      />
      <select
        value={filters.domain}
        onChange={(e) => onChange('domain', e.target.value)}
        className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
      >
        <option value="">Toate domeniile</option>
        {domains.map((d) => (
          <option key={d.value} value={d.value}>{d.label} ({d.courseCount})</option>
        ))}
      </select>
      <select
        value={filters.branch}
        onChange={(e) => onChange('branch', e.target.value)}
        className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
      >
        <option value="">Toate sucursalele</option>
        {branches.map((b) => (
          <option key={b.id} value={String(b.id)}>{b.name}</option>
        ))}
      </select>
      <select
        value={filters.programType}
        onChange={(e) => onChange('programType', e.target.value)}
        className="border border-gray-300 rounded px-3 py-2 text-sm focus:outline-none focus:border-brand"
      >
        <option value="">Toate tipurile</option>
        {Object.entries(ProgramTypeLabels).map(([key, label]) => (
          <option key={key} value={key}>{label}</option>
        ))}
      </select>
    </div>
  )
}
