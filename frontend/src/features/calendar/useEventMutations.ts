import { useMutation, useQueryClient } from '@tanstack/react-query'
import { ApiError } from '@/lib/apiClient'
import { createEvent, deleteEvent, updateEvent, type SaveEventRequest } from './eventsApi'
import { calendarQueryKey } from './useCalendar'
import { eventsQueryKey } from './useEvents'

/**
 * Promjene vlastitih događaja. Nakon uspjeha osvježava se kalendar (i detalji izmijenjenog
 * događaja); nakon greške samo kod 404, jer to znači da je događaj obrisan drugdje.
 */
export function useEventMutations() {
  const queryClient = useQueryClient()
  const refreshCalendar = () => queryClient.invalidateQueries({ queryKey: calendarQueryKey })
  const refreshIfGone = (error: Error) => {
    if (error instanceof ApiError && error.status === 404) {
      void refreshCalendar()
      void queryClient.invalidateQueries({ queryKey: eventsQueryKey })
    }
  }

  return {
    create: useMutation({
      mutationFn: (request: SaveEventRequest) => createEvent(request),
      onSuccess: () => void refreshCalendar(),
    }),
    update: useMutation({
      mutationFn: ({ id, request }: { id: number; request: SaveEventRequest }) =>
        updateEvent(id, request),
      onSuccess: (saved) => {
        queryClient.setQueryData([...eventsQueryKey, saved.id], saved)
        void refreshCalendar()
      },
      onError: refreshIfGone,
    }),
    remove: useMutation({
      mutationFn: (id: number) => deleteEvent(id),
      // Detalj obrisanog se ne dira: prozor ga još prikazuje, a nakon zatvaranja ga cache sam ukloni.
      // Ne invalidira se, jer bi ponovno dohvaćanje vratilo 404.
      onSuccess: () => void refreshCalendar(),
      onError: refreshIfGone,
    }),
  }
}
