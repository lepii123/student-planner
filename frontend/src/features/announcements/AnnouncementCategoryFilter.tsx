import { Button } from '@/components/ui/button'
import type { AnnouncementCategory } from './announcementsApi'

type AnnouncementCategoryFilterProps = {
  categories: AnnouncementCategory[]
  /** Slug odabrane kategorije; undefined = sve. */
  selected: string | undefined
  onChange: (slug: string | undefined) => void
}

/**
 * Gumbi "Sve" i po jedan za svaku kategoriju (D51): kategorija je malo, pa se vide odjednom.
 * aria-pressed čitaču zaslona kaže koji je odabran (ne samo boja, 6.5).
 */
export function AnnouncementCategoryFilter({
  categories,
  selected,
  onChange,
}: AnnouncementCategoryFilterProps) {
  const options = [{ slug: undefined, name: 'Sve' }, ...categories]
  return (
    <div role="group" aria-label="Kategorija" className="flex flex-wrap gap-2">
      {options.map((option) => {
        const active = option.slug === selected
        return (
          <Button
            key={option.slug ?? 'all'}
            size="sm"
            variant={active ? 'default' : 'outline'}
            aria-pressed={active}
            onClick={() => onChange(option.slug)}
          >
            {option.name}
          </Button>
        )
      })}
    </div>
  )
}
