import { keepPreviousData, useQuery } from '@tanstack/react-query'
import {
  getAnnouncement,
  getAnnouncementCategories,
  getAnnouncements,
  type AnnouncementQuery,
} from './announcementsApi'

/** Sve pod ['announcements'] (popisi, detalji, kategorije); CMS (5.4) ga osvježava nakon promjena. */
export const announcementsQueryKey = ['announcements'] as const

/** Stranica obavijesti; dok se učitava druga stranica ili kategorija, ostaje prikazana stara. */
export function useAnnouncements(query: AnnouncementQuery) {
  return useQuery({
    queryKey: [...announcementsQueryKey, 'list', query],
    queryFn: () => getAnnouncements(query),
    placeholderData: keepPreviousData,
  })
}

export function useAnnouncement(slug: string) {
  return useQuery({
    queryKey: [...announcementsQueryKey, 'detail', slug],
    queryFn: () => getAnnouncement(slug),
  })
}

export function useAnnouncementCategories() {
  return useQuery({
    queryKey: [...announcementsQueryKey, 'categories'],
    queryFn: getAnnouncementCategories,
  })
}
