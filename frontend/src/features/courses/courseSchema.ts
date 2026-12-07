import { z } from 'zod'

/** Forma kolegija: ista pravila kao backend (SaveCourseRequest), da se greška vidi odmah. */
export const courseSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, 'Upiši naziv kolegija.')
    .max(100, 'Naziv može imati najviše 100 znakova.'),
  abbreviation: z.string().trim().max(10, 'Kratica može imati najviše 10 znakova.'),
  color: z.string().regex(/^#[0-9A-Fa-f]{6}$/, 'Odaberi boju.'),
  // Polje je <input type="number"> (valueAsNumber): prazno polje daje NaN.
  ects: z
    .number({ error: 'Upiši broj ECTS bodova (1–30).' })
    .int('ECTS mora biti cijeli broj.')
    .min(1, 'ECTS mora biti od 1 do 30.')
    .max(30, 'ECTS mora biti od 1 do 30.'),
  semesterId: z.string().min(1, 'Odaberi semestar.'),
})

export type CourseFormValues = z.infer<typeof courseSchema>
