import { describe, expect, it } from 'vitest'
import { GOOGLE_CONNECT_URL } from '@/features/settings/googleApi'
import { googleSourceMessage } from './googleSource'

describe('googleSourceMessage', () => {
  it('ok nema poruku', () => {
    expect(googleSourceMessage('ok')).toBeNull()
  })

  it('needsReconnect je žuta poruka s izravnim povezivanjem', () => {
    expect(googleSourceMessage('needsReconnect')).toEqual({
      tone: 'warning',
      text: 'Veza s Google Calendarom je istekla ili je dozvola opozvana.',
      link: { label: 'Ponovno poveži', href: GOOGLE_CONNECT_URL, viaServer: true },
    })
  })

  it('unavailable je žuta poruka bez poveznice', () => {
    expect(googleSourceMessage('unavailable')).toMatchObject({ tone: 'warning', link: null })
  })

  it('notConnected je diskretan poziv koji vodi na Postavke', () => {
    expect(googleSourceMessage('notConnected')).toMatchObject({
      tone: 'hint',
      link: { href: '/app/settings', viaServer: false },
    })
  })
})
