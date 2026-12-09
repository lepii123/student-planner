import { Info } from 'lucide-react'
import { Link } from 'react-router'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { formatDateTime } from '@/lib/dates'
import { cn } from '@/lib/utils'
import { dueCountdown, formatDue, formatEstimate } from './taskDue'
import type { Task } from './tasksApi'
import { isOpenStatus } from './taskFilters'
import { TaskInfoRow } from './TaskInfoRow'

type TaskInfoCardProps = {
  task: Task
  /** "Danas" za tekst "za 3 dana" (trenutak dohvaćanja, kao na popisu — D39). */
  today: Date
}

/** Kartica "Podaci" na detalju zadatka: kolegij, rok, procjena, opis i vremena. */
export function TaskInfoCard({ task, today }: TaskInfoCardProps) {
  const isOpen = isOpenStatus(task.status)

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <Info className="size-5 text-primary" aria-hidden />
          Podaci
        </CardTitle>
      </CardHeader>
      <CardContent>
        <dl className="flex flex-col gap-3 text-sm">
          <TaskInfoRow label="Kolegij">
            {task.courseId !== null ? (
              <Link
                to={`/app/courses/${task.courseId}`}
                className="inline-flex items-center gap-2 font-medium hover:underline"
              >
                <span
                  className="size-2.5 shrink-0 rounded-full"
                  style={{ backgroundColor: task.courseColor ?? undefined }}
                  aria-hidden
                />
                {task.courseName}
              </Link>
            ) : (
              <span className="text-muted-foreground">Bez kolegija</span>
            )}
          </TaskInfoRow>
          <TaskInfoRow label="Rok">
            {task.dueDate ? (
              <span className={cn(task.isOverdue && 'text-destructive')}>
                {formatDue(task.dueDate, task.dueTime)}
                {isOpen && (
                  <span className="font-medium">
                    {' · '}
                    {dueCountdown(task.dueDate, task.isOverdue, today)}
                  </span>
                )}
              </span>
            ) : (
              <span className="text-muted-foreground">Bez roka</span>
            )}
          </TaskInfoRow>
          <TaskInfoRow label="Procjena">
            {task.estimatedMinutes !== null ? (
              formatEstimate(task.estimatedMinutes)
            ) : (
              <span className="text-muted-foreground">Nije upisana</span>
            )}
          </TaskInfoRow>
          <TaskInfoRow label="Opis">
            {task.description ? (
              <p className="whitespace-pre-wrap">{task.description}</p>
            ) : (
              <span className="text-muted-foreground">Nema opisa</span>
            )}
          </TaskInfoRow>
          <TaskInfoRow label="Dodan">{formatDateTime(task.createdAtUtc)}</TaskInfoRow>
          {task.completedAtUtc && (
            <TaskInfoRow label="Završen">{formatDateTime(task.completedAtUtc)}</TaskInfoRow>
          )}
        </dl>
      </CardContent>
    </Card>
  )
}
