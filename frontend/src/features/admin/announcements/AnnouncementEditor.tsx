import { useCallback, useEffect, useState } from 'react'
import { useLocation, useNavigate } from 'react-router'
import { BackLink } from '@/components/shared/BackLink'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { backState, type BackTarget } from '@/lib/backTarget'
import { readStateString } from '@/lib/locationState'
import type { AdminAnnouncement, AdminCategory } from './adminAnnouncementsApi'
import { AnnouncementForm } from './AnnouncementForm'
import { AnnouncementImageField } from './AnnouncementImageField'
import { statusChangeError } from './announcementErrors'
import { canManageCategories, canModifyAnnouncement } from './announcementPermissions'
import { AnnouncementReadOnly } from './AnnouncementReadOnly'
import { AnnouncementStatusActions } from './AnnouncementStatusActions'
import { useAdminAnnouncementMutations } from './useAdminAnnouncementMutations'

type AnnouncementEditorProps = {
  /** Postojeća obavijest; bez nje se piše nova. */
  announcement?: AdminAnnouncement
  categories: AdminCategory[]
  back: BackTarget
}

/** Ključ u router stanju: nova obavijest je upravo spremljena (poruka na stranici uređivanja). */
const CREATED_NOTICE = 'created'

/**
 * Uređivanje obavijesti (D52): naslov stranice, status s objavom/povlačenjem i forma.
 * Nakon spremanja nove obavijesti adresa postaje /admin/announcements/{id}, pa osvježavanje
 * stranice ne stvara još jednu. Tuđu obavijest Urednik samo čita (D64).
 */
export function AnnouncementEditor({ announcement, categories, back }: AnnouncementEditorProps) {
  const navigate = useNavigate()
  const location = useLocation()
  const user = useAuthenticatedUser()
  const readOnly = announcement !== undefined && !canModifyAnnouncement(announcement.authorId, user)
  const { publish, withdraw } = useAdminAnnouncementMutations()
  const [dirty, setDirty] = useState(false)
  const [notice, setNotice] = useState<Notice | undefined>(() =>
    readStateString(location.state, 'notice') === CREATED_NOTICE
      ? {
          variant: 'success',
          text: 'Obavijest je spremljena kao skica. Objavi je kad bude spremna.',
        }
      : undefined,
  )

  // Poruka se pokaže jednom: makni je iz router stanja, da se ne ponovi nakon osvježavanja.
  useEffect(() => {
    if (readStateString(location.state, 'notice') !== undefined) {
      navigate(location.pathname, { replace: true, state: backState(back.to, back.label) })
    }
  }, [location.state, location.pathname, navigate, back])

  const onDirtyChange = useCallback((value: boolean) => setDirty(value), [])

  const onSaved = (saved: AdminAnnouncement) => {
    if (!announcement) {
      navigate(`/admin/announcements/${saved.id}`, {
        replace: true,
        state: { ...backState(back.to, back.label), notice: CREATED_NOTICE },
      })
      return
    }
    setNotice({
      variant: 'success',
      text:
        saved.status === 'published'
          ? 'Promjene su spremljene i odmah su vidljive studentima.'
          : 'Promjene su spremljene.',
    })
  }

  const changeStatus = (action: 'publish' | 'withdraw') => {
    if (!announcement) return
    setNotice(undefined)
    const mutation = action === 'publish' ? publish : withdraw
    mutation.mutate(announcement.id, {
      onSuccess: () =>
        setNotice({
          variant: 'success',
          text:
            action === 'publish'
              ? 'Obavijest je objavljena: studenti je vide na popisu i dashboardu.'
              : 'Obavijest je povučena: studenti je više ne vide.',
        }),
      onError: (error) => setNotice({ variant: 'error', text: statusChangeError(error, action) }),
    })
  }

  if (readOnly) {
    return (
      <div className="flex max-w-3xl flex-col gap-6">
        <BackLink {...back} />
        <h1 className="text-2xl font-semibold">Pregled obavijesti</h1>
        <AnnouncementReadOnly announcement={announcement} />
      </div>
    )
  }

  return (
    <div className="flex max-w-3xl flex-col gap-6">
      <BackLink {...back} />
      <header className="flex items-start justify-between gap-4">
        <h1 className="text-2xl font-semibold">
          {announcement ? 'Uredi obavijest' : 'Nova obavijest'}
        </h1>
        {announcement && (
          <AnnouncementStatusActions
            announcement={announcement}
            dirty={dirty}
            busy={publish.isPending || withdraw.isPending}
            backState={backState(location.pathname, 'Uredi obavijest')}
            onPublish={() => changeStatus('publish')}
            onWithdraw={() => changeStatus('withdraw')}
          />
        )}
      </header>

      {notice && <FormAlert variant={notice.variant}>{notice.text}</FormAlert>}
      {categories.length === 0 && (
        <FormAlert variant="error">
          {canManageCategories(user)
            ? 'Nema nijedne kategorije. Dodaj je na stranici Uređivanje obavijesti, pa se vrati ovdje.'
            : 'Nema nijedne kategorije. Zamoli administratora da je doda, pa se vrati ovdje.'}
        </FormAlert>
      )}

      {announcement ? (
        <AnnouncementImageField announcement={announcement} />
      ) : (
        <p className="text-sm text-muted-foreground">
          Sliku možeš dodati nakon prvog spremanja obavijesti.
        </p>
      )}

      <AnnouncementForm
        announcement={announcement}
        categories={categories}
        onSaved={onSaved}
        onCancel={() => navigate(back.to)}
        onDirtyChange={onDirtyChange}
      />
    </div>
  )
}
