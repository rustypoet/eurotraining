import type { InputHTMLAttributes, SelectHTMLAttributes, TextareaHTMLAttributes } from 'react'

interface FieldBaseProps {
  label: string
  error?: string
  required?: boolean
}

interface InputFieldProps extends FieldBaseProps, InputHTMLAttributes<HTMLInputElement> {
  as?: 'input'
}

interface SelectFieldProps extends FieldBaseProps, SelectHTMLAttributes<HTMLSelectElement> {
  as: 'select'
  children: React.ReactNode
}

interface TextareaFieldProps extends FieldBaseProps, TextareaHTMLAttributes<HTMLTextAreaElement> {
  as: 'textarea'
}

type FieldProps = InputFieldProps | SelectFieldProps | TextareaFieldProps

export function Field(props: FieldProps) {
  const { label, error, required, as = 'input', ...rest } = props

  const baseClass =
    'mt-1 block w-full rounded-md border border-gray-300 px-3 py-2 text-sm shadow-sm focus:outline-none focus:border-brand focus:ring-1 focus:ring-brand'

  return (
    <div className="mb-4">
      <label className="block text-sm font-medium text-gray-700">
        {label}
        {required && <span className="text-red-500 ml-1">*</span>}
      </label>
      {as === 'select' ? (
        <select className={baseClass} {...(rest as SelectHTMLAttributes<HTMLSelectElement>)}>
          {(props as SelectFieldProps).children}
        </select>
      ) : as === 'textarea' ? (
        <textarea className={baseClass} rows={3} {...(rest as TextareaHTMLAttributes<HTMLTextAreaElement>)} />
      ) : (
        <input className={baseClass} {...(rest as InputHTMLAttributes<HTMLInputElement>)} />
      )}
      {error && <p className="mt-1 text-xs text-red-500">{error}</p>}
    </div>
  )
}
