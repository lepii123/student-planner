import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { Semester } from './semestersApi'
import { SemesterForm } from './SemesterForm'

type SemesterFormDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  /** Semestar za izmjenu; bez njega prozor stvara novi. */
  semester?: Semester
}

/**
 * Prozor s formom semestra. Sadržaj prozora postoji samo dok je otvoren, pa forma pri svakom
 * otvaranju kreće od svježih podataka (novi semestar ili trenutne vrijednosti za izmjenu).
 */
export function SemesterFormDialog({ open, onOpenChange, semester }: SemesterFormDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{semester ? 'Uredi semestar' : 'Novi semestar'}</DialogTitle>
          <DialogDescription>
            Naziv i trajanje semestra (prvi i zadnji dan nastave).
          </DialogDescription>
        </DialogHeader>
        <SemesterForm semester={semester} onDone={() => onOpenChange(false)} />
      </DialogContent>
    </Dialog>
  )
}
