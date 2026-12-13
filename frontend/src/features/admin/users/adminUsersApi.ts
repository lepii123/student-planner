import { Roles, type Role } from '@/features/auth/roles'
import { apiGet, apiPatch } from '@/lib/apiClient'
import type { Paged } from '@/lib/paged'

/** Korisnik u administraciji (backend: AdminUserResponse). */
export type AdminUser = {
  id: string
  email: string
  displayName: string
  role: Role
  isActive: boolean
  createdAtUtc: string
}

/** Upit popisa: pretraga ('' = svi) i stranica. */
export type AdminUserQuery = { search: string; page: number }

export const ADMIN_USER_PAGE_SIZE = 20

/** Ista granica kao na backendu (AdminUserFilter.Search). */
export const USER_SEARCH_MAX_LENGTH = 100

/** Redoslijed u izborniku uloge (od najmanje do najviše ovlasti). */
export const ROLE_OPTIONS: readonly Role[] = [Roles.Student, Roles.Editor, Roles.Admin]

const URL = '/admin/users'

/** AdminUserQuery → "?search=ana&page=2&pageSize=20". */
export function adminUserQueryString(query: AdminUserQuery): string {
  const params = new URLSearchParams()
  if (query.search) params.set('search', query.search)
  params.set('page', String(query.page))
  params.set('pageSize', String(ADMIN_USER_PAGE_SIZE))
  return `?${params.toString()}`
}

/** Po imenu, pa e-mailu (D54). */
export function getAdminUsers(query: AdminUserQuery): Promise<Paged<AdminUser>> {
  return apiGet<Paged<AdminUser>>(URL + adminUserQueryString(query))
}

/** Nova uloga zamjenjuje staru; korisnik je odjavljen unutar minute (10.2). */
export function changeUserRole(id: string, role: Role): Promise<AdminUser> {
  return apiPatch<AdminUser>(`${URL}/${encodeURIComponent(id)}/role`, { role })
}

/** Deaktiviran korisnik je odjavljen i ne može se prijaviti; aktivacija to vraća. */
export function changeUserActive(id: string, isActive: boolean): Promise<AdminUser> {
  return apiPatch<AdminUser>(`${URL}/${encodeURIComponent(id)}/active`, { isActive })
}
