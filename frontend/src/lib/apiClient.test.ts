import { afterEach, describe, expect, it, vi } from 'vitest'
import { apiPost, apiPostForm } from './apiClient'

function stubFetch() {
  const fetchMock = vi.fn(async () => Response.json({ ok: true }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function sentInit(fetchMock: ReturnType<typeof stubFetch>): RequestInit {
  return (fetchMock.mock.calls[0] as unknown as [string, RequestInit])[1]
}

afterEach(() => {
  vi.unstubAllGlobals()
})

describe('apiClient', () => {
  it('JSON tijelo: Content-Type application/json i X-Requested-With', async () => {
    const fetchMock = stubFetch()

    await apiPost('/x', { a: 1 })

    const init = sentInit(fetchMock)
    expect(init.headers).toMatchObject({
      'Content-Type': 'application/json',
      'X-Requested-With': 'XMLHttpRequest',
    })
    expect(init.body).toBe('{"a":1}')
  })

  it('FormData: šalje se kakva jest, bez Content-Typea (granicu postavlja preglednik)', async () => {
    const fetchMock = stubFetch()
    const form = new FormData()
    form.append('Image', new Blob(['x'], { type: 'image/png' }), 'slika.png')

    await apiPostForm('/x', form)

    const init = sentInit(fetchMock)
    expect(init.body).toBe(form)
    expect(init.headers).not.toHaveProperty('Content-Type')
    expect(init.headers).toHaveProperty('X-Requested-With', 'XMLHttpRequest')
  })
})
