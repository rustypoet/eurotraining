interface EmptyStateProps {
  title: string
  description?: string
}

export function EmptyState({ title, description }: EmptyStateProps) {
  return (
    <div className="text-center py-16">
      <p className="text-gray-500 text-lg font-medium">{title}</p>
      {description && <p className="text-gray-400 mt-2">{description}</p>}
    </div>
  )
}
