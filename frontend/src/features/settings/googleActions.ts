import type { GoogleConnection } from './googleApi'

/** Koji gumbi stoje na kartici Google Calendar (D59). */
export type GoogleActions = {
  /** "Poveži", "Ponovno poveži" ili ništa. */
  connect: 'connect' | 'reconnect' | null
  disconnect: boolean
}

/**
 * Gumbi prema stanju veze. Bez Google postavki na serveru (`configured: false`) povezivanje bi
 * sigurno završilo s `?google=unavailable`, pa se ne nudi; postojeća veza se i tada može odspojiti.
 */
export function googleActions({ status, configured }: GoogleConnection): GoogleActions {
  switch (status) {
    case 'notConnected':
      return { connect: configured ? 'connect' : null, disconnect: false }
    case 'connected':
      return { connect: null, disconnect: true }
    case 'needsReconnect':
      return { connect: configured ? 'reconnect' : null, disconnect: true }
  }
}
