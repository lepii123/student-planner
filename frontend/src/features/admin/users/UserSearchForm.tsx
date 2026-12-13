import { Search } from 'lucide-react'
import { useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { USER_SEARCH_MAX_LENGTH } from './adminUsersApi'

type UserSearchFormProps = {
  /** Trenutna pretraga iz adrese (polje pokazuje što je traženo). */
  initialValue: string
  onSearch: (search: string) => void
}

/** Pretraga po imenu ili e-mailu (D55): Enter ili "Traži", ne pri svakom znaku (kao pretraga zadataka). */
export function UserSearchForm({ initialValue, onSearch }: UserSearchFormProps) {
  const [value, setValue] = useState(initialValue)

  const onSubmit = (event: FormEvent) => {
    event.preventDefault()
    onSearch(value.trim())
  }

  return (
    <form role="search" onSubmit={onSubmit} className="flex w-full max-w-md gap-2">
      <div className="relative flex-1">
        <Search
          className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
          aria-hidden
        />
        <Input
          type="search"
          aria-label="Traži korisnike po imenu ili e-mailu"
          placeholder="Traži po imenu ili e-mailu…"
          maxLength={USER_SEARCH_MAX_LENGTH}
          value={value}
          onChange={(event) => setValue(event.target.value)}
          className="h-10 bg-background pl-9"
        />
      </div>
      <Button type="submit" variant="outline" size="lg">
        Traži
      </Button>
    </form>
  )
}
