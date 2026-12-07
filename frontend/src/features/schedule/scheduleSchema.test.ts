import { describe, expect, it } from 'vitest'
import { scheduleSchema, type ScheduleFormValues } from './scheduleSchema'

const valid: ScheduleFormValues = {
  dayOfWeek: 'monday',
  startTime: '10:15',
  endTime: '12:00',
  kind: 'lecture',
  recurrence: 'weekly',
  location: 'D-101',
}

function firstError(values: ScheduleFormValues, field: keyof ScheduleFormValues) {
  const result = scheduleSchema.safeParse(values)
  return result.success ? undefined : result.error.issues.find((i) => i.path[0] === field)?.message
}

describe('scheduleSchema', () => {
  it('ispravni podaci prolaze; dvorana se obrezuje i neobavezna je', () => {
    expect(scheduleSchema.parse({ ...valid, location: '  Lab 3 ' }).location).toBe('Lab 3')
    expect(scheduleSchema.safeParse({ ...valid, location: '' }).success).toBe(true)
  })

  it('kraj prije početka ili jednak početku → greška uz kraj', () => {
    expect(firstError({ ...valid, endTime: '09:00' }, 'endTime')).toBe(
      'Kraj mora biti nakon početka.',
    )
    expect(firstError({ ...valid, endTime: '10:15' }, 'endTime')).toBe(
      'Kraj mora biti nakon početka.',
    )
  })

  it('vremena se uspoređuju ispravno i preko desetog sata (09:45 < 10:00)', () => {
    expect(
      scheduleSchema.safeParse({ ...valid, startTime: '09:45', endTime: '10:00' }).success,
    ).toBe(true)
  })

  it('predugačka dvorana → poruka', () => {
    expect(firstError({ ...valid, location: 'x'.repeat(101) }, 'location')).toBe(
      'Dvorana može imati najviše 100 znakova.',
    )
  })

  it('nepoznata vrsta → poruka', () => {
    const values = { ...valid, kind: 'party' } as unknown as ScheduleFormValues
    expect(firstError(values, 'kind')).toBe('Odaberi vrstu.')
  })
})
