import { useQueryClient } from '@tanstack/react-query'
import { useEffect } from 'react'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { useCourses } from '@/features/courses/useCourses'
import { ApiError } from '@/lib/apiClient'
import { TaskForm } from './TaskForm'
import { tasksQueryKey, useTask } from './useTasks'

type TaskFormLoaderProps = {
  /** id zadatka za izmjenu; bez njega forma stvara novi. */
  taskId?: number
  defaultCourseId?: number
  onDone: () => void
  onCancel: () => void
}

/**
 * Učita što forma treba: kolegije i, za izmjenu, cijeli zadatak (popis nema opis). Poruka greške
 * kaže što nije uspjelo; obrisan zadatak (404) se ne može "pokušati ponovno".
 */
export function TaskFormLoader({ taskId, defaultCourseId, onDone, onCancel }: TaskFormLoaderProps) {
  const queryClient = useQueryClient()
  const courses = useCourses()
  const task = useTask(taskId ?? 0, taskId !== undefined)
  const taskGone = task.error instanceof ApiError && task.error.status === 404

  // Zadatak je obrisan drugdje: popis koji ga još prikazuje je zastario.
  useEffect(() => {
    if (taskGone) {
      void queryClient.invalidateQueries({ queryKey: tasksQueryKey })
    }
  }, [taskGone, queryClient])

  if (taskGone) {
    return <FormAlert variant="error">Zadatak više ne postoji. Možda je obrisan.</FormAlert>
  }
  if (task.isError) {
    return <ErrorState message="Zadatak nije moguće učitati." onRetry={() => task.refetch()} />
  }
  if (courses.isError) {
    return <ErrorState message="Kolegije nije moguće učitati." onRetry={() => courses.refetch()} />
  }
  if (courses.isPending || (taskId !== undefined && task.isPending)) {
    return <PageLoader fullScreen={false} />
  }

  return (
    <TaskForm
      task={task.data}
      defaultCourseId={defaultCourseId}
      courses={courses.data}
      onDone={onDone}
      onCancel={onCancel}
    />
  )
}
