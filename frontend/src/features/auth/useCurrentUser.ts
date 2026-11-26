import { useQuery } from '@tanstack/react-query'
import { queryKeys } from '@/lib/queryKeys'
import { getCurrentUser } from './authApi'

/**
 * Trenutni korisnik. Dohvaća se jednom i dijeli među svim komponentama; prijava ga postavlja
 * (lib/session.ts), a svaki 401 ga briše (lib/queryClient.ts).
 */
export function useCurrentUser() {
  return useQuery({
    queryKey: queryKeys.currentUser,
    queryFn: getCurrentUser,
    staleTime: 5 * 60 * 1000, // 5 min: ne pita server pri svakoj promjeni stranice
    // Bez ponovnih pokušaja: kad server ne radi, javne stranice (GuestRoute) se prikažu odmah,
    // a ProtectedRoute odmah nudi "Pokušaj ponovno", umjesto ~3 s čekanja.
    retry: false,
  })
}
