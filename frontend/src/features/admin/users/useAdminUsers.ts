import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { Role } from '@/features/auth/roles'
import type { Paged } from '@/lib/paged'
import {
  changeUserActive,
  changeUserRole,
  getAdminUsers,
  type AdminUser,
  type AdminUserQuery,
} from './adminUsersApi'

/** Sve stranice popisa korisnika su pod ['admin', 'users']. */
export const adminUsersQueryKey = ['admin', 'users'] as const

/** Stranica popisa; dok se učitava druga stranica ili pretraga, ostaje prikazana stara. */
export function useAdminUsers(query: AdminUserQuery) {
  return useQuery({
    queryKey: [...adminUsersQueryKey, query],
    queryFn: () => getAdminUsers(query),
    placeholderData: keepPreviousData,
  })
}

/**
 * Promjena uloge i aktivnosti. Odgovor servera se odmah upiše u svaku učitanu stranicu popisa
 * (red se promijeni bez čekanja), a zatim se popis osvježi (npr. 404: korisnik je nestao).
 */
export function useAdminUserMutations() {
  const queryClient = useQueryClient()
  const replace = (saved: AdminUser) =>
    queryClient.setQueriesData<Paged<AdminUser>>(
      { queryKey: adminUsersQueryKey },
      (page) =>
        page && {
          ...page,
          items: page.items.map((user) => (user.id === saved.id ? saved : user)),
        },
    )
  const refresh = () => queryClient.invalidateQueries({ queryKey: adminUsersQueryKey })

  return {
    changeRole: useMutation({
      mutationFn: ({ id, role }: { id: string; role: Role }) => changeUserRole(id, role),
      onSuccess: replace,
      onSettled: refresh,
    }),
    changeActive: useMutation({
      mutationFn: ({ id, isActive }: { id: string; isActive: boolean }) =>
        changeUserActive(id, isActive),
      onSuccess: replace,
      onSettled: refresh,
    }),
  }
}
