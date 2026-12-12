import { SearchX } from 'lucide-react'
import { useParams } from 'react-router'
import { BackLink } from '@/components/shared/BackLink'
import { ErrorState } from '@/components/shared/ErrorState'
import { MessagePage } from '@/components/shared/MessagePage'
import { PageLoader } from '@/components/shared/PageLoader'
import { ApiError } from '@/lib/apiClient'
import { useBackTarget } from '@/lib/backTarget'
import { AnnouncementMeta } from './AnnouncementMeta'
import { useAnnouncement } from './useAnnouncements'

/**
 * Detalj obavijesti (PLAN 6.4). Sadržaj je običan tekst: React ga prikazuje kao tekst (bez
 * dangerouslySetInnerHTML), pa ni HTML u sadržaju ne može izvršiti kod (10.3, D49);
 * whitespace-pre-wrap čuva prelaske redova, uvlake i razmake točno kako ih je urednik upisao.
 */
export function AnnouncementDetailPage() {
  const slug = useParams().slug ?? ''
  // Natrag odakle se došlo (dashboard, filtrirani popis), inače na popis.
  const back = useBackTarget({ to: '/app/announcements', label: 'Obavijesti' })
  const announcementQuery = useAnnouncement(slug)

  // Nepostojeća, skica i povučena obavijest daju isti 404 (D50) — ista poruka.
  if (announcementQuery.error instanceof ApiError && announcementQuery.error.status === 404) {
    return (
      <MessagePage
        icon={SearchX}
        title="Obavijest ne postoji"
        message="Možda je povučena ili obrisana. Vrati se na popis obavijesti."
        action={{ to: '/app/announcements', label: 'Obavijesti' }}
      />
    )
  }
  if (announcementQuery.isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (announcementQuery.isError) {
    return (
      <ErrorState
        message="Obavijest nije moguće učitati."
        onRetry={() => announcementQuery.refetch()}
      />
    )
  }

  const announcement = announcementQuery.data

  return (
    <article className="flex max-w-3xl flex-col gap-6">
      <BackLink {...back} />
      <header className="flex flex-col gap-3">
        <h1 className="text-2xl font-semibold break-words">{announcement.title}</h1>
        <AnnouncementMeta {...announcement} />
        <p className="text-lg break-words text-muted-foreground">{announcement.summary}</p>
      </header>
      {/* Ilustracija uz tekst (D53): alt="" jer je sav sadržaj u tekstu. */}
      {announcement.imageUrl && (
        <img
          src={announcement.imageUrl}
          alt=""
          className="max-h-[28rem] w-fit max-w-full rounded-xl object-contain"
        />
      )}
      <div className="break-words whitespace-pre-wrap">{announcement.content}</div>
    </article>
  )
}
