import { useMutation, useQueryClient } from '@tanstack/react-query'
import { gradesQueryKey } from '@/features/grades/useGrades'
import { semestersQueryKey } from '@/features/semesters/useSemesters'
import { tasksQueryKey } from '@/features/tasks/useTasks'
import { createCourse, deleteCourse, updateCourse, type SaveCourseRequest } from './coursesApi'
import { coursesQueryKey } from './useCourses'

/**
 * Promjene kolegija. Nakon svake se ponovno dohvaćaju kolegiji i semestri (semestar prikazuje
 * broj kolegija u potvrdi brisanja, D34) te zadaci (prikazuju naziv i boju kolegija; brisanje
 * kolegija zadacima postavlja CourseId = null, D37) i pregled ocjena (naziv, ECTS, semestar).
 */
export function useCourseMutations() {
  const queryClient = useQueryClient()
  // Osvježavanje ide u pozadini (bez čekanja): stranica kolegija nakon brisanja odmah preusmjerava,
  // umjesto da prvo dočeka ponovno dohvaćanje (koje bi na trenutak prikazalo "Kolegij ne postoji").
  const refresh = () => {
    void queryClient.invalidateQueries({ queryKey: coursesQueryKey })
    void queryClient.invalidateQueries({ queryKey: semestersQueryKey })
    void queryClient.invalidateQueries({ queryKey: tasksQueryKey })
    void queryClient.invalidateQueries({ queryKey: gradesQueryKey })
  }

  return {
    create: useMutation({
      mutationFn: (request: SaveCourseRequest) => createCourse(request),
      onSuccess: refresh,
    }),
    update: useMutation({
      mutationFn: ({ id, request }: { id: number; request: SaveCourseRequest }) =>
        updateCourse(id, request),
      onSuccess: refresh,
    }),
    remove: useMutation({
      mutationFn: deleteCourse,
      onSuccess: (_, id) => {
        // Obrisani kolegij (i njegov raspored, ključ ['courses', id, 'schedule']) odmah se makne
        // iz cachea, da ga osvježavanje ne pokuša dohvatiti (404). Popis ['courses'] ostaje.
        queryClient.removeQueries({ queryKey: [...coursesQueryKey, id] })
        refresh()
      },
    }),
  }
}
