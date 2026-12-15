import { describe, expect, it } from 'vitest'
import { adminAnnouncementQueryString } from './adminAnnouncementsApi'
import { adminAnnouncementQueryToParams, parseAdminAnnouncementQuery } from './announcementStatus'

const parse = (search: string) => parseAdminAnnouncementQuery(new URLSearchParams(search))

describe('parseAdminAnnouncementQuery', () => {
  it('bez parametara: svi statusi, prva stranica', () => {
    expect(parse('')).toEqual({ status: undefined, page: 1 })
  })

  it('čita status i stranicu', () => {
    expect(parse('?status=withdrawn&page=2')).toEqual({ status: 'withdrawn', page: 2 })
  })

  it.each(['archived', 'Draft', ''])('nepoznat status "%s" se ignorira', (status) => {
    expect(parse(`?status=${status}`).status).toBeUndefined()
  })

  it('čita pretragu bez razmaka na rubovima', () => {
    expect(parse('?search=%20upis%20').search).toBe('upis')
    expect(parse('?search=').search).toBeUndefined()
  })

  it('neispravna stranica → 1', () => {
    expect(parse('?page=0').page).toBe(1)
    expect(parse('?page=1001').page).toBe(1)
  })
})

describe('adminAnnouncementQueryToParams', () => {
  it('povratno: adresa → upit → adresa', () => {
    expect(
      adminAnnouncementQueryToParams(parse('?status=draft&search=upis&page=3')).toString(),
    ).toBe('status=draft&search=upis&page=3')
    expect(adminAnnouncementQueryToParams({ page: 1 }).toString()).toBe('')
  })
})

describe('adminAnnouncementQueryString', () => {
  it('uvijek šalje stranicu i veličinu stranice', () => {
    expect(adminAnnouncementQueryString({ page: 1 })).toBe('?page=1&pageSize=20')
    expect(adminAnnouncementQueryString({ status: 'published', page: 2 })).toBe(
      '?status=published&page=2&pageSize=20',
    )
    expect(adminAnnouncementQueryString({ search: 'rok', page: 1 })).toBe(
      '?search=rok&page=1&pageSize=20',
    )
  })
})
