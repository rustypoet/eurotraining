import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import apiClient from './client'
import type {
  CourseListItemDto,
  CourseDetailDto,
  CourseSeriesDto,
  BranchDto,
  DomainDto,
  LeadCreateDto,
  LeadDto,
  EnrollmentCreateDto,
  EnrollmentCreatedDto,
  EnrollmentStatusDto,
  EnrollmentAdminDto,
  DiplomaVerificationDto,
  DashboardDto,
  LoginRequestDto,
  AuthResponseDto,
  UserDto,
  InstallmentRowDto,
  InstallmentDto,
  LeadStatus,
  PaymentMethod,
  EnrollmentStatus,
  InstallmentStatus,
  ExamDto,
  ExamDetailDto,
  ExamCreateDto,
  ExamCandidateDto,
  ExamGradeDto,
  DiplomaDto,
  VoucherDto,
  VoucherValidationDto,
  VoucherCreateDto,
} from './types'

// --- Public hooks ---

export function useCourses(filters?: {
  domain?: string
  branch?: string
  programType?: string
  q?: string
}) {
  return useQuery({
    queryKey: ['courses', filters],
    queryFn: async () => {
      const params = new URLSearchParams()
      if (filters?.domain) params.set('domain', filters.domain)
      if (filters?.branch) params.set('branch', filters.branch)
      if (filters?.programType) params.set('programType', filters.programType)
      if (filters?.q) params.set('q', filters.q)
      const { data } = await apiClient.get<CourseListItemDto[]>(`/courses?${params.toString()}`)
      return data
    },
  })
}

export function useCourse(slug: string) {
  return useQuery({
    queryKey: ['course', slug],
    queryFn: async () => {
      const { data } = await apiClient.get<CourseDetailDto>(`/courses/${slug}`)
      return data
    },
    enabled: !!slug,
  })
}

export function useDomains() {
  return useQuery({
    queryKey: ['domains'],
    queryFn: async () => {
      const { data } = await apiClient.get<DomainDto[]>('/domains')
      return data
    },
  })
}

export function useBranches() {
  return useQuery({
    queryKey: ['branches'],
    queryFn: async () => {
      const { data } = await apiClient.get<BranchDto[]>('/branches')
      return data
    },
  })
}

export function useCourseSeries(courseId: number) {
  return useQuery({
    queryKey: ['course-series', courseId],
    queryFn: async () => {
      const { data } = await apiClient.get<CourseSeriesDto[]>(`/courses/${courseId}/series`)
      return data
    },
    enabled: !!courseId,
  })
}

export function useCreateLead() {
  return useMutation({
    mutationFn: async (dto: LeadCreateDto) => {
      const { data } = await apiClient.post<LeadDto>('/leads', dto)
      return data
    },
  })
}

export function useCreateEnrollment() {
  return useMutation({
    mutationFn: async (dto: EnrollmentCreateDto) => {
      const { data } = await apiClient.post<EnrollmentCreatedDto>('/enrollments', dto)
      return data
    },
  })
}

export function useEnrollmentStatus(publicRef: string) {
  return useQuery({
    queryKey: ['enrollment-status', publicRef],
    queryFn: async () => {
      const { data } = await apiClient.get<EnrollmentStatusDto>(`/enrollments/${publicRef}`)
      return data
    },
    enabled: !!publicRef,
  })
}

export function useVerifyDiploma(code: string) {
  return useQuery({
    queryKey: ['verify-diploma', code],
    queryFn: async () => {
      const { data } = await apiClient.get<DiplomaVerificationDto>(`/verify/${code}`)
      return data
    },
    enabled: !!code,
  })
}

// --- Auth hooks ---

export function useLogin() {
  return useMutation({
    mutationFn: async (dto: LoginRequestDto) => {
      const { data } = await apiClient.post<AuthResponseDto>('/auth/login', dto)
      return data
    },
  })
}

export function useMe() {
  return useQuery({
    queryKey: ['me'],
    queryFn: async () => {
      const { data } = await apiClient.get<UserDto>('/auth/me')
      return data
    },
  })
}

// --- Admin hooks ---

export function useDashboard() {
  return useQuery({
    queryKey: ['dashboard'],
    queryFn: async () => {
      const { data } = await apiClient.get<DashboardDto>('/admin/dashboard')
      return data
    },
  })
}

export function useAdminEnrollments(status?: EnrollmentStatus) {
  return useQuery({
    queryKey: ['admin-enrollments', status],
    queryFn: async () => {
      const params = status ? `?status=${status}` : ''
      const { data } = await apiClient.get<EnrollmentAdminDto[]>(`/admin/enrollments${params}`)
      return data
    },
  })
}

export function useApproveEnrollment() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (id: number) => {
      const { data } = await apiClient.post<EnrollmentAdminDto>(`/admin/enrollments/${id}/approve`)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['admin-enrollments'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
  })
}

export function useRejectEnrollment() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async ({ id, reason }: { id: number; reason: string }) => {
      const { data } = await apiClient.post<EnrollmentAdminDto>(`/admin/enrollments/${id}/reject`, { reason })
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['admin-enrollments'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
  })
}

export function useAdminLeads(status?: LeadStatus) {
  return useQuery({
    queryKey: ['admin-leads', status],
    queryFn: async () => {
      const params = status ? `?status=${status}` : ''
      const { data } = await apiClient.get<LeadDto[]>(`/admin/leads${params}`)
      return data
    },
  })
}

export function useUpdateLeadStatus() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async ({ id, status, notes }: { id: number; status: LeadStatus; notes?: string }) => {
      const { data } = await apiClient.post<LeadDto>(`/admin/leads/${id}/status`, { status, notes })
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['admin-leads'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
  })
}

export function useAdminSeries() {
  return useQuery({
    queryKey: ['admin-series'],
    queryFn: async () => {
      const { data } = await apiClient.get<CourseSeriesDto[]>('/admin/series')
      return data
    },
  })
}

export function useCreateSeries() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (dto: {
      courseId: number
      branchId: number
      startDate: string
      endDate: string
      capacity: number
      trainerId?: number
    }) => {
      const { data } = await apiClient.post<CourseSeriesDto>('/admin/series', dto)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['admin-series'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
  })
}

export function useInstallments(status?: InstallmentStatus) {
  return useQuery({
    queryKey: ['installments', status],
    queryFn: async () => {
      const params = status ? `?status=${status}` : ''
      const { data } = await apiClient.get<InstallmentRowDto[]>(`/admin/installments${params}`)
      return data
    },
  })
}

export function usePayInstallment() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async ({ id, method }: { id: number; method: PaymentMethod }) => {
      const { data } = await apiClient.post<InstallmentDto>(`/admin/installments/${id}/pay`, { method })
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['installments'] })
      void queryClient.invalidateQueries({ queryKey: ['dashboard'] })
    },
  })
}

// --- Exams & diplomas ---

export function useExams(seriesId?: number) {
  return useQuery({
    queryKey: ['exams', seriesId],
    queryFn: async () => {
      const params = seriesId ? `?seriesId=${seriesId}` : ''
      const { data } = await apiClient.get<ExamDto[]>(`/admin/exams${params}`)
      return data
    },
  })
}

export function useExam(id: number | null) {
  return useQuery({
    queryKey: ['exam', id],
    queryFn: async () => {
      const { data } = await apiClient.get<ExamDetailDto>(`/admin/exams/${id}`)
      return data
    },
    enabled: !!id,
  })
}

export function useCreateExam() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (dto: ExamCreateDto) => {
      const { data } = await apiClient.post<ExamDto>('/admin/exams', dto)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['exams'] })
    },
  })
}

export function useGradeCandidate(examId: number) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (dto: ExamGradeDto) => {
      const { data } = await apiClient.post<ExamCandidateDto>(`/admin/exams/${examId}/grade`, dto)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['exam', examId] })
      void queryClient.invalidateQueries({ queryKey: ['exams'] })
    },
  })
}

export function useIssueDiploma(examId: number) {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (studentId: number) => {
      const { data } = await apiClient.post<DiplomaDto>(`/admin/exams/${examId}/issue-diploma`, { studentId })
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['exam', examId] })
      void queryClient.invalidateQueries({ queryKey: ['diplomas'] })
    },
  })
}

export function useDiplomas(filters?: { branch?: number; q?: string }) {
  return useQuery({
    queryKey: ['diplomas', filters],
    queryFn: async () => {
      const params = new URLSearchParams()
      if (filters?.branch) params.set('branch', String(filters.branch))
      if (filters?.q) params.set('q', filters.q)
      const { data } = await apiClient.get<DiplomaDto[]>(`/admin/diplomas?${params.toString()}`)
      return data
    },
  })
}

export function useDiploma(id: number | null) {
  return useQuery({
    queryKey: ['diploma', id],
    queryFn: async () => {
      const { data } = await apiClient.get<DiplomaDto>(`/admin/diplomas/${id}`)
      return data
    },
    enabled: !!id,
  })
}

// --- Vouchers ---

export function useValidateVoucher() {
  return useMutation({
    mutationFn: async (code: string) => {
      const { data } = await apiClient.get<VoucherValidationDto>(`/vouchers/${encodeURIComponent(code)}`)
      return data
    },
  })
}

export function useAdminVouchers() {
  return useQuery({
    queryKey: ['vouchers'],
    queryFn: async () => {
      const { data } = await apiClient.get<VoucherDto[]>('/admin/vouchers')
      return data
    },
  })
}

export function useGenerateVouchers() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (dto: VoucherCreateDto) => {
      const { data } = await apiClient.post<VoucherDto[]>('/admin/vouchers', dto)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['vouchers'] })
    },
  })
}

export function useDisableVoucher() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (id: number) => {
      const { data } = await apiClient.post<VoucherDto>(`/admin/vouchers/${id}/disable`)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['vouchers'] })
    },
  })
}
