import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { ScheduleSlot } from './scheduleApi'
import { ScheduleSlotForm } from './ScheduleSlotForm'
import type { SlotSuggestion } from './scheduleTimes'

type ScheduleSlotDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  courseId: number
  slot?: ScheduleSlot
  /** Dan i vrijeme za novi termin (nastavak na prethodni). */
  suggestion: SlotSuggestion
}

/** Prozor s formom termina; sadržaj postoji samo dok je otvoren, pa forma kreće od svježih podataka. */
export function ScheduleSlotDialog({
  open,
  onOpenChange,
  courseId,
  slot,
  suggestion,
}: ScheduleSlotDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{slot ? 'Uredi termin' : 'Novi termin'}</DialogTitle>
          <DialogDescription>Termin se ponavlja do kraja semestra.</DialogDescription>
        </DialogHeader>
        <ScheduleSlotForm
          courseId={courseId}
          slot={slot}
          suggestion={suggestion}
          onDone={() => onOpenChange(false)}
        />
      </DialogContent>
    </Dialog>
  )
}
