import type { CurrentUser } from './authApi'
import { useCurrentUser } from './useCurrentUser'

/**
 * Prijavljeni korisnik za komponente UNUTAR ProtectedRoute (AppLayout, stranice aplikacije).
 * ProtectedRoute ih prikazuje tek kad korisnik postoji, pa ovdje nikad nije null.
 */
export function useAuthenticatedUser(): CurrentUser {
  const { data: user } = useCurrentUser()
  if (!user) {
    throw new Error('useAuthenticatedUser se smije koristiti samo unutar ProtectedRoute.')
  }
  return user
}
