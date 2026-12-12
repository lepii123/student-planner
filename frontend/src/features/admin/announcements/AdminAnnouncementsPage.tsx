import { Megaphone, Plus, SearchX } from 'lucide-react'
import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useSearchParams } from 'react-router'
import { EmptyState } from '@/components/shared/EmptyState'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { Pagination } from '@/components/shared/Pagination'
import { Button } from '@/components/ui/button'
import { backState } from '@/lib/backTarget'
import { AdminAnnouncementStatusFilter } from './AdminAnnouncementStatusFilter'
import { AdminAnnouncementTable } from './AdminAnnouncementTable'
import { ADMIN_ANNOUNCEMENT_PAGE_SIZE, type AdminAnnouncementQuery } from './adminAnnouncementsApi'
import { adminAnnouncementQueryToParams, parseAdminAnnouncementQuery } from './announcementStatus'
import { CategoryManager } from './CategoryManager'
import { useAdminAnnouncements } from './useAdminAnnouncements'

/**
 * Uređivanje obavijesti (PLAN 6.4, D52): sve obavijesti svih statusa, zadnje mijenjane prve
 * (D50), filtar statusa i stranica u adresi, a desno kartica kategorija.
 */
export function AdminAnnouncementsPage() {
  const [params, setParams] = useSearchParams()
  const location = useLocation()
  const navigate = useNavigate()
  const query = parseAdminAnnouncementQuery(params)
  const announcementsQuery = useAdminAnnouncements(query)
  // Ishod zadnje radnje iz izbornika retka; nestaje kad se promijeni filtar ili stranica.
  const [notice, setNotice] = useState<Notice>()

  const setQuery = (next: AdminAnnouncementQuery) => {
    setNotice(undefined)
    setParams(adminAnnouncementQueryToParams(next))
  }

  // Prazna stranica iza zadnje (npr. nakon brisanja zadnje obavijesti na njoj) → zadnja postojeća.
  const data = announcementsQuery.isPlaceholderData ? undefined : announcementsQuery.data
  useEffect(() => {
    if (data && data.items.length === 0 && query.page > 1) {
      const last = Math.max(1, Math.ceil(data.totalCount / ADMIN_ANNOUNCEMENT_PAGE_SIZE))
      setParams(
        adminAnnouncementQueryToParams({ ...query, page: Math.min(query.page - 1, last) }),
        { replace: true },
      )
    }
  }, [data, query, setParams])

  const back = backState(location.pathname + location.search, 'Uređivanje obavijesti')

  return (
    <div className="flex flex-col gap-6">
      <header className="flex items-center justify-between gap-4">
        <h1 className="text-2xl font-semibold">Uređivanje obavijesti</h1>
        <Button asChild>
          <Link to="/admin/announcements/new" state={back}>
            <Plus data-icon="inline-start" />
            Nova obavijest
          </Link>
        </Button>
      </header>

      <div className="grid grid-cols-[minmax(0,1fr)_18rem] items-start gap-6">
        <section aria-label="Obavijesti" className="flex flex-col gap-4">
          <AdminAnnouncementStatusFilter
            selected={query.status}
            onChange={(status) => setQuery({ status, page: 1 })}
          />
          {notice && <FormAlert variant={notice.variant}>{notice.text}</FormAlert>}
          {announcementsQuery.isPending ? (
            <PageLoader fullScreen={false} />
          ) : announcementsQuery.isError ? (
            <ErrorState
              message="Obavijesti nije moguće učitati."
              onRetry={() => announcementsQuery.refetch()}
            />
          ) : announcementsQuery.data.items.length === 0 ? (
            query.status ? (
              <EmptyState
                icon={SearchX}
                title="Nema obavijesti s ovim statusom"
                description="Pogledaj sve obavijesti ili odaberi drugi status."
                action={{ label: 'Prikaži sve', onClick: () => setQuery({ page: 1 }) }}
              />
            ) : (
              <EmptyState
                icon={Megaphone}
                title="Još nema obavijesti"
                description="Napiši prvu obavijest. Spremit će se kao skica, a studenti je vide tek kad je objaviš."
                action={{
                  label: 'Nova obavijest',
                  onClick: () => navigate('/admin/announcements/new', { state: back }),
                }}
              />
            )
          ) : (
            <>
              <AdminAnnouncementTable items={announcementsQuery.data.items} onNotice={setNotice} />
              <Pagination
                page={announcementsQuery.data.page}
                pageSize={ADMIN_ANNOUNCEMENT_PAGE_SIZE}
                totalCount={announcementsQuery.data.totalCount}
                onPageChange={(page) => setQuery({ ...query, page })}
              />
            </>
          )}
        </section>

        <CategoryManager />
      </div>
    </div>
  )
}
