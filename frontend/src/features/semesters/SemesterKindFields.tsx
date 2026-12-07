import { useState } from 'react'
import { Controller, type Control, type FieldErrors } from 'react-hook-form'
import { FieldShell } from '@/components/shared/FieldShell'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import { describedById } from '@/lib/fieldIds'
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

const KINDS: SemesterKind[] = ['winter', 'summer', 'other']

/** Izbornici "Vrsta" (Zimski/Ljetni/Drugo) i "Akademska godina" (D29). */
export function SemesterKindFields({
  control,
  errors,
  onChoice,
  initialYear,
  isEditing = false,
}: SemesterKindFieldsProps) {
  // Popis godina računa se jednom: sljedeća, tekuća, 6 prošlih (+ godina uređivanog semestra).
  const [years] = useState(() => academicYearOptions(new Date(), initialYear))

  return (
    <Controller
      control={control}
      name="kind"
      render={({ field: kindField }) => (
        <div className="grid grid-cols-2 gap-4">
          <FieldShell
            id="semester-kind"
            label="Vrsta"
            hint={isEditing ? 'Promjena vrste ili godine ponovno predlaže datume.' : undefined}
          >
            <Select
              value={kindField.value}
              onValueChange={(value) => {
                kindField.onChange(value)
                onChoice(value as SemesterKind)
              }}
            >
              <SelectTrigger
                id="semester-kind"
                className="h-10 w-full"
                aria-describedby={isEditing ? describedById('semester-kind') : undefined}
              >
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {KINDS.map((kind) => (
                  <SelectItem key={kind} value={kind}>
                    {KIND_LABELS[kind]}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </FieldShell>

          {kindField.value !== 'other' && (
            <Controller
              control={control}
              name="academicYear"
              render={({ field: yearField }) => (
                <FieldShell
                  id="semester-year"
                  label="Akademska godina"
                  error={errors.academicYear?.message}
                >
                  <Select
                    value={yearField.value}
                    onValueChange={(value) => {
                      yearField.onChange(value)
                      onChoice(kindField.value, value)
                    }}
                  >
                    <SelectTrigger
                      id="semester-year"
                      className="h-10 w-full"
                      aria-invalid={errors.academicYear ? true : undefined}
                      aria-describedby={
                        errors.academicYear ? describedById('semester-year') : undefined
                      }
                    >
                      <SelectValue placeholder="Odaberi" />
                    </SelectTrigger>
                    <SelectContent>
                      {years.map((year) => (
                        <SelectItem key={year} value={String(year)}>
                          {academicYearLabel(year)}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </FieldShell>
              )}
            />
          )}
        </div>
      )}
    />
  )
}
