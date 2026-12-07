import { describe, expect, it } from 'vitest'
import { WEEKDAYS, type ScheduleSlot } from './scheduleApi'
import { formatTime, slotSummary, WEEKDAY_LABELS } from './scheduleLabels'

describe('scheduleLabels', () => {
  it('tjedan počinje ponedjeljkom i ima svih 7 dana', () => {
    expect(WEEKDAYS.map((day) => WEEKDAY_LABELS[day])).toEqual([
      'Ponedjeljak',
      'Utorak',
      'Srijeda',
      'Četvrtak',
      'Petak',
      'Subota',
      'Nedjelja',
    ])
  })

  it('formatTime skraćuje vrijeme s API-ja na sate i minute', () => {
    expect(formatTime('08:15:00')).toBe('08:15')
    expect(formatTime('08:15')).toBe('08:15')
  })

  it('slotSummary opisuje termin za potvrdu brisanja', () => {
    const slot: ScheduleSlot = {
      id: 1,
      courseId: 1,
      dayOfWeek: 'wednesday',
      startTime: '10:15:00',
      endTime: '12:00:00',
      kind: 'exercise',
      recurrence: 'evenWeeks',
      location: 'D-101',
    }
    expect(slotSummary(slot)).toBe('Srijeda 10:15–12:00 · Vježbe')
  })
})
