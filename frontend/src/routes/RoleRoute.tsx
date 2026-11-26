import { Outlet } from 'react-router'
import { ForbiddenPage } from '@/components/shared/ForbiddenPage'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import type { Role } from '@/features/auth/roles'

/**
 * Rute samo za određene uloge (unutar ProtectedRoute). Bez uloge: stranica "Nemaš pristup".
 * Ovo je samo prikaz — pravu zaštitu radi backend ([Authorize(Roles = …)] vraća 403).
 */
export function RoleRoute({ roles }: { roles: readonly Role[] }) {
  const user = useAuthenticatedUser()

  return roles.includes(user.role) ? <Outlet /> : <ForbiddenPage />
}
