import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import { GRADE_OPTIONS, gradeToOption, optionToGrade } from './gradeFormat'

type GradeSelectProps = {
  grade: number | null
  /** Naziv kolegija, da čitač zaslona zna čija se ocjena mijenja. */
  courseName: string
  onChange: (grade: number | null) => void
  disabled?: boolean
}

/** Izbornik konačne ocjene: „—“ (nije ocijenjen) ili 1–5 s nazivom (7.7). */
export function GradeSelect({ grade, courseName, onChange, disabled }: GradeSelectProps) {
  return (
    <Select
      value={gradeToOption(grade)}
      onValueChange={(value) => onChange(optionToGrade(value))}
      disabled={disabled}
    >
      <SelectTrigger size="sm" className="w-40" aria-label={`Ocjena kolegija „${courseName}“`}>
        <SelectValue />
      </SelectTrigger>
      <SelectContent>
        {GRADE_OPTIONS.map((option) => (
          <SelectItem key={option.value} value={option.value}>
            {option.label}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  )
}
