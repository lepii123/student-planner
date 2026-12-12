import { UserRound } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { formatInstantDate } from '@/lib/dates'
import type { AnnouncementListItem } from './announcementsApi'

type AnnouncementMetaProps = Pick<
  AnnouncementListItem,
  'categoryName' | 'publishedAtUtc' | 'authorName'
>

/** Kategorija (tag s tekstom), datum objave i autor — isto na kartici i na detalju. */
export function AnnouncementMeta({
  categoryName,
  publishedAtUtc,
  authorName,
}: AnnouncementMetaProps) {
  return (
    <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-sm text-muted-foreground">
      <Badge variant="secondary">{categoryName}</Badge>
      <time dateTime={publishedAtUtc}>{formatInstantDate(publishedAtUtc)}</time>
      <span className="flex items-center gap-1">
        <UserRound className="size-3.5" aria-hidden />
        <span className="sr-only">Autor:</span>
        {authorName}
      </span>
    </div>
  )
}
