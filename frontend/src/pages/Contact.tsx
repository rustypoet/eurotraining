import { useState } from 'react'
import { useBranches, useCreateLead } from '../api/hooks'
import { Field } from '../components/Field'
import { Spinner } from '../components/Spinner'

export function Contact() {
  const { data: branches = [] } = useBranches()
  const { mutate: createLead, isPending, isSuccess, error } = useCreateLead()

  const [form, setForm] = useState({
    fullName: '',
    email: '',
    phone: '',
    branchId: '',
    message: '',
  })
  const [validationError, setValidationError] = useState('')

  function handleChange(key: string, value: string) {
    setForm((prev) => ({ ...prev, [key]: value }))
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    setValidationError('')

    if (!form.fullName || !form.email || !form.phone) {
      setValidationError('Completați câmpurile obligatorii: Nume, Email, Telefon.')
      return
    }

    createLead({
      fullName: form.fullName,
      email: form.email,
      phone: form.phone,
      branchId: form.branchId ? parseInt(form.branchId) : undefined,
      message: form.message || undefined,
    })
  }

  return (
    <div className="max-w-7xl mx-auto px-4 py-8">
      <h1 className="text-3xl font-bold text-brand mb-8">Contact</h1>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-12">
        {/* Branches */}
        <div>
          <h2 className="text-xl font-semibold text-brand mb-6">Centrele noastre</h2>
          <div className="space-y-4">
            {branches.map((branch) => (
              <div key={branch.id} className="bg-white rounded-lg shadow p-5">
                <h3 className="font-bold text-brand text-lg mb-1">
                  {branch.name}
                  {branch.isHeadquarters && (
                    <span className="ml-2 text-xs bg-amber-500 text-white px-2 py-0.5 rounded">Sediu central</span>
                  )}
                </h3>
                <div className="space-y-1 text-sm text-gray-600">
                  <p>📍 {branch.address}</p>
                  <p>📞 {branch.phone}</p>
                  <p>✉️ {branch.email}</p>
                  <p className="text-gray-400">🕐 {branch.schedule}</p>
                </div>
              </div>
            ))}
          </div>
        </div>

        {/* Contact form */}
        <div>
          <h2 className="text-xl font-semibold text-brand mb-6">Trimite un mesaj</h2>

          {isSuccess ? (
            <div className="bg-green-50 border border-green-200 rounded-lg p-6 text-center">
              <p className="text-green-700 font-semibold text-lg">✓ Mesaj trimis cu succes!</p>
              <p className="text-green-600 text-sm mt-2">
                Vă vom contacta în cel mai scurt timp posibil.
              </p>
            </div>
          ) : (
            <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow p-6">
              <Field
                label="Nume complet"
                required
                value={form.fullName}
                onChange={(e) => handleChange('fullName', e.target.value)}
                placeholder="Ion Popescu"
              />
              <Field
                label="Email"
                required
                type="email"
                value={form.email}
                onChange={(e) => handleChange('email', e.target.value)}
                placeholder="email@exemplu.ro"
              />
              <Field
                label="Telefon"
                required
                type="tel"
                value={form.phone}
                onChange={(e) => handleChange('phone', e.target.value)}
                placeholder="07xx xxx xxx"
              />
              <Field
                as="select"
                label="Centru de interes"
                value={form.branchId}
                onChange={(e) => handleChange('branchId', e.target.value)}
              >
                <option value="">Orice centru</option>
                {branches.map((b) => (
                  <option key={b.id} value={String(b.id)}>{b.name}</option>
                ))}
              </Field>
              <Field
                as="textarea"
                label="Mesaj"
                value={form.message}
                onChange={(e) => handleChange('message', e.target.value)}
                placeholder="Scrieți mesajul dumneavoastră..."
              />

              {(validationError || error) && (
                <div className="bg-red-50 border border-red-200 rounded p-3 mb-4 text-sm text-red-700">
                  {validationError || 'A apărut o eroare. Încercați din nou.'}
                </div>
              )}

              <button
                type="submit"
                disabled={isPending}
                className="w-full bg-brand text-white py-3 rounded-lg font-semibold hover:bg-brand-dark transition-colors disabled:opacity-50"
              >
                {isPending ? <Spinner /> : 'Trimite mesajul'}
              </button>
            </form>
          )}
        </div>
      </div>
    </div>
  )
}
