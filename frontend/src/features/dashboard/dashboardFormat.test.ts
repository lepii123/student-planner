import { describe, expect, it } from 'vitest'
import type { CalendarItem } from '@/features/calendar/calendarApi'
import {
  describeOnTime,
  describeToday,
  describeWeek,
  scheduleTime,
  studyEstimate,
  toWeekBars,
} from './dashboardFormat'

const week = [
  { date: '2026-12-07', completed: 1 },
  { date: '2026-12-08', completed: 0 },
  { date: '2026-12-09', completed: 2 },
  { date: '2026-12-10', completed: 0 },
  { date: '2026-12-11', completed: 0 },
  { date: '2026-12-12', completed: 0 },
  { date: '2026-12-13', completed: 0 },
]

describe('toWeekBars', () => {
  it('hrvatski kratki nazivi dana i današnji dan', () => {
    const bars = toWeekBars(week, new Date(2026, 11, 9, 15, 30))

    expect(bars.map((bar) => bar.label)).toEqual(['pon', 'uto', 'sri', 'čet', 'pet', 'sub', 'ned'])
    expect(bars.map((bar) => bar.isToday)).toEqual([false, false, true, false, false, false, false])
    expect(bars[2]).toMatchObject({ fullDate: 'srijeda, 9. 12.', completed: 2 })
  })
})

describe('describeWeek', () => {
  it('ukupno i po danima, za čitač zaslona', () => {
    const bars = toWeekBars(week, new Date(2026, 11, 9))

    expect(describeWeek(bars)).toBe(
      'Završenih zadataka ovaj tjedan: 3 (pon 1, uto 0, sri 2, čet 0, pet 0, sub 0, ned 0).',
    )
  })
})

describe('describeToday', () => {
  it.each([
    [1, 3, '1 od 3 današnja roka gotov'],
    [0, 1, '0 od 1 današnjeg roka gotovo'],
    [2, 5, '2 od 5 današnjih rokova gotova'],
  ])('%i od %i → %s', (completed, total, expected) => {
    expect(describeToday(completed, total)).toBe(expected)
  })
})

describe('describeOnTime', () => {
  it.each([
    [3, 4, '3 od 4 zadatka predana na vrijeme'],
    [1, 1, '1 od 1 zadatka predan na vrijeme'],
    [5, 12, '5 od 12 zadataka predano na vrijeme'],
  ])('%i od %i → %s', (onTime, completed, expected) => {
    expect(describeOnTime(onTime, completed)).toBe(expected)
  })
})

describe('studyEstimate', () => {
  it('procjena kao tekst', () => {
    expect(studyEstimate(480)).toBe('~8 h učenja')
    expect(studyEstimate(90)).toBe('~1 h 30 min učenja')
  })
})

describe('scheduleTime', () => {
  const item: CalendarItem = {
    id: 'slot:1:2026-12-10',
    source: 'lecture',
    sourceId: 1,
    title: 'Baze podataka',
    start: '2026-12-10T09:15:00Z',
    end: '2026-12-10T11:00:00Z',
    allDay: false,
    editable: false,
    courseId: 1,
    color: '#6C5DD3',
    category: null,
    kind: 'lecture',
    location: null,
    status: null,
    isOverdue: null,
    htmlLink: null,
  }

  it('lokalno vrijeme (Zagreb, zimi +1 h)', () => {
    expect(scheduleTime(item)).toBe('10:15–12:00')
    expect(scheduleTime({ ...item, source: 'deadline', end: null })).toBe('10:15')
    expect(scheduleTime({ ...item, allDay: true, start: '2026-12-10', end: null })).toBe(
      'Cijeli dan',
    )
  })
})
