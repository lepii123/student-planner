import { format, isSameDay, parseISO } from 'date-fns'
import { hr } from 'date-fns/locale'
import { formatEstimate } from '@/features/tasks/taskDue'
import { pluralize } from '@/lib/pluralize'
import type { CalendarItem } from '@/features/calendar/calendarApi'
import type { WeekDay } from './dashboardApi'

/** Stupac grafa tjedna: kratki naziv dana („pon“), puni datum za oblačić i je li to danas. */
export type WeekBar = { label: string; fullDate: string; completed: number; isToday: boolean }

/** Kratki nazivi dana; tjedan s API-ja uvijek počinje ponedjeljkom (D45, 6.5). */
const WEEKDAY_SHORT = ['pon', 'uto', 'sri', 'čet', 'pet', 'sub', 'ned'] as const

/** Tjedan s API-ja (pon–ned) → stupci grafa. */
export function toWeekBars(week: WeekDay[], today: Date): WeekBar[] {
  return week.map((day, index) => {
    const date = parseISO(day.date)
    return {
      label: WEEKDAY_SHORT[index],
      fullDate: format(date, 'EEEE, d. M.', { locale: hr }),
      completed: day.completed,
      isToday: isSameDay(date, today),
    }
  })
}

/** Za čitač zaslona i opis grafa: „pon 1, uto 0, …“ (boja i visina nisu jedini nositelji, 6.5). */
export function describeWeek(bars: WeekBar[]): string {
  const total = bars.reduce((sum, bar) => sum + bar.completed, 0)
  const days = bars.map((bar) => `${bar.label} ${bar.completed}`).join(', ')
  return `Završenih zadataka ovaj tjedan: ${total} (${days}).`
}

// Oblici uz „od N“ (genitiv): od 1 roka, od 3 roka, od 5 rokova.
const OF_DEADLINES = ['današnjeg roka', 'današnja roka', 'današnjih rokova'] as const
const OF_TASKS = ['zadatka', 'zadatka', 'zadataka'] as const

/** Ispod donuta: „1 od 3 današnja roka gotov“ (7.3). */
export function describeToday(completed: number, total: number): string {
  const done = pluralize(completed, ['gotov', 'gotova', 'gotovo'])
  return `${completed} od ${total} ${pluralize(total, OF_DEADLINES)} ${done}`
}

/** Ispod postotka: „3 od 4 zadatka predana na vrijeme“ (7.3). */
export function describeOnTime(onTime: number, completed: number): string {
  const handedIn = pluralize(onTime, ['predan', 'predana', 'predano'])
  return `${onTime} od ${completed} ${pluralize(completed, OF_TASKS)} ${handedIn} na vrijeme`
}

/** Uz ispit s procjenom: 480 → „~8 h učenja“ (7.4). */
export function studyEstimate(minutes: number): string {
  return `~${formatEstimate(minutes)} učenja`
}

/** Vrijeme stavke u stupcu „Danas“: „Cijeli dan“, „10:00“ (rok) ili „10:15–12:00“, lokalno. */
export function scheduleTime(item: CalendarItem): string {
  if (item.allDay) {
    return 'Cijeli dan'
  }
  const start = format(new Date(item.start), 'HH:mm')
  return item.end ? `${start}–${format(new Date(item.end), 'HH:mm')}` : start
}
