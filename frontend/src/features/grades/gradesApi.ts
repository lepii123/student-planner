import type { Course } from '@/features/courses/coursesApi'
import { apiGet, apiPut } from '@/lib/apiClient'

/** Kolegij u pregledu ocjena (backend: GradeCourseResponse). */
export type GradeCourse = {
  courseId: number
  name: string
  abbreviation: string | null
  color: string
  ects: number
  /** 1–5 ili null (nije ocijenjen). */
  finalGrade: number | null
  /** Ocjena 2–5 (7.7). */
  passed: boolean
  semesterId: number
  semesterName: string
}

/** Odgovor GET /grades/summary (7.7, D47); semesterId null = ukupno. */
export type GradeSummary = {
  semesterId: number | null
  /** Težinski prosjek položenih na dvije decimale; null dok nema položenih. */
  average: number | null
  earnedEcts: number
  enrolledEcts: number
  passedCount: number
  courses: GradeCourse[]
}

/** Ocjene jednog semestra ili ukupno (semesterId null). */
export function getGradeSummary(semesterId: number | null): Promise<GradeSummary> {
  return apiGet<GradeSummary>(
    semesterId === null ? '/grades/summary' : `/grades/summary?semesterId=${semesterId}`,
  )
}

/** Konačna ocjena kolegija; null briše ocjenu (D47). */
export function setCourseGrade(courseId: number, finalGrade: number | null): Promise<Course> {
  return apiPut<Course>(`/courses/${courseId}/grade`, { finalGrade })
}
