import { Link, useLocation, Outlet } from 'react-router-dom'
import { useAuth } from '../../auth/AuthContext'
import { useNavigate } from 'react-router-dom'

const navItems = [
  { to: '/admin', label: 'Dashboard' },
  { to: '/admin/inscrieri', label: 'Înscrieri' },
  { to: '/admin/lead-uri', label: 'Lead-uri' },
  { to: '/admin/serii', label: 'Serii' },
  { to: '/admin/examene', label: 'Examene' },
  { to: '/admin/diplome', label: 'Diplome' },
  { to: '/admin/financiar', label: 'Financiar' },
  { to: '/admin/materiale', label: 'Materiale' },
  { to: '/admin/vouchere', label: 'Vouchere' },
  { to: '/admin/notificari', label: 'Notificări' },
  { to: '/admin/teste', label: 'Teste grilă' },
  { to: '/admin/rapoarte', label: 'Rapoarte' },
]

export function AdminLayout() {
  const location = useLocation()
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  function handleLogout() {
    logout()
    navigate('/admin/login')
  }

  return (
    <div className="min-h-screen flex bg-gray-100">
      {/* Sidebar */}
      <aside className="w-56 bg-brand-dark text-white flex flex-col fixed h-full">
        <div className="p-5 border-b border-brand">
          <div className="font-bold text-lg text-white">EuroTraining</div>
          <div className="text-amber-400 text-xs">Admin Panel</div>
        </div>
        <nav className="flex-1 py-4">
          {navItems.map((item) => {
            const isActive = item.to === '/admin'
              ? location.pathname === '/admin'
              : location.pathname.startsWith(item.to)
            return (
              <Link
                key={item.to}
                to={item.to}
                className={`block px-5 py-3 text-sm font-medium transition-colors ${
                  isActive
                    ? 'bg-brand text-white border-l-4 border-amber-400'
                    : 'text-gray-300 hover:text-white hover:bg-brand/50'
                }`}
              >
                {item.label}
              </Link>
            )
          })}
        </nav>
        <div className="p-4 border-t border-brand">
          {user && (
            <div className="mb-3">
              <div className="text-xs text-gray-400">{user.role}</div>
              <div className="text-sm text-white truncate">{user.fullName}</div>
            </div>
          )}
          <button
            onClick={handleLogout}
            className="w-full text-xs text-gray-300 hover:text-white py-1.5 text-left"
          >
            Deconectare →
          </button>
        </div>
      </aside>

      {/* Main content */}
      <main className="flex-1 ml-56 p-6 overflow-auto">
        <Outlet />
      </main>
    </div>
  )
}
