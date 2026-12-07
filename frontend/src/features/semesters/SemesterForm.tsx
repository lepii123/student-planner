import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { DatePicker } from '@/components/shared/DatePicker'
import { FieldShell } from '@/components/shared/FieldShell'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { Button } from '@/components/ui/button'
import { ApiError } from '@/lib/apiClient'
import { describedById } from '@/lib/fieldIds'
import { SemesterKindFields } from './SemesterKindFields'
import {
  buildSemesterName,
  defaultEndDate,
  parseSemesterName,
  suggestedStartDate,
} from './semesterDefaults'
import { DURATION_MESSAGE, semesterSchema, type SemesterFormValues } from './semesterSchema'
import type { Semester } from './semestersApi'
import { useSemesterMutations } from './useSemesterMutations'

type SemesterFormProps = {
  /** Postojeći semestar za izmjenu; bez njega forma stvara novi. */
  semester?: Semester
  onDone: () => void
}

function initialValues(semester?: Semester): SemesterFormValues {
  if (!semester) {
    return { kind: 'winter', academicYear: '', customName: '', startDate: '', endDate: '' }
  }
  const parsed = parseSemesterName(semester.name)
  return {
    kind: parsed.kind,
    academicYear: parsed.kind === 'other' ? '' : String(parsed.startYear),
    customName: parsed.kind === 'other' ? parsed.customName : '',
    startDate: semester.startDate,
    endDate: semester.endDate,
  }
}

/**
 * Forma semestra (D29). Odabir vrste i godine predlaže početak; promjena početka postavlja kraj
 * na 16 tjedana. Kraj se može ručno pomaknuti unutar 12–18 tjedana.
 */
export function SemesterForm({ semester, onDone }: SemesterFormProps) {
  const { create, update } = useSemesterMutations()
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || update.isPending

  const { control, register, handleSubmit, setError, setValue, getValues, trigger, formState } =
    useForm<SemesterFormValues>({
      resolver: zodResolver(semesterSchema),
      defaultValues: initialValues(semester),
    })
  const { errors, isSubmitted } = formState
  // Akademska godina semestra koji se uređuje (izbornik je mora sadržavati i kad je stara).
  const parsedName = semester ? parseSemesterName(semester.name) : undefined
  const editedYear = parsedName && parsedName.kind !== 'other' ? parsedName.startYear : undefined
  // useWatch (umjesto watch): komponenta se osvježi kad se vrsta promijeni.
  const kind = useWatch({ control, name: 'kind' })

  const setStart = (startDate: string) => {
    setValue('startDate', startDate, { shouldValidate: isSubmitted })
    setValue('endDate', defaultEndDate(startDate), { shouldValidate: isSubmitted })
  }

  // Nakon odabira zimskog/ljetnog i godine predloži datume (mogu se promijeniti).
  const suggestDates = (
    newKind: SemesterFormValues['kind'],
    year: string = getValues('academicYear'),
  ) => {
    // I kod novog i kod uređivanja: promjena vrste ili godine je izričita radnja, pa se datumi
    // usklađuju s njom (inače bi naziv rekao "2027./2028.", a datumi ostali u 2026., D29).
    // Datumi se nakon toga mogu ručno pomaknuti, ali početak mora ostati u toj akademskoj godini.
    if (newKind !== 'other' && year !== '') {
      setStart(suggestedStartDate(newKind, Number(year)))
    } else if (newKind === 'other' && isSubmitted) {
      // "Drugo" nema akademsku godinu: makni zaostalu grešku "početak izvan godine".
      void trigger('startDate')
    }
  }

  const onSubmit = handleSubmit((values) => {
    setFormError(undefined)
    const request = {
      name:
        values.kind === 'other'
          ? values.customName.trim()
          : buildSemesterName(values.kind, Number(values.academicYear)),
      startDate: values.startDate,
      endDate: values.endDate,
    }
    const options = {
      onSuccess: onDone,
      onError: (error: Error) => {
        if (error instanceof ApiError && error.status === 400 && error.errors.EndDate) {
          // Backend javlja dvije greške uz EndDate; koja je, vidi se iz samih datuma.
          setError('endDate', {
            message:
              values.endDate <= values.startDate
                ? 'Kraj semestra mora biti nakon početka.'
                : DURATION_MESSAGE,
          })
        } else if (error instanceof ApiError && error.status === 400 && error.errors.StartDate) {
          // Preklapanje provjerava samo backend (zna sve semestre korisnika), D32.
          setError('startDate', {
            message: 'Semestar se preklapa s drugim semestrom. Promijeni datume.',
          })
        } else if (error instanceof ApiError && error.status === 404) {
          setFormError('Semestar više ne postoji. Osvježi stranicu.')
        } else {
          setFormError('Spremanje nije uspjelo. Pokušaj ponovno.')
        }
      },
    }

    if (semester) {
      update.mutate({ id: semester.id, request }, options)
    } else {
      create.mutate(request, options)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}

      <SemesterKindFields
        control={control}
        errors={errors}
        onChoice={suggestDates}
        initialYear={editedYear}
        isEditing={!!semester}
      />

      {kind === 'other' && (
        <FormField
          id="semester-name"
          label="Naziv"
          placeholder="npr. Ljetna škola 2027."
          error={errors.customName?.message}
          {...register('customName')}
        />
      )}

      <div className="grid grid-cols-2 gap-4">
        <FieldShell id="semester-start" label="Početak nastave" error={errors.startDate?.message}>
          <Controller
            control={control}
            name="startDate"
            render={({ field }) => (
              <DatePicker
                id="semester-start"
                label="Početak nastave"
                value={field.value}
                onChange={setStart}
                invalid={!!errors.startDate}
                describedBy={errors.startDate ? describedById('semester-start') : undefined}
              />
            )}
          />
        </FieldShell>
        <FieldShell
          id="semester-end"
          label="Kraj nastave"
          error={errors.endDate?.message}
          hint="Postavlja se na 16 tjedana; možeš ga pomaknuti (12–18 tjedana)."
        >
          <Controller
            control={control}
            name="endDate"
            render={({ field }) => (
              <DatePicker
                id="semester-end"
                label="Kraj nastave"
                value={field.value}
                onChange={field.onChange}
                invalid={!!errors.endDate}
                describedBy={describedById('semester-end')}
              />
            )}
          />
        </FieldShell>
      </div>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="outline" onClick={onDone}>
          Odustani
        </Button>
        <Button type="submit" disabled={isSaving}>
          {isSaving ? 'Spremam…' : 'Spremi'}
        </Button>
      </div>
    </form>
  )
}
