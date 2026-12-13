import { describe, expect, it } from 'vitest'
import { ApiError } from '@/lib/apiClient'
import { changeUserError } from './userErrors'

const conflict = (detail?: string) => new ApiError(409, { status: 409, detail })

describe('changeUserError', () => {
  it.each(['You cannot change your own role.', 'You cannot deactivate yourself.'])(
    '409 "%s" → vlastiti račun',
    (detail) => {
      expect(changeUserError(conflict(detail))).toBe('Ne možeš mijenjati vlastiti račun.')
    },
  )

  it('409 zadnji aktivni Admin', () => {
    expect(changeUserError(conflict('There must always be at least one active admin.'))).toBe(
      'U sustavu mora ostati barem jedan aktivan Admin.',
    )
  })

  it('409 bez poznatog razloga → poruka za oba pravila', () => {
    expect(changeUserError(conflict())).toContain('barem jedan aktivan Admin')
  })

  it('404, 400 i ostalo', () => {
    expect(changeUserError(new ApiError(404))).toContain('više ne postoji')
    expect(changeUserError(new ApiError(400, { errors: { Role: ['x'] } }))).toBe(
      'Uloga nije ispravna.',
    )
    expect(changeUserError(new ApiError(400))).toBe('Promjena nije uspjela. Pokušaj ponovno.')
    expect(changeUserError(new TypeError('Failed to fetch'))).toContain('Pokušaj ponovno')
  })
})
