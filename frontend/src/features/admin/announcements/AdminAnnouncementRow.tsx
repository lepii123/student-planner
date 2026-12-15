import { Link } from 'react-router'
import { formatDateTime } from '@/lib/dates'
import type { BackState } from '@/lib/backTarget'
import { AdminAnnouncementMenu } from './AdminAnnouncementMenu'
import type { AdminAnnouncementListItem } from './adminAnnouncementsApi'
import { AnnouncementStatusBadge } from './AnnouncementStatusBadge'

type AdminAnnouncementRowProps = {
  announcement: AdminAnnouncementListItem
  /** Stanje za povratak s uređivanja na ovaj popis (isti status i stranica). */
  backState: BackState
  canModify: boolean
  busy: boolean
  onEdit: () => void
  onPublish: () => void
  onWithdraw: () => void
  onView: () => void
  onDelete: () => void
}

/** Red CMS popisa: naslov (link na uređivanje), kategorija, status, autor, zadnja izmjena, izbornik. */
export function AdminAnnouncementRow({
  announcement,
  backState,
  canModify,
  busy,
  ...actions
}: AdminAnnouncementRowProps) {
  return (
    <tr className="border-t">
      <th scope="row" className="py-2.5 pr-4 text-left font-normal">
        <Link
          to={`/admin/announcements/${announcement.id}`}
          state={backState}
          className="font-medium break-words hover:underline"
        >
          {announcement.title}
        </Link>
      </th>
      <td className="py-2.5 pr-4 text-muted-foreground">{announcement.categoryName}</td>
      <td className="py-2.5 pr-4">
        <AnnouncementStatusBadge status={announcement.status} />
      </td>
      <td className="py-2.5 pr-4 text-muted-foreground">{announcement.authorName}</td>
      <td className="py-2.5 pr-4 whitespace-nowrap text-muted-foreground tabular-nums">
        {formatDateTime(announcement.updatedAtUtc)}
      </td>
      <td className="py-2.5 text-right">
        <AdminAnnouncementMenu
          title={announcement.title}
          status={announcement.status}
          canModify={canModify}
          busy={busy}
          {...actions}
        />
      </td>
    </tr>
  )
}
