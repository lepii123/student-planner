import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { SelectField } from '@/components/shared/SelectField'
import { Button } from '@/components/ui/button'
import { ApiError } from '@/lib/apiClient'
import { RECURRENCES, SCHEDULE_KINDS, WEEKDAYS, type ScheduleSlot } from './scheduleApi'
import { formatTime, KIND_LABELS, RECURRENCE_LABELS, WEEKDAY_LABELS } from './scheduleLabels'
import { scheduleSchema, type ScheduleFormValues } from './scheduleSchema'
import { shiftedEnd, timeOptionsWith, type SlotSuggestion } from './scheduleTimes'
import { useScheduleMutations } from './useScheduleMutations'

type ScheduleSlotFormProps = {
  courseId: number
  /** Postojeći termin za izmjenu; bez njega forma dodaje novi. */
  slot?: ScheduleSlot
  /** Dan i vrijeme novog termina; pri uređivanju se ne koristi. */
  suggestion: SlotSuggestion
  onDone: () => void
}

const toOptions = <T extends string>(values: readonly T[], labels: Record<T, string>) =>
  values.map((value) => ({ value, label: labels[value] }))

const timeOptions = (value: string) =>
  timeOptionsWith(value).map((time) => ({ value: time, label: time }))

/** Forma termina rasporeda: dan, vrijeme, vrsta, učestalost i dvorana (PLAN 7.5, 8.1). */
export function ScheduleSlotForm({ courseId, slot, suggestion, onDone }: ScheduleSlotFormProps) {
  const { create, update } = useScheduleMutations(courseId)
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || update.isPending

  const { control, register, handleSubmit, setError, setValue, getValues, formState } =
    useForm<ScheduleFormValues>({
      resolver: zodResolver(scheduleSchema),
      defaultValues: {
        dayOfWeek: slot?.dayOfWeek ?? suggestion.dayOfWeek,
        startTime: slot ? formatTime(slot.startTime) : suggestion.startTime,
        endTime: slot ? formatTime(slot.endTime) : suggestion.endTime,
        kind: slot?.kind ?? 'lecture',
        recurrence: slot?.recurrence ?? 'weekly',
        location: slot?.location ?? '',
      },
    })
  const { errors, isSubmitted } = formState

  // Promjena početka pomiče i kraj, da trajanje termina ostane isto.
  const changeStart = (newStart: string) => {
    const end = shiftedEnd(getValues('startTime'), getValues('endTime'), newStart)
    setValue('startTime', newStart, { shouldValidate: isSubmitted })
    setValue('endTime', end, { shouldValidate: isSubmitted })
  }

  const onSubmit = handleSubmit((values) => {
    setFormError(undefined)
    const request = { ...values, location: values.location === '' ? null : values.location }
    const options = {
      onSuccess: onDone,
      onError: (error: Error) => {
        if (error instanceof ApiError && error.status === 400 && error.errors.EndTime) {
          setError('endTime', { message: 'Kraj mora biti nakon početka.' })
        } else if (error instanceof ApiError && error.status === 404) {
          // Termin je obrisan drugdje (npr. u drugoj kartici); popis se već osvježava (useScheduleMutations).
          setFormError('Termin više ne postoji. Popis termina je osvježen.')
        } else {
          setFormError('Spremanje nije uspjelo. Pokušaj ponovno.')
        }
      },
    }

    if (slot) {
      update.mutate({ slotId: slot.id, request }, options)
    } else {
      create.mutate(request, options)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}

      <div className="grid grid-cols-2 gap-4">
        <Controller
          control={control}
          name="dayOfWeek"
          render={({ field }) => (
            <SelectField
              id="slot-day"
              label="Dan"
              value={field.value}
              onChange={field.onChange}
              options={toOptions(WEEKDAYS, WEEKDAY_LABELS)}
              error={errors.dayOfWeek?.message}
            />
          )}
        />
        <Controller
          control={control}
          name="kind"
          render={({ field }) => (
            <SelectField
              id="slot-kind"
              label="Vrsta"
              value={field.value}
              onChange={field.onChange}
              options={toOptions(SCHEDULE_KINDS, KIND_LABELS)}
              error={errors.kind?.message}
            />
          )}
        />
      </div>

      <div className="grid grid-cols-2 gap-4">
        <Controller
          control={control}
          name="startTime"
          render={({ field }) => (
            <SelectField
              id="slot-start"
              label="Početak"
              value={field.value}
              onChange={changeStart}
              options={timeOptions(field.value)}
              error={errors.startTime?.message}
            />
          )}
        />
        <Controller
          control={control}
          name="endTime"
          render={({ field }) => (
            <SelectField
              id="slot-end"
              label="Kraj"
              value={field.value}
              onChange={field.onChange}
              options={timeOptions(field.value)}
              error={errors.endTime?.message}
            />
          )}
        />
      </div>

      <Controller
        control={control}
        name="recurrence"
        render={({ field }) => (
          <SelectField
            id="slot-recurrence"
            label="Učestalost"
            value={field.value}
            onChange={field.onChange}
            options={toOptions(RECURRENCES, RECURRENCE_LABELS)}
            error={errors.recurrence?.message}
            hint="Tjedni se broje od početka semestra: 1. tjedan je onaj u kojem semestar počinje."
          />
        )}
      />

      <FormField
        id="slot-location"
        label="Dvorana (neobavezno)"
        placeholder="npr. D-101"
        error={errors.location?.message}
        {...register('location')}
      />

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
