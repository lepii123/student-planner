import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { calendarQueryKey } from '@/features/calendar/useCalendar'
import {
  disconnected,
  disconnectGoogle,
  getGoogleConnection,
  type GoogleConnection,
} from './googleApi'

export const googleConnectionQueryKey = ['google-connection'] as const

/** Stanje Google veze prijavljenog korisnika. */
export function useGoogleConnection() {
  return useQuery({ queryKey: googleConnectionQueryKey, queryFn: getGoogleConnection })
}

/**
 * Odspajanje. Kartica odmah prikaže "nije povezano" (setQueryData), a kalendar se osvježi da
 * Google događaji nestanu; zatim se stanje potvrdi s backenda.
 */
export function useDisconnectGoogle() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: disconnectGoogle,
    onSuccess: () =>
      queryClient.setQueryData<GoogleConnection>(googleConnectionQueryKey, (current) =>
        current ? disconnected(current) : current,
      ),
    onSettled: () =>
      Promise.all([
        queryClient.invalidateQueries({ queryKey: googleConnectionQueryKey }),
        queryClient.invalidateQueries({ queryKey: calendarQueryKey }),
      ]),
  })
}
