import { describe, expect, it } from 'vitest'
import { eventSchema, type EventFormValues } from './eventSchema'

const valid: EventFormValues = {
  title: 'Trening',
  description: '',
  category: 'sportHealth',
  courseId: '',
  location: '',
  startDate: '2026-12-15',
  startTime: '19:00',
  endDate: '2026-12-15',
  endTime: '20:30',
}

/** Putanja i poruka prve greške, ili undefined ako je forma ispravna. */
function firstError(values: Partial<EventFormValues>) {
  const result = eventSchema.safeParse({ ...valid, ...values })
  return result.success
    ? undefined
    : [result.error.issues[0].path.join('.'), result.error.issues[0].message]
}

describe('eventSchema', () => {
  it('ispravan događaj prolazi, i preko ponoći', () => {
    expect(firstError({})).toBeUndefined()
    expect(
      firstError({ startTime: '22:00', endDate: '2026-12-16', endTime: '01:00' }),
    ).toBeUndefined()
  })

  it('naziv je obavezan', () => {
    expect(firstError({ title: '   ' })).toEqual(['title', 'Upiši naziv događaja.'])
  })

  it.each([
    ['20:30', 'isti trenutak'],
    ['18:00', 'prije početka'],
  ])('kraj %s (%s) → greška uz vrijeme kraja', (endTime) => {
    expect(firstError({ startTime: '20:30', endTime })).toEqual([
      'endTime',
      'Kraj mora biti poslije početka.',
    ])
  })

  it('točno 14 dana prolazi, dulje ne', () => {
    expect(firstError({ endDate: '2026-12-29', endTime: '19:00' })).toBeUndefined()
    expect(firstError({ endDate: '2026-12-29', endTime: '19:15' })).toEqual([
      'endDate',
      'Događaj može trajati najviše 14 dana.',
    ])
  })

  it('godina izvan 2000–2100', () => {
    expect(firstError({ startDate: '1999-12-31', endDate: '2000-01-01' })).toEqual([
      'startDate',
      'Datum mora biti između 2000. i 2100. godine.',
    ])
  })

  it('godina kraja izvan 2000–2100: greška uz datum kraja', () => {
    expect(
      firstError({ startDate: '2100-12-31', endDate: '2101-01-01', endTime: '01:00' }),
    ).toEqual(['endDate', 'Datum mora biti između 2000. i 2100. godine.'])
  })

  it('bez datuma ili vremena: poruka uz to polje', () => {
    expect(firstError({ endTime: '' })).toEqual(['endTime', 'Odaberi vrijeme kraja.'])
  })
})
