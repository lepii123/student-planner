import { describe, expect, it } from 'vitest'
import { EMAIL_CHARACTERS_MESSAGE, PASSWORD_RULES_MESSAGE, registerSchema } from './authSchemas'

const valid = {
  displayName: 'Ana Anić',
  email: 'ana@primjer.hr',
  password: 'lozinka123',
  confirmPassword: 'lozinka123',
}

/** Prva poruka greške za polje (to je ona koju forma prikazuje). */
function firstError(values: typeof valid, field: keyof typeof valid): string | undefined {
  const result = registerSchema.safeParse(values)
  return result.success ? undefined : result.error.issues.find((i) => i.path[0] === field)?.message
}

describe('registerSchema', () => {
  it('ispravni podaci prolaze; e-mail i ime se obrezuju', () => {
    const result = registerSchema.parse({
      ...valid,
      email: '  ana@primjer.hr ',
      displayName: ' Ana ',
    })

    expect(result.email).toBe('ana@primjer.hr')
    expect(result.displayName).toBe('Ana')
  })

  it.each(['ana.anić@primjer.hr', 'šime@primjer.hr', 'ana žž@primjer.hr'])(
    'e-mail %s → poruka o dopuštenim znakovima (D24)',
    (email) => {
      expect(firstError({ ...valid, email }, 'email')).toBe(EMAIL_CHARACTERS_MESSAGE)
    },
  )

  it('e-mail bez @ → poruka o ispravnom e-mailu', () => {
    expect(firstError({ ...valid, email: 'ana.primjer.hr' }, 'email')).toContain('ispravan e-mail')
  })

  it.each(['kratka1', 'lozinkaaa', '12345678'])('lozinka %s → pravila lozinke', (password) => {
    expect(firstError({ ...valid, password, confirmPassword: password }, 'password')).toBe(
      PASSWORD_RULES_MESSAGE,
    )
  })

  it('lozinka s hrvatskim slovom je ispravna', () => {
    expect(
      firstError({ ...valid, password: '1234567č', confirmPassword: '1234567č' }, 'password'),
    ).toBeUndefined()
  })

  it('različite lozinke → greška uz polje "Ponovi lozinku"', () => {
    expect(firstError({ ...valid, confirmPassword: 'drukcija123' }, 'confirmPassword')).toBe(
      'Lozinke se ne podudaraju.',
    )
  })
})
