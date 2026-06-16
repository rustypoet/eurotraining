// Romanian label maps for all enums per SPEC section 3

export const CourseDomainLabels: Record<string, string> = {
  Constructii: 'Construcții și Industrie',
  Alimentar: 'Alimentar',
  Servicii: 'Servicii',
  IndustrieUsoara: 'Industrie ușoară',
  Comert: 'Comerț',
  Tic: 'TIC',
}

export const ProgramTypeLabels: Record<string, string> = {
  Calificare: 'Calificare',
  CalificareNivel2: 'Calificare Nivel 2',
  Perfectionare: 'Perfecționare',
  Initiere: 'Inițiere',
}

export const EducationLevelLabels: Record<string, string> = {
  InvatamantDeBaza: 'Învățământ de bază',
  InvatamantMinim: 'Învățământ minim',
  StudiiGenerale: 'Studii generale',
  StudiiSuperioareLicenta: 'Studii superioare licență',
  StudiiSuperioareMaster: 'Studii superioare master',
}

export const EnrollmentStatusLabels: Record<string, string> = {
  Pending: 'În așteptare',
  Approved: 'Aprobat',
  Rejected: 'Respins',
  Waitlisted: 'Listă de așteptare',
  Cancelled: 'Anulat',
}

export const InstallmentStatusLabels: Record<string, string> = {
  Pending: 'De plată',
  Paid: 'Plătită',
  Overdue: 'Restantă',
}

export const LeadStatusLabels: Record<string, string> = {
  Interesat: 'Interesat',
  Contactat: 'Contactat',
  Inscris: 'Înscris',
  Abandonat: 'Abandonat',
}

export const SeriesStatusLabels: Record<string, string> = {
  Open: 'Deschis',
  Full: 'Complet',
  InProgress: 'În desfășurare',
  Completed: 'Finalizat',
  Cancelled: 'Anulat',
}

export function formatLei(amount: number): string {
  return (
    new Intl.NumberFormat('ro-RO', {
      minimumFractionDigits: 0,
      maximumFractionDigits: 0,
    }).format(amount) + ' lei'
  )
}

export function formatDate(iso: string): string {
  if (!iso) return ''
  const d = new Date(iso)
  const day = String(d.getDate()).padStart(2, '0')
  const month = String(d.getMonth() + 1).padStart(2, '0')
  const year = d.getFullYear()
  return `${day}.${month}.${year}`
}
