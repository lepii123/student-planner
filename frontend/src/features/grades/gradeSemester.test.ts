import { describe, expect, it } from 'vitest'
import type { Semester } from '@/features/semesters/semestersApi'
import { resolveGradeScope } from './gradeSemester'

const semester = (id: number, status: Semester['status']): Semester => ({
  id,
  name: `Semestar ${id}`,
  startDate: '2026-10-05',
  endDate: '2027-01-24',
  status,
  courseCount: 0,
  createdAtUtc: '2026-09-01T10:00:00Z',
  updatedAtUtc: '2026-09-01T10:00:00Z',
})

const semesters = [semester(1, 'ended'), semester(2, 'current'), semester(3, 'upcoming')]

describe('resolveGradeScope', () => {
  it('iz adrese: postojeći semestar ili ukupno', () => {
    expect(resolveGradeScope('3', semesters)).toBe(3)
    expect(resolveGradeScope('all', semesters)).toBe('all')
  })

  it('bez odabira ili s nepoznatim: tekući semestar', () => {
    expect(resolveGradeScope(null, semesters)).toBe(2)
    expect(resolveGradeScope('99', semesters)).toBe(2)
    expect(resolveGradeScope('abc', semesters)).toBe(2)
  })

  it('bez tekućeg semestra: ukupno', () => {
    expect(resolveGradeScope(null, [semester(1, 'ended')])).toBe('all')
    expect(resolveGradeScope(null, [])).toBe('all')
  })
})
