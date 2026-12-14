import { describe, expect, it } from 'vitest'
import { ApiError } from '@/lib/apiClient'
import { profileErrors } from './profileErrors'

function apiError(status: number, errors: Record<string, string[]> = {}) {
  return new ApiError(status, { title: 'Error', status, errors })
}

describe('profileErrors', () => {
  it('400 uz polja vraća hrvatske poruke uz ta polja', () => {
    expect(profileErrors(apiError(400, { DisplayName: ['x'], TimeZoneId: ['y'] }))).toEqual({
      fields: {
        displayName: 'Upiši ime (najviše 100 znakova).',
        timeZoneId: 'Server ne prepoznaje ovu vremensku zonu. Odaberi drugu.',
      },
    })
  })

  it('409 (istovremeno spremanje) traži osvježavanje', () => {
    expect(profileErrors(apiError(409)).form?.text).toBe(
      'Profil je u međuvremenu promijenjen. Osvježi stranicu i pokušaj ponovno.',
    )
  })

  it('400 bez poznatog polja, 500 i mrežna greška su poruka za cijelu formu', () => {
    const form = { variant: 'error', text: 'Spremanje nije uspjelo. Pokušaj ponovno.' }
    expect(profileErrors(apiError(400, { Other: ['x'] }))).toEqual({ fields: {}, form })
    expect(profileErrors(apiError(500))).toEqual({ fields: {}, form })
    expect(profileErrors(new TypeError('Failed to fetch'))).toEqual({ fields: {}, form })
  })
})
