import { afterEach, describe, expect, it } from 'vitest'
import { ApiError } from './apiClient'
import { queryClient } from './queryClient'
import { queryKeys } from './queryKeys'

const TASKS_KEY = ['tasks', 'list']

describe('queryClient — kraj sesije', () => {
  afterEach(() => queryClient.clear())

  it('401 na bilo kojem upitu: korisnik postaje null, privatni podaci se brišu', async () => {
    queryClient.setQueryData(queryKeys.currentUser, { email: 'ana@primjer.hr' })
    queryClient.setQueryData(TASKS_KEY, ['zadatak'])

    await queryClient
      .fetchQuery({
        queryKey: ['courses'],
        queryFn: () => Promise.reject(new ApiError(401)),
      })
      .catch(() => {})

    expect(queryClient.getQueryData(queryKeys.currentUser)).toBeNull()
    expect(queryClient.getQueryData(TASKS_KEY)).toBeUndefined()
  })

  it('/auth/me vrati null (401): privatni podaci se brišu', async () => {
    queryClient.setQueryData(TASKS_KEY, ['zadatak'])

    await queryClient.fetchQuery({ queryKey: queryKeys.currentUser, queryFn: async () => null })

    expect(queryClient.getQueryData(TASKS_KEY)).toBeUndefined()
  })

  it('druge greške (npr. 500) ne završavaju sesiju', async () => {
    queryClient.setQueryData(queryKeys.currentUser, { email: 'ana@primjer.hr' })

    await queryClient
      .fetchQuery({
        queryKey: ['courses'],
        queryFn: () => Promise.reject(new ApiError(500)),
        retry: false,
      })
      .catch(() => {})

    expect(queryClient.getQueryData(queryKeys.currentUser)).toEqual({ email: 'ana@primjer.hr' })
  })
})
