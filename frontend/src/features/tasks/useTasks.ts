import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getTask, getTasks, type TaskQuery } from './tasksApi'

/** Sve pod ['tasks'] (popisi i detalji) osvježava se nakon svake promjene zadatka. */
export const tasksQueryKey = ['tasks'] as const

/**
 * Stranica zadataka za filtre. keepPreviousData: dok se učitava druga stranica ili filtar,
 * ostaje prikazan stari popis (bez treptanja učitavanja).
 */
export function useTasks(query: TaskQuery) {
  return useQuery({
    queryKey: [...tasksQueryKey, 'list', query],
    queryFn: () => getTasks(query),
    placeholderData: keepPreviousData,
  })
}

/** Jedan zadatak sa svim poljima (forma za uređivanje, detalj u 3.6b). */
export function useTask(id: number, enabled = true) {
  return useQuery({
    queryKey: [...tasksQueryKey, 'detail', id],
    queryFn: () => getTask(id),
    enabled,
  })
}
