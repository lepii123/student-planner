import { describe, expect, it } from 'vitest'
import { ApiError } from '@/lib/apiClient'
import { loginErrorMessage, registerErrors, waitText } from './authErrorMessages'
import { EMAIL_CHARACTERS_MESSAGE, PASSWORD_RULES_MESSAGE } from './authSchemas'

describe('waitText', () => {
  it.each([
    [300, 'za 5 minuta'], // zaključan račun
    [299, 'za 5 minuta'], // zaokružuje naviše
    [60, 'za 1 minutu'], // rate limit
    [5, 'za 1 minutu'], // nikad "za 0 minuta"
    [125, 'za 3 minute'],
    [null, 'za 5 minuta'], // bez headera: koliko traje zaključavanje
  ])('%s s → %s', (seconds, expected) => {
    expect(waitText(seconds)).toBe(expected)
  })
})

describe('loginErrorMessage', () => {
  it('401 → pogrešan e-mail ili lozinka', () => {
    expect(loginErrorMessage(new ApiError(401))).toBe('Pogrešan e-mail ili lozinka.')
  })

  it('429 → poruka s vremenom iz Retry-After', () => {
    expect(loginErrorMessage(new ApiError(429, undefined, 300))).toBe(
      'Previše neuspjelih pokušaja, pokušaj za 5 minuta.',
    )
  })

  it('mrežna greška ili 500 → općenita poruka', () => {
    expect(loginErrorMessage(new TypeError('Failed to fetch'))).toContain('nije moguća')
    expect(loginErrorMessage(new ApiError(500))).toContain('nije moguća')
  })
})

describe('registerErrors', () => {
  it('409 → poruka uz polje e-mail', () => {
    expect(registerErrors(new ApiError(409))).toEqual({
      fields: { email: 'Ovaj e-mail je već registriran.' },
    })
  })

  it('400 s greškama po poljima → hrvatske poruke uz ta polja', () => {
    const error = new ApiError(400, {
      errors: { Email: ['Email may contain only…'], Password: ['Passwords must…'] },
    })

    expect(registerErrors(error)).toEqual({
      fields: { email: EMAIL_CHARACTERS_MESSAGE, password: PASSWORD_RULES_MESSAGE },
    })
  })

  it('400 bez poznatih polja (npr. nedostaje header) → poruka za formu', () => {
    expect(registerErrors(new ApiError(400)).form).toBe('Provjeri upisane podatke.')
  })

  it('429 → poruka za formu s vremenom', () => {
    expect(registerErrors(new ApiError(429, undefined, 45)).form).toBe(
      'Previše pokušaja, pokušaj za 1 minutu.',
    )
  })
})
