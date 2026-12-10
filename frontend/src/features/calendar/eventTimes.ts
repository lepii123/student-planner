import { addDays, addHours, format, parseISO, startOfHour } from 'date-fns'

/**
 * Vrijeme događaja u formi je lokalno (datum "yyyy-MM-dd" + vrijeme "HH:mm" u zoni preglednika),
 * a API prima i vraća UTC trenutke (D42). Pretvorba je samo ovdje.
 */

/** Najdulje trajanje događaja (D42). */
export const MAX_EVENT_DAYS = 14
export const MAX_EVENT_MS = MAX_EVENT_DAYS * 24 * 60 * 60 * 1000

/** Lokalni datum i vrijeme forme (bez dijela). */
export type LocalSlot = { startDate: string; startTime: string; endDate: string; endTime: string }

/** "2026-12-15" + "18:00" → Date u lokalnoj zoni (parseISO bez zone = lokalno vrijeme). */
export function localDateTime(date: string, time: string): Date {
  return parseISO(`${date}T${time}`)
}

/** Lokalni datum i vrijeme → UTC za API: "2026-12-15T17:00:00.000Z" (zimi u Zagrebu). */
export function toUtcIso(date: string, time: string): string {
  return localDateTime(date, time).toISOString()
}

/** Date → dijelovi forme u lokalnoj zoni. */
export function toLocalParts(value: Date): { date: string; time: string } {
  return { date: format(value, 'yyyy-MM-dd'), time: format(value, 'HH:mm') }
}

/** UTC trenutak s API-ja ("…Z") → dijelovi forme u lokalnoj zoni. */
export function fromUtcIso(utc: string): { date: string; time: string } {
  return toLocalParts(new Date(utc))
}

function slot(start: Date, end: Date): LocalSlot {
  const s = toLocalParts(start)
  const e = toLocalParts(end)
  return { startDate: s.date, startTime: s.time, endDate: e.date, endTime: e.time }
}

/** Gumb "Novi događaj": od idućeg punog sata, 1 h. */
export function defaultSlot(now: Date): LocalSlot {
  const start = addHours(startOfHour(now), 1)
  return slot(start, addHours(start, 1))
}

/**
 * Odabir mišem u kalendaru (FullCalendar "select"): s vremenom točno taj raspon; cjelodnevni
 * (dan ili više dana u mjesečnom prikazu) od 09:00 prvog do 10:00 zadnjeg dana. FullCalendar
 * kraj cjelodnevnog odabira daje kao ponoć idućeg dana (nije uključen), pa se oduzima dan.
 */
export function slotFromSelection(start: Date, end: Date, allDay: boolean): LocalSlot {
  if (!allDay) {
    return slot(start, end)
  }
  const lastDay = addDays(end, -1)
  return {
    startDate: toLocalParts(start).date,
    startTime: '09:00',
    endDate: toLocalParts(lastDay).date,
    endTime: '10:00',
  }
}

/**
 * Novi kraj kad se promijeni početak: trajanje ostaje isto (kao kod rasporeda, D36). Trajanje se
 * računa na satu (zidno vrijeme), ne u stvarnim satima: događaj 20:00–08:00 preko noći prelaska na
 * ljetno vrijeme ostaje 20:00–08:00 i kad se pomakne. Ako stari raspon nije ispravan (kraj prije
 * početka), kraj se ne dira, a forma javi grešku.
 */
export function shiftedEnd(
  old: LocalSlot,
  newStartDate: string,
  newStartTime: string,
): { endDate: string; endTime: string } {
  const duration = wallClock(old.endDate, old.endTime) - wallClock(old.startDate, old.startTime)
  if (!(duration > 0)) {
    return { endDate: old.endDate, endTime: old.endTime }
  }
  // "…Z" samo da se računa bez zone; dijelovi se zato čitaju iz ISO teksta, ne lokalno.
  const end = new Date(wallClock(newStartDate, newStartTime) + duration).toISOString()
  return { endDate: end.slice(0, 10), endTime: end.slice(11, 16) }
}

/** Lokalni datum i vrijeme kao broj milisekundi bez zone (sat na zidu, bez pomaka za ljetno vrijeme). */
function wallClock(date: string, time: string): number {
  return Date.parse(`${date}T${time}:00Z`)
}
