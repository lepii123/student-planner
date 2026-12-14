import type { EventInput } from '@fullcalendar/core'
import type { ScheduleKind } from '@/features/schedule/scheduleApi'
import { KIND_LABELS } from '@/features/schedule/scheduleLabels'
import { readableTextColor } from '@/lib/colors'
import type { CalendarItem } from './calendarApi'
import { CATEGORY_COLORS, CATEGORY_LABELS } from './eventCategories'

/** Rok bez kolegija nema boju s backenda (D43). */
export const NO_COURSE_COLOR = '#64748B'

/**
 * Google stavka (D60): svijetlosiva podloga s tamnijim rubom i oznakom "G" — vanjski izvor samo za
 * čitanje ne smije izgledati kao rok bez kolegija (NO_COURSE_COLOR) ni privući pažnju bojom.
 */
export const GOOGLE_COLOR = '#E2E8F0'
export const GOOGLE_BORDER_COLOR = '#94A3B8'

/** Google događaj bez naslova (backend šalje prazan string, D58; tekst dodaje frontend, D19). */
export const UNTITLED = '(bez naslova)'

/** Kratka oznaka vrste uz naziv kolegija: "Baze podataka — P" (primjer u 9.2). */
const KIND_SHORT: Record<ScheduleKind, string> = {
  lecture: 'P',
  exercise: 'V',
  seminar: 'S',
  lab: 'L',
}

/** Boja stavke (6.1): događaj = boja kategorije; rok i predavanje = boja kolegija. */
export function itemColor(item: CalendarItem): string {
  if (item.source === 'google') {
    return GOOGLE_COLOR
  }
  if (item.source === 'event' && item.category) {
    return CATEGORY_COLORS[item.category]
  }
  return item.color ?? NO_COURSE_COLOR
}

/** Naslov u kalendaru; predavanju se dodaje kratka oznaka vrste (D43: backend šalje samo naziv). */
export function itemTitle(item: CalendarItem): string {
  if (item.source === 'google') {
    return item.title.trim() || UNTITLED
  }
  return item.source === 'lecture' && item.kind
    ? `${item.title} — ${KIND_SHORT[item.kind]}`
    : item.title
}

/**
 * Puni opis za čitač zaslona (sr-only) i oblačić (title): boja i ikona nisu jedini nositelji informacije
 * (6.5), npr. "Rok: Zadaća — BP (kasni)" ili "Predavanje: Baze podataka, A-101".
 */
export function itemDescription(item: CalendarItem): string {
  const where = item.location ? `, ${item.location}` : ''
  switch (item.source) {
    case 'lecture':
      return `${item.kind ? KIND_LABELS[item.kind] : 'Nastava'}: ${item.title}${where}`
    case 'deadline': {
      const state = item.isOverdue ? ' (kasni)' : item.status === 'completed' ? ' (završeno)' : ''
      return `Rok: ${item.title}${state}`
    }
    case 'event':
      return `${item.category ? CATEGORY_LABELS[item.category] : 'Događaj'}: ${item.title}${where}`
    case 'google':
      return `Google: ${itemTitle(item)}${where}`
  }
}

/**
 * Kamo vodi klik na stavku: rok → zadatak, predavanje → kolegij. Vlastiti događaj otvara formu
 * na stranici kalendara, pa nema adresu (null).
 */
export function itemLink(item: CalendarItem): string | null {
  if (item.source === 'deadline' && item.sourceId !== null) {
    return `/app/tasks/${item.sourceId}`
  }
  if (item.source === 'lecture' && item.courseId !== null) {
    return `/app/courses/${item.courseId}`
  }
  return null
}

/**
 * Može li se stavka kliknuti: vlastiti događaj otvara formu, Google stavka prozor s detaljima (D60),
 * ostalo vodi na itemLink.
 */
export function isClickable(item: CalendarItem): boolean {
  return (
    (item.source === 'event' && item.sourceId !== null) ||
    item.source === 'google' ||
    itemLink(item) !== null
  )
}

/** Stavka s API-ja → događaj za FullCalendar; izvorna stavka ide u extendedProps za prikaz i klik. */
export function toEventInput(item: CalendarItem): EventInput {
  const color = itemColor(item)
  return {
    id: item.id,
    title: itemTitle(item),
    start: item.start,
    end: item.end ?? undefined,
    allDay: item.allDay,
    // Ništa se ne povlači mišem; događaj se mijenja kroz formu.
    editable: false,
    backgroundColor: color,
    borderColor: item.source === 'google' ? GOOGLE_BORDER_COLOR : color,
    textColor: readableTextColor(color),
    // FullCalendar stavku bez poveznice ne prikazuje kao klikabilnu, pa kursor dodajemo sami.
    classNames: isClickable(item) ? ['cursor-pointer'] : [],
    extendedProps: { item },
  }
}
