import { apiDelete, apiGet, apiPost, apiPut } from '@/lib/apiClient'

/** Status izračunat na backendu iz datuma i današnjeg dana (D32). */
export type SemesterStatus = 'upcoming' | 'current' | 'ended'

/** Semestar s API-ja (backend: Dtos/Semesters/SemesterResponse.cs). Datumi su "yyyy-MM-dd". */
export type Semester = {
  id: number
  name: string
  startDate: string
  endDate: string
  status: SemesterStatus
  /** Broj kolegija (potvrda brisanja: "i 5 kolegija", D34). */
  courseCount: number
  createdAtUtc: string
  updatedAtUtc: string
}

/** Tijelo za novi semestar i za izmjenu (backend: SaveSemesterRequest). */
export type SaveSemesterRequest = {
  name: string
  startDate: string
  endDate: string
}

const URL = '/semesters'

/** Svi semestri korisnika, najnoviji početak prvi. */
export function getSemesters(): Promise<Semester[]> {
  return apiGet<Semester[]>(URL)
}

export function createSemester(request: SaveSemesterRequest): Promise<Semester> {
  return apiPost<Semester>(URL, request)
}

export function updateSemester(id: number, request: SaveSemesterRequest): Promise<Semester> {
  return apiPut<Semester>(`${URL}/${id}`, request)
}

export function deleteSemester(id: number): Promise<void> {
  return apiDelete(`${URL}/${id}`)
}
