import { useQuery } from '@tanstack/react-query'
import apiClient from './client'

export type NotificationType =
  | 'EnrollmentReceived'
  | 'EnrollmentApproved'
  | 'EnrollmentRejected'
  | 'InstallmentPaid'
  | 'DiplomaIssued'

export type NotificationChannel = 'Email' | 'Sms'

export type NotificationStatus = 'Pending' | 'Sent' | 'Failed'

export interface NotificationDto {
  id: number
  type: NotificationType
  typeLabel: string
  channel: NotificationChannel
  recipient: string
  subject: string
  body: string
  status: NotificationStatus
  statusLabel: string
  relatedRef: string | null
  createdAt: string
}

export function useNotifications(filters?: { type?: NotificationType | ''; status?: NotificationStatus | '' }) {
  return useQuery({
    queryKey: ['notifications', filters],
    queryFn: async () => {
      const params = new URLSearchParams()
      if (filters?.type) params.set('type', filters.type)
      if (filters?.status) params.set('status', filters.status)
      const { data } = await apiClient.get<NotificationDto[]>(`/admin/notifications?${params.toString()}`)
      return data
    },
  })
}
