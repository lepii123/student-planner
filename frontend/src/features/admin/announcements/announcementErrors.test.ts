import { describe, expect, it } from 'vitest'
import { ApiError } from '@/lib/apiClient'
import {
  deleteAnnouncementError,
  deleteCategoryError,
  saveAnnouncementError,
  saveCategoryError,
  statusChangeError,
} from './announcementErrors'

const api = (status: number, errors?: Record<string, string[]>) =>
  new ApiError(status, { status, errors })

describe('saveAnnouncementError', () => {
  it('nepostojeća kategorija → uz polje kategorije', () => {
    expect(saveAnnouncementError(api(400, { CategoryId: ['x'] })).field).toBe('categoryId')
  })

  it('neispravan naslov → uz polje naslova', () => {
    expect(saveAnnouncementError(api(400, { Title: ['x'] })).field).toBe('title')
  })

  it.each([404, 409, 500])('%s → poruka za cijelu formu', (status) => {
    const result = saveAnnouncementError(api(status))
    expect(result.field).toBeUndefined()
    expect(result.message).not.toBe('')
  })

  it('greška mreže → općenita poruka', () => {
    expect(saveAnnouncementError(new TypeError('Failed to fetch')).message).toBe(
      'Spremanje nije uspjelo. Pokušaj ponovno.',
    )
  })
})

describe('statusChangeError', () => {
  it('409 → status se promijenio', () => {
    expect(statusChangeError(api(409), 'publish')).toContain('u međuvremenu promijenio')
  })

  it('ostalo ovisi o radnji', () => {
    expect(statusChangeError(api(500), 'publish')).toContain('Objava')
    expect(statusChangeError(api(500), 'withdraw')).toContain('Povlačenje')
  })
})

describe('brisanje', () => {
  it('404 znači da je već obrisano — bez poruke', () => {
    expect(deleteAnnouncementError(api(404))).toBeUndefined()
    expect(deleteCategoryError(api(404))).toBeUndefined()
  })

  it('kategorija s obavijestima (409)', () => {
    expect(deleteCategoryError(api(409))).toContain('ima obavijesti')
  })

  it('ostale greške', () => {
    expect(deleteAnnouncementError(api(500))).toBe('Brisanje nije uspjelo. Pokušaj ponovno.')
  })
})

describe('saveCategoryError', () => {
  it('400 uz Name → naziv već postoji', () => {
    expect(saveCategoryError(api(400, { Name: ['x'] }))).toEqual({
      field: 'name',
      message: 'Kategorija s tim nazivom već postoji.',
    })
  })

  it('404 → kategorija ne postoji', () => {
    expect(saveCategoryError(api(404)).field).toBeUndefined()
  })
})
