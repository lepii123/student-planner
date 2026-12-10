import type { Control, FieldErrors } from 'react-hook-form'
import { Controller } from 'react-hook-form'
import { DatePicker } from '@/components/shared/DatePicker'
import { FieldShell } from '@/components/shared/FieldShell'
import { SelectField } from '@/components/shared/SelectField'
import { timeOptionsWith } from '@/features/schedule/scheduleTimes'
import { describedById } from '@/lib/fieldIds'
import type { EventFormValues } from './eventSchema'

type EventTimeFieldsProps = {
  control: Control<EventFormValues>
  errors: FieldErrors<EventFormValues>
  /** Promjena datuma ili vremena početka (forma pomiče i kraj, da trajanje ostane isto). */
  onStartChange: (date: string, time: string) => void
  startDate: string
  startTime: string
}

const timeOptions = (value: string) =>
  timeOptionsWith(value).map((time) => ({ value: time, label: time }))

/**
 * Početak i kraj događaja: datum (dd/MM/yyyy, D30) i vrijeme u koracima od 15 min (D36).
 * Kraj može biti idući dan (npr. 22:00–01:00), najviše 14 dana nakon početka (D42).
 */
export function EventTimeFields({
  control,
  errors,
  onStartChange,
  startDate,
  startTime,
}: EventTimeFieldsProps) {
  return (
    <>
      <div className="grid grid-cols-2 gap-4">
        <FieldShell id="event-start-date" label="Početak" error={errors.startDate?.message}>
          <DatePicker
            id="event-start-date"
            label="Datum početka"
            value={startDate}
            onChange={(date) => onStartChange(date, startTime)}
            invalid={Boolean(errors.startDate)}
            describedBy={errors.startDate ? describedById('event-start-date') : undefined}
          />
        </FieldShell>
        <SelectField
          id="event-start-time"
          label="Vrijeme početka"
          value={startTime}
          onChange={(time) => onStartChange(startDate, time)}
          options={timeOptions(startTime)}
          error={errors.startTime?.message}
        />
      </div>

      <div className="grid grid-cols-2 gap-4">
        <Controller
          control={control}
          name="endDate"
          render={({ field }) => (
            <FieldShell id="event-end-date" label="Kraj" error={errors.endDate?.message}>
              <DatePicker
                id="event-end-date"
                label="Datum kraja"
                value={field.value}
                onChange={field.onChange}
                invalid={Boolean(errors.endDate)}
                describedBy={errors.endDate ? describedById('event-end-date') : undefined}
              />
            </FieldShell>
          )}
        />
        <Controller
          control={control}
          name="endTime"
          render={({ field }) => (
            <SelectField
              id="event-end-time"
              label="Vrijeme kraja"
              value={field.value}
              onChange={field.onChange}
              options={timeOptions(field.value)}
              error={errors.endTime?.message}
            />
          )}
        />
      </div>
    </>
  )
}
