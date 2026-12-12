import { Button } from '@/components/ui/button'
import { ANNOUNCEMENT_STATUSES, type AnnouncementStatus } from './adminAnnouncementsApi'
import { STATUS_FILTER_LABELS } from './announcementStatus'

type AdminAnnouncementStatusFilterProps = {
  /** undefined = svi statusi. */
  selected: AnnouncementStatus | undefined
  onChange: (status: AnnouncementStatus | undefined) => void
}

/** Gumbi "Sve", "Skice", "Objavljene", "Povučene" iznad CMS popisa (aria-pressed, kao kategorije u D51). */
export function AdminAnnouncementStatusFilter({
  selected,
  onChange,
}: AdminAnnouncementStatusFilterProps) {
  const options = [
    { value: undefined, label: 'Sve' },
    ...ANNOUNCEMENT_STATUSES.map((status) => ({
      value: status,
      label: STATUS_FILTER_LABELS[status],
    })),
  ]
  return (
    <div role="group" aria-label="Status" className="flex flex-wrap gap-2">
      {options.map((option) => {
        const active = option.value === selected
        return (
          <Button
            key={option.value ?? 'all'}
            size="sm"
            variant={active ? 'default' : 'outline'}
            aria-pressed={active}
            onClick={() => onChange(option.value)}
          >
            {option.label}
          </Button>
        )
      })}
    </div>
  )
}
