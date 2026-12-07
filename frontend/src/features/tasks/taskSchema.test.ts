import { describe, expect, it } from 'vitest'
import { taskFormDefaults, toCreateTaskRequest, toSaveTaskRequest } from './taskFormValues'
import { taskSchema, type TaskFormValues } from './taskSchema'
import type { Task } from './tasksApi'

const valid: TaskFormValues = { ...taskFormDefaults(), title: 'Seminar' }

function errorPaths(values: TaskFormValues): string[] {
  const result = taskSchema.safeParse(values)
  return result.success ? [] : result.error.issues.map((issue) => issue.path.join('.'))
}

describe('taskSchema', () => {
  it('zadane vrijednosti s nazivom su valjane (bez roka, kolegija i procjene)', () => {
    expect(errorPaths(valid)).toEqual([])
  })

  it.each<[Partial<TaskFormValues>, string]>([
    [{ title: '   ' }, 'title'],
    [{ title: 'x'.repeat(201) }, 'title'],
    [{ description: 'x'.repeat(2001) }, 'description'],
    [{ estimatedMinutes: 0 }, 'estimatedMinutes'],
    [{ estimatedMinutes: 10001 }, 'estimatedMinutes'],
    [{ estimatedMinutes: 1.5 }, 'estimatedMinutes'],
    [{ dueTime: '10:00' }, 'dueTime'], // vrijeme bez datuma (isto pravilo kao backend)
    [{ subtasks: [{ title: '' }] }, 'subtasks.0.title'],
    [{ subtasks: Array.from({ length: 51 }, () => ({ title: 'Korak' })) }, 'subtasks'],
  ])('%o → greška uz %s', (patch, path) => {
    expect(errorPaths({ ...valid, ...patch })).toEqual([path])
  })
})

describe('toSaveTaskRequest / toCreateTaskRequest', () => {
  it('prazna polja postaju null', () => {
    expect(toCreateTaskRequest(valid)).toEqual({
      title: 'Seminar',
      description: null,
      type: 'assignment',
      priority: 'medium',
      courseId: null,
      dueDate: null,
      dueTime: null,
      estimatedMinutes: null,
      subtasks: null,
    })
  })

  it('popunjena polja i podzadaci (novi nisu gotovi)', () => {
    const request = toCreateTaskRequest({
      ...valid,
      courseId: '4',
      dueDate: '2031-01-20',
      dueTime: '09:15',
      estimatedMinutes: 90,
      subtasks: [{ title: 'Uvod' }],
    })
    expect(request).toMatchObject({
      courseId: 4,
      dueDate: '2031-01-20',
      dueTime: '09:15',
      estimatedMinutes: 90,
      subtasks: [{ title: 'Uvod', isDone: false }],
    })
  })

  it('PUT nema podzadatke', () => {
    expect(toSaveTaskRequest(valid)).not.toHaveProperty('subtasks')
  })
})

describe('taskFormDefaults', () => {
  it('postojeći zadatak: vrijeme bez sekundi, bez kolegija = prazno', () => {
    const task = {
      title: 'Ispit',
      description: null,
      type: 'exam',
      priority: 'high',
      courseId: null,
      dueDate: '2031-01-20',
      dueTime: '10:00:00',
      estimatedMinutes: null,
    } as Task
    expect(taskFormDefaults(task)).toMatchObject({
      courseId: '',
      dueTime: '10:00',
      description: '',
      estimatedMinutes: NaN,
    })
  })

  it('novi zadatak može imati unaprijed odabran kolegij', () => {
    expect(taskFormDefaults(undefined, 9).courseId).toBe('9')
  })
})
