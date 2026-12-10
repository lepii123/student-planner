import type { EventCategory } from './eventsApi'

// Naziv i boja svake kategorije (D43: paletu kategorija drži frontend, kao paletu kolegija, D35).
// Record<…> traži vrijednost za svaku kategoriju, pa TypeScript javi grešku ako backend doda novu.

export const CATEGORY_LABELS: Record<EventCategory, string> = {
  university: 'Fakultet',
  study: 'Učenje',
  work: 'Posao',
  sportHealth: 'Sport i zdravlje',
  social: 'Druženje',
  family: 'Obitelj',
  personal: 'Osobno',
  rest: 'Odmor',
  other: 'Ostalo',
}

export const CATEGORY_COLORS: Record<EventCategory, string> = {
  university: '#6C5DD3',
  study: '#3B82F6',
  work: '#F97316',
  sportHealth: '#22C55E',
  social: '#EC4899',
  family: '#EAB308',
  personal: '#0EA5E9',
  rest: '#14B8A6',
  other: '#64748B',
}
