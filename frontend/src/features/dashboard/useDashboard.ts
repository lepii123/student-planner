import { useQuery } from '@tanstack/react-query'
import { getDashboard } from './dashboardApi'

/** Promjene zadataka osvježavaju i ovo (useTaskMutations); ostalo se osvježi pri otvaranju stranice. */
export const dashboardQueryKey = ['dashboard'] as const

export function useDashboard() {
  return useQuery({ queryKey: dashboardQueryKey, queryFn: getDashboard })
}
