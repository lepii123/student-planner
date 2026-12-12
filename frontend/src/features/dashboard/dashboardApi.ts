import type { AnnouncementListItem } from '@/features/announcements/announcementsApi'
import type { CalendarItem } from '@/features/calendar/calendarApi'
import type { TaskListItem, TaskType } from '@/features/tasks/tasksApi'
import { apiGet } from '@/lib/apiClient'

/** Ispit u odbrojavanju (7.4); tekst „za 6 dana“ slaže frontend iz dueDate (D39, D45). */
export type ExamCountdown = {
  taskId: number
  title: string
  type: TaskType
  courseName: string | null
  courseColor: string | null
  dueDate: string
  dueTime: string | null
  estimatedMinutes: number | null
}

/** Jedan dan tekućeg tjedna (pon–ned) i broj zadataka završenih tog dana (7.3). */
export type WeekDay = { date: string; completed: number }

/** Odgovor GET /dashboard (backend: DashboardResponse, D45). */
export type Dashboard = {
  hasSemesters: boolean
  /** Prvih 6 hitnih istim redom kao popis s filtrom „hitno“, i ukupan broj (7.2). */
  urgent: { items: TaskListItem[]; totalCount: number }
  exams: ExamCountdown[]
  /** Rokovi danas bez otkazanih: završeni / ukupno (7.3). */
  today: { completed: number; total: number }
  week: WeekDay[]
  /** Završeni s rokom u zadnjih 30 dana; percent null = „Još nema podataka“ (7.3). */
  onTime: { completed: number; onTime: number; percent: number | null }
  /** Današnje stavke kalendara, isti oblik kao GET /calendar. */
  schedule: CalendarItem[]
  /** Najnovija objavljena obavijest (traka, 6.2) ili null (D50). */
  latestAnnouncement: AnnouncementListItem | null
}

export function getDashboard(): Promise<Dashboard> {
  return apiGet<Dashboard>('/dashboard')
}
