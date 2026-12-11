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
import { dashboardQueryKey } from '@/features/dashboard/useDashboard'
import { tasksQueryKey } from './useTasks'

/**
 * Promjene zadataka. Nakon svake se osvježava sve pod ['tasks']: promjena roka ili statusa
 * mijenja poredak, "hitno" i filtre, pa nije dovoljno zamijeniti jedan zapis u cacheu.
 * I kod 404 (zadatak obrisan drugdje) popis se osvježi, jer je zastario.
 */
export function useTaskMutations() {
  const queryClient = useQueryClient()
  // Dashboard prikazuje hitne zadatke, ispite i produktivnost, pa se osvježava zajedno sa zadacima.
  const refresh = () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: tasksQueryKey }),
      queryClient.invalidateQueries({ queryKey: dashboardQueryKey }),
    ])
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
        // Obrisani detalj se ne smije ponovno dohvaćati (404). Ako je otvoren (brisanje sa
        // stranice zadatka), stranica se još jednom iscrta prije odlaska na popis: da je query
        // uklonjen, useQuery bi napravio novi, prazan i poslao GET. Zato se preskače u
        // osvježavanju, a iz cachea se odmah briše samo ako ga nitko ne prikazuje; inače ga
        // TanStack makne sam kad se stranica zatvori.
        const isDeletedDetail = (queryKey: readonly unknown[]) =>
          queryKey[1] === 'detail' && queryKey[2] === id
        queryClient.removeQueries({ queryKey: [...tasksQueryKey, 'detail', id], type: 'inactive' })
        void queryClient.invalidateQueries({
          queryKey: tasksQueryKey,
          predicate: (query) => !isDeletedDetail(query.queryKey),
        })
        void queryClient.invalidateQueries({ queryKey: dashboardQueryKey })
      },
      onError: refreshIfGone,
    }),
  }
}
