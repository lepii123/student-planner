import { apiDelete, apiGet, apiPost, apiPut } from '@/lib/apiClient'

/** Kolegij s API-ja (backend: Dtos/Courses/CourseResponse.cs). */
export type Course = {
  id: number
  semesterId: number
  name: string
  abbreviation: string | null
  /** "#RRGGBB" */
  color: string
  ects: number
  /** 1–5 ili null (nije ocijenjen); mijenja se kroz PUT /courses/{id}/grade (D47). */
  finalGrade: number | null
  createdAtUtc: string
  updatedAtUtc: string
}

/** Tijelo za novi kolegij i za izmjenu (backend: SaveCourseRequest). */
export type SaveCourseRequest = {
  name: string
  abbreviation: string | null
  color: string
  ects: number
  semesterId: number
}

const URL = '/courses'

/** Svi kolegiji korisnika, po nazivu (stranica Semestri ih grupira po semestru). */
export function getCourses(): Promise<Course[]> {
  return apiGet<Course[]>(URL)
}

export function getCourse(id: number): Promise<Course> {
  return apiGet<Course>(`${URL}/${id}`)
}

export function createCourse(request: SaveCourseRequest): Promise<Course> {
  return apiPost<Course>(URL, request)
}

export function updateCourse(id: number, request: SaveCourseRequest): Promise<Course> {
  return apiPut<Course>(`${URL}/${id}`, request)
}

export function deleteCourse(id: number): Promise<void> {
  return apiDelete(`${URL}/${id}`)
}
