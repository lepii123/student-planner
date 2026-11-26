import { Navigate, Outlet, useLocation } from 'react-router'
import { PageLoader } from '@/components/shared/PageLoader'
import { useCurrentUser } from '@/features/auth/useCurrentUser'
import { readStateString } from '@/lib/locationState'

/**
 * Rute za neprijavljene (početna, prijava, registracija). Prijavljenog korisnika šalje u
 * aplikaciju — i odmah nakon uspješne prijave, na stranicu s koje je došao (state.from).
 */
export function GuestRoute() {
  const { data: user, isPending } = useCurrentUser()
  const location = useLocation()

  if (isPending) {
    return <PageLoader />
  }
  if (user) {
    return <Navigate to={readStateString(location.state, 'from') ?? '/app'} replace />
  }

  // I kad server nije dostupan (greška pri provjeri), prikazuju se javne stranice.
  return <Outlet />
}
