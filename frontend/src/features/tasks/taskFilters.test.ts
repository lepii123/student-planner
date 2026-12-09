import { describe, expect, it } from 'vitest'
import {
  DEFAULT_FILTERS,
  hasActiveFilters,
  isOpenStatus,
  parseTaskFilters,
  taskFiltersToParams,
  toTaskQuery,
  type TaskFilters,
} from './taskFilters'

const parse = (query: string) => parseTaskFilters(new URLSearchParams(query))

describe('parseTaskFilters', () => {
  it('bez parametara su zadani filtri: otvoreni zadaci, prva stranica', () => {
    expect(parse('')).toEqual(DEFAULT_FILTERS)
  })

  it('čita sve filtre iz adrese', () => {
    expect(
      parse(
        'status=completed&type=exam&priority=high&course=7&urgent=true&search=%20baze%20&page=3',
      ),
    ).toEqual({
      view: 'completed',
      type: 'exam',
      priority: 'high',
      courseId: 7,
      urgent: true,
      search: 'baze',
      page: 3,
    })
  })

  it.each([
    'status=overdue',
    'type=party',
    'priority=1',
    'course=abc',
    'course=-2',
    'page=0',
    'page=1.5',
    'urgent=1',
    'page=1001', // granica backenda (D37)
    'course=2147483648', // veće od int-a
  ])('nepoznatu vrijednost (%s) ignorira', (query) => {
    expect(parse(query)).toEqual(DEFAULT_FILTERS)
  })
})

it('predugu pretragu skraćuje na 200 znakova (backend bi vratio 400)', () => {
  expect(parse(`search=${'a'.repeat(250)}`).search).toHaveLength(200)
})

describe('taskFiltersToParams', () => {
  it('zadane vrijednosti izostavlja', () => {
    expect(taskFiltersToParams(DEFAULT_FILTERS).toString()).toBe('')
  })

  it('u adresu pa natrag daje iste filtre', () => {
    const filters: TaskFilters = {
      view: 'all',
      type: 'colloquium',
      priority: 'urgent',
      courseId: 3,
      urgent: true,
      search: 'SQL upiti',
      page: 2,
    }
    expect(parseTaskFilters(taskFiltersToParams(filters))).toEqual(filters)
  })
})

describe('hasActiveFilters', () => {
  it('zadani filtri i druga stranica nisu "aktivni filtri"', () => {
    expect(hasActiveFilters({ ...DEFAULT_FILTERS, page: 4 })).toBe(false)
  })

  it('bilo koji filtar jest', () => {
    expect(hasActiveFilters({ ...DEFAULT_FILTERS, urgent: true })).toBe(true)
    expect(hasActiveFilters({ ...DEFAULT_FILTERS, view: 'all' })).toBe(true)
  })
})

describe('toTaskQuery', () => {
  it('"otvoreni" su todo i inProgress (7.2)', () => {
    expect(toTaskQuery(DEFAULT_FILTERS)).toEqual({
      status: ['todo', 'inProgress'],
      type: [],
      priority: [],
      courseId: undefined,
      urgent: undefined,
      search: undefined,
      page: 1,
    })
  })

  it('"svi" ne filtrira po statusu', () => {
    expect(toTaskQuery({ ...DEFAULT_FILTERS, view: 'all' }).status).toEqual([])
  })
})

describe('isOpenStatus', () => {
  it.each([
    ['todo', true],
    ['inProgress', true],
    ['completed', false],
    ['cancelled', false],
  ] as const)('%s → %s', (status, expected) => {
    expect(isOpenStatus(status)).toBe(expected)
  })
})
