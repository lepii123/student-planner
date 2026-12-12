import { SearchX } from 'lucide-react'
import { useParams } from 'react-router'
import { ErrorState } from '@/components/shared/ErrorState'
import { MessagePage } from '@/components/shared/MessagePage'
import { PageLoader } from '@/components/shared/PageLoader'
import { ApiError } from '@/lib/apiClient'
import { useBackTarget } from '@/lib/backTarget'
import { parsePositiveInt } from '@/lib/positiveInt'
import { AnnouncementEditor } from './AnnouncementEditor'
import { useAdminAnnouncement, useAdminCategories } from './useAdminAnnouncements'

/**
 * Stranica za novu obavijest (/admin/announcements/new) i uređivanje postojeće
 * (/admin/announcements/:id). Učitava obavijest i kategorije, a prikaz je u AnnouncementEditor.
 */
export function AnnouncementEditorPage() {
  const params = useParams()
  const isNew = params.id === undefined
  const id = isNew ? undefined : parsePositiveInt(params.id)
  const back = useBackTarget({ to: '/admin/announcements', label: 'Uređivanje obavijesti' })
  const announcementQuery = useAdminAnnouncement(id ?? 0, id !== undefined)
  const categoriesQuery = useAdminCategories()

  // Neispravan id u adresi ("abc") i nepostojeća (npr. obrisana) obavijest: ista poruka.
  const notFound =
    (!isNew && id === undefined) ||
    (announcementQuery.error instanceof ApiError && announcementQuery.error.status === 404)
  if (notFound) {
    return (
      <MessagePage
        icon={SearchX}
        title="Obavijest ne postoji"
        message="Možda je obrisana. Vrati se na popis obavijesti."
        action={{ to: '/admin/announcements', label: 'Uređivanje obavijesti' }}
      />
    )
  }
  if ((!isNew && announcementQuery.isPending) || categoriesQuery.isPending) {
    return <PageLoader fullScreen={false} />
  }
  // Greška samo kad podataka nema. Neuspio dohvat u pozadini (npr. pri povratku u karticu) ostavlja
  // stare podatke, pa forma, a s njom i nespremljeni tekst, ostaje na ekranu.
  if (!categoriesQuery.data || (!isNew && !announcementQuery.data)) {
    return (
      <ErrorState
        message="Podatke nije moguće učitati."
        onRetry={() => {
          if (announcementQuery.isError) void announcementQuery.refetch()
          if (categoriesQuery.isError) void categoriesQuery.refetch()
        }}
      />
    )
  }

  return (
    <AnnouncementEditor
      // Nova forma za svaku obavijest (npr. nakon spremanja nove adresa dobiva id).
      key={announcementQuery.data?.id ?? 'new'}
      announcement={announcementQuery.data}
      categories={categoriesQuery.data}
      back={back}
    />
  )
}
