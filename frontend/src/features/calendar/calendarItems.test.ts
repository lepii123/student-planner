import { describe, expect, it } from 'vitest'
import { DARK_TEXT, LIGHT_TEXT } from '@/lib/colors'
import type { CalendarItem } from './calendarApi'
import {
  GOOGLE_BORDER_COLOR,
  GOOGLE_COLOR,
  isClickable,
  itemColor,
  itemDescription,
  itemLink,
  itemTitle,
  NO_COURSE_COLOR,
  toEventInput,
} from './calendarItems'

const base: CalendarItem = {
  id: 'x',
  source: 'event',
  sourceId: 1,
  title: 'Naslov',
  start: '2026-10-20T15:00:00Z',
  end: '2026-10-20T16:30:00Z',
  allDay: false,
  editable: false,
  courseId: null,
  color: null,
  category: null,
  kind: null,
  location: null,
  status: null,
  isOverdue: null,
  htmlLink: null,
}

const lecture: CalendarItem = {
  ...base,
  id: 'slot:7:2026-10-19',
  source: 'lecture',
  sourceId: 7,
  title: 'Baze podataka',
  courseId: 3,
  color: '#EAB308',
  kind: 'lab',
  location: 'PC-lab 2',
}

const deadline: CalendarItem = {
  ...base,
  id: 'task:42',
  source: 'deadline',
  sourceId: 42,
  title: 'Zadaća — BP',
  start: '2026-10-21',
  end: null,
  allDay: true,
  courseId: 3,
  color: '#6C5DD3',
  status: 'todo',
  isOverdue: true,
}

const ownEvent: CalendarItem = {
  ...base,
  id: 'event:12',
  sourceId: 12,
  title: 'Trening',
  editable: true,
  category: 'sportHealth',
  location: 'Teretana',
}

const google: CalendarItem = {
  ...base,
  id: 'google:abc',
  source: 'google',
  sourceId: null,
  title: 'Rođendan',
  location: 'Zagreb',
  htmlLink: 'https://www.google.com/calendar/event?eid=abc',
}

describe('Google stavka (D60)', () => {
  it('je svijetlosiva s tamnijim rubom i tamnim tekstom', () => {
    expect(itemColor(google)).toBe(GOOGLE_COLOR)
    expect(toEventInput(google)).toMatchObject({
      backgroundColor: GOOGLE_COLOR,
      borderColor: GOOGLE_BORDER_COLOR,
      textColor: DARK_TEXT,
      editable: false,
      classNames: ['cursor-pointer'],
    })
  })

  it('bez naslova dobiva "(bez naslova)"', () => {
    expect(itemTitle(google)).toBe('Rođendan')
    expect(itemTitle({ ...google, title: '' })).toBe('(bez naslova)')
    expect(itemTitle({ ...google, title: '   ' })).toBe('(bez naslova)')
  })

  it('opis kaže da je iz Googlea', () => {
    expect(itemDescription(google)).toBe('Google: Rođendan, Zagreb')
    expect(itemDescription({ ...google, title: '', location: null })).toBe('Google: (bez naslova)')
  })

  it('klik otvara detalje u aplikaciji, ne adresu', () => {
    expect(isClickable(google)).toBe(true)
    expect(itemLink(google)).toBeNull()
  })
})

describe('itemColor', () => {
  it('događaj ima boju kategorije, rok i predavanje boju kolegija', () => {
    expect(itemColor(ownEvent)).toBe('#22C55E')
    expect(itemColor(deadline)).toBe('#6C5DD3')
    expect(itemColor(lecture)).toBe('#EAB308')
  })

  it('rok bez kolegija dobiva neutralnu boju', () => {
    expect(itemColor({ ...deadline, courseId: null, color: null })).toBe(NO_COURSE_COLOR)
  })
})

describe('itemTitle', () => {
  it('predavanju dodaje kratku oznaku vrste', () => {
    expect(itemTitle(lecture)).toBe('Baze podataka — L')
    expect(itemTitle({ ...lecture, kind: 'lecture' })).toBe('Baze podataka — P')
  })

  it('rok i događaj ostaju kako ih šalje backend', () => {
    expect(itemTitle(deadline)).toBe('Zadaća — BP')
    expect(itemTitle(ownEvent)).toBe('Trening')
  })
})

describe('itemDescription', () => {
  it.each([
    [lecture, 'Laboratorij: Baze podataka, PC-lab 2'],
    [deadline, 'Rok: Zadaća — BP (kasni)'],
    [
      { ...deadline, isOverdue: false, status: 'completed' as const },
      'Rok: Zadaća — BP (završeno)',
    ],
    [{ ...deadline, isOverdue: false }, 'Rok: Zadaća — BP'],
    [ownEvent, 'Sport i zdravlje: Trening, Teretana'],
  ])('%#: %s', (item, expected) => {
    expect(itemDescription(item)).toBe(expected)
  })
})

describe('itemLink', () => {
  it('rok vodi na zadatak, predavanje na kolegij, događaj nikamo', () => {
    expect(itemLink(deadline)).toBe('/app/tasks/42')
    expect(itemLink(lecture)).toBe('/app/courses/3')
    expect(itemLink(ownEvent)).toBeNull()
  })
})

describe('toEventInput', () => {
  it('cjelodnevni rok bez kraja', () => {
    const input = toEventInput(deadline)

    expect(input).toMatchObject({
      id: 'task:42',
      start: '2026-10-21',
      end: undefined,
      allDay: true,
      editable: false,
      backgroundColor: '#6C5DD3',
      textColor: LIGHT_TEXT,
      classNames: ['cursor-pointer'],
    })
    expect(input.extendedProps?.item).toBe(deadline)
  })

  it('stavka koja nikamo ne vodi nema kursor za klik', () => {
    expect(toEventInput({ ...base, sourceId: null }).classNames).toEqual([])
  })

  it('na svijetloj boji kolegija tekst je tamni', () => {
    expect(toEventInput(lecture)).toMatchObject({
      title: 'Baze podataka — L',
      end: '2026-10-20T16:30:00Z',
      textColor: DARK_TEXT,
    })
  })
})
