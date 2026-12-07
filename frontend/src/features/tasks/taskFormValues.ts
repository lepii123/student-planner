import { formatTime } from '@/features/schedule/scheduleLabels'
import type { TaskFormValues } from './taskSchema'
import type { CreateTaskRequest, SaveTaskRequest, Task } from './tasksApi'

/** Početne vrijednosti forme: postojeći zadatak ili novi (zadaća, srednji prioritet, bez roka). */
export function taskFormDefaults(task?: Task, defaultCourseId?: number): TaskFormValues {
  return {
    title: task?.title ?? '',
    description: task?.description ?? '',
    type: task?.type ?? 'assignment',
    priority: task?.priority ?? 'medium',
    courseId: String(task ? (task.courseId ?? '') : (defaultCourseId ?? '')),
    dueDate: task?.dueDate ?? '',
    dueTime: task?.dueTime ? formatTime(task.dueTime) : '',
    estimatedMinutes: task?.estimatedMinutes ?? NaN,
    subtasks: [],
  }
}

/** Forma → tijelo PUT-a: prazno postaje null; vrijeme bez datuma se ne šalje (forma to i javlja). */
export function toSaveTaskRequest(values: TaskFormValues): SaveTaskRequest {
  return {
    title: values.title,
    description: values.description === '' ? null : values.description,
    type: values.type,
    priority: values.priority,
    courseId: values.courseId === '' ? null : Number(values.courseId),
    dueDate: values.dueDate === '' ? null : values.dueDate,
    dueTime: values.dueDate === '' || values.dueTime === '' ? null : values.dueTime,
    estimatedMinutes: Number.isNaN(values.estimatedMinutes) ? null : values.estimatedMinutes,
  }
}

/** Forma → tijelo POST-a: uz polja i podzadaci (novi nisu gotovi). */
export function toCreateTaskRequest(values: TaskFormValues): CreateTaskRequest {
  return {
    ...toSaveTaskRequest(values),
    subtasks:
      values.subtasks.length === 0
        ? null
        : values.subtasks.map((subtask) => ({ title: subtask.title, isDone: false })),
  }
}
