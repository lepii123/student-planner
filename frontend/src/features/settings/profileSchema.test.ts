import { describe, expect, it } from 'vitest'
import { profileSchema } from './profileSchema'

describe('profileSchema', () => {
  it('ime se skraćuje, zona ostaje', () => {
    expect(profileSchema.parse({ displayName: '  Ana  ', timeZoneId: 'Europe/Zagreb' })).toEqual({
      displayName: 'Ana',
      timeZoneId: 'Europe/Zagreb',
    })
  })

  it('prazno ili predugo ime i prazna zona su greške uz polje', () => {
    const result = profileSchema.safeParse({ displayName: '   ', timeZoneId: '' })
    expect(result.error?.issues.map((issue) => [issue.path[0], issue.message])).toEqual([
      ['displayName', 'Upiši ime.'],
      ['timeZoneId', 'Odaberi vremensku zonu.'],
    ])
    expect(
      profileSchema.safeParse({ displayName: 'a'.repeat(101), timeZoneId: 'UTC' }).success,
    ).toBe(false)
  })
})
