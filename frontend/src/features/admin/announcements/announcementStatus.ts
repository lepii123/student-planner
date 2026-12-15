import { ANNOUNCEMENT_SEARCH_MAX_LENGTH } from '@/features/announcements/announcementsApi'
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

/** Status, pretraga i stranica iz adrese (?status=draft&search=upis&page=2); nepoznato se ignorira. */
export function parseAdminAnnouncementQuery(params: URLSearchParams): AdminAnnouncementQuery {
  const search = params.get('search')?.trim().slice(0, ANNOUNCEMENT_SEARCH_MAX_LENGTH)
  return {
    status: ANNOUNCEMENT_STATUSES.find((status) => status === params.get('status')),
    search: search || undefined,
    page: parsePositiveInt(params.get('page'), MAX_PAGE) ?? 1,
  }
}

/** Upit → parametri adrese; "svi statusi", prazna pretraga i prva stranica se izostavljaju. */
export function adminAnnouncementQueryToParams(query: AdminAnnouncementQuery): URLSearchParams {
  const params = new URLSearchParams()
  if (query.status) params.set('status', query.status)
  if (query.search) params.set('search', query.search)
  if (query.page > 1) params.set('page', String(query.page))
  return params
}
