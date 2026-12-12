import { addDays, format, parseISO } from 'date-fns'

/**
 * Lokalni datumi (DateOnly na backendu) putuju kao tekst "yyyy-MM-dd". parseISO taj oblik tumači
 * kao lokalni dan (ne UTC), pa se datum nikad ne pomiče zbog vremenske zone.
 * Prikaz korisniku je dd/MM/yyyy (D30).
 */

/** "2026-11-03" → "03/11/2026" */
export function formatDate(isoDate: string): string {
  return format(parseISO(isoDate), 'dd/MM/yyyy')
}

/** "03/11/2026 – 23/11/2026" */
export function formatDateRange(startIsoDate: string, endIsoDate: string): string {
  return `${formatDate(startIsoDate)} – ${formatDate(endIsoDate)}`
}

/** Date (npr. iz kalendara) → "yyyy-MM-dd" za API. */
export function toIsoDate(date: Date): string {
  return format(date, 'yyyy-MM-dd')
}

/** "yyyy-MM-dd" → Date (lokalna ponoć tog dana), npr. za kalendar. */
export function fromIsoDate(isoDate: string): Date {
  return parseISO(isoDate)
}

/** "2026-10-05" + 111 → "2027-01-24" */
export function addDaysToIsoDate(isoDate: string, days: number): string {
  return toIsoDate(addDays(parseISO(isoDate), days))
}

/**
 * Trenutak s backenda (UTC, "…Z", D27) → lokalni datum i vrijeme preglednika: "05/12/2026 14:30".
 * Za razliku od rokova, ovdje se zona MORA primijeniti: Date pretvori UTC u lokalno vrijeme.
 */
export function formatDateTime(utcInstant: string): string {
  return format(new Date(utcInstant), 'dd/MM/yyyy HH:mm')
}

/**
 * Trenutak s backenda (UTC) → lokalni datum preglednika bez vremena: "05/12/2026" (npr. datum
 * objave obavijesti). Objava u 00:30 po lokalnom vremenu je već sljedeći dan, kao i u formatDateTime.
 */
export function formatInstantDate(utcInstant: string): string {
  return format(new Date(utcInstant), 'dd/MM/yyyy')
}
