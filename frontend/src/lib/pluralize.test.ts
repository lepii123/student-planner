import { describe, expect, it } from 'vitest'
import { pluralize } from './pluralize'

const MINUTES = ['minutu', 'minute', 'minuta'] as const

describe('pluralize', () => {
  it.each([1, 21, 31, 101])('%i → jednina (minutu)', (count) => {
    expect(pluralize(count, MINUTES)).toBe('minutu')
  })

  it.each([2, 3, 4, 22, 24, 102])('%i → minute', (count) => {
    expect(pluralize(count, MINUTES)).toBe('minute')
  })

  it.each([0, 5, 10, 11, 12, 14, 15, 20, 25, 111, 112])('%i → minuta', (count) => {
    expect(pluralize(count, MINUTES)).toBe('minuta')
  })
})
