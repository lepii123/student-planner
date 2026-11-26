import { describe, expect, it } from 'vitest'
import { initials } from './initials'

describe('initials', () => {
  it.each([
    ['Ana Anić', 'AA'],
    ['ana', 'A'],
    ['  Ivan   Ivić Horvat ', 'II'], // najviše dva slova, višak razmaka ne smeta
    ['čedo šimić', 'ČŠ'],
    ['😀 Ana', '😀A'], // emoji se ne raspolovi
    ['', '?'],
    ['   ', '?'],
  ])('%j → %s', (name, expected) => {
    expect(initials(name)).toBe(expected)
  })
})
