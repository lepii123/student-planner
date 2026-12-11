import { Flag } from 'lucide-react'
import { Link } from 'react-router'
import type { CalendarItem } from '@/features/calendar/calendarApi'
import { itemColor, itemDescription, itemLink, itemTitle } from '@/features/calendar/calendarItems'
import { cn } from '@/lib/utils'
import { scheduleTime } from './dashboardFormat'
import { BACK_TO_DASHBOARD } from './dashboardLinks'

/**
 * Jedna stavka stupca „Danas“: traka u boji kao u kalendaru (6.1), vrijeme, naslov i mjesto.
 * Rok vodi na zadatak, predavanje na kolegij, vlastiti događaj na kalendar (tamo je forma).
 */
export function TodayScheduleItem({ item }: { item: CalendarItem }) {
  const completed = item.source === 'deadline' && item.status === 'completed'

  return (
    <Link
      to={itemLink(item) ?? '/app/calendar'}
      state={BACK_TO_DASHBOARD}
      className="flex gap-3 rounded-lg p-2 hover:bg-muted"
    >
      <span className="sr-only">
        {scheduleTime(item)}, {itemDescription(item)}
      </span>
      <span
        aria-hidden
        className="w-1 shrink-0 rounded-full"
        style={{ backgroundColor: itemColor(item) }}
      />
      {/* Vrijeme iznad naslova: u uskom stupcu naslov tako dobije cijelu širinu. */}
      <span aria-hidden className="flex min-w-0 flex-col">
        <span className="text-xs text-muted-foreground tabular-nums">{scheduleTime(item)}</span>
        <span className={cn('flex items-center gap-1 font-medium', completed && 'line-through')}>
          {item.source === 'deadline' && <Flag className="size-3.5 shrink-0" />}
          <span className="break-words">{itemTitle(item)}</span>
        </span>
        {item.location && <span className="text-sm text-muted-foreground">{item.location}</span>}
        {item.isOverdue && <span className="text-sm font-medium text-destructive">Kasni</span>}
      </span>
    </Link>
  )
}
