import { describe, expect, it } from 'vitest'
import { googleOutcomeNotice } from './googleOutcome'

describe('googleOutcomeNotice', () => {
  it('povezano je uspjeh', () => {
    expect(googleOutcomeNotice('connected')).toEqual({
      variant: 'success',
      text: 'Google Calendar je povezan.',
    })
  })

  it('odbijeno, greška i nedostupno su greške s vlastitom porukom', () => {
    expect(googleOutcomeNotice('denied')?.text).toBe(
      'Povezivanje je otkazano ili nije dana dozvola za kalendar.',
    )
    expect(googleOutcomeNotice('error')?.text).toBe('Povezivanje nije uspjelo. Pokušaj ponovno.')
    expect(googleOutcomeNotice('unavailable')?.text).toBe(
      'Google Calendar trenutno nije dostupan. Pokušaj kasnije.',
    )
    for (const value of ['denied', 'error', 'unavailable']) {
      expect(googleOutcomeNotice(value)?.variant).toBe('error')
    }
  })

  it('bez parametra ili s nepoznatom vrijednošću nema poruke', () => {
    expect(googleOutcomeNotice(null)).toBeUndefined()
    expect(googleOutcomeNotice('')).toBeUndefined()
    expect(googleOutcomeNotice('CONNECTED')).toBeUndefined()
    expect(googleOutcomeNotice('toString')).toBeUndefined() // ne čita svojstva objekta
  })
})
