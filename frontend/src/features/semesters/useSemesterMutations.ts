import { useMutation, useQueryClient } from '@tanstack/react-query'
import { coursesQueryKey } from '@/features/courses/useCourses'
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
  // Brisanje semestra briše i njegove kolegije (D34), pa se osvježavaju i kolegiji.
  const refreshWithCourses = () =>
    Promise.all([refresh(), queryClient.invalidateQueries({ queryKey: coursesQueryKey })])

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
    remove: useMutation({ mutationFn: deleteSemester, onSuccess: refreshWithCourses }),
  }
}
