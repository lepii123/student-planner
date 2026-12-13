import { parsePositiveInt } from '@/lib/positiveInt'
import { USER_SEARCH_MAX_LENGTH, type AdminUserQuery } from './adminUsersApi'

const MAX_PAGE = 1000 // granica backenda (AdminUserFilter)

/** Pretraga i stranica iz adrese (?search=ana&page=2); neispravne vrijednosti se ignoriraju. */
export function parseUserQuery(params: URLSearchParams): AdminUserQuery {
  return {
    search: params.get('search')?.trim().slice(0, USER_SEARCH_MAX_LENGTH) ?? '',
    page: parsePositiveInt(params.get('page'), MAX_PAGE) ?? 1,
  }
}

/** Upit → parametri adrese; prazna pretraga i prva stranica se izostavljaju. */
export function userQueryToParams(query: AdminUserQuery): URLSearchParams {
  const params = new URLSearchParams()
  if (query.search) params.set('search', query.search)
  if (query.page > 1) params.set('page', String(query.page))
  return params
}
