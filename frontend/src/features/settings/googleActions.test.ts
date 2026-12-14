import { describe, expect, it } from 'vitest'
import type { GoogleConnection, GoogleConnectionStatus } from './googleApi'
import { googleActions } from './googleActions'

function connection(status: GoogleConnectionStatus, configured: boolean): GoogleConnection {
  const linked = status !== 'notConnected'
  return {
    status,
    configured,
    googleEmail: linked ? 'ana@gmail.com' : null,
    connectedAtUtc: linked ? '2026-12-14T10:00:00Z' : null,
  }
}

describe('googleActions', () => {
  it('bez veze nudi povezivanje', () => {
    expect(googleActions(connection('notConnected', true))).toEqual({
      connect: 'connect',
      disconnect: false,
    })
  })

  it('povezana veza nudi samo odspajanje', () => {
    expect(googleActions(connection('connected', true))).toEqual({
      connect: null,
      disconnect: true,
    })
  })

  it('veza koja treba ponovno povezivanje nudi oba gumba', () => {
    expect(googleActions(connection('needsReconnect', true))).toEqual({
      connect: 'reconnect',
      disconnect: true,
    })
  })

  it('bez postavki na serveru nema povezivanja, a postojeća veza se može odspojiti', () => {
    expect(googleActions(connection('notConnected', false))).toEqual({
      connect: null,
      disconnect: false,
    })
    expect(googleActions(connection('needsReconnect', false))).toEqual({
      connect: null,
      disconnect: true,
    })
    expect(googleActions(connection('connected', false))).toEqual({
      connect: null,
      disconnect: true,
    })
  })
})
