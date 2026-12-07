import { describe, expect, it } from 'vitest'
import { taskQueryString } from './tasksApi'

describe('taskQueryString', () => {
  it('više vrijednosti istog filtra ponavlja parametar; prazno izostavlja', () => {
    expect(
      taskQueryString({
        status: ['todo', 'inProgress'],
        type: [],
        priority: [],
        search: 'baze',
        page: 2,
      }),
    ).toBe('?status=todo&status=inProgress&search=baze&page=2&pageSize=20')
  })
})
