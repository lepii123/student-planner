import { useMutation, useQueryClient } from '@tanstack/react-query'
import { createSubtask, deleteSubtask, updateSubtask, type SaveSubtaskRequest } from './tasksApi'
import { tasksQueryKey } from './useTasks'

/**
 * Promjene podzadataka jednog zadatka. Nakon svake (i nakon greške, npr. 404 jer je podzadatak
 * obrisan u drugoj kartici) osvježava se sve pod ['tasks']: detalj prikazuje popis, a kartica u
 * popisu brojač "2/5". Vraćanje promisea znači da mutacija traje dok ne stignu svježi podaci,
 * pa kvačica ne "skače" natrag na staro stanje.
 */
export function useSubtaskMutations(taskId: number) {
  const queryClient = useQueryClient()
  const refresh = () => queryClient.invalidateQueries({ queryKey: tasksQueryKey })

  return {
    create: useMutation({
      mutationFn: (request: SaveSubtaskRequest) => createSubtask(taskId, request),
      onSettled: refresh,
    }),
    update: useMutation({
      mutationFn: ({ id, request }: { id: number; request: SaveSubtaskRequest }) =>
        updateSubtask(taskId, id, request),
      onSettled: refresh,
    }),
    remove: useMutation({
      mutationFn: (id: number) => deleteSubtask(taskId, id),
      onSettled: refresh,
    }),
  }
}
