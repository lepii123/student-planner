import { ExternalLink } from 'lucide-react'
import { Link } from 'react-router'
import { Button } from '@/components/ui/button'
import type { BackState } from '@/lib/backTarget'
import type { AdminAnnouncement } from './adminAnnouncementsApi'
import { AnnouncementStatusBadge } from './AnnouncementStatusBadge'

type AnnouncementStatusActionsProps = {
  announcement: AdminAnnouncement
  /** Forma ima nespremljene promjene: objava bi objavila staru verziju, pa čeka spremanje. */
  dirty: boolean
  busy: boolean
  /** Povratak s "Pogledaj kao student" na ovo uređivanje. */
  backState: BackState
  onPublish: () => void
  onWithdraw: () => void
}

/** Status obavijesti i jedini dopušteni prijelaz iz njega (D49): Objavi / Ponovno objavi / Povuci. */
export function AnnouncementStatusActions({
  announcement,
  dirty,
  busy,
  backState,
  onPublish,
  onWithdraw,
}: AnnouncementStatusActionsProps) {
  const published = announcement.status === 'published'
  return (
    <div className="flex flex-col items-end gap-1.5">
      <div className="flex items-center gap-2">
        <AnnouncementStatusBadge status={announcement.status} />
        {published && (
          <Button asChild variant="ghost" size="sm">
            <Link to={`/app/announcements/${announcement.slug}`} state={backState}>
              <ExternalLink data-icon="inline-start" />
              Pogledaj kao student
            </Link>
          </Button>
        )}
        {published ? (
          <Button variant="outline" disabled={busy} onClick={onWithdraw}>
            Povuci
          </Button>
        ) : (
          <Button
            disabled={busy || dirty}
            aria-describedby={dirty ? 'announcement-publish-hint' : undefined}
            onClick={onPublish}
          >
            {announcement.status === 'draft' ? 'Objavi' : 'Ponovno objavi'}
          </Button>
        )}
      </div>
      {!published && dirty && (
        <p id="announcement-publish-hint" className="text-xs text-muted-foreground">
          Spremi promjene prije objave.
        </p>
      )}
    </div>
  )
}
