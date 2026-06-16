interface SeatBadgeProps {
  seatsAvailable: number
}

export function SeatBadge({ seatsAvailable }: SeatBadgeProps) {
  let colorClass = 'bg-green-100 text-green-700'
  let label = `${seatsAvailable} locuri disponibile`

  if (seatsAvailable === 0) {
    colorClass = 'bg-red-100 text-red-700'
    label = 'Complet ocupat'
  } else if (seatsAvailable <= 3) {
    colorClass = 'bg-amber-100 text-amber-700'
    label = `${seatsAvailable} locuri rămase`
  }

  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${colorClass}`}>
      {label}
    </span>
  )
}
