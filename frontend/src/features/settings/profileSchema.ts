import { z } from 'zod'
import { displayNameSchema } from '@/features/auth/authSchemas'

/** Forma profila (D61): ista pravila imena kao kod registracije; zonu provjerava i server. */
export const profileSchema = z.object({
  displayName: displayNameSchema,
  timeZoneId: z.string().min(1, 'Odaberi vremensku zonu.'),
})

export type ProfileValues = z.infer<typeof profileSchema>
