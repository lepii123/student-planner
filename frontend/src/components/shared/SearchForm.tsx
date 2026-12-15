import { Search } from 'lucide-react'
import { useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'

type SearchFormProps = {
  /** Trenutna pretraga iz adrese (polje pokazuje što je traženo). */
  initialValue: string
  /** Opis polja za čitače zaslona, npr. „Traži obavijesti“. */
  label: string
  placeholder: string
  maxLength: number
  onSearch: (search: string) => void
}

/**
 * Pretraga na popisima (korisnici, obavijesti): traži se na Enter ili „Traži“, ne pri svakom znaku.
 * „Očisti“ se pojavi dok je pretraga aktivna. Pozivatelj daje key={pretraga}, da se polje osvježi
 * kad se pretraga promijeni izvana.
 */
export function SearchForm({
  initialValue,
  label,
  placeholder,
  maxLength,
  onSearch,
}: SearchFormProps) {
  const [value, setValue] = useState(initialValue)

  const onSubmit = (event: FormEvent) => {
    event.preventDefault()
    onSearch(value.trim())
  }

  return (
    <div className="flex items-center gap-3">
      <form role="search" onSubmit={onSubmit} className="flex w-full max-w-md gap-2">
        <div className="relative flex-1">
          <Search
            className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
            aria-hidden
          />
          <Input
            type="search"
            aria-label={label}
            placeholder={placeholder}
            maxLength={maxLength}
            value={value}
            onChange={(event) => setValue(event.target.value)}
            className="h-10 bg-background pl-9"
          />
        </div>
        <Button type="submit" variant="outline" size="lg">
          Traži
        </Button>
      </form>
      {initialValue && (
        <Button variant="ghost" size="lg" onClick={() => onSearch('')}>
          Očisti
        </Button>
      )}
    </div>
  )
}
