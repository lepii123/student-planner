import { describe, expect, it } from 'vitest'
import { IMAGE_MAX_BYTES, imageFileError } from './imageFile'

describe('imageFileError', () => {
  it.each(['image/jpeg', 'image/png', 'image/webp'])('%s do 2 MB prolazi', (type) => {
    expect(imageFileError({ type, size: IMAGE_MAX_BYTES })).toBeUndefined()
  })

  it.each(['image/svg+xml', 'image/gif', 'application/pdf', ''])('%s se odbija', (type) => {
    expect(imageFileError({ type, size: 100 })).toContain('JPEG, PNG ili WebP')
  })

  it('veća od 2 MB', () => {
    expect(imageFileError({ type: 'image/png', size: IMAGE_MAX_BYTES + 1 })).toContain('2 MB')
  })

  it('prazna', () => {
    expect(imageFileError({ type: 'image/png', size: 0 })).toBe('Datoteka je prazna.')
  })
})
