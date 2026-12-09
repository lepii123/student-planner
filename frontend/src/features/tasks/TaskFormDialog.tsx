import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { TaskFormLoader } from './TaskFormLoader'

type TaskFormDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  /** id zadatka za izmjenu; bez njega forma stvara novi. */
  taskId?: number
  defaultCourseId?: number
}

/**
 * Prozor s formom zadatka (novi ili izmjena). Učitavanje podataka za formu je u TaskFormLoader.
 */
export function TaskFormDialog({
  open,
  onOpenChange,
  taskId,
  defaultCourseId,
}: TaskFormDialogProps) {
  const close = () => onOpenChange(false)

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-xl">
        <DialogHeader>
          <DialogTitle>{taskId ? 'Uredi zadatak' : 'Novi zadatak'}</DialogTitle>
          <DialogDescription>
            Zadaća, ispit, kolokvij ili bilo što s rokom. Status mijenjaš na kartici ili stranici
            zadatka.
          </DialogDescription>
        </DialogHeader>
        {/* DialogContent sadržaj ionako ukloni kad se prozor zatvori (pa se forma svaki put
            puni ispočetka), ali tek nakon animacije zatvaranja. */}
        <TaskFormLoader
          taskId={taskId}
          defaultCourseId={defaultCourseId}
          onDone={close}
          onCancel={close}
        />
      </DialogContent>
    </Dialog>
  )
}
