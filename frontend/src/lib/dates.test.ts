import { describe, expect, it } from 'vitest'
import { addDaysToIsoDate, formatDate, formatDateRange, fromIsoDate, toIsoDate } from './dates'

describe('formatDate', () => {
  it.each([
    ['2026-11-03', '03/11/2026'],
    ['2027-02-28', '28/02/2027'],
    ['2026-12-31', '31/12/2026'], // zadnji dan godine ostaje isti (bez pomaka zbog zone)
    ['2027-01-01', '01/01/2027'],
  ])('%s → %s', (iso, expected) => {
    expect(formatDate(iso)).toBe(expected)
  })
})

describe('formatDateRange', () => {
  it('spaja dva datuma crticom', () => {
    expect(formatDateRange('2026-11-03', '2026-11-23')).toBe('03/11/2026 – 23/11/2026')
  })
})

describe('toIsoDate / fromIsoDate', () => {
  it('putuju u oba smjera bez pomaka', () => {
    expect(toIsoDate(fromIsoDate('2026-03-29'))).toBe('2026-03-29') // dan prelaska na ljetno vrijeme
  })
})

describe('addDaysToIsoDate', () => {
  it.each([
    ['2026-10-05', 111, '2027-01-24'], // 16 tjedana
    ['2028-02-28', 1, '2028-02-29'], // prijestupna godina
    ['2026-12-31', 1, '2027-01-01'],
  ])('%s + %i → %s', (iso, days, expected) => {
    expect(addDaysToIsoDate(iso, days)).toBe(expected)
  })
})
