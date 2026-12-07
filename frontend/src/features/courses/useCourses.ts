import { useQuery } from '@tanstack/react-query'
import { getCourse, getCourses } from './coursesApi'

export const coursesQueryKey = ['courses'] as const

/** Svi kolegiji korisnika. */
export function useCourses() {
  return useQuery({ queryKey: coursesQueryKey, queryFn: getCourses })
}

/**
 * Jedan kolegij (stranica kolegija). Ključ je ispod ['courses'], pa ga osvježi svaka promjena
 * kolegija. enabled=false: za neispravan id iz adrese (npr. /app/courses/abc) se ništa ne šalje.
 */
export function useCourse(id: number, enabled = true) {
  return useQuery({ queryKey: [...coursesQueryKey, id], queryFn: () => getCourse(id), enabled })
}
