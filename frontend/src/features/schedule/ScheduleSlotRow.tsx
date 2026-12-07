import { MapPin, Pencil, Trash2 } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import type { ScheduleSlot } from './scheduleApi'
import {
  formatTime,
  KIND_LABELS,
  RECURRENCE_BADGES,
  slotSummary,
  WEEKDAY_LABELS,
} from './scheduleLabels'

type ScheduleSlotRowProps = {
  slot: ScheduleSlot
  onEdit: () => void
  onDelete: () => void
}

/** Jedan termin u kartici Raspored: dan, vrijeme, vrsta, dvorana, učestalost i radnje. */
export function ScheduleSlotRow({ slot, onEdit, onDelete }: ScheduleSlotRowProps) {
  const recurrence = RECURRENCE_BADGES[slot.recurrence]

  return (
    <li className="flex items-center gap-3 rounded-lg px-3 py-2 text-sm hover:bg-muted">
      <span className="w-24 shrink-0 font-medium">{WEEKDAY_LABELS[slot.dayOfWeek]}</span>
      <span className="w-24 shrink-0 tabular-nums">
        {formatTime(slot.startTime)}–{formatTime(slot.endTime)}
      </span>
      <span>{KIND_LABELS[slot.kind]}</span>
      {slot.location && (
        <span className="flex items-center gap-1 text-muted-foreground">
          <MapPin className="size-3.5" aria-hidden />
          {slot.location}
        </span>
      )}
      {recurrence && <Badge variant="secondary">{recurrence}</Badge>}
      <div className="ml-auto flex shrink-0 gap-1">
        <Button
          variant="ghost"
          size="icon-sm"
          onClick={onEdit}
          aria-label={`Uredi termin: ${slotSummary(slot)}`}
        >
          <Pencil />
        </Button>
        <Button
          variant="ghost"
          size="icon-sm"
          onClick={onDelete}
          className="text-destructive hover:text-destructive"
          aria-label={`Obriši termin: ${slotSummary(slot)}`}
        >
          <Trash2 />
        </Button>
      </div>
    </li>
  )
}
