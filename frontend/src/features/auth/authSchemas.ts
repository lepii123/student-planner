import { z } from 'zod'

// Isti dopušteni znakovi kao na backendu (Dtos/Auth/EmailAllowedCharacters.cs, D24).
const EMAIL_ALLOWED_CHARACTERS = /^[A-Za-z0-9._+\-@]+$/

export const EMAIL_CHARACTERS_MESSAGE =
  'E-mail smije sadržavati samo engleska slova, brojke i znakove . _ - + @'

export const PASSWORD_RULES_MESSAGE =
  'Lozinka mora imati najmanje 8 znakova, barem jedno slovo i jedan broj.'

/** Ime korisnika: kod registracije i u profilu (backend: [Required, StringLength(100)]). */
export const displayNameSchema = z
  .string()
  .trim()
  .min(1, 'Upiši ime.')
  .max(100, 'Ime može imati najviše 100 znakova.')

/** Pravila nove lozinke (PLAN 10.1): kod registracije i promjene lozinke (D65). */
export const passwordRulesSchema = z
  .string()
  .min(8, PASSWORD_RULES_MESSAGE)
  .max(100, 'Lozinka može imati najviše 100 znakova.')
  .regex(/\p{L}/u, PASSWORD_RULES_MESSAGE)
  .regex(/\d/, PASSWORD_RULES_MESSAGE)

/** Prijava: samo da polja nisu prazna; sve ostalo provjerava server. */
export const loginSchema = z.object({
  email: z.string().trim().min(1, 'Upiši e-mail.'),
  password: z.string().min(1, 'Upiši lozinku.'),
})

export type LoginValues = z.infer<typeof loginSchema>

/**
 * Registracija: ista pravila kao na serveru (PLAN 10.1, D24), da korisnik grešku vidi odmah
 * nakon klika. Server ih svejedno provjerava ponovno.
 */
export const registerSchema = z
  .object({
    displayName: displayNameSchema,
    email: z
      .string()
      .trim()
      .min(1, 'Upiši e-mail.')
      .max(256, 'E-mail može imati najviše 256 znakova.')
      .regex(EMAIL_ALLOWED_CHARACTERS, EMAIL_CHARACTERS_MESSAGE)
      .pipe(z.email('Upiši ispravan e-mail, npr. ana@primjer.hr.')),
    password: passwordRulesSchema,
    confirmPassword: z.string().min(1, 'Ponovi lozinku.'),
  })
  .refine((values) => values.password === values.confirmPassword, {
    message: 'Lozinke se ne podudaraju.',
    path: ['confirmPassword'],
  })

export type RegisterValues = z.infer<typeof registerSchema>
