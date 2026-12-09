import { apiDelete, apiGet, apiPatch, apiPost, apiPut } from '@/lib/apiClient'

// Vrijednosti enuma s backenda zapisane jednom: iz njih se izvode tipovi, shema forme i izbornici.
// Redoslijed je redoslijed prikaza u izbornicima.

export const TASK_TYPES = [
  'assignment',
  'exam',
  'colloquium',
  'seminar',
  'project',
  'other',
] as const
export const TASK_PRIORITIES = ['low', 'medium', 'high', 'urgent'] as const
export const TASK_STATUSES = ['todo', 'inProgress', 'completed', 'cancelled'] as const

export type TaskType = (typeof TASK_TYPES)[number]
export type TaskPriority = (typeof TASK_PRIORITIES)[number]
export type TaskStatus = (typeof TASK_STATUSES)[number]

/** Zajednička polja popisa i detalja (backend: TaskListItemResponse / TaskResponse). */
type TaskBase = {
  id: number
  courseId: number | null
  courseName: string | null
  /** "#RRGGBB" boja kolegija, ili null bez kolegija. */
  courseColor: string | null
  title: string
  type: TaskType
  priority: TaskPriority
  status: TaskStatus
  /** Lokalni datum "yyyy-MM-dd" (7.1). */
  dueDate: string | null
  /** Lokalno vrijeme "HH:mm:ss", samo uz datum. */
  dueTime: string | null
  estimatedMinutes: number | null
  completedAtUtc: string | null
  /** Računa backend prema 7.2 — frontend ih ne računa sam. */
  isOverdue: boolean
  isUrgent: boolean
  createdAtUtc: string
  updatedAtUtc: string
}

/** Zadatak u popisu: bez opisa, s brojem podzadataka. */
export type TaskListItem = TaskBase & { subtaskCount: number; subtasksDone: number }

export type Subtask = { id: number; taskId: number; title: string; isDone: boolean; order: number }

/** Detalj zadatka (GET/POST/PUT/PATCH). */
export type Task = TaskBase & { description: string | null; subtasks: Subtask[] }

export type Paged<T> = { items: T[]; page: number; pageSize: number; totalCount: number }

/** Tijelo za izmjenu (PUT); status se mijenja samo kroz changeTaskStatus (D14). */
export type SaveTaskRequest = {
  title: string
  description: string | null
  type: TaskType
  priority: TaskPriority
  courseId: number | null
  dueDate: string | null
  /** "HH:mm", samo uz dueDate. */
  dueTime: string | null
  estimatedMinutes: number | null
}

/** Tijelo za novi zadatak (POST, provjerava ga i JSON Schema — 9.3). */
export type CreateTaskRequest = SaveTaskRequest & {
  subtasks: { title: string; isDone: boolean }[] | null
}

/** Upit za popis; prazni nizovi i undefined znače "bez filtra". */
export type TaskQuery = {
  status: TaskStatus[]
  type: TaskType[]
  priority: TaskPriority[]
  courseId?: number
  urgent?: boolean
  search?: string
  page: number
}

export const TASK_PAGE_SIZE = 20

const URL = '/tasks'

/** TaskQuery → "?status=todo&status=inProgress&…" (više vrijednosti = ponovljen parametar). */
export function taskQueryString(query: TaskQuery): string {
  const params = new URLSearchParams()
  query.status.forEach((value) => params.append('status', value))
  query.type.forEach((value) => params.append('type', value))
  query.priority.forEach((value) => params.append('priority', value))
  if (query.courseId !== undefined) params.set('courseId', String(query.courseId))
  if (query.urgent) params.set('urgent', 'true')
  if (query.search) params.set('search', query.search)
  params.set('page', String(query.page))
  params.set('pageSize', String(TASK_PAGE_SIZE))
  return `?${params.toString()}`
}

/** Stranica zadataka; poredak (rok, prioritet, stvaranje) određuje backend (D37). */
export function getTasks(query: TaskQuery): Promise<Paged<TaskListItem>> {
  return apiGet<Paged<TaskListItem>>(URL + taskQueryString(query))
}

export function getTask(id: number): Promise<Task> {
  return apiGet<Task>(`${URL}/${id}`)
}

export function createTask(request: CreateTaskRequest): Promise<Task> {
  return apiPost<Task>(URL, request)
}

export function updateTask(id: number, request: SaveTaskRequest): Promise<Task> {
  return apiPut<Task>(`${URL}/${id}`, request)
}

/** Server sam postavlja ili briše vrijeme završetka (D15). */
export function changeTaskStatus(id: number, status: TaskStatus): Promise<Task> {
  return apiPatch<Task>(`${URL}/${id}/status`, { status })
}

export function deleteTask(id: number): Promise<void> {
  return apiDelete(`${URL}/${id}`)
}

/** Tijelo za novi ili izmijenjeni podzadatak (POST/PUT …/subtasks). */
export type SaveSubtaskRequest = { title: string; isDone: boolean }

/** Novi podzadatak dolazi na kraj popisa; 51. podzadatak backend odbija s 409 (D37). */
export function createSubtask(taskId: number, request: SaveSubtaskRequest): Promise<Subtask> {
  return apiPost<Subtask>(`${URL}/${taskId}/subtasks`, request)
}

/** Ista izmjena služi za preimenovanje i za kvačicu "gotovo". */
export function updateSubtask(
  taskId: number,
  subtaskId: number,
  request: SaveSubtaskRequest,
): Promise<Subtask> {
  return apiPut<Subtask>(`${URL}/${taskId}/subtasks/${subtaskId}`, request)
}

export function deleteSubtask(taskId: number, subtaskId: number): Promise<void> {
  return apiDelete(`${URL}/${taskId}/subtasks/${subtaskId}`)
}
