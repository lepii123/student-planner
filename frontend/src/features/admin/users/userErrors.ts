import { ApiError } from '@/lib/apiClient'

/**
 * Razlozi 409 s backenda (UserAdminRules). Ne prikazuju se; po njima se bira hrvatska poruka (D19).
 * Nepoznat razlog 409 dobiva općenitu poruku koja pokriva oba pravila.
 */
const SELF_DETAILS = ['You cannot change your own role.', 'You cannot deactivate yourself.']
const LAST_ADMIN_DETAIL = 'There must always be at least one active admin.'

/** Poruka za neuspjelu promjenu uloge ili aktivnosti. */
export function changeUserError(error: unknown): string {
  if (!(error instanceof ApiError)) {
    return 'Promjena nije uspjela. Pokušaj ponovno.'
  }
  switch (error.status) {
    case 409:
      if (error.detail && SELF_DETAILS.includes(error.detail)) {
        return 'Ne možeš mijenjati vlastiti račun.'
      }
      if (error.detail === LAST_ADMIN_DETAIL) {
        return 'U sustavu mora ostati barem jedan aktivan Admin.'
      }
      return 'Promjena nije dopuštena: vlastiti račun ne možeš mijenjati, a mora ostati barem jedan aktivan Admin.'
    case 404:
      return 'Korisnik više ne postoji. Popis je osvježen.'
    case 400:
      // Samo greška uz Role je o ulozi; ostali 400 (npr. tijelo zahtjeva) dobivaju općenitu poruku.
      return error.errors.Role ? 'Uloga nije ispravna.' : 'Promjena nije uspjela. Pokušaj ponovno.'
    default:
      return 'Promjena nije uspjela. Pokušaj ponovno.'
  }
}
