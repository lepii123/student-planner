import type { QueryClient } from '@tanstack/react-query'
import { queryKeys, SESSION_SCOPE } from './queryKeys'

/** Briše privatne podatke iz cachea (zadatke, kolegije…), a stanje sesije ostavlja. */
export function removePrivateData(queryClient: QueryClient) {
  queryClient.removeQueries({ predicate: (query) => query.queryKey[0] !== SESSION_SCOPE })
}

/**
 * Ponovno dohvaća privatne podatke koji su u cacheu (npr. nakon promjene vremenske zone, o kojoj
 * ovise "danas", "kasni" i kalendar, D61); stanje sesije ne dira.
 */
export function refreshPrivateData(queryClient: QueryClient) {
  return queryClient.invalidateQueries({
    predicate: (query) => query.queryKey[0] !== SESSION_SCOPE,
  })
}

/**
 * Nakon prijave: prvo se brišu podaci eventualnog prethodnog korisnika (da ih novi ne vidi ni
 * na trenutak), pa se upisuje novi korisnik. GuestRoute tada preusmjerava u aplikaciju.
 */
export function startSession<TUser>(queryClient: QueryClient, user: TUser) {
  removePrivateData(queryClient)
  queryClient.setQueryData(queryKeys.currentUser, user)
}

/**
 * Kad sesija istekne (401): prvo se korisnik postavlja na null — postojeći zapis se mijenja, pa
 * ProtectedRoute odmah dobije obavijest i preusmjeri na /login — zatim se brišu privatni podaci.
 */
export function endSession(queryClient: QueryClient) {
  queryClient.setQueryData(queryKeys.currentUser, null)
  removePrivateData(queryClient)
}
