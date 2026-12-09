import { CalendarClock, Clock, EllipsisVertical, Pencil, Trash2 } from 'lucide-react'
import { Link } from 'react-router'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { cn } from '@/lib/utils'
import { SubtaskProgress } from './SubtaskProgress'
import { dueCountdown, formatDue, formatEstimate } from './taskDue'
import { TaskStatusSelect } from './TaskStatusSelect'
import { TaskTags } from './TaskTags'
import type { TaskListItem, TaskStatus } from './tasksApi'
import { isOpenStatus } from './taskFilters'

type TaskCardProps = {
  task: TaskListItem
  today: Date
  onEdit: () => void
  onDelete: () => void
  onStatusChange: (status: TaskStatus) => void
  /** Dok traje promjena ovog zadatka, kontrole su onemogućene. */
  busy: boolean
}

/**
 * Kartica zadatka (PLAN 6.2): kolegij, naslov, tagovi, rok s brojem preostalih dana i napredak
 * podzadataka. Naslov vodi na detalj zadatka. Status se mijenja izravno na kartici; uređivanje i
 * brisanje su u izborniku.
 */
export function TaskCard({ task, today, onEdit, onDelete, onStatusChange, busy }: TaskCardProps) {
  const isOpen = isOpenStatus(task.status)

  return (
    <Card className="shadow-sm ring-0">
      <CardContent className="flex h-full flex-col gap-3">
        <div className="flex items-center justify-between gap-2">
          <span className="flex min-w-0 items-center gap-2 text-sm text-muted-foreground">
            <span
              className="size-2.5 shrink-0 rounded-full bg-muted-foreground/40"
              style={task.courseColor ? { backgroundColor: task.courseColor } : undefined}
              aria-hidden
            />
            <span className="truncate">{task.courseName ?? 'Bez kolegija'}</span>
          </span>
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button
                variant="ghost"
                size="icon-sm"
                disabled={busy}
                aria-label={`Radnje za zadatak „${task.title}“`}
              >
                <EllipsisVertical />
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end">
              <DropdownMenuItem onSelect={onEdit}>
                <Pencil aria-hidden />
                Uredi
              </DropdownMenuItem>
              <DropdownMenuItem variant="destructive" onSelect={onDelete}>
                <Trash2 aria-hidden />
                Obriši
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        </div>

        <h3
          className={cn(
            'text-base leading-snug font-semibold break-words',
            !isOpen && 'text-muted-foreground line-through',
          )}
        >
          <Link to={`/app/tasks/${task.id}`} className="hover:underline">
            {task.title}
          </Link>
        </h3>

        <TaskTags {...task} />

        <div className="mt-auto flex flex-col gap-2 text-sm">
          {task.dueDate && (
            <p className={cn('flex items-center gap-1.5', task.isOverdue && 'text-destructive')}>
              <CalendarClock className="size-4 shrink-0" aria-hidden />
              <span>
                {formatDue(task.dueDate, task.dueTime)}
                {isOpen && (
                  <span className="font-medium">
                    {' · '}
                    {dueCountdown(task.dueDate, task.isOverdue, today)}
                  </span>
                )}
              </span>
            </p>
          )}
          {task.estimatedMinutes !== null && (
            <p className="flex items-center gap-1.5 text-muted-foreground">
              <Clock className="size-4 shrink-0" aria-hidden />
              Procjena: {formatEstimate(task.estimatedMinutes)}
            </p>
          )}
          {task.subtaskCount > 0 && (
            <SubtaskProgress done={task.subtasksDone} total={task.subtaskCount} />
          )}
        </div>

        <TaskStatusSelect
          status={task.status}
          taskTitle={task.title}
          onChange={onStatusChange}
          disabled={busy}
        />
      </CardContent>
    </Card>
  )
}
