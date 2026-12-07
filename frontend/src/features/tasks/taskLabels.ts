import type { TaskPriority, TaskStatus, TaskType } from './tasksApi'

// Hrvatski nazivi i boje tagova za vrijednosti iz tasksApi.ts. Record<…> traži unos za svaku
// vrijednost, pa TypeScript javi grešku ako se na backendu doda nova vrsta, prioritet ili status.
// Boje prema PLAN 6.1: status zeleno, vrsta plavo, prioritet narančasto/crveno; tag uvijek ima tekst.

export const TYPE_LABELS: Record<TaskType, string> = {
  assignment: 'Zadaća',
  exam: 'Ispit',
  colloquium: 'Kolokvij',
  seminar: 'Seminar',
  project: 'Projekt',
  other: 'Ostalo',
}

export const PRIORITY_LABELS: Record<TaskPriority, string> = {
  low: 'Niski prioritet',
  medium: 'Srednji prioritet',
  high: 'Visoki prioritet',
  urgent: 'Hitan prioritet', // ne "Hitno": to je izračun iz 7.2 ("Samo hitni")
}

/** Kraći nazivi za izbornik forme i filtra (uz oznaku "Prioritet"). */
export const PRIORITY_OPTION_LABELS: Record<TaskPriority, string> = {
  low: 'Niski',
  medium: 'Srednji',
  high: 'Visoki',
  urgent: 'Hitan',
}

export const STATUS_LABELS: Record<TaskStatus, string> = {
  todo: 'Za napraviti',
  inProgress: 'U tijeku',
  completed: 'Završeno',
  cancelled: 'Otkazano',
}

export const TYPE_TAG_CLASS = 'bg-sky-50 text-sky-800'

export const PRIORITY_TAG_CLASSES: Record<TaskPriority, string> = {
  low: 'bg-slate-100 text-slate-700',
  medium: 'bg-amber-50 text-amber-800',
  high: 'bg-orange-100 text-orange-800',
  urgent: 'bg-red-50 text-red-700',
}

export const STATUS_TAG_CLASSES: Record<TaskStatus, string> = {
  todo: 'bg-emerald-50 text-emerald-800',
  inProgress: 'bg-emerald-100 text-emerald-900',
  completed: 'bg-success/10 text-success',
  cancelled: 'bg-muted text-muted-foreground',
}

export const OVERDUE_TAG_CLASS = 'bg-destructive/10 text-destructive'
