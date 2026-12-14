import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { SelectField } from '@/components/shared/SelectField'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { profileErrors } from './profileErrors'
import { profileSchema, type ProfileValues } from './profileSchema'
import { browserTimeZone, timeZoneOptions } from './timeZones'
import { useUpdateProfile } from './useUpdateProfile'
import { ZoneMismatchNotice } from './ZoneMismatchNotice'

const FIELDS = ['displayName', 'timeZoneId'] as const

/** Profil na Postavkama (O2, PLAN 9.2, D61): ime i vremenska zona; e-mail se samo prikazuje. */
export function ProfileCard() {
  const user = useAuthenticatedUser()
  const updateProfile = useUpdateProfile()
  const [notice, setNotice] = useState<Notice>()
  // Jednom pri otvaranju: nova vrijednost zone uvijek je s ovog popisa, pa ga ne treba ponovno slagati.
  const [computerZone] = useState(browserTimeZone)
  const [zoneOptions] = useState(() => timeZoneOptions(user.timeZoneId, computerZone, new Date()))

  const {
    register,
    control,
    handleSubmit,
    setError,
    setValue,
    reset,
    formState: { errors, isDirty },
  } = useForm<ProfileValues>({
    resolver: zodResolver(profileSchema),
    defaultValues: { displayName: user.displayName, timeZoneId: user.timeZoneId },
  })
  const zone = useWatch({ control, name: 'timeZoneId' })
  // "Spremljeno" više ne opisuje formu čim korisnik opet nešto promijeni; greška ostaje.
  const shownNotice = notice?.variant === 'success' && isDirty ? undefined : notice

  // Vraća spremljene vrijednosti i briše greške uz polja (D61).
  const cancel = () => {
    setNotice(undefined)
    reset({ displayName: user.displayName, timeZoneId: user.timeZoneId })
  }

  const onSubmit = handleSubmit((values) => {
    setNotice(undefined)
    updateProfile.mutate(values, {
      onSuccess: (saved) => {
        reset({ displayName: saved.displayName, timeZoneId: saved.timeZoneId })
        setNotice({ variant: 'success', text: 'Profil je spremljen.' })
      },
      onError: (error) => {
        const { fields, form } = profileErrors(error)
        FIELDS.filter((field) => fields[field]).forEach((field, index) =>
          setError(field, { message: fields[field] }, { shouldFocus: index === 0 }),
        )
        setNotice(form)
      },
    })
  })

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle>Profil</CardTitle>
        <CardDescription>E-mail: {user.email} (ne mijenja se)</CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
          {shownNotice && <FormAlert variant={shownNotice.variant}>{shownNotice.text}</FormAlert>}
          <FormField
            id="profile-name"
            label="Ime"
            autoComplete="name"
            error={errors.displayName?.message}
            {...register('displayName')}
          />
          <Controller
            control={control}
            name="timeZoneId"
            render={({ field }) => (
              <SelectField
                id="profile-time-zone"
                label="Vremenska zona"
                ref={field.ref}
                value={field.value}
                onChange={field.onChange}
                options={zoneOptions}
                error={errors.timeZoneId?.message}
                hint="U njoj se računaju „danas“, rokovi koji kasne i raspored."
              />
            )}
          />
          {zone !== computerZone && (
            <ZoneMismatchNotice
              computerZone={computerZone}
              onUseComputerZone={() =>
                setValue('timeZoneId', computerZone, { shouldDirty: true, shouldValidate: true })
              }
            />
          )}
          <div className="flex gap-2">
            <Button type="submit" disabled={!isDirty || updateProfile.isPending}>
              {updateProfile.isPending ? 'Spremam…' : 'Spremi'}
            </Button>
            <Button
              type="button"
              variant="outline"
              disabled={!isDirty || updateProfile.isPending}
              onClick={cancel}
            >
              Odustani
            </Button>
          </div>
        </form>
      </CardContent>
    </Card>
  )
}
