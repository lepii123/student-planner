import { Search } from 'lucide-react'
import { useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router'
import { Input } from '@/components/ui/input'
import { MAX_SEARCH_LENGTH } from '@/features/tasks/taskFilters'

type TaskSearchProps = {
  /** Trenutna pretraga iz adrese (na stranici Zadaci), da polje pokazuje što je traženo. */
  initialValue: string
}

/**
 * Pretraga zadataka u gornjoj traci (PLAN 6.2): Enter otvara popis zadataka s pretragom po
 * naslovu i opisu (?search=…); ostali filtri se tada poništavaju.
 */
export function TaskSearch({ initialValue }: TaskSearchProps) {
  const navigate = useNavigate()
  const [value, setValue] = useState(initialValue)

  const onSubmit = (event: FormEvent) => {
    event.preventDefault()
    const search = value.trim()
    navigate(search ? `/app/tasks?${new URLSearchParams({ search })}` : '/app/tasks')
  }

  return (
    <form role="search" onSubmit={onSubmit} className="relative w-full max-w-sm">
      <Search
        className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
        aria-hidden
      />
      <Input
        type="search"
        aria-label="Traži zadatke"
        placeholder="Traži zadatke…"
        maxLength={MAX_SEARCH_LENGTH}
        value={value}
        onChange={(event) => setValue(event.target.value)}
        className="h-10 bg-background pl-9"
      />
    </form>
  )
}
