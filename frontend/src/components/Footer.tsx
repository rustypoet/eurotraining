import type { BranchDto } from '../api/types'

interface FooterProps {
  branches: BranchDto[]
}

export function Footer({ branches }: FooterProps) {
  return (
    <footer className="bg-brand-dark text-white mt-16">
      <div className="max-w-7xl mx-auto px-4 py-12 sm:px-6 lg:px-8">
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-8">
          {branches.map((branch) => (
            <div key={branch.id}>
              <h3 className="font-semibold text-amber-400 mb-3">
                {branch.name}
                {branch.isHeadquarters && (
                  <span className="ml-2 text-xs bg-amber-500 text-white px-2 py-0.5 rounded">HQ</span>
                )}
              </h3>
              <div className="space-y-1 text-sm text-gray-300">
                <p>{branch.address}</p>
                <p>{branch.phone}</p>
                <p>{branch.email}</p>
                <p className="text-gray-400 text-xs">{branch.schedule}</p>
              </div>
            </div>
          ))}
        </div>
        <div className="mt-10 border-t border-brand pt-6 text-center text-sm text-gray-400">
          <p>&copy; {new Date().getFullYear()} EuroTraining Digital. Toate drepturile rezervate.</p>
          <p className="mt-1">Centru de formare profesională autorizat ANC</p>
        </div>
      </div>
    </footer>
  )
}
