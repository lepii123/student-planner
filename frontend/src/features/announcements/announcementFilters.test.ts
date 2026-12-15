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

  it('čita pretragu bez razmaka na rubovima i skraćuje je na 100 znakova', () => {
    expect(parse('?search=%20ispit%20').search).toBe('ispit')
    expect(parse(`?search=${'a'.repeat(150)}`).search).toHaveLength(100)
    expect(parse('?search=%20%20').search).toBeUndefined()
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

  it('pretraga uz kategoriju', () => {
    expect(
      announcementQueryToParams({ category: 'obavijesti', search: 'ispit', page: 1 }).toString(),
    ).toBe('category=obavijesti&search=ispit')
  })

  it('povratno: adresa → upit → adresa', () => {
    const search = 'category=rokovi-i-upisi&search=upis&page=4'
    expect(announcementQueryToParams(parse(`?${search}`)).toString()).toBe(search)
  })
})
