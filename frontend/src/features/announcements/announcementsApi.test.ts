import { describe, expect, it } from 'vitest'
import { announcementQueryString } from './announcementsApi'

describe('announcementQueryString', () => {
  it('uvijek šalje stranicu i veličinu stranice', () => {
    expect(announcementQueryString({ page: 1 })).toBe('?page=1&pageSize=10')
    expect(announcementQueryString({ category: 'obavijesti', page: 2 })).toBe(
      '?category=obavijesti&page=2&pageSize=10',
    )
  })

  it('šalje pretragu kad postoji', () => {
    expect(announcementQueryString({ search: 'ispit iz baza', page: 1 })).toBe(
      '?search=ispit+iz+baza&page=1&pageSize=10',
    )
  })
})
