import { describe, expect, it } from 'vitest'
import { disconnected, GOOGLE_CONNECT_URL, type GoogleConnection } from './googleApi'

describe('googleApi', () => {
  it('povezivanje ide na backend kroz Vite proxy (navigacija, ne fetch)', () => {
    expect(GOOGLE_CONNECT_URL).toBe('/api/v1/integrations/google/connect')
  })

  it('nakon odspajanja nema računa ni vremena, a configured ostaje', () => {
    const connected: GoogleConnection = {
      status: 'connected',
      googleEmail: 'ana@gmail.com',
      connectedAtUtc: '2026-12-14T10:00:00Z',
      configured: true,
    }

    expect(disconnected(connected)).toEqual({
      status: 'notConnected',
      googleEmail: null,
      connectedAtUtc: null,
      configured: true,
    })
  })
})
