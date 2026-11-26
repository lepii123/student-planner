import { Badge } from '@/components/ui/badge'
import type { SemesterStatus } from './semestersApi'

const STATUS: Record<SemesterStatus, { label: string; className: string }> = {
  current: { label: 'Tekući', className: 'bg-success/10 text-success' },
  upcoming: { label: 'Nadolazeći', className: 'bg-accent text-accent-foreground' },
  ended: { label: 'Završen', className: 'bg-muted text-muted-foreground' },
}

/** Oznaka statusa semestra (računa ga backend iz datuma, D32); uvijek s tekstom, ne samo bojom. */
export function SemesterStatusBadge({ status }: { status: SemesterStatus }) {
  const { label, className } = STATUS[status]
  return <Badge className={className}>{label}</Badge>
}
