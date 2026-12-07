import { CalendarClock, Plus } from 'lucide-react'
import { useState } from 'react'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { FormAlert } from '@/components/shared/FormAlert'
import { Button } from '@/components/ui/button'
import { Card, CardAction, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { ApiError } from '@/lib/apiClient'
import type { ScheduleSlot } from './scheduleApi'
import { slotSummary } from './scheduleLabels'
import { ScheduleSlotDialog } from './ScheduleSlotDialog'
import { ScheduleSlotRow } from './ScheduleSlotRow'
import { suggestedSlot } from './scheduleTimes'
import { useSchedule } from './useSchedule'
import { useScheduleMutations } from './useScheduleMutations'

/** Kartica "Raspored" na stranici kolegija: popis termina, dodavanje, uređivanje i brisanje (3.3). */
export function CourseSchedule({ courseId }: { courseId: number }) {
  const { data: slots, isPending, isError, refetch } = useSchedule(courseId)
  const { remove } = useScheduleMutations(courseId)
  const [dialogOpen, setDialogOpen] = useState(false)
  // Termin koji se uređuje (undefined = novi termin) i termin čije se brisanje potvrđuje.
  const [editedSlot, setEditedSlot] = useState<ScheduleSlot>()
  // Termin ostaje zapamćen i dok se potvrda zatvara, da tekst ne nestane usred animacije.
  const [slotToDelete, setSlotToDelete] = useState<ScheduleSlot>()
  const [confirmOpen, setConfirmOpen] = useState(false)
  const [deleteError, setDeleteError] = useState<string>()

  const openDialog = (slot?: ScheduleSlot) => {
    setEditedSlot(slot)
    setDialogOpen(true)
  }

  const askToDelete = (slot: ScheduleSlot) => {
    setSlotToDelete(slot)
    setConfirmOpen(true)
  }

  const deleteConfirmed = () => {
    if (!slotToDelete) return
    setDeleteError(undefined)
    remove.mutate(slotToDelete.id, {
      onError: (error) => {
        // 404: termin je već obrisan (npr. u drugoj kartici) — cilj je postignut, popis se osvježava.
        if (!(error instanceof ApiError && error.status === 404)) {
          setDeleteError('Brisanje termina nije uspjelo. Pokušaj ponovno.')
        }
      },
    })
  }

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <CalendarClock className="size-5 text-primary" aria-hidden />
          Raspored
        </CardTitle>
        <CardAction>
          {/* Prijedlog novog termina računa se iz učitanih termina, pa gumb čeka popis (D36). */}
          <Button
            size="sm"
            variant="outline"
            onClick={() => openDialog()}
            disabled={isPending || isError}
          >
            <Plus data-icon="inline-start" />
            Dodaj termin
          </Button>
        </CardAction>
      </CardHeader>
      <CardContent className="flex flex-col gap-3 text-sm">
        {deleteError && <FormAlert variant="error">{deleteError}</FormAlert>}

        {isPending && <p className="text-muted-foreground">Učitavam raspored…</p>}
        {isError && (
          <div className="flex items-center gap-3">
            <p className="text-destructive">Raspored nije moguće učitati.</p>
            <Button size="sm" variant="outline" onClick={() => refetch()}>
              Pokušaj ponovno
            </Button>
          </div>
        )}
        {slots?.length === 0 && (
          <p className="text-muted-foreground">
            Još nema termina. Dodaj predavanja i vježbe; ponavljaju se do kraja semestra.
          </p>
        )}
        {slots && slots.length > 0 && (
          <ul className="-mx-3 flex flex-col">
            {slots.map((slot) => (
              <ScheduleSlotRow
                key={slot.id}
                slot={slot}
                onEdit={() => openDialog(slot)}
                onDelete={() => askToDelete(slot)}
              />
            ))}
          </ul>
        )}
      </CardContent>

      <ScheduleSlotDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        courseId={courseId}
        slot={editedSlot}
        suggestion={suggestedSlot(slots ?? [])}
      />

      <ConfirmDialog
        open={confirmOpen}
        onOpenChange={setConfirmOpen}
        destructive
        title="Obrisati termin?"
        description={slotToDelete ? `Termin „${slotSummary(slotToDelete)}“ bit će obrisan.` : ''}
        confirmLabel="Obriši"
        onConfirm={deleteConfirmed}
      />
    </Card>
  )
}
