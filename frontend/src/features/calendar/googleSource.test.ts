import { describe, expect, it } from 'vitest'
import { GOOGLE_CONNECT_URL } from '@/features/settings/googleApi'
import { googleSourceMessage } from './googleSource'

describe('googleSourceMessage', () => {
  it('ok bez vremena dohvata nema poruku', () => {
    expect(googleSourceMessage('ok')).toBeNull()
  })

  it('ok s vremenom dohvata je sivi redak s datumom i vremenom (D65)', () => {
    const message = googleSourceMessage('ok', '2026-12-15T13:32:00Z')
    expect(message?.tone).toBe('hint')
    expect(message?.link).toBeNull()
    // Lokalno vrijeme ovisi o zoni računala na kojem se test vrti, pa se provjerava samo oblik.
    expect(message?.text).toMatch(/^Google Calendar: podaci dohvaćeni \d{2}\/12\/2026 \d{2}:32\.$/)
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
