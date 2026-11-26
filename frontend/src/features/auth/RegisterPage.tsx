import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { Link, useLocation, useNavigate } from 'react-router'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { readStateString } from '@/lib/locationState'
import { REGISTER_FIELDS, registerErrors } from './authErrorMessages'
import { registerSchema, type RegisterValues } from './authSchemas'
import { useRegister } from './useRegister'

/**
 * Registracija. Pravila se provjeravaju odmah na klijentu (Zod); greške sa servera (npr. zauzet
 * e-mail) prikazuju se uz polje na koje se odnose. Nakon uspjeha korisnik ide na prijavu.
 */
export function RegisterPage() {
  const navigate = useNavigate()
  // Stranica na koju se korisnik vraća nakon prijave (ako je s nje bio preusmjeren) — prenosi se
  // kroz registraciju natrag na prijavu, da se ne izgubi.
  const from = readStateString(useLocation().state, 'from')
  const registerUser = useRegister()
  const [formError, setFormError] = useState<string>()

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<RegisterValues>({
    resolver: zodResolver(registerSchema),
    defaultValues: { displayName: '', email: '', password: '', confirmPassword: '' },
  })

  const onSubmit = handleSubmit(({ displayName, email, password }) => {
    setFormError(undefined)
    registerUser.mutate(
      { displayName, email, password },
      {
        onSuccess: () => navigate('/login', { state: { registeredEmail: email, from } }),
        onError: (error) => {
          const { fields, form } = registerErrors(error)
          // Fokus ide na prvo polje s greškom, kao i kod grešaka koje pronađe Zod.
          const fieldsWithError = REGISTER_FIELDS.filter((field) => fields[field])
          fieldsWithError.forEach((field, index) =>
            setError(field, { message: fields[field] }, { shouldFocus: index === 0 }),
          )
          setFormError(form)
        },
      },
    )
  })

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="text-xl font-semibold">Registracija</CardTitle>
        <CardDescription>Napravi račun i počni planirati.</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
          {formError && <FormAlert variant="error">{formError}</FormAlert>}

          <FormField
            id="displayName"
            label="Ime"
            autoComplete="name"
            error={errors.displayName?.message}
            {...register('displayName')}
          />
          <FormField
            id="email"
            label="E-mail"
            type="email"
            autoComplete="email"
            error={errors.email?.message}
            {...register('email')}
          />
          <FormField
            id="password"
            label="Lozinka"
            type="password"
            autoComplete="new-password"
            error={errors.password?.message}
            {...register('password')}
          />
          <FormField
            id="confirmPassword"
            label="Ponovi lozinku"
            type="password"
            autoComplete="new-password"
            error={errors.confirmPassword?.message}
            {...register('confirmPassword')}
          />

          <Button type="submit" size="lg" disabled={registerUser.isPending}>
            {registerUser.isPending ? 'Stvaram račun…' : 'Napravi račun'}
          </Button>
          <p className="text-center text-sm text-muted-foreground">
            Već imaš račun?{' '}
            <Link to="/login" state={{ from }} className="font-medium text-primary hover:underline">
              Prijavi se
            </Link>
          </p>
        </form>
      </CardContent>
    </Card>
  )
}
