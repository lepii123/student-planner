import type { Semester } from '@/features/semesters/semestersApi'

/** Odabir na stranici Ocjene: id semestra ili 'all' (ukupno). U adresi kao ?semester=3 ili ?semester=all. */
export type GradeScope = number | 'all'

/**
 * Odabir iz adrese; bez njega ili s nepoznatim semestrom zadano je trenutni (tekući) semestar,
 * a bez tekućeg ukupno (D47).
 */
export function resolveGradeScope(param: string | null, semesters: Semester[]): GradeScope {
  if (param === 'all') {
    return 'all'
  }
  const id = Number(param)
  if (param !== null && semesters.some((semester) => semester.id === id)) {
    return id
  }
  return semesters.find((semester) => semester.status === 'current')?.id ?? 'all'
}
