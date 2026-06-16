import { useQuery } from '@tanstack/react-query'
import apiClient from './client'

// --- TS interfaces mirroring ReportDtos.cs ---

export interface RevenueByBranchDto {
  branchName: string
  collected: number
  outstanding: number
}

export interface RevenueByMonthDto {
  month: string
  collected: number
}

export interface RevenueByCourseDto {
  courseName: string
  collected: number
  outstanding: number
}

export interface FinancialReportDto {
  revenueByBranch: RevenueByBranchDto[]
  revenueByMonth: RevenueByMonthDto[]
  revenueByCourse: RevenueByCourseDto[]
  totalCollected: number
  totalOutstanding: number
  paidInstallments: number
  overdueInstallments: number
}

export interface EnrollmentByStatusDto {
  status: string
  statusLabel: string
  count: number
}

export interface EnrollmentByBranchDto {
  branchName: string
  count: number
}

export interface EnrollmentByDomainDto {
  domain: string
  domainLabel: string
  count: number
}

export interface EnrollmentReportDto {
  byStatus: EnrollmentByStatusDto[]
  byBranch: EnrollmentByBranchDto[]
  byDomain: EnrollmentByDomainDto[]
  totalStudents: number
}

// --- Query hooks ---

export function useFinancialReport() {
  return useQuery({
    queryKey: ['report-financial'],
    queryFn: async () => {
      const { data } = await apiClient.get<FinancialReportDto>('/admin/reports/financial')
      return data
    },
  })
}

export function useEnrollmentReport() {
  return useQuery({
    queryKey: ['report-enrollments'],
    queryFn: async () => {
      const { data } = await apiClient.get<EnrollmentReportDto>('/admin/reports/enrollments')
      return data
    },
  })
}

// --- CSV downloads ---

async function downloadCsv(url: string, fileName: string) {
  const { data } = await apiClient.get<Blob>(url, { responseType: 'blob' })
  const objectUrl = window.URL.createObjectURL(data)
  const anchor = document.createElement('a')
  anchor.href = objectUrl
  anchor.download = fileName
  document.body.appendChild(anchor)
  anchor.click()
  anchor.remove()
  window.URL.revokeObjectURL(objectUrl)
}

export function downloadDiplomaExport() {
  return downloadCsv('/admin/reports/diplomas/export', 'registru-diplome-ANC.csv')
}

export function downloadFinancialExport() {
  return downloadCsv('/admin/reports/financial/export', 'situatie-financiara.csv')
}
