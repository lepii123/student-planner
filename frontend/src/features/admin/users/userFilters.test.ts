import { describe, expect, it } from 'vitest'
import { adminUserQueryString } from './adminUsersApi'
import { parseUserQuery, userQueryToParams } from './userFilters'

const parse = (search: string) => parseUserQuery(new URLSearchParams(search))

describe('parseUserQuery', () => {
  it('bez parametara: bez pretrage, prva stranica', () => {
    expect(parse('')).toEqual({ search: '', page: 1 })
  })

  it('čita pretragu (bez razmaka na rubovima) i stranicu', () => {
    expect(parse('?search=%20Ana%20&page=3')).toEqual({ search: 'Ana', page: 3 })
  })

  it('pretraga se skraćuje na 100 znakova', () => {
    expect(parse(`?search=${'a'.repeat(150)}`).search).toHaveLength(100)
  })

  it('neispravna stranica → 1', () => {
    expect(parse('?page=abc').page).toBe(1)
    expect(parse('?page=1001').page).toBe(1)
  })
})

describe('userQueryToParams', () => {
  it('povratno: adresa → upit → adresa', () => {
    expect(userQueryToParams(parse('?search=ana&page=2')).toString()).toBe('search=ana&page=2')
    expect(userQueryToParams({ search: '', page: 1 }).toString()).toBe('')
  })
})

describe('adminUserQueryString', () => {
  it('uvijek šalje stranicu i veličinu', () => {
    expect(adminUserQueryString({ search: '', page: 1 })).toBe('?page=1&pageSize=20')
    expect(adminUserQueryString({ search: 'a b', page: 2 })).toBe('?search=a+b&page=2&pageSize=20')
  })
})
