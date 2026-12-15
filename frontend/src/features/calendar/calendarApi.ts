import type { ScheduleKind } from '@/features/schedule/scheduleApi'
import type { TaskStatus } from '@/features/tasks/tasksApi'
import { apiGet } from '@/lib/apiClient'
import type { EventCategory } from './eventsApi'

/** Izvor stavke (backend: Dtos/Calendar/CalendarSource.cs); svaki ima svoj stil (6.1). */
export type CalendarSource = 'event' | 'deadline' | 'lecture' | 'google'

/** Stanje Google izvora (11.5, D58). */
export type GoogleSourceStatus = 'ok' | 'notConnected' | 'needsReconnect' | 'unavailable'

/**
 * Jedna stavka kalendara (backend: CalendarItemResponse, D43). Polja koja ne vrijede za izvor su
 * null (npr. kind samo za predavanje, status samo za rok).
 */
export type CalendarItem = {
  /** Jedinstven u odgovoru: "event:12", "task:42", "slot:7:2026-11-24". */
  id: string
  source: CalendarSource
  /** id događaja, zadatka ili termina rasporeda. */
  sourceId: number | null
  title: string
  /** Cjelodnevno: lokalni datum "2026-11-28"; inače UTC trenutak "…Z". */
  start: string
  /** null za rok s vremenom (rok je trenutak, ne trajanje). */
  end: string | null
  allDay: boolean
  editable: boolean
  courseId: number | null
  /** Boja kolegija (rok, predavanje); vlastiti događaj ima category. */
  color: string | null
  category: EventCategory | null
  kind: ScheduleKind | null
  location: string | null
  status: TaskStatus | null
  isOverdue: boolean | null
  /** Poveznica na događaj u Google Calendaru; samo Google stavke (D58), ostali null. */
  htmlLink: string | null
}

export type CalendarResponse = {
  items: CalendarItem[]
  /**
   * Stanje Google izvora; googleFetchedAtUtc je trenutak kad su prikazani Google događaji dohvaćeni
   * (do 5 min iz cachea, D58), null kad Google nije "ok" (D65).
   */
  sources: { google: GoogleSourceStatus; googleFetchedAtUtc: string | null }
}

/** Raspon lokalnih datuma "yyyy-MM-dd"; "to" nije uključen, najviše 62 dana (D43). */
export type CalendarRange = { from: string; to: string }

export function getCalendar({ from, to }: CalendarRange): Promise<CalendarResponse> {
  return apiGet<CalendarResponse>(`/calendar?from=${from}&to=${to}`)
}
