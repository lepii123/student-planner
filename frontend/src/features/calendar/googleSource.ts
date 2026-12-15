import { GOOGLE_CONNECT_URL } from '@/features/settings/googleApi'
import { formatDateTime } from '@/lib/dates'
import type { GoogleSourceStatus } from './calendarApi'

/** Poruka iznad kalendara o Google izvoru (11.5, D60). */
export type GoogleSourceMessage = {
  /** warning: žuta poruka (FormAlert); hint: diskretan sivi redak. */
  tone: 'warning' | 'hint'
  text: string
  /**
   * viaServer: obična poveznica jer preglednik mora otići na Google (D56);
   * inače poveznica unutar aplikacije.
   */
  link: { label: string; href: string; viaServer: boolean } | null
}

/**
 * Poruka prema sources.google. "ok" daje diskretan redak s vremenom zadnjeg dohvata s Googlea, jer
 * događaji mogu biti iz cachea do 5 min (D65). "Ponovno poveži" vodi izravno na povezivanje (jedan
 * klik); na serveru bez Google postavki to završi na Postavkama s porukom "nije dostupan" (D60).
 */
export function googleSourceMessage(
  status: GoogleSourceStatus,
  fetchedAtUtc: string | null = null,
): GoogleSourceMessage | null {
  switch (status) {
    case 'ok':
      return fetchedAtUtc
        ? {
            tone: 'hint',
            text: `Google Calendar: podaci dohvaćeni ${formatDateTime(fetchedAtUtc)}.`,
            link: null,
          }
        : null
    case 'needsReconnect':
      return {
        tone: 'warning',
        text: 'Veza s Google Calendarom je istekla ili je dozvola opozvana.',
        link: { label: 'Ponovno poveži', href: GOOGLE_CONNECT_URL, viaServer: true },
      }
    case 'unavailable':
      return {
        tone: 'warning',
        text: 'Google Calendar trenutno nije dostupan. Ostali podaci su prikazani normalno.',
        link: null,
      }
    case 'notConnected':
      return {
        tone: 'hint',
        text: 'Google Calendar nije povezan.',
        link: { label: 'Poveži ga u Postavkama', href: '/app/settings', viaServer: false },
      }
  }
}
