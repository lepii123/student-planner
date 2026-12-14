import { format, isSameDay } from 'date-fns'
import { addDaysToIsoDate, formatDate, formatDateRange, formatDateTime } from '@/lib/dates'
import type { CalendarItem } from './calendarApi'

/**
 * Vrijeme Google događaja za detalje (lokalno): "14/12/2026 10:00 – 11:00", preko ponoći
 * "14/12/2026 22:00 – 15/12/2026 01:00", cjelodnevni "14/12/2026" ili "14/12/2026 – 16/12/2026".
 * Cjelodnevni kraj s backenda je dan nakon zadnjeg dana (D58), pa se za prikaz oduzima dan.
 */
export function googleEventWhen(item: CalendarItem): string {
  if (item.allDay) {
    const lastDay = item.end ? addDaysToIsoDate(item.end, -1) : item.start
    return lastDay > item.start ? formatDateRange(item.start, lastDay) : formatDate(item.start)
  }

  const start = formatDateTime(item.start)
  if (!item.end) {
    return start
  }
  const end = new Date(item.end)
  return isSameDay(new Date(item.start), end)
    ? `${start} – ${format(end, 'HH:mm')}`
    : `${start} – ${formatDateTime(item.end)}`
}

/**
 * Poveznica "Otvori u Google Calendaru" samo za https adrese (D60): htmlLink dolazi iz vanjskog
 * izvora, pa se ne vjeruje slijepo (npr. javascript: ili http:); inače gumba nema.
 */
export function googleEventLink(item: CalendarItem): string | null {
  if (!item.htmlLink) {
    return null
  }
  try {
    return new URL(item.htmlLink).protocol === 'https:' ? item.htmlLink : null
  } catch {
    return null
  }
}
