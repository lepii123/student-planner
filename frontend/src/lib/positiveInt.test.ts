import { describe, expect, it } from 'vitest'
import { parsePositiveInt } from './positiveInt'

describe('parsePositiveInt', () => {
  it.each([
    ['1', 1],
    ['42', 42],
    ['007', 7],
    ['2147483647', 2147483647],
  ])('%s → %d', (value, expected) => {
    expect(parsePositiveInt(value)).toBe(expected)
  })

  it.each([undefined, null, '', 'abc', '1.5', '-3', '+3', '0', '1e3', ' 5', '0x10', '2147483648'])(
    '%s → undefined',
    (value) => {
      expect(parsePositiveInt(value)).toBeUndefined()
    },
  )

  it('poštuje zadanu gornju granicu', () => {
    expect(parsePositiveInt('1000', 1000)).toBe(1000)
    expect(parsePositiveInt('1001', 1000)).toBeUndefined()
  })
})
