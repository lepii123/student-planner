import { ListTodo, Plus } from 'lucide-react'
import { useRef, useState, type FormEvent } from 'react'
import { FormAlert } from '@/components/shared/FormAlert'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { SubtaskItem } from './SubtaskItem'
import { subtaskErrorMessage } from './subtaskErrors'
import { SubtaskProgress } from './SubtaskProgress'
import { MAX_SUBTASKS, SUBTASK_TITLE_MAX } from './taskSchema'
import type { Task } from './tasksApi'
import { useSubtaskMutations } from './useSubtaskMutations'

/**
 * Kartica "Podzadaci" na detalju zadatka: napredak, popis i dodavanje (Enter).
 * Redoslijed je redoslijed dodavanja (D37). Kad su svi gotovi, zadatak se NE završava sam:
 * status mijenja korisnik.
 */
export function TaskSubtasks({ task }: { task: Task }) {
  const { create, update, remove } = useSubtaskMutations(task.id)
  const [newTitle, setNewTitle] = useState('')
  const [error, setError] = useState<string>()
  const newTitleRef = useRef<HTMLInputElement>(null)

  // Izmjena koja se upravo sprema prikazuje se odmah (kvačica ne čeka odgovor servera); kad
  // stignu svježi podaci, mutacija završi i prikaz je opet samo ono što je na serveru.
  const pending = update.isPending ? update.variables : undefined
  const subtasks = task.subtasks.map((subtask) =>
    subtask.id === pending?.id ? { ...subtask, ...pending.request } : subtask,
  )
  const done = subtasks.filter((subtask) => subtask.isDone).length
  const full = subtasks.length >= MAX_SUBTASKS
  // Jedna mutacija služi cijeloj kartici, a TanStack callbackove iz mutate() zove samo za zadnji
  // poziv. Zato su, dok se jedna promjena sprema, ostale zaključane (inače bi se npr. izgubila
  // poruka greške ili polje za preimenovanje ne bi se zatvorilo).
  const locked = update.isPending || remove.isPending

  const onError = (mutationError: Error) => setError(subtaskErrorMessage(mutationError))

  const add = (event: FormEvent) => {
    event.preventDefault()
    const title = newTitle.trim()
    if (title === '' || create.isPending) return
    setError(undefined)
    create.mutate(
      { title, isDone: false },
      {
        // Polje se ne zaključava dok se sprema, pa je korisnik možda već počeo pisati sljedeći.
        onSuccess: () => setNewTitle((current) => (current.trim() === title ? '' : current)),
        onError,
      },
    )
  }

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <ListTodo className="size-5 text-primary" aria-hidden />
          Podzadaci
        </CardTitle>
      </CardHeader>
      <CardContent className="flex flex-col gap-4 text-sm">
        {subtasks.length > 0 ? (
          <>
            <SubtaskProgress done={done} total={subtasks.length} />
            <ul className="flex flex-col divide-y">
              {subtasks.map((subtask) => (
                <li key={subtask.id}>
                  <SubtaskItem
                    subtask={subtask}
                    locked={locked}
                    onToggle={(isDone) => {
                      setError(undefined)
                      update.mutate(
                        { id: subtask.id, request: { title: subtask.title, isDone } },
                        { onError },
                      )
                    }}
                    onRename={(title, onSaved) => {
                      setError(undefined)
                      update.mutate(
                        { id: subtask.id, request: { title, isDone: subtask.isDone } },
                        { onSuccess: onSaved, onError },
                      )
                    }}
                    onDelete={() => {
                      setError(undefined)
                      remove.mutate(subtask.id, {
                        // Obrisani redak nestane zajedno s fokusom; fokus ide na polje za novi.
                        onSuccess: () => newTitleRef.current?.focus(),
                        onError,
                      })
                    }}
                  />
                </li>
              ))}
            </ul>
          </>
        ) : (
          <p className="text-muted-foreground">
            Razbij zadatak na manje korake, npr. „Riješiti 1. zadatak“.
          </p>
        )}

        {error && <FormAlert variant="error">{error}</FormAlert>}

        <form onSubmit={add} className="flex gap-2">
          <Input
            ref={newTitleRef}
            value={newTitle}
            onChange={(event) => setNewTitle(event.target.value)}
            maxLength={SUBTASK_TITLE_MAX}
            // Ne zaključava se dok se sprema: fokus ostaje u polju za sljedeći podzadatak.
            disabled={full}
            placeholder={full ? `Najviše ${MAX_SUBTASKS} podzadataka` : 'Novi podzadatak'}
            aria-label="Naziv novog podzadatka"
          />
          <Button
            type="submit"
            variant="outline"
            disabled={full || newTitle.trim() === ''}
            aria-disabled={create.isPending}
            className="aria-disabled:cursor-not-allowed aria-disabled:opacity-50"
          >
            <Plus data-icon="inline-start" />
            Dodaj
          </Button>
        </form>
      </CardContent>
    </Card>
  )
}
