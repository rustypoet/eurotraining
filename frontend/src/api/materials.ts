import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import apiClient from './client'

export interface MaterialDto {
  id: number
  courseId: number
  title: string
  description?: string | null
  fileName: string
  contentType: string
  sizeBytes: number
  downloadUrl: string
  uploadedAt: string
}

export interface UploadMaterialInput {
  courseId: number
  title: string
  description?: string
  file: File
}

// --- Public ---

export function useCourseMaterials(slug: string) {
  return useQuery({
    queryKey: ['course-materials', slug],
    queryFn: async () => {
      const { data } = await apiClient.get<MaterialDto[]>(`/courses/${slug}/materials`)
      return data
    },
    enabled: !!slug,
  })
}

// --- Admin ---

export function useAdminMaterials(courseId: number) {
  return useQuery({
    queryKey: ['admin-materials', courseId],
    queryFn: async () => {
      const { data } = await apiClient.get<MaterialDto[]>(`/admin/materials?courseId=${courseId}`)
      return data
    },
    enabled: !!courseId,
  })
}

export function useUploadMaterial() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (input: UploadMaterialInput) => {
      const formData = new FormData()
      formData.append('courseId', String(input.courseId))
      formData.append('title', input.title)
      if (input.description) formData.append('description', input.description)
      formData.append('file', input.file)
      const { data } = await apiClient.post<MaterialDto>('/admin/materials', formData)
      return data
    },
    onSuccess: (_data, variables) => {
      void queryClient.invalidateQueries({ queryKey: ['admin-materials', variables.courseId] })
      void queryClient.invalidateQueries({ queryKey: ['course-materials'] })
    },
  })
}

export function useDeleteMaterial() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async ({ id }: { id: number; courseId: number }) => {
      await apiClient.delete(`/admin/materials/${id}`)
    },
    onSuccess: (_data, variables) => {
      void queryClient.invalidateQueries({ queryKey: ['admin-materials', variables.courseId] })
      void queryClient.invalidateQueries({ queryKey: ['course-materials'] })
    },
  })
}
