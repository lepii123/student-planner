import { SearchX } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import { EmptyState } from '@/components/shared/EmptyState'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { Pagination } from '@/components/shared/Pagination'
import { Button } from '@/components/ui/button'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { ADMIN_USER_PAGE_SIZE, type AdminUserQuery } from './adminUsersApi'
import { useAdminUsers } from './useAdminUsers'
import { parseUserQuery, userQueryToParams } from './userFilters'
import { UserSearchForm } from './UserSearchForm'
import { UserTable } from './UserTable'

/**
 * Korisnici (PLAN 6.4, D55): samo Admin. Pretraga i stranica su u adresi; uloga se mijenja u
 * retku, a deaktivacija i promjena uloge traže potvrdu. Vlastiti račun je zaključan (10.2).
 */
export function AdminUsersPage() {
  const [params, setParams] = useSearchParams()
  const currentUser = useAuthenticatedUser()
  const query = parseUserQuery(params)
  const usersQuery = useAdminUsers(query)
  // Ishod zadnje radnje; briše se kad korisnik promijeni pretragu ili stranicu. (Ako radnja završi
  // tek nakon te promjene, njezin ishod se ipak prikaže — rijedak rubni slučaj, prihvaćen.)
  const [notice, setNotice] = useState<Notice>()

  const setQuery = (next: AdminUserQuery) => {
    setNotice(undefined)
    setParams(userQueryToParams(next))
  }

  // Prazna stranica iza zadnje (npr. ručno upisan ?page=9) → zadnja postojeća.
  const data = usersQuery.isPlaceholderData ? undefined : usersQuery.data
  useEffect(() => {
    if (data && data.items.length === 0 && query.page > 1) {
      const last = Math.max(1, Math.ceil(data.totalCount / ADMIN_USER_PAGE_SIZE))
      setParams(userQueryToParams({ ...query, page: Math.min(query.page - 1, last) }), {
        replace: true,
      })
    }
  }, [data, query, setParams])

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-2xl font-semibold">Korisnici</h1>

      <div className="flex items-center gap-3">
        <UserSearchForm
          // Novo polje kad se pretraga promijeni izvana (npr. "Očisti"), da pokazuje adresu.
          key={query.search}
          initialValue={query.search}
          onSearch={(search) => setQuery({ search, page: 1 })}
        />
        {query.search && (
          <Button variant="ghost" size="lg" onClick={() => setQuery({ search: '', page: 1 })}>
            Očisti
          </Button>
        )}
      </div>

      {notice && <FormAlert variant={notice.variant}>{notice.text}</FormAlert>}

      {/* Prazna stranica iza zadnje (preusmjerava se) ili prazan placeholder dok stiže nova:
          učitavanje, ne lažno prazno stanje. */}
      {usersQuery.isPending ||
      (usersQuery.data?.items.length === 0 && (query.page > 1 || usersQuery.isPlaceholderData)) ? (
        <PageLoader fullScreen={false} />
      ) : usersQuery.isError ? (
        <ErrorState message="Korisnike nije moguće učitati." onRetry={() => usersQuery.refetch()} />
      ) : usersQuery.data.items.length === 0 ? (
        // Bez pretrage popis nikad nije prazan (na njemu je barem prijavljeni Admin).
        <EmptyState
          icon={SearchX}
          title={`Nema korisnika za „${query.search}“`}
          description="Provjeri upisano ime ili e-mail, ili pogledaj sve korisnike."
          action={{ label: 'Očisti pretragu', onClick: () => setQuery({ search: '', page: 1 }) }}
        />
      ) : (
        <>
          <UserTable
            users={usersQuery.data.items}
            currentUserId={currentUser.id}
            onNotice={setNotice}
          />
          <Pagination
            page={usersQuery.data.page}
            pageSize={ADMIN_USER_PAGE_SIZE}
            totalCount={usersQuery.data.totalCount}
            onPageChange={(page) => setQuery({ ...query, page })}
          />
        </>
      )}
    </div>
  )
}
