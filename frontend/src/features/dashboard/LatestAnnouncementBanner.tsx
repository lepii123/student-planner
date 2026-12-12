import { Megaphone } from 'lucide-react'
import { Link } from 'react-router'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import type { AnnouncementListItem } from '@/features/announcements/announcementsApi'
import { backState } from '@/lib/backTarget'

type LatestAnnouncementBannerProps = {
  announcement: AnnouncementListItem
}

/** Traka najnovije objavljene obavijesti na vrhu dashboarda (6.2, D50); bez "zatvori" (D49). */
export function LatestAnnouncementBanner({ announcement }: LatestAnnouncementBannerProps) {
  return (
    <section
      aria-label="Najnovija obavijest"
      className="flex items-center justify-between gap-6 rounded-xl bg-accent px-6 py-4"
    >
      <div className="flex min-w-0 items-center gap-3">
        <Megaphone className="size-6 shrink-0 text-primary" aria-hidden />
        <div className="flex min-w-0 flex-col gap-1">
          <div className="flex min-w-0 items-center gap-2">
            <Badge variant="outline" className="bg-card">
              {announcement.categoryName}
            </Badge>
            <span className="truncate font-semibold">{announcement.title}</span>
          </div>
          <p className="truncate text-sm text-muted-foreground">{announcement.summary}</p>
        </div>
      </div>
      {/* Gumb kao na susjednoj traci "Napravi prvi semestar" (NoSemesterBanner). */}
      <Button asChild variant="outline" className="shrink-0">
        <Link
          to={`/app/announcements/${encodeURIComponent(announcement.slug)}`}
          state={backState('/app', 'Dashboard')}
        >
          Pročitaj
          <span className="sr-only">: {announcement.title}</span>
        </Link>
      </Button>
    </section>
  )
}
