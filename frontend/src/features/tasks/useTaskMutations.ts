import { useMutation, useQueryClient } from '@tanstack/react-query'
import { ApiError } from '@/lib/apiClient'
import {
  changeTaskStatus,
  createTask,
  deleteTask,
  updateTask,
  type CreateTaskRequest,
  type SaveTaskRequest,
  type TaskStatus,
} from './tasksApi'
import { tasksQueryKey } from './useTasks'

/**
 * Promjene zadataka. Nakon svake se osvježava sve pod ['tasks']: promjena roka ili statusa
 * mijenja poredak, "hitno" i filtre, pa nije dovoljno zamijeniti jedan zapis u cacheu.
 * I kod 404 (zadatak obrisan drugdje) popis se osvježi, jer je zastario.
 */
export function useTaskMutations() {
  const queryClient = useQueryClient()
  const refresh = () => queryClient.invalidateQueries({ queryKey: tasksQueryKey })
  const refreshIfGone = (error: Error) => {
    if (error instanceof ApiError && error.status === 404) {
      void refresh()
    }
  }

  return {
    create: useMutation({
      mutationFn: (request: CreateTaskRequest) => createTask(request),
      onSuccess: refresh,
    }),
    update: useMutation({
      mutationFn: ({ id, request }: { id: number; request: SaveTaskRequest }) =>
        updateTask(id, request),
      onSuccess: refresh,
      onError: refreshIfGone,
    }),
    changeStatus: useMutation({
      mutationFn: ({ id, status }: { id: number; status: TaskStatus }) =>
        changeTaskStatus(id, status),
      onSuccess: refresh,
      onError: refreshIfGone,
    }),
    remove: useMutation({
      mutationFn: (id: number) => deleteTask(id),
      onSuccess: (_, id) => {
        // Obrisani detalj se makne odmah, da ga osvježavanje ne pokuša dohvatiti (404).
        queryClient.removeQueries({ queryKey: [...tasksQueryKey, 'detail', id] })
        void refresh()
      },
      onError: refreshIfGone,
    }),
  }
}
