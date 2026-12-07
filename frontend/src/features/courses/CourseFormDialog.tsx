import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { Semester } from '@/features/semesters/semestersApi'
import { CourseForm } from './CourseForm'
import type { Course } from './coursesApi'

type CourseFormDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  course?: Course
  defaultSemesterId?: number
  semesters: Semester[]
}

/** Prozor s formom kolegija; sadržaj postoji samo dok je otvoren, pa forma kreće od svježih podataka. */
export function CourseFormDialog({
  open,
  onOpenChange,
  course,
  defaultSemesterId,
  semesters,
}: CourseFormDialogProps) {
  const close = () => onOpenChange(false)

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{course ? 'Uredi kolegij' : 'Novi kolegij'}</DialogTitle>
          <DialogDescription>Kolegij pripada jednom semestru.</DialogDescription>
        </DialogHeader>
        <CourseForm
          course={course}
          defaultSemesterId={defaultSemesterId}
          semesters={semesters}
          onDone={close}
          onCancel={close}
        />
      </DialogContent>
    </Dialog>
  )
}
