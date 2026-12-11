import { lazy } from 'react'

/**
 * Stranice s velikim bibliotekama (FullCalendar, Recharts) učitavaju se tek kad se otvore, u
 * zasebnom paketu, pa početna stranica i prijava ne preuzimaju njihov kod (D46).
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
