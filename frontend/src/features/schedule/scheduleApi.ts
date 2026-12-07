import { apiDelete, apiGet, apiPost, apiPut } from '@/lib/apiClient'

// Vrijednosti enuma s backenda zapisane jednom: iz njih se izvode tipovi, shema forme i izbornici.
// Redoslijed je redoslijed prikaza u izbornicima.

/** Dani u tjednu; tjedan počinje ponedjeljkom (backend: Models/Weekday.cs). */
export const WEEKDAYS = [
  'monday',
  'tuesday',
  'wednesday',
  'thursday',
  'friday',
  'saturday',
  'sunday',
] as const

export const SCHEDULE_KINDS = ['lecture', 'exercise', 'seminar', 'lab'] as const

/** Parni/neparni = tjedan semestra (PLAN 7.5). */
export const RECURRENCES = ['weekly', 'oddWeeks', 'evenWeeks'] as const

export type Weekday = (typeof WEEKDAYS)[number]
export type ScheduleKind = (typeof SCHEDULE_KINDS)[number]
export type ScheduleRecurrence = (typeof RECURRENCES)[number]

/** Termin rasporeda s API-ja (backend: Dtos/Schedule/ScheduleSlotResponse.cs). */
export type ScheduleSlot = {
  id: number
  courseId: number
  dayOfWeek: Weekday
  /** Lokalno vrijeme "HH:mm:ss". */
  startTime: string
  endTime: string
  kind: ScheduleKind
  recurrence: ScheduleRecurrence
  location: string | null
}

/** Tijelo za novi termin i izmjenu (backend: SaveScheduleSlotRequest); vremena "HH:mm". */
export type SaveScheduleSlotRequest = {
  dayOfWeek: Weekday
  startTime: string
  endTime: string
  kind: ScheduleKind
  recurrence: ScheduleRecurrence
  location: string | null
}

const url = (courseId: number) => `/courses/${courseId}/schedule`

/** Termini kolegija, od ponedjeljka do nedjelje pa po početku (poreda backend). */
export function getSchedule(courseId: number): Promise<ScheduleSlot[]> {
  return apiGet<ScheduleSlot[]>(url(courseId))
}

export function createScheduleSlot(
  courseId: number,
  request: SaveScheduleSlotRequest,
): Promise<ScheduleSlot> {
  return apiPost<ScheduleSlot>(url(courseId), request)
}

export function updateScheduleSlot(
  courseId: number,
  slotId: number,
  request: SaveScheduleSlotRequest,
): Promise<ScheduleSlot> {
  return apiPut<ScheduleSlot>(`${url(courseId)}/${slotId}`, request)
}

export function deleteScheduleSlot(courseId: number, slotId: number): Promise<void> {
  return apiDelete(`${url(courseId)}/${slotId}`)
}
