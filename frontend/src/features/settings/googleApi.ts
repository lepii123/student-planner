import { apiDelete, apiGet } from '@/lib/apiClient'

/** Stanje Google veze (backend: GoogleConnectionState, D57). */
export type GoogleConnectionStatus = 'notConnected' | 'connected' | 'needsReconnect'

/** Odgovor GET /integrations/google (D57). */
export type GoogleConnection = {
  status: GoogleConnectionStatus
  /** Povezani Google račun; null bez veze. */
  googleEmail: string | null
  /** Zadnje uspješno povezivanje (UTC); null bez veze. */
  connectedAtUtc: string | null
  /** Server ima Google postavke; bez njih povezivanje nije moguće. */
  configured: boolean
}

/**
 * Početak povezivanja (D56). Nije fetch nego navigacija preglednika: backend preusmjerava na
 * Google, a Google se vraća na /app/settings?google=<ishod>.
 */
export const GOOGLE_CONNECT_URL = '/api/v1/integrations/google/connect'

export function getGoogleConnection(): Promise<GoogleConnection> {
  return apiGet<GoogleConnection>('/integrations/google')
}

/** Odspajanje: backend opoziva token kod Googlea i briše vezu; bez veze isto uspijeva (D57). */
export function disconnectGoogle(): Promise<void> {
  return apiDelete('/integrations/google')
}

/** Stanje nakon odspajanja, za cache bez novog dohvata. */
export function disconnected(connection: GoogleConnection): GoogleConnection {
  return { ...connection, status: 'notConnected', googleEmail: null, connectedAtUtc: null }
}
