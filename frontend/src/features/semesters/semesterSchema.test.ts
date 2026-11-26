import { describe, expect, it } from 'vitest'
import { DURATION_MESSAGE, semesterSchema, type SemesterFormValues } from './semesterSchema'

const valid: SemesterFormValues = {
  kind: 'winter',
  academicYear: '2026',
  customName: '',
  startDate: '2026-10-05',
  endDate: '2027-01-24', // 16 tjedana
}

function firstError(values: SemesterFormValues, field: keyof SemesterFormValues) {
  const result = semesterSchema.safeParse(values)
  return result.success ? undefined : result.error.issues.find((i) => i.path[0] === field)?.message
}

describe('semesterSchema', () => {
  it('zimski/ljetni s godinom i 16 tjedana prolazi', () => {
    expect(semesterSchema.safeParse(valid).success).toBe(true)
  })

  it('vrsta bez akademske godine → poruka', () => {
    expect(firstError({ ...valid, academicYear: '' }, 'academicYear')).toBe(
      'Odaberi akademsku godinu.',
    )
  })

  it('"Drugo" traži vlastiti naziv', () => {
    expect(firstError({ ...valid, kind: 'other', customName: '   ' }, 'customName')).toBe(
      'Upiši naziv.',
    )
    expect(
      semesterSchema.safeParse({ ...valid, kind: 'other', customName: 'Ljetna škola' }).success,
    ).toBe(true)
  })

  it('kraj prije početka → poruka', () => {
    expect(firstError({ ...valid, endDate: '2026-10-01' }, 'endDate')).toBe(
      'Kraj semestra mora biti nakon početka.',
    )
  })

  it.each([
    ['2026-11-23', '3 tjedna (ručni test)'],
    ['2026-12-26', '83 dana'],
    ['2027-02-08', '127 dana'],
  ])('kraj %s (%s) → trajanje izvan 12–18 tjedana', (endDate) => {
    expect(firstError({ ...valid, endDate }, 'endDate')).toBe(DURATION_MESSAGE)
  })

  it.each(['2026-12-27', '2027-02-07'])('kraj %s (točno 12 ili 18 tjedana) prolazi', (endDate) => {
    expect(semesterSchema.safeParse({ ...valid, endDate }).success).toBe(true)
  })

  it('nedostaje datum → poruka', () => {
    expect(firstError({ ...valid, startDate: '' }, 'startDate')).toBe('Odaberi datum početka.')
  })
})
