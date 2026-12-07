import { differenceInCalendarDays } from 'date-fns'
import { z } from 'zod'
import { fromIsoDate } from '@/lib/dates'
import { academicYearLabel, isInAcademicYear, MAX_WEEKS, MIN_WEEKS } from './semesterDefaults'

export const DURATION_MESSAGE = `Semestar mora trajati od ${MIN_WEEKS} do ${MAX_WEEKS} tjedana (uobičajeno 16).`

/**
 * Forma semestra (D29): vrsta (Zimski/Ljetni/Drugo) + akademska godina, ili vlastiti naziv uz
 * "Drugo". Ista pravila trajanja kao backend (SemesterRules), da se greška vidi odmah.
 * Datumi su "yyyy-MM-dd".
 */
export const semesterSchema = z
  .object({
    kind: z.enum(['winter', 'summer', 'other']),
    academicYear: z.string(),
    customName: z.string(),
    startDate: z.iso.date('Odaberi datum početka.'),
    endDate: z.iso.date('Odaberi datum završetka.'),
  })
  .superRefine((values, context) => {
    if (values.kind === 'other') {
      const name = values.customName.trim()
      if (name.length === 0 || name.length > 100) {
        context.addIssue({
          code: 'custom',
          path: ['customName'],
          message: name.length === 0 ? 'Upiši naziv.' : 'Naziv može imati najviše 100 znakova.',
        })
      }
    } else if (values.academicYear === '') {
      context.addIssue({
        code: 'custom',
        path: ['academicYear'],
        message: 'Odaberi akademsku godinu.',
      })
    } else if (!isInAcademicYear(values.startDate, Number(values.academicYear))) {
      // Naziv ("Ljetni semestar 2027./2028.") i datumi moraju govoriti isto, jer se status
      // (tekući / završen) računa iz datuma (D32).
      context.addIssue({
        code: 'custom',
        path: ['startDate'],
        // Bez točke na kraju: oznaka godine ("2027./2028.") već završava točkom.
        message: `Početak mora biti u akademskoj godini ${academicYearLabel(Number(values.academicYear))}`,
      })
    }

    // Kraj uključujući: pon → ned 16. tjedna = 112 dana.
    const days =
      differenceInCalendarDays(fromIsoDate(values.endDate), fromIsoDate(values.startDate)) + 1
    if (days < 2) {
      context.addIssue({
        code: 'custom',
        path: ['endDate'],
        message: 'Kraj semestra mora biti nakon početka.',
      })
    } else if (days < MIN_WEEKS * 7 || days > MAX_WEEKS * 7) {
      context.addIssue({ code: 'custom', path: ['endDate'], message: DURATION_MESSAGE })
    }
  })

export type SemesterFormValues = z.infer<typeof semesterSchema>
