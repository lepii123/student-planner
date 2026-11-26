import { Pencil, Trash2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { formatDateRange } from '@/lib/dates'
import type { Semester } from './semestersApi'
import { SemesterStatusBadge } from './SemesterStatusBadge'

type SemesterCardProps = {
  semester: Semester
  onEdit: () => void
  onDelete: () => void
  /** Dok traje brisanje, gumbi su onemogućeni. */
  disabled: boolean
}

/** Jedan semestar: naziv, trajanje, status iz datuma i radnje (uređivanje i za prošle, D31). */
export function SemesterCard({ semester, onEdit, onDelete, disabled }: SemesterCardProps) {
  return (
    <Card className="shadow-sm ring-0">
      <CardContent className="flex items-center justify-between gap-6 py-1">
        <div className="flex flex-col gap-1">
          <div className="flex items-center gap-2">
            <h3 className="text-base font-semibold">{semester.name}</h3>
            <SemesterStatusBadge status={semester.status} />
          </div>
          <p className="text-sm text-muted-foreground">
            {formatDateRange(semester.startDate, semester.endDate)}
          </p>
        </div>

        <div className="flex shrink-0 gap-2">
          <Button variant="ghost" size="sm" onClick={onEdit} disabled={disabled}>
            <Pencil data-icon="inline-start" />
            Uredi
          </Button>
          <Button
            variant="ghost"
            size="sm"
            onClick={onDelete}
            disabled={disabled}
            className="text-destructive hover:text-destructive"
          >
            <Trash2 data-icon="inline-start" />
            Obriši
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}
