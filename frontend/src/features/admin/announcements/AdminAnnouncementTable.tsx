import { useState } from 'react'
import { useLocation, useNavigate } from 'react-router'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import type { Notice } from '@/components/shared/FormAlert'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { backState } from '@/lib/backTarget'
import { AdminAnnouncementRow } from './AdminAnnouncementRow'
import type { AdminAnnouncementListItem } from './adminAnnouncementsApi'
import { deleteAnnouncementError, statusChangeError } from './announcementErrors'
import { canModifyAnnouncement } from './announcementPermissions'
import { useAdminAnnouncementMutations } from './useAdminAnnouncementMutations'

type AdminAnnouncementTableProps = {
  items: AdminAnnouncementListItem[]
  /** Ishod radnje; prikazuje ga stranica, pa ostaje i kad radnja isprazni popis. */
  onNotice: (notice: Notice | undefined) => void
}

/** Tablica CMS popisa s radnjama iz izbornika retka (objava, povlačenje, brisanje uz potvrdu). */
export function AdminAnnouncementTable({ items, onNotice }: AdminAnnouncementTableProps) {
  const navigate = useNavigate()
  const location = useLocation()
  const user = useAuthenticatedUser()
  const { publish, withdraw, remove } = useAdminAnnouncementMutations()
  // Zapis ostaje zapamćen i dok se prozor zatvara (animacija), pa tekst ne "preskoči".
  const [toDelete, setToDelete] = useState<{
    open: boolean
    announcement: AdminAnnouncementListItem
  }>()

  // Uređivanje i "Pogledaj" vode natrag na ovaj popis, s istim statusom i stranicom.
  const back = backState(location.pathname + location.search, 'Uređivanje obavijesti')
  // Dok traje jedna radnja, izbornici svih redaka su onemogućeni: ista mutacija za drugi red
  // preuzela bi praćenje, pa se ishod prve (poruka) ne bi prikazao.
  const busy = [publish, withdraw, remove].some((mutation) => mutation.isPending)

  const changeStatus = (
    announcement: AdminAnnouncementListItem,
    action: 'publish' | 'withdraw',
  ) => {
    onNotice(undefined)
    const mutation = action === 'publish' ? publish : withdraw
    mutation.mutate(announcement.id, {
      onSuccess: () =>
        onNotice({
          variant: 'success',
          text: `Obavijest „${announcement.title}“ je ${action === 'publish' ? 'objavljena' : 'povučena'}.`,
        }),
      onError: (error) => onNotice({ variant: 'error', text: statusChangeError(error, action) }),
    })
  }

  const confirmDelete = () => {
    if (!toDelete) return
    const { announcement } = toDelete
    onNotice(undefined)
    remove.mutate(announcement.id, {
      onSuccess: () =>
        onNotice({ variant: 'success', text: `Obavijest „${announcement.title}“ je obrisana.` }),
      onError: (error) => {
        const text = deleteAnnouncementError(error)
        onNotice(text ? { variant: 'error', text } : undefined)
      },
    })
  }

  return (
    <>
      <div className="rounded-xl bg-card px-6 py-4 shadow-sm">
        <table className="w-full text-sm">
          <caption className="sr-only">Obavijesti svih statusa, zadnje mijenjane prve</caption>
          <thead>
            <tr className="text-left text-muted-foreground">
              <th scope="col" className="pb-2 font-medium">
                Naslov
              </th>
              <th scope="col" className="pb-2 font-medium">
                Kategorija
              </th>
              <th scope="col" className="pb-2 font-medium">
                Status
              </th>
              <th scope="col" className="pb-2 font-medium">
                Autor
              </th>
              <th scope="col" className="pb-2 font-medium">
                Zadnja izmjena
              </th>
              <th scope="col" className="pb-2">
                <span className="sr-only">Radnje</span>
              </th>
            </tr>
          </thead>
          <tbody>
            {items.map((announcement) => (
              <AdminAnnouncementRow
                key={announcement.id}
                announcement={announcement}
                backState={back}
                canModify={canModifyAnnouncement(announcement.authorId, user)}
                busy={busy}
                onEdit={() => navigate(`/admin/announcements/${announcement.id}`, { state: back })}
                onPublish={() => changeStatus(announcement, 'publish')}
                onWithdraw={() => changeStatus(announcement, 'withdraw')}
                onView={() => navigate(`/app/announcements/${announcement.slug}`, { state: back })}
                onDelete={() => setToDelete({ open: true, announcement })}
              />
            ))}
          </tbody>
        </table>
      </div>

      <ConfirmDialog
        open={toDelete?.open ?? false}
        onOpenChange={(open) => setToDelete((previous) => previous && { ...previous, open })}
        title="Obrisati obavijest?"
        description={
          toDelete
            ? `Obavijest „${toDelete.announcement.title}“ će se trajno obrisati. Ako je objavljena, studenti je više neće vidjeti. Ako je samo želiš skloniti, povuci je.`
            : ''
        }
        confirmLabel="Obriši"
        destructive
        onConfirm={confirmDelete}
      />
    </>
  )
}
