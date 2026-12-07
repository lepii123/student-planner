import { nextMonday, isMonday } from 'date-fns'
import { addDaysToIsoDate, toIsoDate } from '@/lib/dates'

/**
 * Nazivi i prijedlozi datuma za formu semestra (PLAN 7.6, D29).
 * Semestar = razdoblje nastave: uobičajeno 16 tjedana, dopušteno 12–18 (isto pravilo i na backendu).
 */

export const SEMESTER_WEEKS = 16
export const MIN_WEEKS = 12
export const MAX_WEEKS = 18

export type SemesterKind = 'winter' | 'summer' | 'other'

export const KIND_LABELS: Record<SemesterKind, string> = {
  winter: 'Zimski',
  summer: 'Ljetni',
  other: 'Drugo',
}

/** Akademska godina se označava početnom godinom: 2026 = "2026./2027." */
export function academicYearLabel(startYear: number): string {
  return `${startYear}./${startYear + 1}.`
}

/** Tekuća akademska godina: od rujna nova (rujan 2026. → 2026./2027.), prije toga prethodna. */
export function currentAcademicYear(today: Date): number {
  return today.getMonth() >= 8 ? today.getFullYear() : today.getFullYear() - 1
}

/** Koliko akademskih godina unatrag se nudi (unos ranijih semestara, npr. student na 3. godini). */
const PAST_YEARS = 6

/**
 * Ponuđene godine, najnovija prva: sljedeća, tekuća i 6 prošlih. Uvijek uključuje i godinu
 * semestra koji se uređuje (selectedYear), da izbornik nikad ne ostane prazan.
 */
export function academicYearOptions(today: Date, selectedYear?: number): number[] {
  const current = currentAcademicYear(today)
  const years = Array.from({ length: PAST_YEARS + 2 }, (_, index) => current + 1 - index)
  if (selectedYear !== undefined && !years.includes(selectedYear)) {
    years.push(selectedYear)
    years.sort((a, b) => b - a)
  }
  return years
}

/**
 * Je li datum ("yyyy-MM-dd") u akademskoj godini koja počinje startYear: od 1. 9. te godine do
 * 31. 8. sljedeće (isto kao currentAcademicYear: od rujna kreće nova).
 */
export function isInAcademicYear(isoDate: string, startYear: number): boolean {
  return isoDate >= `${startYear}-09-01` && isoDate <= `${startYear + 1}-08-31`
}

/** "Zimski semestar 2026./2027." */
export function buildSemesterName(kind: 'winter' | 'summer', startYear: number): string {
  return `${KIND_LABELS[kind]} semestar ${academicYearLabel(startYear)}`
}

export type ParsedSemesterName =
  { kind: 'winter' | 'summer'; startYear: number } | { kind: 'other'; customName: string }

/** Obrnuto od buildSemesterName (za uređivanje); sve drugo je "Drugo" s tim nazivom. */
export function parseSemesterName(name: string): ParsedSemesterName {
  const match = /^(Zimski|Ljetni) semestar (\d{4})\.\/(\d{4})\.$/.exec(name)
  if (match && Number(match[3]) === Number(match[2]) + 1) {
    return { kind: match[1] === 'Zimski' ? 'winter' : 'summer', startYear: Number(match[2]) }
  }
  return { kind: 'other', customName: name }
}

/** Prijedlog početka: zimski prvi ponedjeljak u listopadu, ljetni prvi ponedjeljak u ožujku. */
export function suggestedStartDate(kind: 'winter' | 'summer', startYear: number): string {
  const firstDay = kind === 'winter' ? new Date(startYear, 9, 1) : new Date(startYear + 1, 2, 1)
  return toIsoDate(isMonday(firstDay) ? firstDay : nextMonday(firstDay))
}

/** Kraj nakon 16 tjedana: zadnji dan 16. tjedna (pon → ned, 112 dana uključujući oba kraja). */
export function defaultEndDate(startIsoDate: string): string {
  return addDaysToIsoDate(startIsoDate, SEMESTER_WEEKS * 7 - 1)
}
