import { describe, expect, it } from 'vitest'
import { DARK_TEXT, LIGHT_TEXT, readableTextColor } from './colors'

describe('readableTextColor', () => {
  it.each([
    ['#6C5DD3', LIGHT_TEXT], // ljubičasta: bijeli 5.1 : 1, tamni 3.2 : 1
    ['#64748B', LIGHT_TEXT], // siva
    ['#3B82F6', DARK_TEXT], // plava: bijeli samo 3.7 : 1, tamni 4.3 : 1
    ['#F97316', DARK_TEXT], // narančasta
    ['#0EA5E9', DARK_TEXT], // svijetloplava
    ['#EAB308', DARK_TEXT], // žuta
    ['#22C55E', DARK_TEXT], // zelena
    ['#FFFFFF', DARK_TEXT],
    ['#000000', LIGHT_TEXT],
  ])('%s → %s', (background, expected) => {
    expect(readableTextColor(background)).toBe(expected)
  })
})
