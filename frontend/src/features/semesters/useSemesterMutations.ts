import { useMutation, useQueryClient } from '@tanstack/react-query'
import {
  createSemester,
  deleteSemester,
  updateSemester,
  type SaveSemesterRequest,
} from './semestersApi'
import { semestersQueryKey } from './useSemesters'

/**
 * Promjene semestara. Nakon svake se popis ponovno dohvaća sa servera (status i redoslijed
 * računa backend), umjesto da se cache ručno popravlja.
 */
export function useSemesterMutations() {
  const queryClient = useQueryClient()
  const refresh = () => queryClient.invalidateQueries({ queryKey: semestersQueryKey })

  return {
    create: useMutation({
      mutationFn: (request: SaveSemesterRequest) => createSemester(request),
      onSuccess: refresh,
    }),
    update: useMutation({
      mutationFn: ({ id, request }: { id: number; request: SaveSemesterRequest }) =>
        updateSemester(id, request),
      onSuccess: refresh,
    }),
    remove: useMutation({ mutationFn: deleteSemester, onSuccess: refresh }),
  }
}
