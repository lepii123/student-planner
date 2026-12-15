import { apiGet } from '@/lib/apiClient'
import type { Paged } from '@/lib/paged'

/** Kategorija obavijesti (backend: CategoryResponse, D48). */
export type AnnouncementCategory = { id: number; name: string; slug: string }

/** Objavljena obavijest u popisu i na dashboardu, bez sadržaja (backend: AnnouncementListItemResponse). */
export type AnnouncementListItem = {
  id: number
  title: string
  slug: string
  summary: string
  categoryName: string
  categorySlug: string
  authorName: string
  /** Trenutak zadnje objave, UTC (D49). */
  publishedAtUtc: string
}

/**
 * Objavljena obavijest sa sadržajem (običan tekst s prelascima redova, D49) i adresom slike
 * ("/uploads/….png") ili null (D53).
 */
export type Announcement = AnnouncementListItem & { content: string; imageUrl: string | null }

/** Upit popisa: slug kategorije (undefined = sve), pretraga (D64) i stranica. */
export type AnnouncementQuery = { category?: string; search?: string; page: number }

export const ANNOUNCEMENT_PAGE_SIZE = 10

/** Granica backenda (AnnouncementFilter.SearchMaxLength); isto vrijedi i za CMS. */
export const ANNOUNCEMENT_SEARCH_MAX_LENGTH = 100

/** AnnouncementQuery → "?category=…&search=…&page=2&pageSize=10". */
export function announcementQueryString(query: AnnouncementQuery): string {
  const params = new URLSearchParams()
  if (query.category) params.set('category', query.category)
  if (query.search) params.set('search', query.search)
  params.set('page', String(query.page))
  params.set('pageSize', String(ANNOUNCEMENT_PAGE_SIZE))
  return `?${params.toString()}`
}

/** Objavljene obavijesti, najnovije prve (D50); nepostojeća kategorija daje praznu stranicu. */
export function getAnnouncements(query: AnnouncementQuery): Promise<Paged<AnnouncementListItem>> {
  return apiGet<Paged<AnnouncementListItem>>('/announcements' + announcementQueryString(query))
}

/** Skica, povučena i nepostojeća obavijest daju 404. */
export function getAnnouncement(slug: string): Promise<Announcement> {
  return apiGet<Announcement>(`/announcements/${encodeURIComponent(slug)}`)
}

export function getAnnouncementCategories(): Promise<AnnouncementCategory[]> {
  return apiGet<AnnouncementCategory[]>('/announcement-categories')
}
