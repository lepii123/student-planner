/**
 * Ključevi TanStack Query cachea koje koristi više dijelova aplikacije.
 * Sve pod "auth" je stanje sesije; sve ostalo su privatni podaci prijavljenog korisnika.
 */
export const SESSION_SCOPE = 'auth'

export const queryKeys = {
  /** Trenutni korisnik (null = nitko nije prijavljen). */
  currentUser: [SESSION_SCOPE, 'me'] as const,
}
