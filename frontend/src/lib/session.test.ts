import { QueryClient } from '@tanstack/react-query'
import { describe, expect, it } from 'vitest'
import { queryKeys } from './queryKeys'
import { endSession, refreshPrivateData, startSession } from './session'

const TASKS_KEY = ['tasks', 'list']

function clientWithPrivateData() {
  const queryClient = new QueryClient()
  queryClient.setQueryData(queryKeys.currentUser, { email: 'prvi@primjer.hr' })
  queryClient.setQueryData(TASKS_KEY, ['zadatak prvog korisnika'])
  return queryClient
}

describe('startSession', () => {
  it('briše podatke prethodnog korisnika i upisuje novog', () => {
    const queryClient = clientWithPrivateData()

    startSession(queryClient, { email: 'drugi@primjer.hr' })

    expect(queryClient.getQueryData(TASKS_KEY)).toBeUndefined()
    expect(queryClient.getQueryData(queryKeys.currentUser)).toEqual({ email: 'drugi@primjer.hr' })
  })
})

describe('endSession', () => {
  it('korisnik postaje null, a privatni podaci se brišu', () => {
    const queryClient = clientWithPrivateData()

    endSession(queryClient)

    expect(queryClient.getQueryData(queryKeys.currentUser)).toBeNull()
    expect(queryClient.getQueryData(TASKS_KEY)).toBeUndefined()
  })

  it('zapis o korisniku ostaje isti objekt u cacheu (komponente koje ga prate dobiju obavijest)', () => {
    const queryClient = clientWithPrivateData()
    const before = queryClient.getQueryCache().find({ queryKey: queryKeys.currentUser })

    endSession(queryClient)

    expect(queryClient.getQueryCache().find({ queryKey: queryKeys.currentUser })).toBe(before)
  })
})

describe('refreshPrivateData', () => {
  it('označava privatne podatke zastarjelima, a sesiju ne dira', async () => {
    const queryClient = clientWithPrivateData()

    await refreshPrivateData(queryClient)

    const cache = queryClient.getQueryCache()
    expect(cache.find({ queryKey: TASKS_KEY })?.state.isInvalidated).toBe(true)
    expect(cache.find({ queryKey: queryKeys.currentUser })?.state.isInvalidated).toBe(false)
    expect(queryClient.getQueryData(TASKS_KEY)).toEqual(['zadatak prvog korisnika'])
  })
})
