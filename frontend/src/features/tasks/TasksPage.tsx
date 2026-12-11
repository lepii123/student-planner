import { ListChecks, Plus, SearchX } from 'lucide-react'
import { useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { EmptyState } from '@/components/shared/EmptyState'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { Pagination } from '@/components/shared/Pagination'
import { Button } from '@/components/ui/button'
import { useCourses } from '@/features/courses/useCourses'
import { ApiError } from '@/lib/apiClient'
import { TaskCard } from './TaskCard'
import { TaskFilterBar } from './TaskFilterBar'
import {
  DEFAULT_FILTERS,
  hasActiveFilters,
  parseTaskFilters,
  taskFiltersToParams,
  toTaskQuery,
  type TaskFilters,
} from './taskFilters'
import { TaskFormDialog } from './TaskFormDialog'
import { TASK_PAGE_SIZE, type TaskListItem } from './tasksApi'
import { useTaskMutations } from './useTaskMutations'
import { useTasks } from './useTasks'

/**
 * Popis zadataka (PLAN 6.4): filtri u adresi, kartice, straničenje. Poredak (rok, pa prioritet)
 * i "kasni"/"hitno" određuje backend (7.2, D37).
 */
export function TasksPage() {
  const [params, setParams] = useSearchParams()
  const filters = parseTaskFilters(params)
  const tasksQuery = useTasks(toTaskQuery(filters))
  const coursesQuery = useCourses()
  const { changeStatus, remove } = useTaskMutations()
  const [form, setForm] = useState<{ open: boolean; taskId?: number }>({ open: false })
  // Pri zatvaranju se mijenja samo "open": sadržaj prozora ostaje isti dok traje animacija.
  const [toDelete, setToDelete] = useState<{ open: boolean; task: TaskListItem }>()
  const [actionError, setActionError] = useState<string>()
  // Nakon brisanja kartica (i njezin izbornik) nestane; fokus ide na naslov stranice.
  const headingRef = useRef<HTMLHeadingElement>(null)

  const setFilters = (next: TaskFilters) => setParams(taskFiltersToParams(next))

  // Stranica je prazna (obrisan zadnji zadatak na zadnjoj stranici, ili ?page=5 kad ih ima 2)
  // → izravno na zadnju postojeću. isPlaceholderData: dok stiže nova stranica, "data" je još stara
  // (keepPreviousData), pa bi se inače stranica smanjivala korak po korak do prve.
  const data = tasksQuery.isPlaceholderData ? undefined : tasksQuery.data
  useEffect(() => {
    if (data && data.items.length === 0 && filters.page > 1) {
      const last = Math.max(1, Math.ceil(data.totalCount / TASK_PAGE_SIZE))
      setParams(taskFiltersToParams({ ...filters, page: Math.min(filters.page - 1, last) }), {
        replace: true,
      })
    }
  }, [data, filters, setParams])

  if (tasksQuery.isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (tasksQuery.isError) {
    return (
      <ErrorState message="Zadatke nije moguće učitati." onRetry={() => tasksQuery.refetch()} />
    )
  }

  const { items, page, totalCount } = tasksQuery.data
  const openNew = () => setForm({ open: true })
  const filtered = hasActiveFilters(filters)
  const busyId = changeStatus.isPending ? changeStatus.variables.id : undefined
  // "Danas" za tekst "za 3 dana": trenutak zadnjeg dohvaćanja, pa se osvježi zajedno s
  // isOverdue s backenda (npr. refetch nakon ponoći). Dani se broje u zoni preglednika (D39).
  const today = new Date(tasksQuery.dataUpdatedAt)

  const deleteConfirmed = () => {
    if (!toDelete) return
    setActionError(undefined)
    remove.mutate(toDelete.task.id, {
      onSuccess: () => headingRef.current?.focus(),
      onError: (error) => {
        // 404: zadatak je već obrisan (npr. u drugoj kartici) — ishod je isti, popis se osvježi.
        if (!(error instanceof ApiError && error.status === 404)) {
          setActionError('Brisanje nije uspjelo. Osvježi stranicu i pokušaj ponovno.')
        }
      },
    })
  }

  return (
    <div className="flex flex-col gap-6">
      <div className="flex items-center justify-between">
        <h1 ref={headingRef} tabIndex={-1} className="text-2xl font-semibold outline-none">
          Zadaci
        </h1>
        <Button onClick={openNew}>
          <Plus data-icon="inline-start" />
          Novi zadatak
        </Button>
      </div>

      <TaskFilterBar filters={filters} courses={coursesQuery.data ?? []} onChange={setFilters} />

      {actionError && <FormAlert variant="error">{actionError}</FormAlert>}

      {items.length === 0 ? (
        filtered ? (
          <EmptyState
            icon={SearchX}
            title="Nema zadataka za ove filtre"
            description="Promijeni ili očisti filtre, ili dodaj novi zadatak."
            action={{ label: 'Očisti filtre', onClick: () => setFilters(DEFAULT_FILTERS) }}
          />
        ) : (
          <EmptyState
            icon={ListChecks}
            title="Nema otvorenih zadataka"
            description="Dodaj zadaću, ispit ili kolokvij s rokom, pa ćeš ga vidjeti ovdje i na dashboardu."
            action={{ label: 'Dodaj zadatak', onClick: openNew }}
          />
        )
      ) : (
        <>
          <p className="text-sm text-muted-foreground" aria-live="polite">
            Ukupno: {totalCount}
          </p>
          <ul className="grid grid-cols-[repeat(auto-fill,minmax(19rem,1fr))] gap-4">
            {items.map((task) => (
              <li key={task.id}>
                <TaskCard
                  task={task}
                  today={today}
                  busy={busyId === task.id}
                  actions={{
                    onEdit: () => setForm({ open: true, taskId: task.id }),
                    onDelete: () => setToDelete({ open: true, task }),
                  }}
                  onStatusChange={(status) => {
                    setActionError(undefined)
                    changeStatus.mutate(
                      { id: task.id, status },
                      {
                        onError: () =>
                          setActionError('Promjena statusa nije uspjela. Pokušaj ponovno.'),
                      },
                    )
                  }}
                />
              </li>
            ))}
          </ul>
          <Pagination
            page={page}
            pageSize={TASK_PAGE_SIZE}
            totalCount={totalCount}
            onPageChange={(next) => setFilters({ ...filters, page: next })}
          />
        </>
      )}

      <TaskFormDialog
        open={form.open}
        taskId={form.taskId}
        onOpenChange={(open) => setForm((previous) => ({ ...previous, open }))}
      />

      <ConfirmDialog
        open={toDelete?.open ?? false}
        onOpenChange={(open) => setToDelete((previous) => previous && { ...previous, open })}
        destructive
        title="Obrisati zadatak?"
        description={
          toDelete
            ? `Zadatak „${toDelete.task.title}“ bit će trajno obrisan, zajedno s podzadacima.`
            : ''
        }
        confirmLabel="Obriši"
        onConfirm={deleteConfirmed}
      />
    </div>
  )
}
