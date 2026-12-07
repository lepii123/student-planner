import { differenceInCalendarDays, parseISO } from 'date-fns'
import { formatDate } from '@/lib/dates'
import { pluralize } from '@/lib/pluralize'
import { formatTime } from '@/features/schedule/scheduleLabels'

const DAY_FORMS = ['dan', 'dana', 'dana'] as const

/** Rok za prikaz: "20/01/2031" ili "20/01/2031 u 09:15" (D30). */
export function formatDue(dueDate: string, dueTime: string | null): string {
  return dueTime ? `${formatDate(dueDate)} u ${formatTime(dueTime)}` : formatDate(dueDate)
}

/**
 * Koliko je do roka, za otvoreni zadatak: "danas", "sutra", "za 5 dana", "kasni 2 dana".
 * Je li zadatak zakasnio odlučuje backend (isOverdue, 7.1/7.2) — ovdje se samo broje dani za tekst.
 * Rok danas s prošlim vremenom kasni, ali dana još nema: "rok je istekao".
 */
export function dueCountdown(dueDate: string, isOverdue: boolean, today: Date): string {
  const days = differenceInCalendarDays(parseISO(dueDate), today)

  if (isOverdue) {
    const late = Math.max(-days, 0)
    return late === 0 ? 'rok je istekao' : `kasni ${late} ${pluralize(late, DAY_FORMS)}`
  }
  if (days <= 0) return 'danas' // ni "kasni" ni prošlo: rok je danas (ili se sat razlikuje od servera)
  if (days === 1) return 'sutra'
  return `za ${days} ${pluralize(days, DAY_FORMS)}`
}

/** Procjena trajanja: 45 → "45 min", 90 → "1 h 30 min", 120 → "2 h". */
export function formatEstimate(minutes: number): string {
  const hours = Math.floor(minutes / 60)
  const rest = minutes % 60
  if (hours === 0) return `${rest} min`
  return rest === 0 ? `${hours} h` : `${hours} h ${rest} min`
}
