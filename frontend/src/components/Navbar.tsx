import { Link, useLocation } from 'react-router-dom'

export function Navbar() {
  const location = useLocation()

  const links = [
    { to: '/', label: 'Acasă' },
    { to: '/cursuri', label: 'Cursuri' },
    { to: '/contact', label: 'Contact' },
    { to: '/verificare', label: 'Verificare Diplomă' },
  ]

  return (
    <nav className="bg-brand shadow-md">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          <Link to="/" className="flex items-center gap-2">
            <span className="text-white font-bold text-xl">EuroTraining</span>
            <span className="text-amber-400 font-bold text-xl">Digital</span>
          </Link>
          <div className="hidden md:flex items-center gap-6">
            {links.map((link) => (
              <Link
                key={link.to}
                to={link.to}
                className={`text-sm font-medium transition-colors ${
                  location.pathname === link.to
                    ? 'text-amber-400'
                    : 'text-white hover:text-amber-400'
                }`}
              >
                {link.label}
              </Link>
            ))}
            <Link
              to="/status"
              className="bg-amber-500 text-white text-xs px-3 py-1.5 rounded-full font-semibold hover:bg-amber-600 transition-colors"
            >
              🎟 Voucher 50% 2026
            </Link>
          </div>
          <Link to="/admin" className="text-white text-sm hover:text-amber-400 transition-colors">
            Admin
          </Link>
        </div>
      </div>
    </nav>
  )
}
