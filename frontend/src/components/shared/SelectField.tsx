import { FieldShell } from '@/components/shared/FieldShell'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import { describedById } from '@/lib/fieldIds'

type SelectFieldProps = {
  id: string
  label: string
  value: string
  onChange: (value: string) => void
  options: { value: string; label: string }[]
  error?: string
  hint?: string
  placeholder?: string
  disabled?: boolean
}

/** Oznaka + izbornik (shadcn Select) + greška ili objašnjenje, povezani za čitače zaslona. */
export function SelectField({
  id,
  label,
  value,
  onChange,
  options,
  error,
  hint,
  placeholder = 'Odaberi',
  disabled,
}: SelectFieldProps) {
  return (
    <FieldShell id={id} label={label} error={error} hint={hint}>
      <Select value={value} onValueChange={onChange} disabled={disabled}>
        <SelectTrigger
          id={id}
          className="h-10 w-full"
          aria-invalid={error ? true : undefined}
          aria-describedby={error || hint ? describedById(id) : undefined}
        >
          <SelectValue placeholder={placeholder} />
        </SelectTrigger>
        <SelectContent className="max-h-72">
          {options.map((option) => (
            <SelectItem key={option.value} value={option.value}>
              {option.label}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </FieldShell>
  )
}
