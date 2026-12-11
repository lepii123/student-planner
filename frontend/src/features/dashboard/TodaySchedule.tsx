import { format } from 'date-fns'
import { useId } from 'react'
import { hr } from 'date-fns/locale'
import { Link } from 'react-router'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import type { CalendarItem } from '@/features/calendar/calendarApi'
import { TodayScheduleItem } from './TodayScheduleItem'

type TodayScheduleProps = {
  items: CalendarItem[]
  now: Date
}

/**
 * Desni stupac „Danas“ (6.2): rokovi, predavanja i događaji današnjeg dana redom kao u kalendaru
 * (D43, D45). Jednostavan popis umjesto FullCalendara, da je čitljiv u uskom stupcu (D46).
 */
export function TodaySchedule({ items, now }: TodayScheduleProps) {
  const titleId = useId()
  return (
    <Card className="shadow-sm ring-0" role="region" aria-labelledby={titleId}>
      <CardHeader>
        {/* Pravi naslov (CardTitle je div), da ga čitač zaslona nađe među naslovima. */}
        <CardTitle>
          <h2 id={titleId}>Danas</h2>
        </CardTitle>
        <p className="text-sm text-muted-foreground">
          {format(now, 'EEEE, d. MMMM', { locale: hr })}
        </p>
      </CardHeader>
      <CardContent className="flex flex-col gap-1">
        {items.length === 0 ? (
          <p className="text-sm text-muted-foreground">
            Danas nemaš predavanja, događaja ni rokova.
          </p>
        ) : (
          <ul className="flex flex-col gap-1">
            {items.map((item) => (
              <li key={item.id}>
                <TodayScheduleItem item={item} />
              </li>
            ))}
          </ul>
        )}
        <Link to="/app/calendar" className="mt-2 text-sm font-medium text-primary hover:underline">
          Otvori kalendar
        </Link>
      </CardContent>
    </Card>
  )
}
