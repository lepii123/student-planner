import { Plus, X } from 'lucide-react'
import {
  useFieldArray,
  type Control,
  type FieldErrors,
  type UseFormRegister,
} from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { MAX_SUBTASKS, type TaskFormValues } from './taskSchema'

type TaskSubtasksFieldProps = {
  control: Control<TaskFormValues>
  register: UseFormRegister<TaskFormValues>
  errors: FieldErrors<TaskFormValues>
}

/**
 * Podzadaci pri stvaranju zadatka (koraci, npr. "Pročitati upute"). Kasnije se uređuju na
 * detalju zadatka (3.6b). Redoslijed je redoslijed unosa.
 */
export function TaskSubtasksField({ control, register, errors }: TaskSubtasksFieldProps) {
  const { fields, append, remove } = useFieldArray({ control, name: 'subtasks' })

  return (
    <fieldset className="flex flex-col gap-2">
      <legend className="mb-1.5 text-sm font-medium">Podzadaci (neobavezno)</legend>

      {fields.map((field, index) => {
        const id = `task-subtask-${index}`
        const error = errors.subtasks?.[index]?.title?.message
        return (
          <div key={field.id} className="flex flex-col gap-1">
            <div className="flex gap-1">
              <Label htmlFor={id} className="sr-only">
                Podzadatak {index + 1}
              </Label>
              <Input
                id={id}
                className="h-9"
                placeholder={`Korak ${index + 1}`}
                aria-invalid={error ? true : undefined}
                aria-describedby={error ? `${id}-error` : undefined}
                {...register(`subtasks.${index}.title`)}
              />
              <Button
                type="button"
                variant="ghost"
                size="icon"
                className="size-9 shrink-0"
                onClick={() => remove(index)}
                aria-label={`Ukloni podzadatak ${index + 1}`}
              >
                <X />
              </Button>
            </div>
            {error && (
              <p id={`${id}-error`} className="text-sm text-destructive">
                {error}
              </p>
            )}
          </div>
        )
      })}

      {errors.subtasks?.message && (
        <p className="text-sm text-destructive">{errors.subtasks.message}</p>
      )}

      <Button
        type="button"
        variant="outline"
        size="sm"
        className="w-fit"
        onClick={() => append({ title: '' })}
        disabled={fields.length >= MAX_SUBTASKS}
      >
        <Plus data-icon="inline-start" />
        Dodaj podzadatak
      </Button>
    </fieldset>
  )
}
