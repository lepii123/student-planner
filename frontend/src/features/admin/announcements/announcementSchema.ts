import { z } from 'zod'

/**
 * Ima li tekst barem jedno slovo ili brojku od kojih backend može napraviti slug (D48, D49).
 * Isto kao SlugRules.Slugify: đ→dj, a NFD rastavi slovo s dijakritikom ("č", "é") na osnovno
 * slovo i znak, pa vrijede i ona. Slova bez rastava (npr. "ø") ne vrijede ni na backendu.
 */
export function hasSlugCharacter(text: string): boolean {
  return /[a-z0-9]/.test(text.toLowerCase().replaceAll('đ', 'dj').normalize('NFD'))
}

export const SUMMARY_MAX_LENGTH = 300
export const CONTENT_MAX_LENGTH = 10_000

/** Forma obavijesti: ista pravila kao backend (SaveAnnouncementRequest, D50), da se greška vidi odmah. */
export const announcementSchema = z.object({
  title: z
    .string()
    .trim()
    .min(3, 'Naslov mora imati barem 3 znaka.')
    .max(200, 'Naslov može imati najviše 200 znakova.')
    .refine(hasSlugCharacter, 'Naslov mora sadržavati barem jedno slovo ili broj.'),
  categoryId: z.string().min(1, 'Odaberi kategoriju.'),
  summary: z
    .string()
    .trim()
    .min(1, 'Upiši kratak sažetak.')
    .max(SUMMARY_MAX_LENGTH, `Sažetak može imati najviše ${SUMMARY_MAX_LENGTH} znakova.`),
  content: z
    .string()
    .trim()
    .min(1, 'Upiši sadržaj obavijesti.')
    .max(CONTENT_MAX_LENGTH, `Sadržaj može imati najviše ${CONTENT_MAX_LENGTH} znakova.`),
})

export type AnnouncementFormValues = z.infer<typeof announcementSchema>

/** Forma kategorije (SaveCategoryRequest, D48); jedinstvenost naziva provjerava backend. */
export const categorySchema = z.object({
  name: z
    .string()
    .trim()
    .min(2, 'Naziv mora imati barem 2 znaka.')
    .max(50, 'Naziv može imati najviše 50 znakova.')
    .refine(hasSlugCharacter, 'Naziv mora sadržavati barem jedno slovo ili broj.'),
})

export type CategoryFormValues = z.infer<typeof categorySchema>
