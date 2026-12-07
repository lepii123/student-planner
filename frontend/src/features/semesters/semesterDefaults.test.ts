import { describe, expect, it } from 'vitest'
import {
  academicYearLabel,
  academicYearOptions,
  buildSemesterName,
  currentAcademicYear,
  defaultEndDate,
  isInAcademicYear,
  parseSemesterName,
  suggestedStartDate,
} from './semesterDefaults'

describe('akademska godina', () => {
  it('od rujna kreće nova, prije toga je prethodna', () => {
    expect(currentAcademicYear(new Date(2026, 8, 1))).toBe(2026) // 1. 9. 2026.
    expect(currentAcademicYear(new Date(2026, 7, 31))).toBe(2025) // 31. 8. 2026.
    expect(currentAcademicYear(new Date(2027, 0, 15))).toBe(2026) // siječanj
  })

  it('nudi sljedeću, tekuću i 6 prošlih (za unos ranijih semestara), najnoviju prvu', () => {
    expect(academicYearOptions(new Date(2026, 10, 26))).toEqual([
      2027, 2026, 2025, 2024, 2023, 2022, 2021, 2020,
    ])
    expect(academicYearLabel(2026)).toBe('2026./2027.')
  })

  it('uvijek uključuje godinu semestra koji se uređuje', () => {
    expect(academicYearOptions(new Date(2026, 10, 26), 2015)).toContain(2015)
    expect(academicYearOptions(new Date(2026, 10, 26), 2015).at(-1)).toBe(2015)
    expect(academicYearOptions(new Date(2026, 10, 26), 2024)).toHaveLength(8) // bez duplikata
  })
})

describe('naziv semestra', () => {
  it('slaže naziv iz vrste i godine', () => {
    expect(buildSemesterName('winter', 2026)).toBe('Zimski semestar 2026./2027.')
    expect(buildSemesterName('summer', 2026)).toBe('Ljetni semestar 2026./2027.')
  })

  it('prepoznaje složeni naziv (za uređivanje)', () => {
    expect(parseSemesterName('Ljetni semestar 2026./2027.')).toEqual({
      kind: 'summer',
      startYear: 2026,
    })
  })

  it.each(['Ljetna škola 2027.', 'Zimski semestar 2026./2028.', 'Ivan Horvat'])(
    '"%s" → Drugo s istim nazivom',
    (name) => {
      expect(parseSemesterName(name)).toEqual({ kind: 'other', customName: name })
    },
  )
})

describe('isInAcademicYear', () => {
  it.each([
    ['2026-09-01', true], // prvi dan akademske godine 2026./2027.
    ['2026-10-05', true], // zimski
    ['2027-03-01', true], // ljetni
    ['2027-08-31', true], // zadnji dan
    ['2026-08-31', false], // dan prije
    ['2027-09-01', false], // već sljedeća akademska godina
  ])('%s u 2026./2027. → %s', (date, expected) => {
    expect(isInAcademicYear(date, 2026)).toBe(expected)
  })
})

describe('prijedlog datuma', () => {
  it('zimski: prvi ponedjeljak u listopadu početne godine', () => {
    expect(suggestedStartDate('winter', 2026)).toBe('2026-10-05') // 1. 10. 2026. je četvrtak
  })

  it('ljetni: prvi ponedjeljak u ožujku sljedeće godine', () => {
    expect(suggestedStartDate('summer', 2026)).toBe('2027-03-01') // 1. 3. 2027. je ponedjeljak
  })

  it('kraj je zadnji dan 16. tjedna', () => {
    expect(defaultEndDate('2026-10-05')).toBe('2027-01-24') // pon → ned
  })
})
