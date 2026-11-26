import { Navigate, Outlet, useLocation } from 'react-router'
import { ErrorState } from '@/components/shared/ErrorState'
import { PageLoader } from '@/components/shared/PageLoader'
import { useCurrentUser } from '@/features/auth/useCurrentUser'

/**
 * Rute samo za prijavljene. Neprijavljenog šalje na /login i pamti adresu (state.from), pa se
 * nakon prijave vraća točno tamo (PLAN 10.1). Isto se događa kad kolačić istekne usred rada:
 * svaki 401 završava sesiju (lib/session.ts) i ova ruta ga preusmjeri.
 */
export function ProtectedRoute() {
  const { data: user, isPending, isError, refetch } = useCurrentUser()
  const location = useLocation()

  if (isPending) {
    return <PageLoader />
  }
  // Korisnik je poznat: neuspjela pozadinska provjera (npr. kratki prekid servera) ne smije
  // zamijeniti stranicu porukom o grešci i izgubiti ono što je korisnik upisao.
  if (user) {
    return <Outlet />
  }
  if (isError) {
    return (
      <ErrorState
        message="Server trenutno nije dostupan. Pokušaj ponovno za nekoliko trenutaka."
        onRetry={() => refetch()}
      />
    )
  }

  return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />
}
