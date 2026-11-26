/**
 * Sigurno čitanje teksta iz react-router "state" (location.state je tipa unknown: može biti
 * bilo što ili ništa, npr. nakon ručno upisane adrese). Vraća undefined ako vrijednost nije tekst.
 */
export function readStateString(state: unknown, key: string): string | undefined {
  if (typeof state !== 'object' || state === null) {
    return undefined
  }
  const value = (state as Record<string, unknown>)[key]
  return typeof value === 'string' ? value : undefined
}
