import { describe, expect, it } from 'vitest'
import { browserTimeZone, timeZoneOptions, zoneOffset } from './timeZones'

const WINTER = new Date('2026-12-14T12:00:00Z')
const SUMMER = new Date('2026-07-14T12:00:00Z')

describe('browserTimeZone', () => {
  it('čita zonu preglednika (testovi rade u Europe/Zagreb)', () => {
    expect(browserTimeZone()).toBe('Europe/Zagreb')
  })
})

describe('zoneOffset', () => {
  it('pomak ovisi o ljetnom vremenu', () => {
    expect(zoneOffset('Europe/Zagreb', WINTER)).toBe('GMT+1')
    expect(zoneOffset('Europe/Zagreb', SUMMER)).toBe('GMT+2')
    expect(zoneOffset('America/New_York', WINTER)).toBe('GMT-5')
  })

  it('nepoznata zona nema pomak', () => {
    expect(zoneOffset('Mars/Olympus_Mons', WINTER)).toBe('')
  })
})

describe('timeZoneOptions', () => {
  it('kratak popis s gradom i pomakom, Zagreb prvi', () => {
    const options = timeZoneOptions('Europe/Zagreb', 'Europe/Zagreb', WINTER)

    expect(options[0]).toEqual({ value: 'Europe/Zagreb', label: 'Zagreb (GMT+1)' })
    expect(options.map((option) => option.value)).toContain('UTC')
    expect(new Set(options.map((option) => option.value)).size).toBe(options.length)
  })

  it('zona profila i zona računala koje nisu na popisu dodaju se na kraj', () => {
    const options = timeZoneOptions('Asia/Kolkata', 'America/Toronto', WINTER)

    expect(options.slice(-2)).toEqual([
      { value: 'Asia/Kolkata', label: 'Asia/Kolkata (GMT+5:30)' },
      { value: 'America/Toronto', label: 'America/Toronto (GMT-5)' },
    ])
  })

  it('ista dodatna zona dodaje se samo jednom', () => {
    const base = timeZoneOptions('Europe/Zagreb', 'Europe/Zagreb', WINTER).length

    expect(timeZoneOptions('Asia/Kolkata', 'Asia/Kolkata', WINTER)).toHaveLength(base + 1)
  })
})
