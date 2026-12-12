import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { AdminCategory } from './adminAnnouncementsApi'
import { CategoryForm } from './CategoryForm'

type CategoryFormDialogProps = {
  open: boolean
  onOpenChange: (open: boolean) => void
  /** Postojeća kategorija za preimenovanje; bez nje se dodaje nova. */
  category?: AdminCategory
}

/**
 * Prozor za dodavanje ili preimenovanje kategorije; adresa (slug) se ne mijenja (D48).
 * Sadržaj postoji samo dok je prozor otvoren, pa forma svaki put kreće od svježih podataka.
 */
export function CategoryFormDialog({ open, onOpenChange, category }: CategoryFormDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{category ? 'Preimenuj kategoriju' : 'Nova kategorija'}</DialogTitle>
          <DialogDescription>
            {category
              ? 'Novi naziv vidi se odmah uz sve obavijesti; adresa kategorije ostaje ista.'
              : 'Kategorija grupira obavijesti, a studenti po njoj filtriraju popis.'}
          </DialogDescription>
        </DialogHeader>
        <CategoryForm category={category} onDone={() => onOpenChange(false)} />
      </DialogContent>
    </Dialog>
  )
}
