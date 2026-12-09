import { describe, expect, it } from 'vitest'
import { ApiError } from '@/lib/apiClient'
import { subtaskErrorMessage } from './subtaskErrors'

describe('subtaskErrorMessage', () => {
  it.each([
    [409, 'Zadatak može imati najviše 50 podzadataka.'],
    [404, 'Podzadatak više ne postoji. Popis je osvježen.'],
    [400, 'Naziv nije ispravan (1 do 200 znakova).'],
    [500, 'Promjena nije uspjela. Pokušaj ponovno.'],
  ])('status %d → hrvatska poruka', (status, expected) => {
    expect(subtaskErrorMessage(new ApiError(status))).toBe(expected)
  })

  it('greška mreže (nije ApiError) → općenita poruka', () => {
    expect(subtaskErrorMessage(new TypeError('Failed to fetch'))).toBe(
      'Promjena nije uspjela. Pokušaj ponovno.',
    )
  })
})
