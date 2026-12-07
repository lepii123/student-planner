import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'

// Radix Select ne dopušta praznu vrijednost stavke, pa "sve" ima svoju oznaku.
const ANY = 'any'

type TaskFilterSelectProps<T extends string> = {
  /** Naziv za čitač zaslona (npr. "Kolegij"). */
  label: string
  /** undefined = bez filtra ("Sve vrste", "Svi kolegiji"…). */
  value: T | undefined
  anyLabel: string
  options: { value: T; label: string }[]
  onChange: (value: T | undefined) => void
}

/**
 * Izbornik jednog filtra popisa zadataka. Vrijednost iz adrese koje nema među opcijama (npr.
 * obrisan kolegij) prikazuje se kao "Nepoznato", umjesto praznog okidača.
 */
export function TaskFilterSelect<T extends string>({
  label,
  value,
  anyLabel,
  options,
  onChange,
}: TaskFilterSelectProps<T>) {
  const unknown = value !== undefined && !options.some((option) => option.value === value)

  return (
    <Select value={value ?? ANY} onValueChange={(v) => onChange(v === ANY ? undefined : (v as T))}>
      <SelectTrigger className="h-9 max-w-56 min-w-36 bg-card" aria-label={label}>
        <SelectValue />
      </SelectTrigger>
      <SelectContent className="max-h-72">
        <SelectItem value={ANY}>{anyLabel}</SelectItem>
        {unknown && <SelectItem value={value}>Nepoznato</SelectItem>}
        {options.map((option) => (
          <SelectItem key={option.value} value={option.value}>
            {option.label}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  )
}
