import { z } from 'zod'
import { EVENT_CATEGORIES } from './eventsApi'
import { localDateTime, MAX_EVENT_DAYS, MAX_EVENT_MS } from './eventTimes'

/** Godine kao na backendu (D42). */
const MIN_YEAR = 2000
const MAX_YEAR = 2100

/**
 * Forma događaja: ista pravila kao backend (SaveEventRequest, EventRules, D42), da se greška vidi
 * odmah. Datum i vrijeme su lokalni tekst; "nije odabrano" je prazan string (''), kao kod zadataka.
 */
export const eventSchema = z
  .object({
    title: z
      .string()
      .trim()
      .min(1, 'Upiši naziv događaja.')
      .max(200, 'Naziv može imati najviše 200 znakova.'),
    description: z.string().trim().max(2000, 'Opis može imati najviše 2000 znakova.'),
    category: z.enum(EVENT_CATEGORIES, { error: 'Odaberi kategoriju.' }),
    /** id kolegija kao tekst, '' = bez kolegija. */
    courseId: z.string(),
    location: z.string().trim().max(100, 'Mjesto može imati najviše 100 znakova.'),
    startDate: z.string().min(1, 'Odaberi datum početka.'),
    startTime: z.string().min(1, 'Odaberi vrijeme početka.'),
    endDate: z.string().min(1, 'Odaberi datum kraja.'),
    endTime: z.string().min(1, 'Odaberi vrijeme kraja.'),
  })
  .superRefine((values, ctx) => {
    if (!values.startDate || !values.startTime || !values.endDate || !values.endTime) {
      return // poruke "Odaberi…" su već uz polja
    }
    const start = localDateTime(values.startDate, values.startTime)
    const end = localDateTime(values.endDate, values.endTime)

    const yearMessage = `Datum mora biti između ${MIN_YEAR}. i ${MAX_YEAR}. godine.`
    const startYearInvalid = isOutOfYears(start)
    const endYearInvalid = isOutOfYears(end)
    if (startYearInvalid) {
      ctx.addIssue({ code: 'custom', path: ['startDate'], message: yearMessage })
    }
    if (endYearInvalid) {
      ctx.addIssue({ code: 'custom', path: ['endDate'], message: yearMessage })
    }
    if (startYearInvalid || endYearInvalid) {
      return
    }

    if (end <= start) {
      ctx.addIssue({
        code: 'custom',
        path: ['endTime'],
        message: 'Kraj mora biti poslije početka.',
      })
    } else if (end.getTime() - start.getTime() > MAX_EVENT_MS) {
      ctx.addIssue({
        code: 'custom',
        path: ['endDate'],
        message: `Događaj može trajati najviše ${MAX_EVENT_DAYS} dana.`,
      })
    }
  })

function isOutOfYears(date: Date): boolean {
  return date.getFullYear() < MIN_YEAR || date.getFullYear() > MAX_YEAR
}

export type EventFormValues = z.infer<typeof eventSchema>
