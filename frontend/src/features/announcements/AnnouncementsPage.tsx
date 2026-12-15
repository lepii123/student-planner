import { Megaphone, SearchX } from 'lucide-react'
import { useEffect } from 'react'
import { useLocation, useNavigate, useSearchParams } from 'react-router'
import { EmptyState } from '@/components/shared/EmptyState'
import { ErrorState } from '@/components/shared/ErrorState'
import { PageLoader } from '@/components/shared/PageLoader'
import { Pagination } from '@/components/shared/Pagination'
import { SearchForm } from '@/components/shared/SearchForm'
import { backState } from '@/lib/backTarget'
import { AnnouncementCard } from './AnnouncementCard'
import { AnnouncementCategoryFilter } from './AnnouncementCategoryFilter'
import { announcementQueryToParams, parseAnnouncementQuery } from './announcementFilters'
import {
  ANNOUNCEMENT_PAGE_SIZE,
  ANNOUNCEMENT_SEARCH_MAX_LENGTH,
  type AnnouncementQuery,
} from './announcementsApi'
import { useAnnouncementCategories, useAnnouncements } from './useAnnouncements'

/**
 * Obavijesti i savjeti (PLAN 6.4, O11): samo objavljene, najnovije prve (D50). Kategorija,
 * pretraga (D64) i stranica su u adresi; sadržaj je na detalju.
 */
export function AnnouncementsPage() {
  const [params, setParams] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const query = parseAnnouncementQuery(params)
  const announcementsQuery = useAnnouncements(query)
  const categoriesQuery = useAnnouncementCategories()

  const setQuery = (next: AnnouncementQuery) => setParams(announcementQueryToParams(next))

  // Prazna stranica iza zadnje (npr. ?page=5 kad ih ima 2) → zadnja postojeća, kao kod zadataka.
  const data = announcementsQuery.isPlaceholderData ? undefined : announcementsQuery.data
  useEffect(() => {
    if (data && data.items.length === 0 && query.page > 1) {
      const last = Math.max(1, Math.ceil(data.totalCount / ANNOUNCEMENT_PAGE_SIZE))
      setParams(announcementQueryToParams({ ...query, page: Math.min(query.page - 1, last) }), {
        replace: true,
      })
    }
  }, [data, query, setParams])

  if (announcementsQuery.isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (announcementsQuery.isError) {
    return (
      <ErrorState
        message="Obavijesti nije moguće učitati."
        onRetry={() => announcementsQuery.refetch()}
      />
    )
  }

  const { items, page, totalCount } = announcementsQuery.data
  // Detalj vodi natrag na ovaj popis, s istom kategorijom i stranicom.
  const back = backState(location.pathname + location.search, 'Obavijesti')

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-2xl font-semibold">Obavijesti i savjeti</h1>

      <SearchForm
        key={query.search ?? ''}
        initialValue={query.search ?? ''}
        label="Traži obavijesti po naslovu ili sadržaju"
        placeholder="Traži po naslovu ili sadržaju…"
        maxLength={ANNOUNCEMENT_SEARCH_MAX_LENGTH}
        onSearch={(search) => setQuery({ ...query, search: search || undefined, page: 1 })}
      />

      {/* Kategorije su samo filtar: ako se ne učitaju, popis i dalje radi. */}
      {categoriesQuery.data && (
        <AnnouncementCategoryFilter
          categories={categoriesQuery.data}
          selected={query.category}
          onChange={(category) => setQuery({ ...query, category, page: 1 })}
        />
      )}

      {items.length === 0 ? (
        query.search ? (
          <EmptyState
            icon={SearchX}
            title="Nema rezultata pretrage"
            description={`Nijedna obavijest${query.category ? ' u ovoj kategoriji' : ''} ne sadrži „${query.search}“. Pokušaj s drugim pojmom.`}
            action={{ label: 'Prikaži sve', onClick: () => setQuery({ page: 1 }) }}
          />
        ) : query.category ? (
          <EmptyState
            icon={SearchX}
            title="Nema obavijesti u ovoj kategoriji"
            description="Pogledaj sve obavijesti ili odaberi drugu kategoriju."
            action={{ label: 'Prikaži sve', onClick: () => setQuery({ page: 1 }) }}
          />
        ) : (
          <EmptyState
            icon={Megaphone}
            title="Još nema obavijesti"
            description="Kad urednici objave obavijest ili savjet, pojavit će se ovdje i na dashboardu."
            action={{ label: 'Na dashboard', onClick: () => navigate('/app') }}
          />
        )
      ) : (
        <>
          <ul className="flex flex-col gap-4">
            {items.map((announcement) => (
              <li key={announcement.id}>
                <AnnouncementCard announcement={announcement} backState={back} />
              </li>
            ))}
          </ul>
          <Pagination
            page={page}
            pageSize={ANNOUNCEMENT_PAGE_SIZE}
            totalCount={totalCount}
            onPageChange={(next) => setQuery({ ...query, page: next })}
          />
        </>
      )}
    </div>
  )
}
