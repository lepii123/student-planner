import type { Notice } from '@/components/shared/FormAlert'
import { PASSWORD_RULES_MESSAGE } from '@/features/auth/authSchemas'
import { ApiError } from '@/lib/apiClient'
import { SAME_PASSWORD_MESSAGE, type PasswordValues } from './passwordSchema'

/**
 * Serverov tekst za novu lozinku jednaku trenutnoj (AuthService.SamePasswordMessage). Ključ je isti
 * kao za pravila lozinke (`NewPassword`), pa se slučaj prepoznaje po tekstu, kao 409 kod korisnika.
 */
const SERVER_SAME_PASSWORD = 'must be different from the current password'

export type PasswordErrors = {
  /** Poruka uz polje forme. */
  fields: Partial<Record<keyof PasswordValues, string>>
  /** Poruka za cijelu formu. */
  form?: Notice
}

/** Greška promjene lozinke → hrvatska poruka uz polje ili za cijelu formu (D19, D65). */
export function passwordErrors(error: unknown): PasswordErrors {
  if (error instanceof ApiError && error.status === 400) {
    if (error.errors.CurrentPassword) {
      return { fields: { currentPassword: 'Trenutna lozinka nije točna.' } }
    }
    if (error.errors.NewPassword) {
      const same = error.errors.NewPassword.some((m) => m.includes(SERVER_SAME_PASSWORD))
      return { fields: { newPassword: same ? SAME_PASSWORD_MESSAGE : PASSWORD_RULES_MESSAGE } }
    }
  }
  if (error instanceof ApiError && error.status === 429) {
    return {
      fields: {},
      form: { variant: 'error', text: 'Previše pokušaja. Pričekaj minutu pa pokušaj ponovno.' },
    }
  }
  if (error instanceof ApiError && error.status === 409) {
    return {
      fields: {},
      form: {
        variant: 'error',
        text: 'Račun je u međuvremenu promijenjen. Osvježi stranicu i pokušaj ponovno.',
      },
    }
  }
  return {
    fields: {},
    form: { variant: 'error', text: 'Promjena lozinke nije uspjela. Pokušaj ponovno.' },
  }
}
