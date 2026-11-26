import { useQuery } from '@tanstack/react-query'
import { getSemesters } from './semestersApi'

export const semestersQueryKey = ['semesters'] as const

/** Svi semestri prijavljenog korisnika; status (tekući, nadolazeći, završen) računa backend. */
export function useSemesters() {
  return useQuery({ queryKey: semestersQueryKey, queryFn: getSemesters })
}
