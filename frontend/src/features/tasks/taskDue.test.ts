import { describe, expect, it } from 'vitest'
import { dueCountdown, formatDue, formatEstimate } from './taskDue'

// Fiksni "danas" (srijeda 14. 1. 2031. u podne), da testovi ne ovise o danu pokretanja.
const TODAY = new Date(2031, 0, 14, 12, 0)

describe('formatDue', () => {
  it('bez vremena prikazuje samo datum', () => {
    expect(formatDue('2031-01-20', null)).toBe('20/01/2031')
  })

  it('s vremenom dodaje "u HH:mm" (bez sekundi s API-ja)', () => {
    expect(formatDue('2031-01-20', '09:15:00')).toBe('20/01/2031 u 09:15')
  })
})

describe('dueCountdown', () => {
  it.each([
    ['2031-01-14', 'danas'],
    ['2031-01-15', 'sutra'],
    ['2031-01-16', 'za 2 dana'],
    ['2031-02-04', 'za 21 dan'],
    ['2031-01-19', 'za 5 dana'],
  ])('otvoren, rok %s → "%s"', (due, expected) => {
    expect(dueCountdown(due, false, TODAY)).toBe(expected)
  })

  it.each([
    ['2031-01-13', 'kasni 1 dan'],
    ['2031-01-11', 'kasni 3 dana'],
    ['2031-01-09', 'kasni 5 dana'],
  ])('kasni (backend), rok %s → "%s"', (due, expected) => {
    expect(dueCountdown(due, true, TODAY)).toBe(expected)
  })

  it('rok danas s prošlim vremenom kasni, ali bez broja dana', () => {
    expect(dueCountdown('2031-01-14', true, TODAY)).toBe('rok je istekao')
  })

  it('o "kasni" odlučuje backend: jučerašnji rok koji (još) nije označen kao kasni je "danas"', () => {
    // Npr. sat preglednika i servera se razlikuju oko ponoći — ne izmišljamo "kasni" na frontendu.
    expect(dueCountdown('2031-01-13', false, TODAY)).toBe('danas')
  })
})

describe('formatEstimate', () => {
  it.each([
    [45, '45 min'],
    [60, '1 h'],
    [90, '1 h 30 min'],
    [600, '10 h'],
  ])('%i → "%s"', (minutes, expected) => {
    expect(formatEstimate(minutes)).toBe(expected)
  })
})
