// TS interfaces mirroring all DTOs in SPEC section 4
// Enums as string unions

export type CourseDomain = 'Constructii' | 'Alimentar' | 'Servicii' | 'IndustrieUsoara' | 'Comert' | 'Tic'
export type ProgramType = 'Calificare' | 'CalificareNivel2' | 'Perfectionare' | 'Initiere'
export type EducationLevel = 'InvatamantDeBaza' | 'InvatamantMinim' | 'StudiiGenerale' | 'StudiiSuperioareLicenta' | 'StudiiSuperioareMaster'
export type SeriesStatus = 'Open' | 'Full' | 'InProgress' | 'Completed' | 'Cancelled'
export type EnrollmentStatus = 'Pending' | 'Approved' | 'Rejected' | 'Waitlisted' | 'Cancelled'
export type DocumentType = 'CarteIdentitate' | 'DiplomaStudii' | 'Cazier' | 'Fotografie' | 'Alt'
export type DocumentStatus = 'Pending' | 'Approved' | 'Rejected'
export type InstallmentStatus = 'Pending' | 'Paid' | 'Overdue'
export type InvoiceStatus = 'Issued' | 'Cancelled'
export type LeadStatus = 'Interesat' | 'Contactat' | 'Inscris' | 'Abandonat'
export type RoomType = 'Teorie' | 'Atelier' | 'Laborator'
export type PaymentMethod = 'Card' | 'Transfer' | 'Numerar' | 'Voucher'
export type UserRole = 'Admin' | 'Operator' | 'Trainer' | 'Student'

export interface CourseListItemDto {
  id: number
  slug: string
  name: string
  domain: CourseDomain
  domainLabel: string
  durationLabel: string
  programType: ProgramType
  programTypeLabel: string
  studyRequirement: EducationLevel
  studyRequirementLabel: string
  price: number
  downPayment: number
  installmentCount: number
  shortDescription: string
  isActive: boolean
  openSeriesCount: number
  minAvailableSeats: number
}

export interface CourseSeriesDto {
  id: number
  courseId: number
  courseName: string
  branchId: number
  branchName: string
  startDate: string
  endDate: string
  capacity: number
  seatsTaken: number
  seatsAvailable: number
  status: SeriesStatus
  statusLabel: string
  trainerName: string | null
}

export interface CourseDetailDto extends CourseListItemDto {
  corCode: string | null
  description: string
  theoryHours: number
  practiceHours: number
  competencies: string[]
  installmentAmount: number
  series: CourseSeriesDto[]
}

export interface BranchDto {
  id: number
  name: string
  city: string
  address: string
  phone: string
  email: string
  schedule: string
  isHeadquarters: boolean
}

export interface DomainDto {
  value: CourseDomain
  label: string
  courseCount: number
}

export interface LeadCreateDto {
  fullName: string
  email: string
  phone: string
  courseId?: number
  branchId?: number
  message?: string
}

export interface LeadDto {
  id: number
  fullName: string
  email: string
  phone: string
  courseName?: string
  branchName?: string
  message?: string
  status: LeadStatus
  statusLabel: string
  notes?: string
  createdAt: string
}

export interface EnrollmentCreateDto {
  courseSeriesId: number
  fullName: string
  cnp: string
  email: string
  phone: string
  educationLevel: EducationLevel
  address?: string
  consentGdpr: boolean
  voucherCode?: string
}

export interface EnrollmentCreatedDto {
  publicRef: string
  status: EnrollmentStatus
  statusLabel: string
}

export interface InstallmentDto {
  id: number
  sequence: number
  amount: number
  dueDate: string
  status: InstallmentStatus
  statusLabel: string
  paidAt?: string
}

export interface PaymentPlanDto {
  id: number
  totalAmount: number
  downPayment: number
  installmentCount: number
  installments: InstallmentDto[]
}

export interface EnrollmentStatusDto {
  publicRef: string
  status: EnrollmentStatus
  statusLabel: string
  courseName: string
  branchName: string
  seriesStartDate: string
  createdAt: string
  rejectionReason?: string
  paymentPlan?: PaymentPlanDto
  discountPercent: number
}

export interface DocumentDto {
  id: number
  type: DocumentType
  fileName: string
  contentType: string
  sizeBytes: number
  status: DocumentStatus
  uploadedAt: string
}

export interface StudentInfoDto {
  fullName: string
  cnp: string
  email: string
  phone: string
  educationLevel: EducationLevel
  educationLevelLabel: string
  address?: string
}

export interface EnrollmentAdminDto {
  id: number
  publicRef: string
  status: EnrollmentStatus
  statusLabel: string
  student: StudentInfoDto
  courseName: string
  branchName: string
  seriesStartDate: string
  consentGdpr: boolean
  createdAt: string
  rejectionReason?: string
  documents: DocumentDto[]
}

export interface InstallmentRowDto {
  id: number
  enrollmentPublicRef: string
  studentName: string
  courseName: string
  branchName: string
  sequence: number
  amount: number
  dueDate: string
  status: InstallmentStatus
  statusLabel: string
  paidAt?: string
}

export interface LoginRequestDto {
  email: string
  password: string
}

export interface UserDto {
  id: number
  fullName: string
  email: string
  role: UserRole
  branchId?: number
}

export interface AuthResponseDto {
  token: string
  expiresAt: string
  user: UserDto
}

export interface DashboardDto {
  totalCourses: number
  activeSeries: number
  pendingEnrollments: number
  approvedThisMonth: number
  totalStudents: number
  totalLeads: number
  overdueInstallments: number
  revenueThisMonth: number
  leadsByStatus: {
    interesat: number
    contactat: number
    inscris: number
    abandonat: number
  }
}

export interface DiplomaVerificationDto {
  valid: boolean
  studentName?: string
  courseName?: string
  programTypeLabel?: string
  seriesNumber?: string
  number?: string
  issuedAt?: string
  corCode?: string
}

// --- Exams & diplomas (ANC certification module) ---

export interface ExamDto {
  id: number
  courseSeriesId: number
  courseName: string
  branchName: string
  seriesStartDate: string
  scheduledAt: string
  location: string
  commissionInfo?: string
  candidateCount: number
  gradedCount: number
  passedCount: number
}

export interface ExamCreateDto {
  courseSeriesId: number
  scheduledAt: string
  location: string
  commissionInfo?: string
}

export interface ExamCandidateDto {
  studentId: number
  studentName: string
  cnp: string
  hasResult: boolean
  theoryGrade?: number
  practiceGrade?: number
  finalGrade?: number
  passed: boolean
  hasDiploma: boolean
  diplomaNumber?: string
  diplomaVerificationCode?: string
}

export interface ExamDetailDto extends ExamDto {
  candidates: ExamCandidateDto[]
}

export interface ExamGradeDto {
  studentId: number
  theoryGrade: number
  practiceGrade: number
}

export interface DiplomaDto {
  id: number
  publicRef: string
  number: string
  seriesNumber: string
  verificationCode: string
  studentName: string
  cnp: string
  courseName: string
  programTypeLabel: string
  corCode?: string
  branchName: string
  issuedAt: string
}

// --- Vouchers (50% campaign) ---

export type VoucherStatus = 'Active' | 'Disabled' | 'Expired' | 'Used'

export interface VoucherValidationDto {
  valid: boolean
  code: string
  discountPercent: number
  message: string
}

export interface VoucherDto {
  id: number
  code: string
  discountPercent: number
  description?: string
  status: VoucherStatus
  statusLabel: string
  expiresAt?: string
  maxUses: number
  usedCount: number
  createdAt: string
}

export interface VoucherCreateDto {
  discountPercent: number
  count: number
  prefix?: string
  description?: string
  expiresAt?: string
  maxUses: number
}
