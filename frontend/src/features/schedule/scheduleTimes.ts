import type { ScheduleSlot, Weekday } from './scheduleApi'

/** Korak izbornika vremena (D36): termini fakulteta su na četvrt sata. */
const STEP_MINUTES = 15
const LAST_MINUTE = 23 * 60 + 45

/** Zadani termin (D36): dva školska sata od 45 min = 1,5 h, od 8:00. */
const DEFAULT_START = '08:00'
const DEFAULT_DURATION_MINUTES = 90

function toMinutes(time: string): number {
  const [hours, minutes] = time.split(':').map(Number)
  return hours * 60 + minutes
}

function toTime(totalMinutes: number): string {
  const hours = Math.floor(totalMinutes / 60)
  const minutes = totalMinutes % 60
  return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}`
}

/** Sva vremena od 00:00 do 23:45 u koracima od 15 min ("HH:mm", 24-satni oblik). */
export const TIME_OPTIONS: string[] = Array.from(
  { length: LAST_MINUTE / STEP_MINUTES + 1 },
  (_, index) => toTime(index * STEP_MINUTES),
)

/**
 * Vremena za izbornik. Ako postojeći termin ima vrijeme izvan koraka (npr. 10:10 upisano
 * kroz API), i ono je ponuđeno, da se uređivanjem ne izgubi.
 */
export function timeOptionsWith(value: string): string[] {
  return value === '' || TIME_OPTIONS.includes(value)
    ? TIME_OPTIONS
    : [...TIME_OPTIONS, value].sort()
}

/**
 * Novi kraj kad se promijeni početak: trajanje termina ostaje isto (10:15–12:00 → 12:15–14:00).
 * Ako bi kraj prešao ponoć, ostaje stari kraj, a forma javi grešku.
 */
export function shiftedEnd(oldStart: string, oldEnd: string, newStart: string): string {
  const duration = toMinutes(oldEnd) - toMinutes(oldStart)
  const newEnd = toMinutes(newStart) + duration
  return duration > 0 && newEnd <= LAST_MINUTE ? toTime(newEnd) : oldEnd
}

export type SlotSuggestion = { dayOfWeek: Weekday; startTime: string; endTime: string }

/**
 * Prijedlog za novi termin: nastavlja se na zadnje dodani (isti dan, početak = njegov kraj,
 * 1,5 h). Zadnje dodani ima najveći id — popis je poredan po danu, ne po unosu. Bez termina,
 * ili ako bi kraj prešao 23:45, predlaže ponedjeljak 08:00–09:30.
 */
export function suggestedSlot(slots: ScheduleSlot[]): SlotSuggestion {
  const fallback: SlotSuggestion = {
    dayOfWeek: 'monday',
    startTime: DEFAULT_START,
    endTime: toTime(toMinutes(DEFAULT_START) + DEFAULT_DURATION_MINUTES),
  }
  if (slots.length === 0) {
    return fallback
  }

  const last = slots.reduce((latest, slot) => (slot.id > latest.id ? slot : latest))
  const start = last.endTime.slice(0, 5)
  const end = toMinutes(start) + DEFAULT_DURATION_MINUTES
  return end <= LAST_MINUTE
    ? { dayOfWeek: last.dayOfWeek, startTime: start, endTime: toTime(end) }
    : fallback
}
