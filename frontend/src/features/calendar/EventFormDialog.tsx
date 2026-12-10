import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { EventFormLoader } from './EventFormLoader'
import type { LocalSlot } from './eventTimes'

/** Što prozor prikazuje: izmjenu postojećeg događaja ili novi u terminu (nikad oboje). */
export type EventDialogTarget = { eventId: number } | { slot: LocalSlot }

type EventFormDialogProps = {
  open: boolean
  /** Zadnji otvoreni sadržaj; ostaje i dok se prozor zatvara, da animacija ne bude prazna. */
  target: EventDialogTarget
  onClose: () => void
}

/** Prozor s formom vlastitog događaja (novi ili izmjena s brisanjem). */
export function EventFormDialog({ open, target, onClose }: EventFormDialogProps) {
  return (
    <Dialog open={open} onOpenChange={(next) => !next && onClose()}>
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-xl">
        <DialogHeader>
          <DialogTitle>{'eventId' in target ? 'Uredi događaj' : 'Novi događaj'}</DialogTitle>
          <DialogDescription>
            Trening, posao, učenje ili bilo što s početkom i krajem. Rokove dodaješ kao zadatke.
          </DialogDescription>
        </DialogHeader>
        <EventFormLoader target={target} onDone={onClose} onCancel={onClose} />
      </DialogContent>
    </Dialog>
  )
}
