import { Flame, Search, X } from 'lucide-react'
import { Button } from '@/components/ui/button'
import type { Course } from '@/features/courses/coursesApi'
import { cn } from '@/lib/utils'
import {
  DEFAULT_FILTERS,
  hasActiveFilters,
  STATUS_VIEWS,
  type StatusView,
  type TaskFilters,
} from './taskFilters'
import { PRIORITY_OPTION_LABELS, TYPE_LABELS } from './taskLabels'
import { TaskFilterSelect } from './TaskFilterSelect'
import { TASK_PRIORITIES, TASK_TYPES } from './tasksApi'

const VIEW_LABELS: Record<StatusView, string> = {
  open: 'Otvoreni',
  completed: 'Završeni',
  cancelled: 'Otkazani',
  all: 'Svi',
}

type TaskFilterBarProps = {
  filters: TaskFilters
  courses: Course[]
  /** Nova vrijednost filtara; stranica se pri svakoj promjeni vraća na prvu. */
  onChange: (filters: TaskFilters) => void
}

/** Filtri popisa zadataka: status, vrsta, prioritet, kolegij, "samo hitni" (7.2) i pretraga. */
export function TaskFilterBar({ filters, courses, onChange }: TaskFilterBarProps) {
  const set = (patch: Partial<TaskFilters>) => onChange({ ...filters, ...patch, page: 1 })

  return (
    <div className="flex flex-wrap items-center gap-2">
      <div role="group" aria-label="Status" className="flex rounded-lg bg-muted p-0.5">
        {STATUS_VIEWS.map((view) => (
          <button
            key={view}
            type="button"
            aria-pressed={filters.view === view}
            onClick={() => set({ view })}
            className={cn(
              'rounded-md px-3 py-1 text-sm font-medium text-muted-foreground focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none',
              filters.view === view && 'bg-card text-foreground shadow-sm',
            )}
          >
            {VIEW_LABELS[view]}
          </button>
        ))}
      </div>

      <TaskFilterSelect
        label="Vrsta"
        value={filters.type}
        anyLabel="Sve vrste"
        options={TASK_TYPES.map((type) => ({ value: type, label: TYPE_LABELS[type] }))}
        onChange={(type) => set({ type })}
      />
      <TaskFilterSelect
        label="Prioritet"
        value={filters.priority}
        anyLabel="Svi prioriteti"
        options={TASK_PRIORITIES.map((p) => ({ value: p, label: PRIORITY_OPTION_LABELS[p] }))}
        onChange={(priority) => set({ priority })}
      />
      <TaskFilterSelect
        label="Kolegij"
        value={filters.courseId === undefined ? undefined : String(filters.courseId)}
        anyLabel="Svi kolegiji"
        options={courses.map((course) => ({ value: String(course.id), label: course.name }))}
        onChange={(id) => set({ courseId: id === undefined ? undefined : Number(id) })}
      />

      <Button
        variant={filters.urgent ? 'default' : 'outline'}
        size="lg"
        aria-pressed={filters.urgent}
        onClick={() => set({ urgent: !filters.urgent })}
        title="Kasne, rok je danas ili sutra, ili su označeni kao hitni"
      >
        <Flame data-icon="inline-start" />
        Samo hitni
      </Button>

      {filters.search && (
        <span className="flex h-9 max-w-72 items-center gap-1 rounded-lg bg-accent pr-1 pl-2.5 text-sm text-accent-foreground">
          <Search className="size-3.5 shrink-0" aria-hidden />
          <span className="truncate" title={filters.search}>
            „{filters.search}“
          </span>
          <Button
            variant="ghost"
            size="icon-xs"
            onClick={() => set({ search: '' })}
            aria-label="Ukloni pretragu"
          >
            <X />
          </Button>
        </span>
      )}

      {hasActiveFilters(filters) && (
        <Button variant="ghost" size="lg" onClick={() => onChange(DEFAULT_FILTERS)}>
          Očisti filtre
        </Button>
      )}
    </div>
  )
}
