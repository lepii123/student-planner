import { Link } from 'react-router'
import { Badge } from '@/components/ui/badge'
import { dueCountdown, formatDue } from '@/features/tasks/taskDue'
import { OVERDUE_TAG_CLASS, TYPE_LABELS, TYPE_TAG_CLASS } from '@/features/tasks/taskLabels'
import type { TaskListItem } from '@/features/tasks/tasksApi'
import { backState } from '@/lib/backTarget'
import { cn } from '@/lib/utils'

type CourseTaskRowProps = {
  task: TaskListItem
  /** "Danas" za "za 3 dana" (trenutak dohvaćanja, D39). */
  today: Date
}

/** Kompaktan red otvorenog zadatka na stranici kolegija: naslov (link), vrsta, rok. */
export function CourseTaskRow({ task, today }: CourseTaskRowProps) {
  return (
    <div className="flex flex-col gap-1 py-2.5">
      <div className="flex items-start justify-between gap-3">
        <Link
          to={`/app/tasks/${task.id}`}
          // Zadatak otvoren sa stranice kolegija vraća se na kolegij, ne na popis zadataka.
          state={backState(`/app/courses/${task.courseId}`, task.courseName ?? 'Kolegij')}
          className="min-w-0 font-medium break-words hover:underline"
        >
          {task.title}
        </Link>
        <div className="flex shrink-0 gap-1.5">
          {task.isOverdue && <Badge className={OVERDUE_TAG_CLASS}>Kasni</Badge>}
          <Badge className={TYPE_TAG_CLASS}>{TYPE_LABELS[task.type]}</Badge>
        </div>
      </div>
      <p className={cn('text-muted-foreground', task.isOverdue && 'text-destructive')}>
        {task.dueDate
          ? `${formatDue(task.dueDate, task.dueTime)} · ${dueCountdown(task.dueDate, task.isOverdue, today)}`
          : 'Bez roka'}
      </p>
    </div>
  )
}
