import { describe, expect, it } from 'vitest'
import { readStateString } from './locationState'

describe('readStateString', () => {
  it('vraća tekst kad postoji', () => {
    expect(readStateString({ from: '/app/tasks' }, 'from')).toBe('/app/tasks')
  })

  it.each([null, undefined, 'tekst', 42, {}, { from: 42 }, { from: null }])(
    'za %j vraća undefined',
    (state) => {
      expect(readStateString(state, 'from')).toBeUndefined()
    },
  )
})
