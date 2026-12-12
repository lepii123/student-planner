import { describe, expect, it } from 'vitest'
import { announcementQueryToParams, parseAnnouncementQuery } from './announcementFilters'

const parse = (search: string) => parseAnnouncementQuery(new URLSearchParams(search))

describe('parseAnnouncementQuery', () => {
  it('bez parametara: sve kategorije, prva stranica', () => {
    expect(parse('')).toEqual({ category: undefined, page: 1 })
  })

  it('čita kategoriju i stranicu', () => {
    expect(parse('?category=savjeti-za-ucenje&page=3')).toEqual({
      category: 'savjeti-za-ucenje',
      page: 3,
    })
  })

  it.each(['0', '-1', 'abc', '1001'])('neispravna stranica %s → 1', (page) => {
    expect(parse(`?page=${page}`).page).toBe(1)
  })

  it('preduga ili prazna kategorija se ignorira (backend bi vratio 400)', () => {
    expect(parse(`?category=${'a'.repeat(61)}`).category).toBeUndefined()
    expect(parse('?category=%20%20').category).toBeUndefined()
  })
})

describe('announcementQueryToParams', () => {
  it('zadane vrijednosti se izostavljaju', () => {
    expect(announcementQueryToParams({ page: 1 }).toString()).toBe('')
  })

  it('kategorija i stranica', () => {
    expect(announcementQueryToParams({ category: 'obavijesti', page: 2 }).toString()).toBe(
      'category=obavijesti&page=2',
    )
  })

  it('povratno: adresa → upit → adresa', () => {
    const search = 'category=rokovi-i-upisi&page=4'
    expect(announcementQueryToParams(parse(`?${search}`)).toString()).toBe(search)
  })
})
