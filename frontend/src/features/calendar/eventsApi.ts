import { apiDelete, apiGet, apiPost, apiPut } from '@/lib/apiClient'

/** Kategorije vlastitog događaja (backend: Models/EventCategory.cs); redoslijed u izborniku. */
export const EVENT_CATEGORIES = [
  'university',
  'study',
  'work',
  'sportHealth',
  'social',
  'family',
  'personal',
  'rest',
  'other',
] as const

export type EventCategory = (typeof EVENT_CATEGORIES)[number]

/** Vlastiti događaj s API-ja (backend: Dtos/Events/EventResponse.cs). */
export type CalendarEvent = {
  id: number
  courseId: number | null
  courseName: string | null
  courseColor: string | null
  title: string
  description: string | null
  category: EventCategory
  /** UTC trenutak "…Z", na minutu (D42). */
  startAtUtc: string
  endAtUtc: string
  location: string | null
  createdAtUtc: string
  updatedAtUtc: string
}

/** Tijelo POST/PUT; vremena moraju imati oznaku zone (toISOString daje "…Z", D42). */
export type SaveEventRequest = {
  title: string
  description: string | null
  category: EventCategory
  startAtUtc: string
  endAtUtc: string
  courseId: number | null
  location: string | null
}

const url = '/events'

export function getEvent(id: number): Promise<CalendarEvent> {
  return apiGet<CalendarEvent>(`${url}/${id}`)
}

export function createEvent(request: SaveEventRequest): Promise<CalendarEvent> {
  return apiPost<CalendarEvent>(url, request)
}

export function updateEvent(id: number, request: SaveEventRequest): Promise<CalendarEvent> {
  return apiPut<CalendarEvent>(`${url}/${id}`, request)
}

export function deleteEvent(id: number): Promise<void> {
  return apiDelete(`${url}/${id}`)
}
