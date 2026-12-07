import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { FieldShell } from '@/components/shared/FieldShell'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { Button } from '@/components/ui/button'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import type { Semester } from '@/features/semesters/semestersApi'
import { ApiError } from '@/lib/apiClient'
import { describedById } from '@/lib/fieldIds'
import { ColorPicker } from './ColorPicker'
import { DEFAULT_COURSE_COLOR } from './courseColors'
import { courseSchema, type CourseFormValues } from './courseSchema'
import type { Course } from './coursesApi'
import { useCourseMutations } from './useCourseMutations'

type CourseFormProps = {
  /** Postojeći kolegij za izmjenu; bez njega forma stvara novi. */
  course?: Course
  /** Semestar unaprijed odabran za novi kolegij (npr. "Dodaj kolegij" na kartici semestra). */
  defaultSemesterId?: number
  semesters: Semester[]
  onDone: (saved: Course) => void
  onCancel: () => void
}

/** Forma kolegija: naziv, kratica, ECTS, semestar i boja (PLAN 8.1). */
export function CourseForm({
  course,
  defaultSemesterId,
  semesters,
  onDone,
  onCancel,
}: CourseFormProps) {
  const { create, update } = useCourseMutations()
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || update.isPending

  const {
    control,
    register,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<CourseFormValues>({
    resolver: zodResolver(courseSchema),
    defaultValues: {
      name: course?.name ?? '',
      abbreviation: course?.abbreviation ?? '',
      color: course?.color ?? DEFAULT_COURSE_COLOR,
      ects: course?.ects ?? 5,
      semesterId: String(course?.semesterId ?? defaultSemesterId ?? ''),
    },
  })

  const onSubmit = handleSubmit((values) => {
    setFormError(undefined)
    const request = {
      name: values.name,
      abbreviation: values.abbreviation === '' ? null : values.abbreviation,
      color: values.color,
      ects: values.ects,
      semesterId: Number(values.semesterId),
    }
    const options = {
      onSuccess: onDone,
      onError: (error: Error) => {
        if (error instanceof ApiError && error.status === 400 && error.errors.SemesterId) {
          setError('semesterId', { message: 'Semestar više ne postoji. Odaberi drugi.' })
        } else if (error instanceof ApiError && error.status === 404) {
          setFormError('Kolegij više ne postoji. Osvježi stranicu.')
        } else {
          setFormError('Spremanje nije uspjelo. Pokušaj ponovno.')
        }
      },
    }

    if (course) {
      update.mutate({ id: course.id, request }, options)
    } else {
      create.mutate(request, options)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}

      <FormField
        id="course-name"
        label="Naziv"
        placeholder="npr. Baze podataka"
        error={errors.name?.message}
        {...register('name')}
      />

      <div className="grid grid-cols-2 gap-4">
        <FormField
          id="course-abbreviation"
          label="Kratica (neobavezno)"
          placeholder="npr. BP"
          error={errors.abbreviation?.message}
          {...register('abbreviation')}
        />
        <FormField
          id="course-ects"
          label="ECTS"
          type="number"
          min={1}
          max={30}
          error={errors.ects?.message}
          {...register('ects', { valueAsNumber: true })}
        />
      </div>

      <Controller
        control={control}
        name="semesterId"
        render={({ field }) => (
          <FieldShell id="course-semester" label="Semestar" error={errors.semesterId?.message}>
            <Select value={field.value} onValueChange={field.onChange}>
              <SelectTrigger
                id="course-semester"
                className="h-10 w-full"
                aria-invalid={errors.semesterId ? true : undefined}
                aria-describedby={errors.semesterId ? describedById('course-semester') : undefined}
              >
                <SelectValue placeholder="Odaberi semestar" />
              </SelectTrigger>
              <SelectContent>
                {semesters.map((semester) => (
                  <SelectItem key={semester.id} value={String(semester.id)}>
                    {semester.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FieldShell>
        )}
      />

      <Controller
        control={control}
        name="color"
        render={({ field }) => (
          <FieldShell
            id="course-color"
            label="Boja (u kalendaru i na karticama)"
            error={errors.color?.message}
          >
            <ColorPicker
              id="course-color"
              value={field.value}
              onChange={field.onChange}
              describedBy={errors.color ? describedById('course-color') : undefined}
            />
          </FieldShell>
        )}
      />

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="outline" onClick={onCancel}>
          Odustani
        </Button>
        <Button type="submit" disabled={isSaving}>
          {isSaving ? 'Spremam…' : 'Spremi'}
        </Button>
      </div>
    </form>
  )
}
