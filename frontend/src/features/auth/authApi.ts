import { apiGet, apiPost, apiPut, ApiError } from '@/lib/apiClient'
import type { Role } from './roles'

/** Odgovor GET /auth/me, login i register (backend: Dtos/Auth/MeResponse.cs). */
export type CurrentUser = {
  id: string
  email: string
  displayName: string
  role: Role
  timeZoneId: string
}

export type LoginRequest = { email: string; password: string }

export type RegisterRequest = { email: string; password: string; displayName: string }

/** Tijelo PUT /auth/me (D61): samo ime i vremenska zona (IANA, npr. "Europe/Zagreb"). */
export type UpdateProfileRequest = { displayName: string; timeZoneId: string }

/** Trenutni korisnik, ili null ako nitko nije prijavljen (401 ovdje nije greška). */
export async function getCurrentUser(): Promise<CurrentUser | null> {
  try {
    return await apiGet<CurrentUser>('/auth/me')
  } catch (error) {
    if (error instanceof ApiError && error.status === 401) {
      return null
    }
    throw error
  }
}

export function login(request: LoginRequest): Promise<CurrentUser> {
  return apiPost<CurrentUser>('/auth/login', request)
}

export function register(request: RegisterRequest): Promise<CurrentUser> {
  return apiPost<CurrentUser>('/auth/register', request)
}

export function updateProfile(request: UpdateProfileRequest): Promise<CurrentUser> {
  return apiPut<CurrentUser>('/auth/me', request)
}

/** Tijelo PUT /auth/me/password (D65). */
export type ChangePasswordRequest = { currentPassword: string; newPassword: string }

/** Promjena lozinke: 204, a server odmah odjavljuje (kolačić se briše) i ostale sesije (D65). */
export function changePassword(request: ChangePasswordRequest): Promise<void> {
  return apiPut<void>('/auth/me/password', request)
}

export function logout(): Promise<void> {
  return apiPost<void>('/auth/logout')
}
