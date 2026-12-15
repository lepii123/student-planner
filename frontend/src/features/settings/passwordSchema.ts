import { z } from 'zod'
import { passwordRulesSchema } from '@/features/auth/authSchemas'

export const SAME_PASSWORD_MESSAGE = 'Nova lozinka mora biti drukčija od trenutne.'

/**
 * Promjena lozinke (D65): trenutna (provjerava je server), nova po pravilima kao kod registracije,
 * ponovljena nova i različita od trenutne. Server sve to provjerava ponovno.
 */
export const passwordSchema = z
  .object({
    currentPassword: z.string().min(1, 'Upiši trenutnu lozinku.'),
    newPassword: passwordRulesSchema,
    confirmPassword: z.string().min(1, 'Ponovi novu lozinku.'),
  })
  .refine((values) => values.newPassword === values.confirmPassword, {
    message: 'Lozinke se ne podudaraju.',
    path: ['confirmPassword'],
  })
  .refine((values) => values.newPassword !== values.currentPassword, {
    message: SAME_PASSWORD_MESSAGE,
    path: ['newPassword'],
  })

export type PasswordValues = z.infer<typeof passwordSchema>
