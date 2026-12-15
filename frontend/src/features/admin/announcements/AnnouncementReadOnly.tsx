import { FormAlert } from '@/components/shared/FormAlert'
import { formatDateTime } from '@/lib/dates'
import type { AdminAnnouncement } from './adminAnnouncementsApi'
import { AnnouncementStatusBadge } from './AnnouncementStatusBadge'

/**
 * Tuđa obavijest za Urednika (D64): vidi je u CMS-u, ali je ne smije mijenjati, pa umjesto forme
 * dobiva sadržaj i objašnjenje. Backend bi svaku izmjenu ionako odbio (403).
 */
export function AnnouncementReadOnly({ announcement }: { announcement: AdminAnnouncement }) {
  return (
    <div className="flex flex-col gap-6">
      <FormAlert variant="warning">
        Ovu obavijest je napisao/la {announcement.authorName}. Urednik mijenja samo svoje
        obavijesti, pa je ovu može urediti, objaviti ili obrisati samo autor ili administrator.
      </FormAlert>

      <section className="flex flex-col gap-4 rounded-xl bg-card p-6 shadow-sm">
        <div className="flex flex-wrap items-center gap-3 text-sm text-muted-foreground">
          <AnnouncementStatusBadge status={announcement.status} />
          <span>{announcement.categoryName}</span>
          <span>Zadnja izmjena: {formatDateTime(announcement.updatedAtUtc)}</span>
        </div>
        <h2 className="text-xl font-semibold break-words">{announcement.title}</h2>
        <p className="break-words text-muted-foreground">{announcement.summary}</p>
        {announcement.imageUrl && (
          <img
            src={announcement.imageUrl}
            alt=""
            className="max-h-80 w-fit max-w-full rounded-xl object-contain"
          />
        )}
        <div className="break-words whitespace-pre-wrap">{announcement.content}</div>
      </section>
    </div>
  )
}
