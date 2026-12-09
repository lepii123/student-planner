import { Check, Pencil, Trash2, X } from 'lucide-react'
import { useEffect, useRef, useState, type FormEvent, type KeyboardEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Checkbox } from '@/components/ui/checkbox'
import { Input } from '@/components/ui/input'
import { cn } from '@/lib/utils'
import { SUBTASK_TITLE_MAX } from './taskSchema'
import type { Subtask } from './tasksApi'

type SubtaskItemProps = {
  subtask: Subtask
  onToggle: (isDone: boolean) => void
  /** onSaved se pozove tek kad backend prihvati novi naziv (tada se polje zatvori). */
  onRename: (title: string, onSaved: () => void) => void
  onDelete: () => void
  /** Dok traje neka promjena podzadataka, radnje se ignoriraju. */
  locked: boolean
}

/**
 * Zaključane kontrole su aria-disabled, ne disabled: onemogućen element izgubi fokus (preglednik
 * ga prebaci na <body>), pa bi korisnik na tipkovnici nakon svake kvačice tabirao ispočetka.
 */
const LOCKED_CLASS = 'aria-disabled:cursor-not-allowed aria-disabled:opacity-50'

/**
 * Jedan podzadatak: kvačica "gotovo", naziv i radnje. Preimenovanje je u retku:
 * Enter (ili kvačica) sprema, Esc (ili X) odustaje. Nakon toga fokus se vraća na olovku.
 */
export function SubtaskItem({ subtask, onToggle, onRename, onDelete, locked }: SubtaskItemProps) {
  const [draft, setDraft] = useState<string>()
  const editing = draft !== undefined
  const checkboxId = `subtask-${subtask.id}`
  const renameButtonRef = useRef<HTMLButtonElement>(null)
  const returnFocus = useRef(false)

  // Polje za preimenovanje nestane iz DOM-a zajedno s fokusom; vrati ga na olovku istog retka.
  useEffect(() => {
    if (!editing && returnFocus.current) {
      returnFocus.current = false
      renameButtonRef.current?.focus()
    }
  }, [editing])

  const closeEditor = () => {
    returnFocus.current = true
    setDraft(undefined)
  }

  const save = (event: FormEvent) => {
    event.preventDefault()
    if (locked) return
    const title = draft?.trim() ?? ''
    if (title === '' || title === subtask.title) {
      closeEditor() // prazan ili isti naziv: nema se što spremiti
      return
    }
    onRename(title, closeEditor)
  }

  const cancelOnEscape = (event: KeyboardEvent) => {
    if (event.key === 'Escape') closeEditor()
  }

  if (editing) {
    return (
      <form onSubmit={save} className="flex items-center gap-2 py-1">
        <Input
          value={draft}
          onChange={(event) => setDraft(event.target.value)}
          onKeyDown={cancelOnEscape}
          maxLength={SUBTASK_TITLE_MAX}
          readOnly={locked}
          autoFocus
          aria-label="Novi naziv podzadatka"
        />
        <Button
          type="submit"
          variant="ghost"
          size="icon-sm"
          aria-disabled={locked}
          className={LOCKED_CLASS}
          aria-label="Spremi"
        >
          <Check />
        </Button>
        <Button
          type="button"
          variant="ghost"
          size="icon-sm"
          onClick={closeEditor}
          aria-label="Odustani"
        >
          <X />
        </Button>
      </form>
    )
  }

  return (
    <div className="flex items-center gap-3 py-1.5">
      <Checkbox
        id={checkboxId}
        checked={subtask.isDone}
        onCheckedChange={(checked) => {
          if (!locked) onToggle(checked === true)
        }}
        aria-disabled={locked}
        className={LOCKED_CLASS}
      />
      <label
        htmlFor={checkboxId}
        className={cn(
          'min-w-0 flex-1 text-sm break-words',
          subtask.isDone && 'text-muted-foreground line-through',
        )}
      >
        {subtask.title}
      </label>
      <Button
        ref={renameButtonRef}
        variant="ghost"
        size="icon-sm"
        onClick={() => {
          if (!locked) setDraft(subtask.title)
        }}
        aria-disabled={locked}
        className={LOCKED_CLASS}
        aria-label={`Preimenuj podzadatak „${subtask.title}“`}
      >
        <Pencil />
      </Button>
      <Button
        variant="ghost"
        size="icon-sm"
        onClick={() => {
          if (!locked) onDelete()
        }}
        aria-disabled={locked}
        className={cn('text-muted-foreground hover:text-destructive', LOCKED_CLASS)}
        aria-label={`Obriši podzadatak „${subtask.title}“`}
      >
        <Trash2 />
      </Button>
    </div>
  )
}
