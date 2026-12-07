import { X } from 'lucide-react'
import type { Control, FieldErrors } from 'react-hook-form'
import { Controller } from 'react-hook-form'
import { DatePicker } from '@/components/shared/DatePicker'
import { FieldShell } from '@/components/shared/FieldShell'
import { SelectField } from '@/components/shared/SelectField'
import { Button } from '@/components/ui/button'
import { formatTime } from '@/features/schedule/scheduleLabels'
import { timeOptionsWith } from '@/features/schedule/scheduleTimes'
import { describedById } from '@/lib/fieldIds'
import type { TaskFormValues } from './taskSchema'

// Radix Select ne dopušta praznu vrijednost stavke, pa "cijeli dan" ima svoju oznaku.
const WHOLE_DAY = 'whole-day'

type TaskDueFieldsProps = {
  control: Control<TaskFormValues>
  errors: FieldErrors<TaskFormValues>
  dueDate: string
  /** Uklanja rok (datum i vrijeme). */
  onClear: () => void
}

/**
 * Rok zadatka (7.1): datum je neobavezan, vrijeme samo uz datum. Bez vremena rok vrijedi cijeli
 * dan i zadatak kasni tek od ponoći. Vrijeme se bira u koracima od 15 min, kao u rasporedu (D36).
 */
export function TaskDueFields({ control, errors, dueDate, onClear }: TaskDueFieldsProps) {
  return (
    <div className="grid grid-cols-2 gap-4">
      <Controller
        control={control}
        name="dueDate"
        render={({ field }) => (
          <FieldShell id="task-due-date" label="Rok (neobavezno)" error={errors.dueDate?.message}>
            <div className="flex gap-1">
              {/* min-w-0 + flex-1: birač se suzi i ostavi mjesta gumbu ✕ (inače ga gura u susjedni stupac). */}
              <div className="min-w-0 flex-1">
                <DatePicker
                  id="task-due-date"
                  label="Rok"
                  value={field.value}
                  onChange={field.onChange}
                  invalid={Boolean(errors.dueDate)}
                  describedBy={errors.dueDate ? describedById('task-due-date') : undefined}
                />
              </div>
              {field.value && (
                <Button
                  type="button"
                  variant="ghost"
                  size="icon"
                  className="size-10 shrink-0"
                  onClick={onClear}
                  aria-label="Ukloni rok"
                  title="Ukloni rok"
                >
                  <X />
                </Button>
              )}
            </div>
          </FieldShell>
        )}
      />

      <Controller
        control={control}
        name="dueTime"
        render={({ field }) => (
          <SelectField
            id="task-due-time"
            label="Vrijeme roka"
            value={field.value === '' ? WHOLE_DAY : field.value}
            onChange={(value) => field.onChange(value === WHOLE_DAY ? '' : value)}
            options={[
              { value: WHOLE_DAY, label: 'Cijeli dan' },
              ...timeOptionsWith(field.value).map((time) => ({
                value: time,
                label: formatTime(time),
              })),
            ]}
            error={errors.dueTime?.message}
            hint={dueDate ? undefined : 'Prvo odaberi datum.'}
            disabled={!dueDate && field.value === ''}
          />
        )}
      />
    </div>
  )
}
