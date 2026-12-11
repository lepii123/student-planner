import { ArrowRight, PartyPopper } from 'lucide-react'
import { useState } from 'react'
import { Link } from 'react-router'
import { FormAlert } from '@/components/shared/FormAlert'
import { TaskCard } from '@/features/tasks/TaskCard'
import { useTaskMutations } from '@/features/tasks/useTaskMutations'
import type { TaskListItem } from '@/features/tasks/tasksApi'
import { DashboardSection } from './DashboardSection'
import { BACK_TO_DASHBOARD } from './dashboardLinks'

type UrgentTasksSectionProps = {
  tasks: TaskListItem[]
  totalCount: number
  /** „Danas“ za „za 3 dana“: trenutak dohvaćanja, kao na popisu (D39). */
  today: Date
}

/**
 * Hitni zadaci (7.2): do 6 kartica istim redom kao popis s filtrom „hitno“ i poveznica na taj
 * popis. Na kartici se mijenja samo status; završen zadatak nestane jer više nije hitan (D46).
 */
export function UrgentTasksSection({ tasks, totalCount, today }: UrgentTasksSectionProps) {
  const { changeStatus } = useTaskMutations()
  const [error, setError] = useState<string>()
  const busyId = changeStatus.isPending ? changeStatus.variables.id : null

  return (
    <DashboardSection
      title={`Hitni zadaci (${totalCount})`}
      action={
        totalCount > 0 && (
          <Link
            to="/app/tasks?urgent=true"
            className="flex items-center gap-1 text-sm font-medium text-primary hover:underline"
          >
            Prikaži sve ({totalCount})
            <ArrowRight className="size-4" aria-hidden />
          </Link>
        )
      }
    >
      {error && <FormAlert variant="error">{error}</FormAlert>}
      {tasks.length === 0 ? (
        <p className="flex items-center gap-2 rounded-xl bg-card px-6 py-5 text-muted-foreground shadow-sm">
          <PartyPopper className="size-5 text-primary" aria-hidden />
          Nema hitnih zadataka. Ništa ne kasni i nema rokova danas ni sutra.
        </p>
      ) : (
        <ul className="grid grid-cols-[repeat(auto-fill,minmax(17rem,1fr))] gap-4">
          {tasks.map((task) => (
            <li key={task.id}>
              <TaskCard
                task={task}
                today={today}
                linkState={BACK_TO_DASHBOARD}
                busy={busyId === task.id}
                onStatusChange={(status) => {
                  setError(undefined)
                  changeStatus.mutate(
                    { id: task.id, status },
                    { onError: () => setError('Promjena statusa nije uspjela. Pokušaj ponovno.') },
                  )
                }}
              />
            </li>
          ))}
        </ul>
      )}
    </DashboardSection>
  )
}
