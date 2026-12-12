import { Pencil, Trash2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { pluralize } from '@/lib/pluralize'
import type { AdminCategory } from './adminAnnouncementsApi'

type CategoryRowProps = {
  category: AdminCategory
  busy: boolean
  onRename: () => void
  onDelete: () => void
}

/**
 * Kategorija u kartici: naziv, broj obavijesti (svih statusa) i radnje. Kategorija s obavijestima
 * se ne može obrisati (backend 409, 8.3), pa umjesto gumba piše zašto.
 */
export function CategoryRow({ category, busy, onRename, onDelete }: CategoryRowProps) {
  const count = category.announcementCount
  return (
    <li className="flex items-center gap-2 border-t py-2 first:border-t-0">
      <div className="flex min-w-0 flex-1 flex-col">
        <span className="font-medium break-words">{category.name}</span>
        <span className="text-xs text-muted-foreground">
          {count === 0
            ? 'Nema obavijesti'
            : `${count} ${pluralize(count, ['obavijest', 'obavijesti', 'obavijesti'])}`}
        </span>
      </div>
      <Button
        variant="ghost"
        size="icon-sm"
        disabled={busy}
        aria-label={`Preimenuj kategoriju „${category.name}“`}
        onClick={onRename}
      >
        <Pencil />
      </Button>
      {count === 0 && (
        <Button
          variant="ghost"
          size="icon-sm"
          disabled={busy}
          aria-label={`Obriši kategoriju „${category.name}“`}
          onClick={onDelete}
        >
          <Trash2 />
        </Button>
      )}
    </li>
  )
}
