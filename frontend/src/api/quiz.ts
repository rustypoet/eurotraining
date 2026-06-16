import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import apiClient from './client'

// --- TS interfaces mirroring QuizDtos.cs ---

export interface QuizQuestionPublicDto {
  id: number
  text: string
  options: string[]
}

export interface QuizDto {
  courseId: number
  courseName: string
  questions: QuizQuestionPublicDto[]
}

export interface QuizAnswerDto {
  questionId: number
  selected: number
}

export interface QuizSubmitDto {
  answers: QuizAnswerDto[]
}

export interface QuizQuestionResultDto {
  questionId: number
  isCorrect: boolean
  correctOption: number
  explanation?: string | null
}

export interface QuizResultDto {
  total: number
  correct: number
  results: QuizQuestionResultDto[]
}

export interface QuizQuestionAdminDto {
  id: number
  courseId: number
  text: string
  optionA: string
  optionB: string
  optionC: string
  optionD: string
  correctOption: number
  explanation?: string | null
}

export interface QuizQuestionCreateDto {
  courseId: number
  text: string
  optionA: string
  optionB: string
  optionC: string
  optionD: string
  correctOption: number
  explanation?: string | null
}

// --- Public hooks ---

export function useQuiz(slug: string) {
  return useQuery({
    queryKey: ['quiz', slug],
    queryFn: async () => {
      const { data } = await apiClient.get<QuizDto>(`/courses/${slug}/quiz`)
      return data
    },
    enabled: !!slug,
  })
}

export function useSubmitQuiz(slug: string) {
  return useMutation({
    mutationFn: async (dto: QuizSubmitDto) => {
      const { data } = await apiClient.post<QuizResultDto>(`/courses/${slug}/quiz/submit`, dto)
      return data
    },
  })
}

// --- Admin hooks ---

export function useAdminQuizQuestions(courseId?: number) {
  return useQuery({
    queryKey: ['admin-quiz-questions', courseId],
    queryFn: async () => {
      const params = courseId ? `?courseId=${courseId}` : ''
      const { data } = await apiClient.get<QuizQuestionAdminDto[]>(`/admin/quiz-questions${params}`)
      return data
    },
    enabled: !!courseId,
  })
}

export function useCreateQuizQuestion() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (dto: QuizQuestionCreateDto) => {
      const { data } = await apiClient.post<QuizQuestionAdminDto>('/admin/quiz-questions', dto)
      return data
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['admin-quiz-questions'] })
    },
  })
}

export function useDeleteQuizQuestion() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: async (id: number) => {
      await apiClient.delete(`/admin/quiz-questions/${id}`)
      return id
    },
    onSuccess: () => {
      void queryClient.invalidateQueries({ queryKey: ['admin-quiz-questions'] })
    },
  })
}
