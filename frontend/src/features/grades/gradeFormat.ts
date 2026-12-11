/** Prosjek (backend ga zaokruži na dvije decimale) s decimalnim zarezom: 3.89 → „3,89“, null → „—“. */
export function formatAverage(average: number | null): string {
  return average === null ? '—' : average.toFixed(2).replace('.', ',')
}

/** Ocjene u izborniku; „—“ = nije ocijenjen (null). */
export const GRADE_OPTIONS = [
  { value: 'none', label: '—' },
  { value: '5', label: '5 (izvrstan)' },
  { value: '4', label: '4 (vrlo dobar)' },
  { value: '3', label: '3 (dobar)' },
  { value: '2', label: '2 (dovoljan)' },
  { value: '1', label: '1 (nedovoljan)' },
] as const

/** Ocjena ↔ vrijednost izbornika (Radix Select ne dopušta praznu vrijednost, pa je „none“). */
export function gradeToOption(grade: number | null): string {
  return grade === null ? 'none' : String(grade)
}

export function optionToGrade(value: string): number | null {
  return value === 'none' ? null : Number(value)
}

/** Stanje kolegija tekstom (boja nije jedini nositelj, 6.5). */
export function gradeStatus(finalGrade: number | null, passed: boolean): string {
  if (finalGrade === null) return 'Nije ocijenjen'
  return passed ? 'Položen' : 'Nije položen'
}
