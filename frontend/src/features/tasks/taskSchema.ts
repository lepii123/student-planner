import { z } from 'zod'
import { TASK_PRIORITIES, TASK_TYPES } from './tasksApi'

export const MAX_SUBTASKS = 50
/** Najdulji naziv podzadatka (backend: SaveSubtaskRequest, StringLength 200). */
export const SUBTASK_TITLE_MAX = 200

/**
 * Forma zadatka: ista pravila kao backend (SaveTaskRequest / JSON Schema 9.3), da se greška vidi
 * odmah. Izbornici i birač datuma rade s tekstom, pa je "nije odabrano" prazan string ('').
 */
export const taskSchema = z
  .object({
    title: z
      .string()
      .trim()
      .min(1, 'Upiši naziv zadatka.')
      .max(200, 'Naziv može imati najviše 200 znakova.'),
    description: z.string().trim().max(2000, 'Opis može imati najviše 2000 znakova.'),
    type: z.enum(TASK_TYPES, { error: 'Odaberi vrstu.' }),
    priority: z.enum(TASK_PRIORITIES, { error: 'Odaberi prioritet.' }),
    /** id kolegija kao tekst, '' = bez kolegija. */
    courseId: z.string(),
    /** "yyyy-MM-dd" ili '' = bez roka. */
    dueDate: z.string(),
    /** "HH:mm" ili '' = cijeli dan (7.1). */
    dueTime: z.string(),
    // <input type="number"> (valueAsNumber): prazno polje daje NaN = bez procjene.
    estimatedMinutes: z
      .number()
      .int('Upiši cijeli broj minuta.')
      .min(1, 'Procjena mora biti od 1 do 10000 minuta.')
      .max(10000, 'Procjena mora biti od 1 do 10000 minuta.')
      .or(z.nan()),
    subtasks: z
      .array(
        z.object({
          title: z
            .string()
            .trim()
            .min(1, 'Upiši naziv podzadatka ili ga ukloni.')
            .max(SUBTASK_TITLE_MAX, `Naziv može imati najviše ${SUBTASK_TITLE_MAX} znakova.`),
        }),
      )
      .max(MAX_SUBTASKS, `Najviše ${MAX_SUBTASKS} podzadataka.`),
  })
  .refine((values) => values.dueTime === '' || values.dueDate !== '', {
    path: ['dueTime'],
    message: 'Vrijeme ide samo uz datum roka.',
  })

export type TaskFormValues = z.infer<typeof taskSchema>
