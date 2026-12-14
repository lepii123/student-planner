import { useMutation, useQueryClient } from '@tanstack/react-query'
import { updateProfile, type CurrentUser } from '@/features/auth/authApi'
import { queryKeys } from '@/lib/queryKeys'
import { refreshPrivateData } from '@/lib/session'

/**
 * Spremanje profila (D61). Odgovor je novi trenutni korisnik, pa se ime u izborniku odmah
 * promijeni. Promjena zone mijenja "danas", "kasni" i kalendar, pa se tada ponovno dohvaćaju
 * svi privatni podaci.
 */
export function useUpdateProfile() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: updateProfile,
    onSuccess: (user) => {
      const previous = queryClient.getQueryData<CurrentUser | null>(queryKeys.currentUser)
      queryClient.setQueryData(queryKeys.currentUser, user)
      if (previous?.timeZoneId !== user.timeZoneId) {
        return refreshPrivateData(queryClient)
      }
    },
  })
}
