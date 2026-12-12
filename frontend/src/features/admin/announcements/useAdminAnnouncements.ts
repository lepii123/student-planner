import { keepPreviousData, useQuery } from '@tanstack/react-query'
import {
  getAdminAnnouncement,
  getAdminAnnouncements,
  getAdminCategories,
  type AdminAnnouncementQuery,
} from './adminAnnouncementsApi'

/** Sve pod ['admin', 'announcements'] (popisi, detalji, kategorije u CMS-u). */
export const adminAnnouncementsQueryKey = ['admin', 'announcements'] as const

export const adminCategoriesQueryKey = [...adminAnnouncementsQueryKey, 'categories'] as const

/** Stranica CMS popisa; dok se učitava druga stranica ili status, ostaje prikazana stara. */
export function useAdminAnnouncements(query: AdminAnnouncementQuery) {
  return useQuery({
    queryKey: [...adminAnnouncementsQueryKey, 'list', query],
    queryFn: () => getAdminAnnouncements(query),
    placeholderData: keepPreviousData,
  })
}

export function useAdminAnnouncement(id: number, enabled = true) {
  return useQuery({
    queryKey: [...adminAnnouncementsQueryKey, 'detail', id],
    queryFn: () => getAdminAnnouncement(id),
    enabled,
  })
}

export function useAdminCategories() {
  return useQuery({ queryKey: adminCategoriesQueryKey, queryFn: getAdminCategories })
}
