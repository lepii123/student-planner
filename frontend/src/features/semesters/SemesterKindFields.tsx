import { useState } from 'react'
import { Controller, type Control, type FieldErrors } from 'react-hook-form'
import { SelectField } from '@/components/shared/SelectField'
import {
  academicYearLabel,
  academicYearOptions,
  KIND_LABELS,
  type SemesterKind,
} from './semesterDefaults'
import type { SemesterFormValues } from './semesterSchema'

type SemesterKindFieldsProps = {
  control: Control<SemesterFormValues>
  errors: FieldErrors<SemesterFormValues>
  /**
   * Poziva se nakon odabira vrste ili godine (forma tada predlaže datume).
   * Bez godine forma uzima već odabranu.
   */
  onChoice: (kind: SemesterKind, academicYear?: string) => void
  /** Godina semestra koji se uređuje (ulazi u izbornik i kad je starija od ponuđenih). */
  initialYear?: number
  /** Uređivanje: napomena da promjena vrste/godine ponovno predlaže datume. */
  isEditing?: boolean
}

const KIND_OPTIONS = (['winter', 'summer', 'other'] as const).map((kind) => ({
  value: kind,
  label: KIND_LABELS[kind],
}))

/** Izbornici "Vrsta" (Zimski/Ljetni/Drugo) i "Akademska godina" (D29). */
export function SemesterKindFields({
  control,
  errors,
  onChoice,
  initialYear,
  isEditing = false,
}: SemesterKindFieldsProps) {
  // Popis godina računa se jednom: sljedeća, tekuća, 6 prošlih (+ godina uređivanog semestra).
  const [yearOptions] = useState(() =>
    academicYearOptions(new Date(), initialYear).map((year) => ({
      value: String(year),
      label: academicYearLabel(year),
    })),
  )

  return (
    <Controller
      control={control}
      name="kind"
      render={({ field: kindField }) => (
        <div className="grid grid-cols-2 gap-4">
          <SelectField
            id="semester-kind"
            label="Vrsta"
            value={kindField.value}
            onChange={(value) => {
              kindField.onChange(value)
              onChoice(value as SemesterKind)
            }}
            options={KIND_OPTIONS}
            hint={isEditing ? 'Promjena vrste ili godine ponovno predlaže datume.' : undefined}
          />

          {kindField.value !== 'other' && (
            <Controller
              control={control}
              name="academicYear"
              render={({ field: yearField }) => (
                <SelectField
                  id="semester-year"
                  label="Akademska godina"
                  value={yearField.value}
                  onChange={(value) => {
                    yearField.onChange(value)
                    onChoice(kindField.value, value)
                  }}
                  options={yearOptions}
                  error={errors.academicYear?.message}
                />
              )}
            />
          )}
        </div>
      )}
    />
  )
}
