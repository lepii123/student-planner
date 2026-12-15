import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { passwordErrors } from './passwordErrors'
import { passwordSchema, type PasswordValues } from './passwordSchema'
import { useChangePassword } from './useChangePassword'

const FIELDS = ['currentPassword', 'newPassword', 'confirmPassword'] as const

/**
 * Promjena lozinke na Postavkama (D65). Nakon uspjeha korisnik je odjavljen (i na ostalim
 * uređajima) i prijavljuje se novom lozinkom.
 */
export function PasswordCard() {
  const changePassword = useChangePassword()
  const [notice, setNotice] = useState<Notice>()
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<PasswordValues>({
    resolver: zodResolver(passwordSchema),
    defaultValues: { currentPassword: '', newPassword: '', confirmPassword: '' },
  })

  const onSubmit = handleSubmit(({ currentPassword, newPassword }) => {
    setNotice(undefined)
    changePassword.mutate(
      { currentPassword, newPassword },
      {
        onError: (error) => {
          const { fields, form } = passwordErrors(error)
          FIELDS.filter((field) => fields[field]).forEach((field, index) =>
            setError(field, { message: fields[field] }, { shouldFocus: index === 0 }),
          )
          setNotice(form)
        },
      },
    )
  })

  // Nakon uspjeha stranica se ponovno učitava na prijavi; dotad gumb ostaje onemogućen.
  const busy = changePassword.isPending || changePassword.isSuccess

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle>Lozinka</CardTitle>
        <CardDescription>
          Nova lozinka ima najmanje 8 znakova, barem jedno slovo i jedan broj. Nakon promjene
          odjavit ćeš se na svim uređajima i prijaviti novom lozinkom.
        </CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
          {notice && <FormAlert variant={notice.variant}>{notice.text}</FormAlert>}
          <FormField
            id="current-password"
            label="Trenutna lozinka"
            type="password"
            autoComplete="current-password"
            error={errors.currentPassword?.message}
            {...register('currentPassword')}
          />
          <FormField
            id="new-password"
            label="Nova lozinka"
            type="password"
            autoComplete="new-password"
            error={errors.newPassword?.message}
            {...register('newPassword')}
          />
          <FormField
            id="confirm-password"
            label="Ponovi novu lozinku"
            type="password"
            autoComplete="new-password"
            error={errors.confirmPassword?.message}
            {...register('confirmPassword')}
          />
          <div>
            <Button type="submit" disabled={busy}>
              {busy ? 'Mijenjam…' : 'Promijeni lozinku'}
            </Button>
          </div>
        </form>
      </CardContent>
    </Card>
  )
}
