import type { Notice } from '@/components/shared/FormAlert'
import { ApiError } from '@/lib/apiClient'
import type { ProfileValues } from './profileSchema'

export type ProfileErrors = {
  /** Poruka uz polje forme. */
  fields: Partial<Record<keyof ProfileValues, string>>
  /** Poruka za cijelu formu. */
  form?: Notice
}

// Ključevi u `errors` s backenda → polje forme i hrvatska poruka (D19).
const SERVER_FIELD_MESSAGES: Record<string, [keyof ProfileValues, string]> = {
  DisplayName: ['displayName', 'Upiši ime (najviše 100 znakova).'],
  TimeZoneId: ['timeZoneId', 'Server ne prepoznaje ovu vremensku zonu. Odaberi drugu.'],
}

/** Greška spremanja profila → poruke uz polja ili za cijelu formu (401 rješava apiClient). */
export function profileErrors(error: unknown): ProfileErrors {
  if (error instanceof ApiError && error.status === 409) {
    return {
      fields: {},
      form: {
        variant: 'error',
        text: 'Profil je u međuvremenu promijenjen. Osvježi stranicu i pokušaj ponovno.',
      },
    }
  }
  if (error instanceof ApiError && error.status === 400) {
    const fields: ProfileErrors['fields'] = {}
    for (const key of Object.keys(error.errors)) {
      const mapped = SERVER_FIELD_MESSAGES[key]
      if (mapped) {
        fields[mapped[0]] = mapped[1]
      }
    }
    if (Object.keys(fields).length > 0) {
      return { fields }
    }
  }
  return {
    fields: {},
    form: { variant: 'error', text: 'Spremanje nije uspjelo. Pokušaj ponovno.' },
  }
}
