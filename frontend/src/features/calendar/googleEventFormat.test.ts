import { describe, expect, it } from 'vitest'
import type { CalendarItem } from './calendarApi'
import { googleEventLink, googleEventWhen } from './googleEventFormat'

const timed: CalendarItem = {
  id: 'google:abc',
  source: 'google',
  sourceId: null,
  title: 'Sastanak',
  start: '2026-12-14T09:00:00Z',
  end: '2026-12-14T10:30:00Z',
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

describe('googleEventWhen (Europe/Zagreb)', () => {
  it('događaj unutar dana: datum, početak i kraj', () => {
    expect(googleEventWhen(timed)).toBe('14/12/2026 10:00 – 11:30')
  })

  it('preko ponoći: puni datum i kraja', () => {
    expect(
      googleEventWhen({ ...timed, start: '2026-12-14T21:00:00Z', end: '2026-12-15T00:30:00Z' }),
    ).toBe('14/12/2026 22:00 – 15/12/2026 01:30')
  })

  it('bez kraja samo početak', () => {
    expect(googleEventWhen({ ...timed, end: null })).toBe('14/12/2026 10:00')
  })

  it('cjelodnevni jedan dan: kraj je dan nakon, prikazuje se samo dan', () => {
    expect(
      googleEventWhen({ ...timed, allDay: true, start: '2026-12-14', end: '2026-12-15' }),
    ).toBe('14/12/2026')
  })

  it('cjelodnevni više dana: zadnji dan je dan prije kraja', () => {
    expect(
      googleEventWhen({ ...timed, allDay: true, start: '2026-12-14', end: '2026-12-17' }),
    ).toBe('14/12/2026 – 16/12/2026')
  })

  it('cjelodnevni bez kraja: samo dan početka', () => {
    expect(googleEventWhen({ ...timed, allDay: true, start: '2026-12-14', end: null })).toBe(
      '14/12/2026',
    )
  })
})

describe('googleEventLink', () => {
  it('https poveznica se prikazuje', () => {
    const link = 'https://www.google.com/calendar/event?eid=abc'
    expect(googleEventLink({ ...timed, htmlLink: link })).toBe(link)
  })

  it.each([
    [null],
    [''],
    ['javascript:alert(1)'],
    ['http://www.google.com/calendar/event?eid=abc'],
    ['nije adresa'],
  ])('%s → bez gumba', (htmlLink) => {
    expect(googleEventLink({ ...timed, htmlLink })).toBeNull()
  })
})
