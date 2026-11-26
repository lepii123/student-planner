import { ApiError } from '@/lib/apiClient'
import { pluralize } from '@/lib/pluralize'
import { EMAIL_CHARACTERS_MESSAGE, PASSWORD_RULES_MESSAGE } from './authSchemas'

/**
 * Hrvatske poruke za greške prijave i registracije (D19): bira ih frontend prema statusu i
 * poljima u `errors`; engleski tekst s backenda se ne prikazuje.
 */

const DEFAULT_LOCKOUT_SECONDS = 5 * 60

/** "za 5 minuta" / "za 1 minutu" iz headera Retry-After (D25); bez headera 5 minuta. */
export function waitText(retryAfterSeconds: number | null): string {
  const minutes = Math.max(1, Math.ceil((retryAfterSeconds ?? DEFAULT_LOCKOUT_SECONDS) / 60))
  return `za ${minutes} ${pluralize(minutes, ['minutu', 'minute', 'minuta'])}`
}

export function loginErrorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    switch (error.status) {
      case 401:
        return 'Pogrešan e-mail ili lozinka.'
      case 429:
        return `Previše neuspjelih pokušaja, pokušaj ${waitText(error.retryAfterSeconds)}.`
      case 400:
        return 'Provjeri upisane podatke.'
    }
  }
  return 'Prijava trenutno nije moguća. Pokušaj ponovno kasnije.'
}

/** Polja forme za registraciju, redom kojim su na stranici (prvo s greškom dobiva fokus). */
export const REGISTER_FIELDS = ['displayName', 'email', 'password'] as const

export type RegisterField = (typeof REGISTER_FIELDS)[number]

export type RegisterErrors = {
  /** Poruka uz pojedino polje forme. */
  fields: Partial<Record<RegisterField, string>>
  /** Poruka za cijelu formu (kad se ne odnosi na jedno polje). */
  form?: string
}

// Ključevi u `errors` s backenda (nazivi svojstava DTO-a) → polje forme i hrvatska poruka.
const SERVER_FIELD_MESSAGES: Record<string, [RegisterField, string]> = {
  Email: ['email', EMAIL_CHARACTERS_MESSAGE],
  Password: ['password', PASSWORD_RULES_MESSAGE],
  DisplayName: ['displayName', 'Upiši ime (najviše 100 znakova).'],
}

export function registerErrors(error: unknown): RegisterErrors {
  if (error instanceof ApiError) {
    if (error.status === 409) {
      return { fields: { email: 'Ovaj e-mail je već registriran.' } }
    }
    if (error.status === 429) {
      return { fields: {}, form: `Previše pokušaja, pokušaj ${waitText(error.retryAfterSeconds)}.` }
    }
    if (error.status === 400) {
      const fields: RegisterErrors['fields'] = {}
      for (const key of Object.keys(error.errors)) {
        const mapped = SERVER_FIELD_MESSAGES[key]
        if (mapped) {
          fields[mapped[0]] = mapped[1]
        }
      }
      return Object.keys(fields).length > 0
        ? { fields }
        : { fields, form: 'Provjeri upisane podatke.' }
    }
  }
  return { fields: {}, form: 'Registracija trenutno nije moguća. Pokušaj ponovno kasnije.' }
}
