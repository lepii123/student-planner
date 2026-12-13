import { lazy } from 'react'

/**
 * Stranice s velikim bibliotekama (FullCalendar, Recharts) te CMS i korisnici, koje otvaraju samo
 * Urednik i Admin, učitavaju se tek kad se otvore, u zasebnom paketu, pa ostali ne preuzimaju
 * njihov kod (D46, D52, D55).
 * lazy traži default export, a stranice imaju imenovani, pa se ovdje preimenuje.
 */
export const LazyCalendarPage = lazy(() =>
  import('@/features/calendar/CalendarPage').then((module) => ({ default: module.CalendarPage })),
)

export const LazyDashboardPage = lazy(() =>
  import('@/features/dashboard/DashboardPage').then((module) => ({
    default: module.DashboardPage,
  })),
)

export const LazyAdminAnnouncementsPage = lazy(() =>
  import('@/features/admin/announcements/AdminAnnouncementsPage').then((module) => ({
    default: module.AdminAnnouncementsPage,
  })),
)

export const LazyAnnouncementEditorPage = lazy(() =>
  import('@/features/admin/announcements/AnnouncementEditorPage').then((module) => ({
    default: module.AnnouncementEditorPage,
  })),
)

export const LazyAdminUsersPage = lazy(() =>
  import('@/features/admin/users/AdminUsersPage').then((module) => ({
    default: module.AdminUsersPage,
  })),
)
