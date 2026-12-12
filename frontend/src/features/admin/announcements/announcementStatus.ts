import { parsePositiveInt } from '@/lib/positiveInt'
import {
  ANNOUNCEMENT_STATUSES,
  type AdminAnnouncementQuery,
  type AnnouncementStatus,
} from './adminAnnouncementsApi'

/** Oznake statusa (tag uvijek ima tekst, ne samo boju — 6.5). */
export const STATUS_LABELS: Record<AnnouncementStatus, string> = {
  draft: 'Skica',
  published: 'Objavljena',
  withdrawn: 'Povučena',
}

export const STATUS_TAG_CLASSES: Record<AnnouncementStatus, string> = {
  draft: 'bg-amber-50 text-amber-800',
  published: 'bg-success/10 text-success',
  withdrawn: 'bg-muted text-muted-foreground',
}

/** Filtar statusa u CMS-u (množina, za gumbe iznad popisa). */
export const STATUS_FILTER_LABELS: Record<AnnouncementStatus, string> = {
  draft: 'Skice',
  published: 'Objavljene',
  withdrawn: 'Povučene',
}

const MAX_PAGE = 1000 // granica backenda (AnnouncementFilter)

/** Status i stranica iz adrese (?status=draft&page=2); nepoznate vrijednosti se ignoriraju. */
export function parseAdminAnnouncementQuery(params: URLSearchParams): AdminAnnouncementQuery {
  return {
    status: ANNOUNCEMENT_STATUSES.find((status) => status === params.get('status')),
    page: parsePositiveInt(params.get('page'), MAX_PAGE) ?? 1,
  }
}

/** Upit → parametri adrese; "svi statusi" i prva stranica se izostavljaju. */
export function adminAnnouncementQueryToParams(query: AdminAnnouncementQuery): URLSearchParams {
  const params = new URLSearchParams()
  if (query.status) params.set('status', query.status)
  if (query.page > 1) params.set('page', String(query.page))
  return params
}
