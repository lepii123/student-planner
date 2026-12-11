import { useMutation, useQueryClient } from '@tanstack/react-query'
import { coursesQueryKey } from '@/features/courses/useCourses'
import { gradesQueryKey } from '@/features/grades/useGrades'
import { tasksQueryKey } from '@/features/tasks/useTasks'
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
  // Pregled ocjena prikazuje naziv semestra i njime je grupiran, pa se osvježava uz svaku promjenu.
  const refresh = () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: semestersQueryKey }),
      queryClient.invalidateQueries({ queryKey: gradesQueryKey }),
    ])
  // Brisanje semestra briše i njegove kolegije (D34), pa se osvježavaju i kolegiji te zadaci
  // (njihov CourseId postaje null, D37).
  const refreshWithCourses = () =>
    Promise.all([
      refresh(),
      queryClient.invalidateQueries({ queryKey: coursesQueryKey }),
      queryClient.invalidateQueries({ queryKey: tasksQueryKey }),
    ])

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
