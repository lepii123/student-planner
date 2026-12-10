import { describe, expect, it } from 'vitest'
import { eventFormDefaults, toSaveEventRequest } from './eventFormValues'
import type { CalendarEvent } from './eventsApi'

const slot = {
  startDate: '2026-12-15',
  startTime: '19:00',
  endDate: '2026-12-15',
  endTime: '20:30',
}

const saved: CalendarEvent = {
  id: 12,
  courseId: 3,
  courseName: 'Baze podataka',
  courseColor: '#6C5DD3',
  title: 'Učenje',
  description: null,
  category: 'study',
  startAtUtc: '2026-12-15T21:00:00Z',
  endAtUtc: '2026-12-16T00:30:00Z',
  location: 'Knjižnica',
  createdAtUtc: '2026-12-01T10:00:00Z',
  updatedAtUtc: '2026-12-01T10:00:00Z',
}

describe('eventFormDefaults', () => {
  it('novi događaj: odabrani termin, kategorija "osobno"', () => {
    expect(eventFormDefaults({ slot })).toEqual({
      title: '',
      description: '',
      category: 'personal',
      courseId: '',
      location: '',
      ...slot,
    })
  })

  it('postojeći: UTC → lokalno (Zagreb, zimi +1 h), null → prazno', () => {
    expect(eventFormDefaults({ event: saved })).toEqual({
      title: 'Učenje',
      description: '',
      category: 'study',
      courseId: '3',
      location: 'Knjižnica',
      startDate: '2026-12-15',
      startTime: '22:00',
      endDate: '2026-12-16',
      endTime: '01:30',
    })
  })
})

describe('toSaveEventRequest', () => {
  it('lokalno → UTC s "Z", prazno → null', () => {
    expect(toSaveEventRequest({ ...eventFormDefaults({ slot }), title: 'Trening' })).toEqual({
      title: 'Trening',
      description: null,
      category: 'personal',
      startAtUtc: '2026-12-15T18:00:00.000Z',
      endAtUtc: '2026-12-15T19:30:00.000Z',
      courseId: null,
      location: null,
    })
  })

  it('kolegij kao broj', () => {
    expect(toSaveEventRequest(eventFormDefaults({ event: saved })).courseId).toBe(3)
  })
})
