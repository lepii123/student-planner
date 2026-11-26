import { hashKey, MutationCache, QueryCache, QueryClient } from '@tanstack/react-query'
import { ApiError } from './apiClient'
import { queryKeys } from './queryKeys'
import { endSession, removePrivateData } from './session'

const currentUserHash = hashKey(queryKeys.currentUser)

/**
 * Jedan zajednički cache za sve API pozive (TanStack Query).
 *
 * Globalno pravilo za 401 (PLAN 10.1, D26): kad bilo koji poziv dobije 401 (kolačić je istekao ili
 * je korisnik deaktiviran), sesija se završava: korisnik postaje null i privatni podaci se brišu.
 * ProtectedRoute tada preusmjerava na /login i pamti stranicu na koju se korisnik vraća.
 * (401 stiže i na krivu lozinku pri prijavi; korisnik je tada već null, pa to nema učinka.)
 */
function handleError(error: unknown) {
  if (error instanceof ApiError && error.status === 401) {
    endSession(queryClient)
  }
}

export const queryClient = new QueryClient({
  queryCache: new QueryCache({
    onError: handleError,
    // /auth/me na 401 ne baca grešku nego vraća null (features/auth/authApi.ts); i tada je sesija
    // gotova, pa se privatni podaci brišu kao i kod svakog drugog 401.
    onSuccess: (data, query) => {
      if (data === null && query.queryHash === currentUserHash) {
        removePrivateData(queryClient)
      }
    },
  }),
  mutationCache: new MutationCache({ onError: handleError }),
  defaultOptions: {
    queries: {
      // Greške klijenta (4xx) se ne ponavljaju — ponovni pokušaj ih ne bi popravio.
      retry: (failureCount, error) =>
        !(error instanceof ApiError && error.status < 500) && failureCount < 2,
    },
  },
})
