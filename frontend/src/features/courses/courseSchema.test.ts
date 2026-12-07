import { describe, expect, it } from 'vitest'
import { colorName } from './courseColors'
import { courseSchema, type CourseFormValues } from './courseSchema'

const valid: CourseFormValues = {
  name: 'Baze podataka',
  abbreviation: 'BP',
  color: '#6C5DD3',
  ects: 6,
  semesterId: '1',
}

function firstError(values: CourseFormValues, field: keyof CourseFormValues) {
  const result = courseSchema.safeParse(values)
  return result.success ? undefined : result.error.issues.find((i) => i.path[0] === field)?.message
}

describe('courseSchema', () => {
  it('ispravni podaci prolaze; naziv i kratica se obrezuju', () => {
    const parsed = courseSchema.parse({ ...valid, name: '  Baze ', abbreviation: ' BP ' })
    expect(parsed.name).toBe('Baze')
    expect(parsed.abbreviation).toBe('BP')
  })

  it('kratica je neobavezna', () => {
    expect(courseSchema.safeParse({ ...valid, abbreviation: '' }).success).toBe(true)
  })

  it('prazan naziv i predugačka kratica → poruke', () => {
    expect(firstError({ ...valid, name: '  ' }, 'name')).toBe('Upiši naziv kolegija.')
    expect(firstError({ ...valid, abbreviation: 'PREDUGAKRATICA' }, 'abbreviation')).toBe(
      'Kratica može imati najviše 10 znakova.',
    )
  })

  it.each([
    [Number.NaN, 'Upiši broj ECTS bodova (1–30).'], // prazno polje
    [0, 'ECTS mora biti od 1 do 30.'],
    [31, 'ECTS mora biti od 1 do 30.'],
    [5.5, 'ECTS mora biti cijeli broj.'],
  ])('ECTS %s → %s', (ects, message) => {
    expect(firstError({ ...valid, ects }, 'ects')).toBe(message)
  })

  it('bez semestra → poruka', () => {
    expect(firstError({ ...valid, semesterId: '' }, 'semesterId')).toBe('Odaberi semestar.')
  })
})

describe('colorName', () => {
  it('daje naziv boje iz palete, neovisno o velikim/malim slovima', () => {
    expect(colorName('#6c5dd3')).toBe('Ljubičasta')
  })

  it('za boju izvan palete vraća kod', () => {
    expect(colorName('#123456')).toBe('#123456')
  })
})
