import { Flag } from 'lucide-react'
import type { CalendarItem } from './calendarApi'
import { itemDescription } from './calendarItems'
import { cn } from '@/lib/utils'

/** Pruge predavanja (6.1): svjetlije dijagonale preko boje kolegija. */
const LECTURE_STRIPES =
  'repeating-linear-gradient(135deg, rgb(255 255 255 / 0.25) 0 6px, transparent 6px 12px)'

type CalendarItemContentProps = {
  item: CalendarItem
  /** Naslov iz FullCalendara (predavanje već ima oznaku vrste, calendarItems). */
  title: string
  /** Vrijeme koje FullCalendar ispiše za stavku, npr. "10:15 - 12:00"; prazno za cjelodnevne. */
  timeText: string
}

/**
 * Izgled jedne stavke prema izvoru (6.1): predavanje prugasto, rok sa zastavicom (prekrižen kad je
 * završen, s oznakom "Kasni"), događaj u boji kategorije, Google siv s oznakom "G" (D60).
 * Puni opis je u title za oblačić i u skrivenom tekstu za čitač zaslona; vidljivi dijelovi su mu
 * skriveni da se ne čitaju dvaput.
 */
export function CalendarItemContent({ item, title, timeText }: CalendarItemContentProps) {
  const completed = item.source === 'deadline' && item.status === 'completed'

  return (
    <div
      title={itemDescription(item)}
      className="flex h-full w-full flex-col overflow-hidden px-1 py-0.5 text-xs leading-tight"
      style={item.source === 'lecture' ? { backgroundImage: LECTURE_STRIPES } : undefined}
    >
      <span className="sr-only">
        {itemDescription(item)}
        {timeText && `, ${timeText}`}
      </span>
      <span aria-hidden className="flex min-w-0 items-center gap-1 font-medium">
        {item.source === 'deadline' && <Flag className="size-3 shrink-0" aria-hidden />}
        {item.source === 'google' && (
          <span className="shrink-0 rounded bg-white px-1 text-[10px] font-bold text-slate-600">
            G
          </span>
        )}
        {item.isOverdue && (
          <span className="shrink-0 rounded bg-white px-1 text-[10px] font-semibold text-destructive">
            Kasni
          </span>
        )}
        <span className={cn('truncate', completed && 'line-through')}>{title}</span>
      </span>
      {timeText && (
        <span aria-hidden className="truncate opacity-90">
          {timeText}
        </span>
      )}
      {item.location && (
        <span aria-hidden className="truncate opacity-90">
          {item.location}
        </span>
      )}
    </div>
  )
}
