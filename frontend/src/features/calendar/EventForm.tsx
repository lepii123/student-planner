import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { FieldShell } from '@/components/shared/FieldShell'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { SelectField } from '@/components/shared/SelectField'
import { Button } from '@/components/ui/button'
import { Textarea } from '@/components/ui/textarea'
import type { Course } from '@/features/courses/coursesApi'
import { ApiError } from '@/lib/apiClient'
import { describedById } from '@/lib/fieldIds'
import { CATEGORY_LABELS } from './eventCategories'
import { EventDeleteButton } from './EventDeleteButton'
import { eventFormDefaults, toSaveEventRequest, type EventFormSource } from './eventFormValues'
import { eventSchema, type EventFormValues } from './eventSchema'
import { EVENT_CATEGORIES } from './eventsApi'
import { EventTimeFields } from './EventTimeFields'
import { shiftedEnd } from './eventTimes'
import { useEventMutations } from './useEventMutations'

// Radix Select ne dopušta praznu vrijednost stavke, pa "bez kolegija" ima svoju oznaku.
const NO_COURSE = 'none'

type EventFormProps = {
  /** Postojeći događaj za izmjenu ili termin novog. */
  source: EventFormSource
  courses: Course[]
  onDone: () => void
  onCancel: () => void
}

/** Forma vlastitog događaja (PLAN 8.1, D42): naziv, kategorija, kolegij, početak i kraj, mjesto, opis. */
export function EventForm({ source, courses, onDone, onCancel }: EventFormProps) {
  const event = 'event' in source ? source.event : undefined
  const { create, update, remove } = useEventMutations()
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || update.isPending

  const { control, register, handleSubmit, setError, setValue, getValues, formState } =
    useForm<EventFormValues>({
      resolver: zodResolver(eventSchema),
      defaultValues: eventFormDefaults(source),
    })
  const { errors, isSubmitted } = formState
  const [startDate, startTime] = useWatch({ control, name: ['startDate', 'startTime'] })

  // Promjena početka pomiče i kraj, da trajanje ostane isto.
  const changeStart = (date: string, time: string) => {
    const end = shiftedEnd(getValues(), date, time)
    const options = { shouldValidate: isSubmitted }
    setValue('startDate', date, options)
    setValue('startTime', time, options)
    setValue('endDate', end.endDate, options)
    setValue('endTime', end.endTime, options)
  }

  const onSubmit = handleSubmit((values) => {
    setFormError(undefined)
    const request = toSaveEventRequest(values)
    const options = {
      onSuccess: onDone,
      onError: (error: Error) => {
        // Greške polja s backenda (400) prikazuju se sve, svaka uz svoje polje.
        const fieldErrors: Record<string, string[]> =
          error instanceof ApiError && error.status === 400 ? error.errors : {}
        if (fieldErrors.CourseId) {
          setError('courseId', { message: 'Kolegij više ne postoji. Odaberi drugi.' })
        }
        if (fieldErrors.StartAtUtc) {
          setError('startDate', { message: 'Početak nije ispravan. Provjeri datum i vrijeme.' })
        }
        if (fieldErrors.EndAtUtc) {
          setError('endDate', { message: 'Kraj nije ispravan. Provjeri datum i trajanje.' })
        }
        if (fieldErrors.CourseId || fieldErrors.StartAtUtc || fieldErrors.EndAtUtc) {
          return
        }
        if (error instanceof ApiError && error.status === 404) {
          setFormError('Događaj više ne postoji. Možda je obrisan.')
        } else {
          setFormError('Spremanje nije uspjelo. Provjeri podatke i pokušaj ponovno.')
        }
      },
    }

    if (event) {
      update.mutate({ id: event.id, request }, options)
    } else {
      create.mutate(request, options)
    }
  })

  const onDelete = (id: number) => {
    setFormError(undefined)
    remove.mutate(id, {
      onSuccess: onDone,
      onError: () => setFormError('Brisanje nije uspjelo. Pokušaj ponovno.'),
    })
  }

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}

      <FormField
        id="event-title"
        label="Naziv"
        placeholder="npr. Trening, posao, učenje"
        error={errors.title?.message}
        {...register('title')}
      />

      <div className="grid grid-cols-2 gap-4">
        <Controller
          control={control}
          name="category"
          render={({ field }) => (
            <SelectField
              id="event-category"
              label="Kategorija"
              value={field.value}
              onChange={field.onChange}
              options={EVENT_CATEGORIES.map((category) => ({
                value: category,
                label: CATEGORY_LABELS[category],
              }))}
              error={errors.category?.message}
            />
          )}
        />
        <Controller
          control={control}
          name="courseId"
          render={({ field }) => (
            <SelectField
              id="event-course"
              label="Kolegij (neobavezno)"
              value={field.value === '' ? NO_COURSE : field.value}
              onChange={(value) => field.onChange(value === NO_COURSE ? '' : value)}
              options={[
                { value: NO_COURSE, label: 'Bez kolegija' },
                ...courses.map((course) => ({ value: String(course.id), label: course.name })),
              ]}
              error={errors.courseId?.message}
            />
          )}
        />
      </div>

      <EventTimeFields
        control={control}
        errors={errors}
        startDate={startDate}
        startTime={startTime}
        onStartChange={changeStart}
      />

      <FormField
        id="event-location"
        label="Mjesto (neobavezno)"
        placeholder="npr. Teretana, Knjižnica"
        error={errors.location?.message}
        {...register('location')}
      />

      <FieldShell
        id="event-description"
        label="Opis (neobavezno)"
        error={errors.description?.message}
      >
        <Textarea
          id="event-description"
          rows={3}
          className="max-h-40"
          aria-invalid={errors.description ? true : undefined}
          aria-describedby={errors.description ? describedById('event-description') : undefined}
          {...register('description')}
        />
      </FieldShell>

      <div className="flex items-center gap-2 pt-2">
        {event && (
          <EventDeleteButton
            title={event.title}
            isDeleting={remove.isPending}
            disabled={isSaving}
            onConfirm={() => onDelete(event.id)}
          />
        )}
        <div className="ml-auto flex gap-2">
          <Button type="button" variant="outline" onClick={onCancel}>
            Odustani
          </Button>
          <Button type="submit" disabled={isSaving || remove.isPending}>
            {isSaving ? 'Spremam…' : 'Spremi'}
          </Button>
        </div>
      </div>
    </form>
  )
}
