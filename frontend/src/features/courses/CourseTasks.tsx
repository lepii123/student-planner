import { ArrowRight, ListChecks, Plus } from 'lucide-react'
import { useState } from 'react'
import { Link } from 'react-router'
import { ErrorState } from '@/components/shared/ErrorState'
import { PageLoader } from '@/components/shared/PageLoader'
import { Button } from '@/components/ui/button'
import { Card, CardAction, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { DEFAULT_FILTERS, taskFiltersToParams, toTaskQuery } from '@/features/tasks/taskFilters'
import { TaskFormDialog } from '@/features/tasks/TaskFormDialog'
import { useTasks } from '@/features/tasks/useTasks'
import { CourseTaskRow } from './CourseTaskRow'

/** Koliko se otvorenih zadataka prikazuje na stranici kolegija; ostali su na popisu zadataka. */
const SHOWN_TASKS = 5

/**
 * Kartica "Zadaci" na stranici kolegija: otvoreni zadaci kolegija, najbliži rok prvi (poredak
 * određuje backend, D37). "Prikaži sve" vodi na popis zadataka s filtrom ovog kolegija.
 */
export function CourseTasks({ courseId }: { courseId: number }) {
  const filters = { ...DEFAULT_FILTERS, courseId }
  const tasksQuery = useTasks(toTaskQuery(filters))
  const [formOpen, setFormOpen] = useState(false)
  const allTasksLink = `/app/tasks?${taskFiltersToParams(filters).toString()}`
  // "Danas" za "za 3 dana": trenutak dohvaćanja, kao na popisu zadataka (D39).
  const today = new Date(tasksQuery.dataUpdatedAt)

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <ListChecks className="size-5 text-primary" aria-hidden />
          Zadaci
        </CardTitle>
        <CardAction>
          <Button variant="outline" size="sm" onClick={() => setFormOpen(true)}>
            <Plus data-icon="inline-start" />
            Dodaj zadatak
          </Button>
        </CardAction>
      </CardHeader>
      <CardContent className="text-sm">
        {/* isPlaceholderData: pri prelasku s jednog kolegija na drugi (ista stranica, drugi id)
            ne prikazuju se zadaci prethodnog kolegija dok stižu novi. */}
        {tasksQuery.isPending || tasksQuery.isPlaceholderData ? (
          <PageLoader fullScreen={false} />
        ) : tasksQuery.isError ? (
          <ErrorState message="Zadatke nije moguće učitati." onRetry={() => tasksQuery.refetch()} />
        ) : tasksQuery.data.items.length === 0 ? (
          <p className="text-muted-foreground">Nema otvorenih zadataka za ovaj kolegij.</p>
        ) : (
          <div className="flex flex-col gap-2">
            <ul className="flex flex-col divide-y">
              {tasksQuery.data.items.slice(0, SHOWN_TASKS).map((task) => (
                <li key={task.id}>
                  <CourseTaskRow task={task} today={today} />
                </li>
              ))}
            </ul>
            <Link
              to={allTasksLink}
              className="flex w-fit items-center gap-1 font-medium text-primary hover:underline"
            >
              Prikaži sve otvorene ({tasksQuery.data.totalCount})
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </div>
        )}
      </CardContent>

      <TaskFormDialog open={formOpen} onOpenChange={setFormOpen} defaultCourseId={courseId} />
    </Card>
  )
}
