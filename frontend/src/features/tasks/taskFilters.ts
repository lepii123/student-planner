import {
  TASK_PRIORITIES,
  TASK_TYPES,
  type TaskPriority,
  type TaskQuery,
  type TaskStatus,
  type TaskType,
} from './tasksApi'

/**
 * Filtri popisa zadataka žive u adresi (?status=completed&type=exam&search=…), pa prežive
 * osvježavanje i tipku Natrag, a dashboard može linkati na filtrirani popis (7.2).
 * Zadano (bez parametra) su otvoreni zadaci; nepoznate vrijednosti iz adrese se ignoriraju.
 */

export const STATUS_VIEWS = ['open', 'completed', 'cancelled', 'all'] as const
export type StatusView = (typeof STATUS_VIEWS)[number]

/** Otvoren = todo + inProgress (7.2). */
const VIEW_STATUSES: Record<StatusView, TaskStatus[]> = {
  open: ['todo', 'inProgress'],
  completed: ['completed'],
  cancelled: ['cancelled'],
  all: [],
}

export type TaskFilters = {
  view: StatusView
  type?: TaskType
  priority?: TaskPriority
  courseId?: number
  urgent: boolean
  search: string
  page: number
}

export const DEFAULT_FILTERS: TaskFilters = { view: 'open', urgent: false, search: '', page: 1 }

function oneOf<T extends string>(values: readonly T[], value: string | null): T | undefined {
  return values.find((v) => v === value)
}

// Granice backenda (D37, TaskFilter): veće vrijednosti bi dale 400 koji "Pokušaj ponovno" ne
// može popraviti, pa se iz adrese ignoriraju ili skraćuju.
const MAX_PAGE = 1000
const MAX_ID = 2147483647
export const MAX_SEARCH_LENGTH = 200

function positiveInt(value: string | null, max: number): number | undefined {
  const number = Number(value)
  return value !== null && Number.isInteger(number) && number > 0 && number <= max
    ? number
    : undefined
}

export function parseTaskFilters(params: URLSearchParams): TaskFilters {
  return {
    view: oneOf(STATUS_VIEWS, params.get('status')) ?? 'open',
    type: oneOf(TASK_TYPES, params.get('type')),
    priority: oneOf(TASK_PRIORITIES, params.get('priority')),
    courseId: positiveInt(params.get('course'), MAX_ID),
    urgent: params.get('urgent') === 'true',
    search: params.get('search')?.trim().slice(0, MAX_SEARCH_LENGTH) ?? '',
    page: positiveInt(params.get('page'), MAX_PAGE) ?? 1,
  }
}

/** Filtri → parametri adrese; zadane vrijednosti se izostavljaju, da adresa ostane kratka. */
export function taskFiltersToParams(filters: TaskFilters): URLSearchParams {
  const params = new URLSearchParams()
  if (filters.view !== 'open') params.set('status', filters.view)
  if (filters.type) params.set('type', filters.type)
  if (filters.priority) params.set('priority', filters.priority)
  if (filters.courseId !== undefined) params.set('course', String(filters.courseId))
  if (filters.urgent) params.set('urgent', 'true')
  if (filters.search) params.set('search', filters.search)
  if (filters.page > 1) params.set('page', String(filters.page))
  return params
}

/** Je li postavljen ijedan filtar osim zadanog (za "Očisti filtre" i prazno stanje). */
export function hasActiveFilters(filters: TaskFilters): boolean {
  return taskFiltersToParams({ ...filters, page: 1 }).toString() !== ''
}

export function toTaskQuery(filters: TaskFilters): TaskQuery {
  return {
    status: VIEW_STATUSES[filters.view],
    type: filters.type ? [filters.type] : [],
    priority: filters.priority ? [filters.priority] : [],
    courseId: filters.courseId,
    urgent: filters.urgent || undefined,
    search: filters.search || undefined,
    page: filters.page,
  }
}
