import type { ScheduleKind, ScheduleRecurrence, ScheduleSlot, Weekday } from './scheduleApi'

// Hrvatski nazivi za vrijednosti iz scheduleApi.ts. Record<…> traži naziv za svaku vrijednost,
// pa TypeScript javi grešku ako se na backendu doda novi dan, vrsta ili učestalost.

export const WEEKDAY_LABELS: Record<Weekday, string> = {
  monday: 'Ponedjeljak',
  tuesday: 'Utorak',
  wednesday: 'Srijeda',
  thursday: 'Četvrtak',
  friday: 'Petak',
  saturday: 'Subota',
  sunday: 'Nedjelja',
}

export const KIND_LABELS: Record<ScheduleKind, string> = {
  lecture: 'Predavanje',
  exercise: 'Vježbe',
  seminar: 'Seminar',
  lab: 'Laboratorij',
}

/** Nazivi u izborniku forme. */
export const RECURRENCE_LABELS: Record<ScheduleRecurrence, string> = {
  weekly: 'Svaki tjedan',
  oddWeeks: 'Neparni tjedni (1., 3., 5. …)',
  evenWeeks: 'Parni tjedni (2., 4., 6. …)',
}

/** Oznaka u retku termina; "svaki tjedan" je uobičajeno, pa se ne prikazuje. */
export const RECURRENCE_BADGES: Record<ScheduleRecurrence, string | null> = {
  weekly: null,
  oddWeeks: 'Neparni tjedni',
  evenWeeks: 'Parni tjedni',
}

/** "10:15:00" (API) ili "10:15" (forma) → "10:15". */
export function formatTime(time: string): string {
  return time.slice(0, 5)
}

/** Kratki opis termina, npr. "Ponedjeljak 10:15–12:00 · Predavanje" (potvrda brisanja). */
export function slotSummary(slot: ScheduleSlot): string {
  return `${WEEKDAY_LABELS[slot.dayOfWeek]} ${formatTime(slot.startTime)}–${formatTime(slot.endTime)} · ${KIND_LABELS[slot.kind]}`
}
