import { z } from 'zod'
import { RECURRENCES, SCHEDULE_KINDS, WEEKDAYS } from './scheduleApi'

const time = z.string().regex(/^\d{2}:\d{2}$/, 'Odaberi vrijeme.')

/** Forma termina: ista pravila kao backend (SaveScheduleSlotRequest, 8.1), da se greška vidi odmah. */
export const scheduleSchema = z
  .object({
    dayOfWeek: z.enum(WEEKDAYS, { error: 'Odaberi dan.' }),
    startTime: time,
    endTime: time,
    kind: z.enum(SCHEDULE_KINDS, { error: 'Odaberi vrstu.' }),
    recurrence: z.enum(RECURRENCES, { error: 'Odaberi učestalost.' }),
    location: z.string().trim().max(100, 'Dvorana može imati najviše 100 znakova.'),
  })
  // "HH:mm" se uspoređuje kao tekst: "09:00" < "10:00" jer imaju istu duljinu.
  .refine((values) => values.endTime > values.startTime, {
    path: ['endTime'],
    message: 'Kraj mora biti nakon početka.',
  })

export type ScheduleFormValues = z.infer<typeof scheduleSchema>
