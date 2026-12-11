import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getGradeSummary } from './gradesApi'

/** Sve pod ['grades'] osvježava se nakon promjene ocjene (useGradeMutation). */
export const gradesQueryKey = ['grades'] as const

/**
 * Pregled ocjena; pri promjeni semestra stari ostaje vidljiv dok se novi ne učita.
 * enabled=false dok se ne zna koji je semestar odabran (čeka se popis semestara).
 */
export function useGradeSummary(semesterId: number | null, enabled = true) {
  return useQuery({
    queryKey: [...gradesQueryKey, semesterId ?? 'all'],
    queryFn: () => getGradeSummary(semesterId),
    placeholderData: keepPreviousData,
    enabled,
  })
}
