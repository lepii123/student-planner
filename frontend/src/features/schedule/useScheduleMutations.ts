import { useMutation, useQueryClient } from '@tanstack/react-query'
import { ApiError } from '@/lib/apiClient'
import {
  createScheduleSlot,
  deleteScheduleSlot,
  updateScheduleSlot,
  type SaveScheduleSlotRequest,
} from './scheduleApi'
import { scheduleQueryKey } from './useSchedule'

/**
 * Promjene rasporeda jednog kolegija; nakon svake se raspored ponovno dohvaća. Popis se osvježava
 * i kod 404: termin je obrisan drugdje (npr. u drugoj kartici), pa je prikazani popis zastario.
 */
export function useScheduleMutations(courseId: number) {
  const queryClient = useQueryClient()
  const refresh = () => queryClient.invalidateQueries({ queryKey: scheduleQueryKey(courseId) })
  const refreshIfGone = (error: Error) => {
    if (error instanceof ApiError && error.status === 404) {
      void refresh()
    }
  }

  return {
    create: useMutation({
      mutationFn: (request: SaveScheduleSlotRequest) => createScheduleSlot(courseId, request),
      onSuccess: refresh,
      onError: refreshIfGone,
    }),
    update: useMutation({
      mutationFn: ({ slotId, request }: { slotId: number; request: SaveScheduleSlotRequest }) =>
        updateScheduleSlot(courseId, slotId, request),
      onSuccess: refresh,
      onError: refreshIfGone,
    }),
    remove: useMutation({
      mutationFn: (slotId: number) => deleteScheduleSlot(courseId, slotId),
      onSuccess: refresh,
      onError: refreshIfGone,
    }),
  }
}
