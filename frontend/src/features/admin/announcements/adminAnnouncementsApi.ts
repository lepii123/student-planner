import { apiDelete, apiGet, apiPost, apiPostForm, apiPut } from '@/lib/apiClient'
import type { Paged } from '@/lib/paged'

/** Status obavijesti (D49); prijelazi su Draft → Published, Published → Withdrawn, Withdrawn → Published. */
export const ANNOUNCEMENT_STATUSES = ['draft', 'published', 'withdrawn'] as const
export type AnnouncementStatus = (typeof ANNOUNCEMENT_STATUSES)[number]

/** Obavijest u popisu CMS-a (backend: AdminAnnouncementListItemResponse). */
export type AdminAnnouncementListItem = {
  id: number
  title: string
  slug: string
  categoryName: string
  /** Autor; Urednik mijenja samo svoje obavijesti (D64). */
  authorId: string
  authorName: string
  status: AnnouncementStatus
  /** Zadnja objava (UTC) ili null ako nikad nije objavljena. */
  publishedAtUtc: string | null
  updatedAtUtc: string
}

/** Obavijest u CMS-u sa svim poljima (backend: AdminAnnouncementResponse). */
export type AdminAnnouncement = AdminAnnouncementListItem & {
  summary: string
  content: string
  /** Adresa slike ("/uploads/….png", D53) ili null. */
  imageUrl: string | null
  categoryId: number
  createdAtUtc: string
}

/** Tijelo POST/PUT; status se ne šalje (objava i povlačenje su zasebni pozivi, D50). */
export type SaveAnnouncementRequest = {
  title: string
  summary: string
  content: string
  categoryId: number
}

/** Kategorija u CMS-u, s brojem obavijesti svih statusa (backend: AdminCategoryResponse). */
export type AdminCategory = { id: number; name: string; slug: string; announcementCount: number }

/** Upit CMS popisa: status (undefined = svi), pretraga (D64) i stranica. */
export type AdminAnnouncementQuery = { status?: AnnouncementStatus; search?: string; page: number }

export const ADMIN_ANNOUNCEMENT_PAGE_SIZE = 20

const URL = '/admin/announcements'
const CATEGORIES_URL = '/admin/announcement-categories'

/** AdminAnnouncementQuery → "?status=draft&search=…&page=2&pageSize=20". */
export function adminAnnouncementQueryString(query: AdminAnnouncementQuery): string {
  const params = new URLSearchParams()
  if (query.status) params.set('status', query.status)
  if (query.search) params.set('search', query.search)
  params.set('page', String(query.page))
  params.set('pageSize', String(ADMIN_ANNOUNCEMENT_PAGE_SIZE))
  return `?${params.toString()}`
}

/** Svi statusi, zadnje mijenjane prve (D50). */
export function getAdminAnnouncements(
  query: AdminAnnouncementQuery,
): Promise<Paged<AdminAnnouncementListItem>> {
  return apiGet<Paged<AdminAnnouncementListItem>>(URL + adminAnnouncementQueryString(query))
}

export function getAdminAnnouncement(id: number): Promise<AdminAnnouncement> {
  return apiGet<AdminAnnouncement>(`${URL}/${id}`)
}

/** Nova obavijest je uvijek skica. */
export function createAnnouncement(request: SaveAnnouncementRequest): Promise<AdminAnnouncement> {
  return apiPost<AdminAnnouncement>(URL, request)
}

export function updateAnnouncement(
  id: number,
  request: SaveAnnouncementRequest,
): Promise<AdminAnnouncement> {
  return apiPut<AdminAnnouncement>(`${URL}/${id}`, request)
}

export function deleteAnnouncement(id: number): Promise<void> {
  return apiDelete(`${URL}/${id}`)
}

/** Skica ili povučena → objavljena; inače 409. */
export function publishAnnouncement(id: number): Promise<AdminAnnouncement> {
  return apiPost<AdminAnnouncement>(`${URL}/${id}/publish`)
}

/** Objavljena → povučena; inače 409. */
export function withdrawAnnouncement(id: number): Promise<AdminAnnouncement> {
  return apiPost<AdminAnnouncement>(`${URL}/${id}/withdraw`)
}

/** Postavlja ili zamjenjuje sliku (polje "Image"); vraća obavijest s novim imageUrl. */
export function uploadAnnouncementImage(id: number, file: File): Promise<AdminAnnouncement> {
  const form = new FormData()
  form.append('Image', file)
  return apiPostForm<AdminAnnouncement>(`${URL}/${id}/image`, form)
}

/** Uklanja sliku; obavijest bez slike također daje 204. */
export function deleteAnnouncementImage(id: number): Promise<void> {
  return apiDelete(`${URL}/${id}/image`)
}

export function getAdminCategories(): Promise<AdminCategory[]> {
  return apiGet<AdminCategory[]>(CATEGORIES_URL)
}

export function createCategory(name: string): Promise<AdminCategory> {
  return apiPost<AdminCategory>(CATEGORIES_URL, { name })
}

/** Preimenovanje; slug se ne mijenja (D48). */
export function renameCategory(id: number, name: string): Promise<AdminCategory> {
  return apiPut<AdminCategory>(`${CATEGORIES_URL}/${id}`, { name })
}

/** Kategorija s obavijestima daje 409 (8.3). */
export function deleteCategory(id: number): Promise<void> {
  return apiDelete(`${CATEGORIES_URL}/${id}`)
}
