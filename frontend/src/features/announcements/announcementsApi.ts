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

/** Upit popisa: slug kategorije (undefined = sve) i stranica. */
export type AnnouncementQuery = { category?: string; page: number }

export const ANNOUNCEMENT_PAGE_SIZE = 10

/** AnnouncementQuery → "?category=…&page=2&pageSize=10". */
export function announcementQueryString(query: AnnouncementQuery): string {
  const params = new URLSearchParams()
  if (query.category) params.set('category', query.category)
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
