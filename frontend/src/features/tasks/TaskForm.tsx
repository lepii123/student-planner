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
import { TaskDueFields } from './TaskDueFields'
import { TaskSubtasksField } from './TaskSubtasksField'
import { taskFormDefaults, toCreateTaskRequest, toSaveTaskRequest } from './taskFormValues'
import { PRIORITY_OPTION_LABELS, TYPE_LABELS } from './taskLabels'
import { taskSchema, type TaskFormValues } from './taskSchema'
import { TASK_PRIORITIES, TASK_TYPES, type Task } from './tasksApi'
import { useTaskMutations } from './useTaskMutations'

// Radix Select ne dopušta praznu vrijednost stavke, pa "bez kolegija" ima svoju oznaku.
const NO_COURSE = 'none'

type TaskFormProps = {
  /** Postojeći zadatak za izmjenu; bez njega forma stvara novi (s podzadacima). */
  task?: Task
  /** Kolegij unaprijed odabran za novi zadatak (npr. sa stranice kolegija, 3.6b). */
  defaultCourseId?: number
  courses: Course[]
  onDone: (saved: Task) => void
  onCancel: () => void
}

/** Forma zadatka (PLAN 8.1): naziv, opis, vrsta, prioritet, kolegij, rok, procjena, podzadaci. */
export function TaskForm({ task, defaultCourseId, courses, onDone, onCancel }: TaskFormProps) {
  const { create, update } = useTaskMutations()
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || update.isPending

  const {
    control,
    register,
    handleSubmit,
    setError,
    setValue,
    formState: { errors },
  } = useForm<TaskFormValues>({
    resolver: zodResolver(taskSchema),
    defaultValues: taskFormDefaults(task, defaultCourseId),
  })

  // useWatch (umjesto watch): polje vremena zna je li datum odabran.
  const dueDate = useWatch({ control, name: 'dueDate' })

  const onSubmit = handleSubmit((values) => {
    setFormError(undefined)
    const options = {
      onSuccess: onDone,
      onError: (error: Error) => {
        if (error instanceof ApiError && error.status === 400 && error.errors.CourseId) {
          setError('courseId', { message: 'Kolegij više ne postoji. Odaberi drugi.' })
        } else if (error instanceof ApiError && error.status === 404) {
          setFormError('Zadatak više ne postoji. Osvježi stranicu.')
        } else {
          setFormError('Spremanje nije uspjelo. Provjeri podatke i pokušaj ponovno.')
        }
      },
    }

    if (task) {
      update.mutate({ id: task.id, request: toSaveTaskRequest(values) }, options)
    } else {
      create.mutate(toCreateTaskRequest(values), options)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}

      <FormField
        id="task-title"
        label="Naziv"
        placeholder="npr. Kolokvij iz baza podataka"
        error={errors.title?.message}
        {...register('title')}
      />

      <FieldShell
        id="task-description"
        label="Opis (neobavezno)"
        error={errors.description?.message}
      >
        <Textarea
          id="task-description"
          rows={3}
          className="max-h-40"
          aria-invalid={errors.description ? true : undefined}
          aria-describedby={errors.description ? describedById('task-description') : undefined}
          {...register('description')}
        />
      </FieldShell>

      <div className="grid grid-cols-2 gap-4">
        <Controller
          control={control}
          name="type"
          render={({ field }) => (
            <SelectField
              id="task-type"
              label="Vrsta"
              value={field.value}
              onChange={field.onChange}
              options={TASK_TYPES.map((type) => ({ value: type, label: TYPE_LABELS[type] }))}
              error={errors.type?.message}
            />
          )}
        />
        <Controller
          control={control}
          name="priority"
          render={({ field }) => (
            <SelectField
              id="task-priority"
              label="Prioritet"
              value={field.value}
              onChange={field.onChange}
              options={TASK_PRIORITIES.map((priority) => ({
                value: priority,
                label: PRIORITY_OPTION_LABELS[priority],
              }))}
              error={errors.priority?.message}
            />
          )}
        />
      </div>

      <div className="grid grid-cols-2 gap-4">
        <Controller
          control={control}
          name="courseId"
          render={({ field }) => (
            <SelectField
              id="task-course"
              label="Kolegij"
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
        <FormField
          id="task-estimate"
          label="Procjena (minute, neobavezno)"
          type="number"
          min={1}
          max={10000}
          placeholder="npr. 90 = 1 h 30 min"
          error={errors.estimatedMinutes?.message}
          {...register('estimatedMinutes', { valueAsNumber: true })}
        />
      </div>

      <TaskDueFields
        control={control}
        errors={errors}
        dueDate={dueDate}
        onClear={() => {
          setValue('dueDate', '')
          setValue('dueTime', '', { shouldValidate: true })
          // Gumb ✕ nestaje; fokus ide na birač datuma, a ne na početak stranice.
          document.getElementById('task-due-date')?.focus()
        }}
      />

      {!task && <TaskSubtasksField control={control} register={register} errors={errors} />}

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
