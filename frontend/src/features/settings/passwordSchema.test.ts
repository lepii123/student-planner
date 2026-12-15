import { describe, expect, it } from 'vitest'
import { passwordSchema } from './passwordSchema'

const valid = {
  currentPassword: 'staralozinka1',
  newPassword: 'novalozinka2',
  confirmPassword: 'novalozinka2',
}

function firstError(values: typeof valid, field: keyof typeof valid) {
  const result = passwordSchema.safeParse(values)
  return result.success ? undefined : result.error.issues.find((i) => i.path[0] === field)?.message
}

describe('passwordSchema', () => {
  it('ispravne vrijednosti prolaze', () => {
    expect(passwordSchema.safeParse(valid).success).toBe(true)
  })

  it('trenutna lozinka je obavezna', () => {
    expect(firstError({ ...valid, currentPassword: '' }, 'currentPassword')).toBe(
      'Upiši trenutnu lozinku.',
    )
  })

  it.each(['kratka1', 'lozinkaaa', '12345678'])('nova %s → pravila lozinke', (password) => {
    expect(
      firstError({ ...valid, newPassword: password, confirmPassword: password }, 'newPassword'),
    ).toMatch(/najmanje 8 znakova/)
  })

  it('ponovljena se mora podudarati', () => {
    expect(firstError({ ...valid, confirmPassword: 'drugalozinka3' }, 'confirmPassword')).toBe(
      'Lozinke se ne podudaraju.',
    )
  })

  it('nova mora biti drukčija od trenutne', () => {
    const same = {
      currentPassword: 'istalozinka1',
      newPassword: 'istalozinka1',
      confirmPassword: 'istalozinka1',
    }
    expect(firstError(same, 'newPassword')).toBe('Nova lozinka mora biti drukčija od trenutne.')
  })
})
