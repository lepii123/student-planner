import { Badge } from '@/components/ui/badge'
import type { AnnouncementStatus } from './adminAnnouncementsApi'
import { STATUS_LABELS, STATUS_TAG_CLASSES } from './announcementStatus'

/** Oznaka statusa obavijesti: boja i tekst (ne samo boja, 6.5). */
export function AnnouncementStatusBadge({ status }: { status: AnnouncementStatus }) {
  return <Badge className={STATUS_TAG_CLASSES[status]}>{STATUS_LABELS[status]}</Badge>
}
