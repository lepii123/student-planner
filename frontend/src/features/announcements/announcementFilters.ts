import { parsePositiveInt } from '@/lib/positiveInt'
import { ANNOUNCEMENT_SEARCH_MAX_LENGTH, type AnnouncementQuery } from './announcementsApi'

/**
 * Filtar popisa obavijesti živi u adresi (?category=savjeti-za-ucenje&search=ispit&page=2), pa preživi
 * osvježavanje i tipku Natrag, a link na kategoriju se može podijeliti. Kao kod zadataka,
 * vrijednosti koje backend ne bi prihvatio (400) se iz adrese ignoriraju.
 */

// Granice backenda (AnnouncementFilter): stranica najviše 1000, slug kategorije do 60 znakova.
const MAX_PAGE = 1000
const MAX_SLUG_LENGTH = 60

export function parseAnnouncementQuery(params: URLSearchParams): AnnouncementQuery {
  const category = params.get('category')?.trim()
  const search = params.get('search')?.trim().slice(0, ANNOUNCEMENT_SEARCH_MAX_LENGTH)
  return {
    category: category && category.length <= MAX_SLUG_LENGTH ? category : undefined,
    search: search || undefined,
    page: parsePositiveInt(params.get('page'), MAX_PAGE) ?? 1,
  }
}

/** Upit → parametri adrese; prva stranica, "sve kategorije" i prazna pretraga se izostavljaju. */
export function announcementQueryToParams(query: AnnouncementQuery): URLSearchParams {
  const params = new URLSearchParams()
  if (query.category) params.set('category', query.category)
  if (query.search) params.set('search', query.search)
  if (query.page > 1) params.set('page', String(query.page))
  return params
}
