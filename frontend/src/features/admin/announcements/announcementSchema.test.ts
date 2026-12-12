import { describe, expect, it } from 'vitest'
import {
  announcementSchema,
  categorySchema,
  CONTENT_MAX_LENGTH,
  hasSlugCharacter,
} from './announcementSchema'

const valid = { title: 'Upisi', categoryId: '1', summary: 'Sažetak', content: 'Sadržaj' }

function firstError(values: Record<string, string>) {
  const result = announcementSchema.safeParse(values)
  return result.success ? undefined : result.error.issues[0]
}

describe('hasSlugCharacter', () => {
  it.each([
    ['Rokovi', true],
    ['2026.', true],
    ['đđ', true], // backend: đ → dj
    ['ĐŽ', true],
    ['ČĆŠ', true],
    ['ÉÉÉ', true], // NFD: é → e, kao na backendu
    ['øø', false], // nema rastav ni na backendu
    ['!!!', false],
    ['   ', false],
  ])('%s → %s', (text, expected) => {
    expect(hasSlugCharacter(text)).toBe(expected)
  })
})

describe('announcementSchema', () => {
  it('ispravna obavijest prolazi i razmaci na rubovima se brišu', () => {
    const result = announcementSchema.parse({ ...valid, title: '  Upisi  ' })
    expect(result.title).toBe('Upisi')
  })

  it.each([
    [{ title: 'ab' }, 'title'],
    [{ title: '  ab  ' }, 'title'], // nakon brisanja razmaka 2 znaka
    [{ title: '!!!' }, 'title'],
    [{ title: 'a'.repeat(201) }, 'title'],
    [{ categoryId: '' }, 'categoryId'],
    [{ summary: '   ' }, 'summary'],
    [{ summary: 'a'.repeat(301) }, 'summary'],
    [{ content: '' }, 'content'],
    [{ content: 'a'.repeat(CONTENT_MAX_LENGTH + 1) }, 'content'],
  ])('%o → greška uz %s', (change, field) => {
    expect(firstError({ ...valid, ...change })?.path).toEqual([field])
  })

  it('sadržaj od točno najviše znakova prolazi', () => {
    expect(
      announcementSchema.safeParse({ ...valid, content: 'a'.repeat(CONTENT_MAX_LENGTH) }).success,
    ).toBe(true)
  })
})

describe('categorySchema', () => {
  it.each([
    ['Savjeti', true],
    ['a', false],
    ['  a  ', false],
    ['!!', false],
    ['a'.repeat(51), false],
  ])('%s → %s', (name, expected) => {
    expect(categorySchema.safeParse({ name }).success).toBe(expected)
  })
})
