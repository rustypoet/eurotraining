import { useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { useCreateEnrollment, useValidateVoucher } from '../api/hooks'
import { Field } from '../components/Field'
import { Spinner } from '../components/Spinner'
import type { EducationLevel, VoucherValidationDto } from '../api/types'
import { EducationLevelLabels } from '../lib/labels'

export function Enrollment() {
  const { seriesId } = useParams<{ seriesId: string }>()
  const navigate = useNavigate()
  const { mutate: createEnrollment, isPending, error } = useCreateEnrollment()
  const { mutate: validateVoucher, isPending: validatingVoucher } = useValidateVoucher()

  const [form, setForm] = useState({
    fullName: '',
    cnp: '',
    email: '',
    phone: '',
    educationLevel: '' as EducationLevel | '',
    address: '',
    consentGdpr: false,
  })

  const [voucherCode, setVoucherCode] = useState('')
  const [voucherResult, setVoucherResult] = useState<VoucherValidationDto | null>(null)
  const [validationError, setValidationError] = useState('')

  function handleApplyVoucher() {
    const code = voucherCode.trim()
    if (!code) return
    validateVoucher(code, { onSuccess: (res) => setVoucherResult(res) })
  }

  function handleChange(key: string, value: string | boolean) {
    setForm((prev) => ({ ...prev, [key]: value }))
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    setValidationError('')

    if (!form.fullName || !form.cnp || !form.email || !form.phone || !form.educationLevel) {
      setValidationError('Completați toate câmpurile obligatorii.')
      return
    }
    if (form.cnp.length !== 13) {
      setValidationError('CNP-ul trebuie să aibă 13 cifre.')
      return
    }
    if (!form.consentGdpr) {
      setValidationError('Trebuie să acceptați politica GDPR.')
      return
    }
    if (!seriesId) {
      setValidationError('Serie invalidă.')
      return
    }

    createEnrollment(
      {
        courseSeriesId: parseInt(seriesId),
        fullName: form.fullName,
        cnp: form.cnp,
        email: form.email,
        phone: form.phone,
        educationLevel: form.educationLevel as EducationLevel,
        address: form.address || undefined,
        consentGdpr: form.consentGdpr,
        voucherCode: voucherResult?.valid ? voucherResult.code : undefined,
      },
      {
        onSuccess: (data) => {
          navigate(`/status/${data.publicRef}`)
        },
      }
    )
  }

  return (
    <div className="max-w-2xl mx-auto px-4 py-8">
      <h1 className="text-3xl font-bold text-brand mb-6">Formular de înscriere</h1>

      <div className="bg-blue-50 border border-blue-200 rounded-lg p-4 mb-6 text-sm text-blue-700">
        Completați datele personale pentru a vă înscrie la curs. Înscrierea este supusă aprobării administrative.
      </div>

      <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow p-6">
        <Field
          label="Nume complet"
          required
          value={form.fullName}
          onChange={(e) => handleChange('fullName', e.target.value)}
          placeholder="ex: Ion Popescu"
        />
        <Field
          label="CNP"
          required
          value={form.cnp}
          onChange={(e) => handleChange('cnp', e.target.value)}
          placeholder="13 cifre"
          maxLength={13}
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
          label="Nivel de studii"
          required
          value={form.educationLevel}
          onChange={(e) => handleChange('educationLevel', e.target.value)}
        >
          <option value="">Selectați nivelul de studii</option>
          {Object.entries(EducationLevelLabels).map(([key, label]) => (
            <option key={key} value={key}>{label}</option>
          ))}
        </Field>
        <Field
          label="Adresă (opțional)"
          value={form.address}
          onChange={(e) => handleChange('address', e.target.value)}
          placeholder="Str. Exemplu nr. 1, Localitate"
        />

        {/* Voucher / cod reducere */}
        <div className="mb-6">
          <label className="block text-sm font-medium text-gray-700 mb-1">Cod voucher (opțional)</label>
          <div className="flex gap-2">
            <input
              type="text"
              value={voucherCode}
              onChange={(e) => {
                setVoucherCode(e.target.value)
                setVoucherResult(null)
              }}
              placeholder="ex: EDU2026"
              className="flex-1 rounded-md border border-gray-300 px-3 py-2 text-sm shadow-sm focus:outline-none focus:border-brand uppercase"
            />
            <button
              type="button"
              onClick={handleApplyVoucher}
              disabled={validatingVoucher || !voucherCode.trim()}
              className="bg-amber-500 text-white px-4 py-2 rounded font-medium text-sm hover:bg-amber-600 disabled:opacity-50"
            >
              {validatingVoucher ? 'Verific...' : 'Aplică'}
            </button>
          </div>
          {voucherResult && (
            <div className={`mt-2 text-sm ${voucherResult.valid ? 'text-green-700' : 'text-red-600'}`}>
              {voucherResult.valid ? `✓ ${voucherResult.message}` : `✗ ${voucherResult.message}`}
            </div>
          )}
        </div>

        <div className="mb-6">
          <label className="flex items-start gap-3 cursor-pointer">
            <input
              type="checkbox"
              checked={form.consentGdpr}
              onChange={(e) => handleChange('consentGdpr', e.target.checked)}
              className="mt-1 h-4 w-4 text-brand rounded border-gray-300"
            />
            <span className="text-sm text-gray-700">
              Am citit și sunt de acord cu{' '}
              <a href="#" className="text-brand underline">politica de confidențialitate</a>{' '}
              (GDPR). Datele mele vor fi procesate pentru înscrierea la curs.
            </span>
          </label>
        </div>

        {(validationError || error) && (
          <div className="bg-red-50 border border-red-200 rounded p-3 mb-4 text-sm text-red-700">
            {validationError || 'A apărut o eroare. Verificați datele și încercați din nou.'}
          </div>
        )}

        <button
          type="submit"
          disabled={isPending}
          className="w-full bg-brand text-white py-3 rounded-lg font-semibold hover:bg-brand-dark transition-colors disabled:opacity-50"
        >
          {isPending ? <Spinner /> : 'Trimite formularul de înscriere'}
        </button>
      </form>
    </div>
  )
}
