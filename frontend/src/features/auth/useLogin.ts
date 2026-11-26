import { useMutation, useQueryClient } from '@tanstack/react-query'
import { startSession } from '@/lib/session'
import { login } from './authApi'

/** Prijava. Nakon uspjeha korisnik ulazi u cache, a GuestRoute ga sam preusmjerava u aplikaciju. */
export function useLogin() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: login,
    onSuccess: (user) => startSession(queryClient, user),
  })
}
