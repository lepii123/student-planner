import { useQuery } from '@tanstack/react-query'
import { getEvent } from './eventsApi'

/** Detalji događaja (forma za uređivanje: stavka kalendara nema opis). */
export const eventsQueryKey = ['events'] as const

export function useEvent(id: number, enabled = true) {
  return useQuery({
    queryKey: [...eventsQueryKey, id],
    queryFn: () => getEvent(id),
    enabled,
  })
}
