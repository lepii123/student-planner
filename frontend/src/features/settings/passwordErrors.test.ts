import { describe, expect, it } from 'vitest'
import { ApiError } from '@/lib/apiClient'
import { passwordErrors } from './passwordErrors'

const api = (status: number, errors?: Record<string, string[]>) =>
  new ApiError(status, { status, errors })

describe('passwordErrors', () => {
  it('kriva trenutna lozinka → uz polje trenutne', () => {
    expect(passwordErrors(api(400, { CurrentPassword: ['x'] })).fields).toEqual({
      currentPassword: 'Trenutna lozinka nije točna.',
    })
  })

  it('nova ne zadovoljava pravila → uz polje nove', () => {
    expect(passwordErrors(api(400, { NewPassword: ['x'] })).fields.newPassword).toMatch(
      /najmanje 8/,
    )
  })

  it('nova ista kao trenutna (server) → zasebna poruka, ne pravila', () => {
    const error = api(400, {
      NewPassword: ['New password must be different from the current password.'],
    })
    expect(passwordErrors(error).fields.newPassword).toBe(
      'Nova lozinka mora biti drukčija od trenutne.',
    )
  })

  it.each([429, 409, 500])('%s → poruka za cijelu formu', (status) => {
    const result = passwordErrors(api(status))
    expect(result.fields).toEqual({})
    expect(result.form?.variant).toBe('error')
  })
})
