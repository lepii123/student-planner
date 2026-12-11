import { useMutation, useQueryClient } from '@tanstack/react-query'
import { coursesQueryKey } from '@/features/courses/useCourses'
import { setCourseGrade } from './gradesApi'
import { gradesQueryKey } from './useGrades'

/**
 * Promjena ocjene. Server vraća ažurirani kolegij pa se on odmah upiše u cache detalja kolegija;
 * zatim se osvježe pregledi ocjena i samo popis kolegija (exact) — raspored kolegija
 * (['courses', id, 'schedule']) ne ovisi o ocjeni pa se ne dohvaća ponovno.
 */
export function useGradeMutation() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: ({ courseId, finalGrade }: { courseId: number; finalGrade: number | null }) =>
      setCourseGrade(courseId, finalGrade),
    onSuccess: (course) => queryClient.setQueryData([...coursesQueryKey, course.id], course),
    onSettled: () =>
      Promise.all([
        queryClient.invalidateQueries({ queryKey: gradesQueryKey }),
        queryClient.invalidateQueries({ queryKey: coursesQueryKey, exact: true }),
      ]),
  })
}
