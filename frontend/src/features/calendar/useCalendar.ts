import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getCalendar, type CalendarRange } from './calendarApi'

/** Sve pod ['calendar'] osvježava se nakon svake promjene događaja. */
export const calendarQueryKey = ['calendar'] as const

/**
 * Stavke za prikazani raspon (tjedan ili mjesec). null dok FullCalendar ne javi raspon.
 * keepPreviousData: pri prelasku na idući tjedan stari ostaje vidljiv dok se novi ne učita.
 */
export function useCalendar(range: CalendarRange | null) {
  return useQuery({
    queryKey: [...calendarQueryKey, range?.from, range?.to],
    queryFn: () => getCalendar(range!),
    enabled: range !== null,
    placeholderData: keepPreviousData,
  })
}
