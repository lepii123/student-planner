import { describe, expect, it } from 'vitest'
import type { ScheduleSlot } from './scheduleApi'
import { shiftedEnd, suggestedSlot, TIME_OPTIONS, timeOptionsWith } from './scheduleTimes'

describe('TIME_OPTIONS', () => {
  it('od 00:00 do 23:45 u koracima od 15 minuta, 24-satni oblik', () => {
    expect(TIME_OPTIONS).toHaveLength(96)
    expect(TIME_OPTIONS[0]).toBe('00:00')
    expect(TIME_OPTIONS).toContain('08:15')
    expect(TIME_OPTIONS).toContain('13:30')
    expect(TIME_OPTIONS.at(-1)).toBe('23:45')
  })
})

describe('timeOptionsWith', () => {
  it('vrijeme izvan koraka (npr. upisano kroz API) se doda na pravo mjesto', () => {
    const options = timeOptionsWith('10:10')
    expect(options).toHaveLength(97)
    expect(options.slice(options.indexOf('10:00'), options.indexOf('10:00') + 3)).toEqual([
      '10:00',
      '10:10',
      '10:15',
    ])
  })

  it('vrijeme u koraku ne mijenja popis', () => {
    expect(timeOptionsWith('10:15')).toBe(TIME_OPTIONS)
  })
})

describe('shiftedEnd', () => {
  it('pomak početka zadržava trajanje', () => {
    expect(shiftedEnd('10:15', '12:00', '12:15')).toBe('14:00')
    expect(shiftedEnd('10:15', '12:00', '08:00')).toBe('09:45')
  })

  it('kraj nakon 23:45 → ostaje stari kraj (forma javi grešku)', () => {
    expect(shiftedEnd('10:00', '12:00', '23:00')).toBe('12:00')
  })

  it('neispravan stari raspon (kraj prije početka) → ostaje stari kraj', () => {
    expect(shiftedEnd('12:00', '10:00', '13:00')).toBe('10:00')
  })
})

function slot(
  id: number,
  dayOfWeek: ScheduleSlot['dayOfWeek'],
  startTime: string,
  endTime: string,
) {
  const result: ScheduleSlot = {
    id,
    courseId: 1,
    dayOfWeek,
    startTime,
    endTime,
    kind: 'lecture',
    recurrence: 'weekly',
    location: null,
  }
  return result
}

describe('suggestedSlot', () => {
  it('bez termina → ponedjeljak 08:00–09:30 (1,5 h)', () => {
    expect(suggestedSlot([])).toEqual({
      dayOfWeek: 'monday',
      startTime: '08:00',
      endTime: '09:30',
    })
  })

  it('nastavlja se na prethodni termin: isti dan, od njegova kraja, 1,5 h', () => {
    expect(suggestedSlot([slot(1, 'monday', '09:30:00', '11:00:00')])).toEqual({
      dayOfWeek: 'monday',
      startTime: '11:00',
      endTime: '12:30',
    })
  })

  it('nastavlja se na zadnje dodani (najveći id), ne na zadnji u tjednu', () => {
    const slots = [
      slot(1, 'monday', '08:00:00', '09:30:00'),
      slot(3, 'wednesday', '10:00:00', '11:30:00'),
      slot(2, 'friday', '12:00:00', '13:30:00'),
    ]
    expect(suggestedSlot(slots)).toEqual({
      dayOfWeek: 'wednesday',
      startTime: '11:30',
      endTime: '13:00',
    })
  })

  it('kraj bi prešao 23:45 → ponedjeljak 08:00–09:30', () => {
    expect(suggestedSlot([slot(1, 'friday', '20:00:00', '22:30:00')])).toEqual({
      dayOfWeek: 'monday',
      startTime: '08:00',
      endTime: '09:30',
    })
  })
})
