import { Link } from 'react-router'
import { Card, CardContent } from '@/components/ui/card'
import type { BackState } from '@/lib/backTarget'
import { AnnouncementMeta } from './AnnouncementMeta'
import type { AnnouncementListItem } from './announcementsApi'

type AnnouncementCardProps = {
  announcement: AnnouncementListItem
  /** Povratak s detalja na isti popis (kategorija i stranica). */
  backState: BackState
}

/** Obavijest u popisu: naslov (link na detalj), kategorija, datum, autor i sažetak. */
export function AnnouncementCard({ announcement, backState }: AnnouncementCardProps) {
  return (
    <Card className="shadow-sm ring-0">
      <CardContent className="flex flex-col gap-2">
        <h2 className="text-lg font-semibold break-words">
          <Link
            to={`/app/announcements/${encodeURIComponent(announcement.slug)}`}
            state={backState}
            className="hover:underline"
          >
            {announcement.title}
          </Link>
        </h2>
        <AnnouncementMeta {...announcement} />
        <p className="break-words text-muted-foreground">{announcement.summary}</p>
      </CardContent>
    </Card>
  )
}
