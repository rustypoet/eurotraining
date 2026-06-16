import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useLogin } from '../../api/hooks'
import { useAuth } from '../../auth/AuthContext'
import { Field } from '../../components/Field'

export function Login() {
  const navigate = useNavigate()
  const { login } = useAuth()
  const { mutate: loginMutation, isPending, error } = useLogin()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    loginMutation(
      { email, password },
      {
        onSuccess: (data) => {
          login(data.token, data.user)
          navigate('/admin')
        },
      }
    )
  }

  return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center">
      <div className="bg-white rounded-lg shadow-xl p-8 w-full max-w-sm">
        <div className="text-center mb-6">
          <h1 className="text-2xl font-bold text-brand">EuroTraining</h1>
          <p className="text-gray-500 text-sm mt-1">Panou de administrare</p>
        </div>

        <form onSubmit={handleSubmit}>
          <Field
            label="Email"
            type="email"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            placeholder="admin@eurotraining.ro"
          />
          <Field
            label="Parolă"
            type="password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            placeholder="••••••••"
          />

          {error && (
            <div className="bg-red-50 border border-red-200 rounded p-3 mb-4 text-sm text-red-700">
              Email sau parolă incorectă.
            </div>
          )}

          <button
            type="submit"
            disabled={isPending}
            className="w-full bg-brand text-white py-2.5 rounded-lg font-semibold hover:bg-brand-dark transition-colors disabled:opacity-50 mt-2"
          >
            {isPending ? 'Se conectează...' : 'Conectare'}
          </button>
        </form>
      </div>
    </div>
  )
}
