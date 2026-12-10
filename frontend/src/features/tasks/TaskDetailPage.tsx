import { Pencil, SearchX, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { BackLink } from '@/components/shared/BackLink'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { MessagePage } from '@/components/shared/MessagePage'
import { PageLoader } from '@/components/shared/PageLoader'
import { Button } from '@/components/ui/button'
import { ApiError } from '@/lib/apiClient'
import { useBackTarget } from '@/lib/backTarget'
import { parsePositiveInt } from '@/lib/positiveInt'
import { cn } from '@/lib/utils'
import { TaskFormDialog } from './TaskFormDialog'
import { TaskInfoCard } from './TaskInfoCard'
import { TaskStatusSelect } from './TaskStatusSelect'
import { TaskSubtasks } from './TaskSubtasks'
import { TaskTags } from './TaskTags'
import { useTaskMutations } from './useTaskMutations'
import { useTask } from './useTasks'
import { isOpenStatus } from './taskFilters'

/** Detalj zadatka (PLAN 6.4): podaci, status, podzadaci, uređivanje i brisanje. */
export function TaskDetailPage() {
  const taskId = parsePositiveInt(useParams().id)
  const navigate = useNavigate()
  // Natrag odakle se došlo (kalendar, kolegij…), inače na popis.
  const back = useBackTarget({ to: '/app/tasks', label: 'Zadaci' })
  const taskQuery = useTask(taskId ?? 0, taskId !== undefined)
  const { changeStatus, remove } = useTaskMutations()
  const [editing, setEditing] = useState(false)
  const [confirmOpen, setConfirmOpen] = useState(false)
  const [actionError, setActionError] = useState<string>()

  // Neispravan id, nepostojeći ILI tuđi zadatak (backend vraća 404 za oba, D8) — ista poruka.
  if (
    taskId === undefined ||
    (taskQuery.error instanceof ApiError && taskQuery.error.status === 404)
  ) {
    return (
      <MessagePage
        icon={SearchX}
        title="Zadatak ne postoji"
        message="Možda je obrisan. Vrati se na popis zadataka."
        action={{ to: '/app/tasks', label: 'Zadaci' }}
      />
    )
  }
  if (taskQuery.isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (taskQuery.isError) {
    return <ErrorState message="Zadatak nije moguće učitati." onRetry={() => taskQuery.refetch()} />
  }

  const task = taskQuery.data
  const isOpen = isOpenStatus(task.status)
  const busy = changeStatus.isPending || remove.isPending
  // "Danas" za "za 3 dana": trenutak dohvaćanja, kao na popisu (D39).
  const today = new Date(taskQuery.dataUpdatedAt)

  const deleteConfirmed = () => {
    setActionError(undefined)
    remove.mutate(task.id, {
      onSuccess: () => navigate(back.to, { replace: true }),
      onError: () => setActionError('Brisanje nije uspjelo. Pokušaj ponovno.'),
    })
  }

  return (
    <div className="flex flex-col gap-6">
      <BackLink {...back} />

      <div className="flex items-start justify-between gap-6">
        <div className="flex min-w-0 flex-col gap-3">
          <h1
            className={cn(
              'text-2xl font-semibold break-words',
              !isOpen && 'text-muted-foreground line-through',
            )}
          >
            {task.title}
          </h1>
          <TaskTags {...task} />
        </div>
        <div className="flex shrink-0 items-center gap-2">
          <TaskStatusSelect
            status={task.status}
            taskTitle={task.title}
            disabled={busy}
            onChange={(status) => {
              setActionError(undefined)
              changeStatus.mutate(
                { id: task.id, status },
                {
                  onError: () => setActionError('Promjena statusa nije uspjela. Pokušaj ponovno.'),
                },
              )
            }}
          />
          <Button variant="outline" onClick={() => setEditing(true)} disabled={busy}>
            <Pencil data-icon="inline-start" />
            Uredi
          </Button>
          <Button
            variant="ghost"
            onClick={() => setConfirmOpen(true)}
            disabled={busy}
            className="text-destructive hover:text-destructive"
          >
            <Trash2 data-icon="inline-start" />
            Obriši
          </Button>
        </div>
      </div>

      {actionError && <FormAlert variant="error">{actionError}</FormAlert>}

      <div className="grid grid-cols-2 items-start gap-6">
        <TaskInfoCard task={task} today={today} />
        <TaskSubtasks task={task} />
      </div>

      <TaskFormDialog open={editing} onOpenChange={setEditing} taskId={task.id} />

      <ConfirmDialog
        open={confirmOpen}
        onOpenChange={setConfirmOpen}
        destructive
        title="Obrisati zadatak?"
        description={`Zadatak „${task.title}“ bit će trajno obrisan, zajedno s podzadacima.`}
        confirmLabel="Obriši"
        onConfirm={deleteConfirmed}
      />
    </div>
  )
}
