import { useQuery } from '@tanstack/react-query'
import { coursesQueryKey } from '@/features/courses/useCourses'
import { getSchedule } from './scheduleApi'

/** Ključ je ispod ['courses', id], pa brisanje kolegija iz cachea makne i njegov raspored. */
export const scheduleQueryKey = (courseId: number) =>
  [...coursesQueryKey, courseId, 'schedule'] as const

/** Raspored jednog kolegija (stranica kolegija). */
export function useSchedule(courseId: number) {
  return useQuery({ queryKey: scheduleQueryKey(courseId), queryFn: () => getSchedule(courseId) })
}
