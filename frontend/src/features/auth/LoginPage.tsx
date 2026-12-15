import { zodResolver } from '@hookform/resolvers/zod'
import { useForm } from 'react-hook-form'
import { Link, useLocation, useSearchParams } from 'react-router'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { readStateString } from '@/lib/locationState'
import { loginErrorMessage } from './authErrorMessages'
import { loginSchema, type LoginValues } from './authSchemas'
import { PASSWORD_CHANGED_PARAM } from './passwordChanged'
import { useLogin } from './useLogin'

/**
 * Prijava. Nakon uspjeha ne preusmjerava sama: korisnik ulazi u cache, a GuestRoute ga šalje
 * u aplikaciju (ili na stranicu s koje je bio preusmjeren na prijavu).
 */
export function LoginPage() {
  const location = useLocation()
  // E-mail upravo registriranog korisnika (RegisterPage) — upisuje se u polje i prikazuje se potvrda.
  const registeredEmail = readStateString(location.state, 'registeredEmail')
  // Dolazak nakon promjene lozinke (D65, ?lozinka=promijenjena): stranica je ponovno učitana, pa ne state.
  const [params] = useSearchParams()
  const passwordChanged = params.get(PASSWORD_CHANGED_PARAM.name) === PASSWORD_CHANGED_PARAM.value
  const login = useLogin()

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: registeredEmail ?? '', password: '' },
  })

  const onSubmit = handleSubmit((values) => login.mutate(values))

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="text-xl font-semibold">Prijava</CardTitle>
        <CardDescription>Prijavi se svojim e-mailom i lozinkom.</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
          {registeredEmail && !login.isError && (
            <FormAlert variant="success">Račun je napravljen. Prijavi se.</FormAlert>
          )}
          {passwordChanged && !login.isError && (
            <FormAlert variant="success">
              Lozinka je promijenjena. Prijavi se novom lozinkom.
            </FormAlert>
          )}
          {login.isError && <FormAlert variant="error">{loginErrorMessage(login.error)}</FormAlert>}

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
            autoComplete="current-password"
            error={errors.password?.message}
            {...register('password')}
          />

          <Button type="submit" size="lg" disabled={login.isPending}>
            {login.isPending ? 'Prijavljujem…' : 'Prijava'}
          </Button>
          <p className="text-center text-sm text-muted-foreground">
            Nemaš račun?{' '}
            {/* "from" ide kroz registraciju i natrag, da se povratak na zapamćenu stranicu ne izgubi */}
            <Link
              to="/register"
              state={{ from: readStateString(location.state, 'from') }}
              className="font-medium text-primary hover:underline"
            >
              Registriraj se
            </Link>
          </p>
        </form>
      </CardContent>
    </Card>
  )
}
