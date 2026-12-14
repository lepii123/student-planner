/** Zone u izborniku profila (D61): kratak popis umjesto svih ~400 IANA zona. */
const TIME_ZONES: { id: string; city: string }[] = [
  { id: 'Europe/Zagreb', city: 'Zagreb' },
  { id: 'Europe/Ljubljana', city: 'Ljubljana' },
  { id: 'Europe/Sarajevo', city: 'Sarajevo' },
  { id: 'Europe/Belgrade', city: 'Beograd' },
  { id: 'Europe/Vienna', city: 'Beč' },
  { id: 'Europe/Berlin', city: 'Berlin' },
  { id: 'Europe/Rome', city: 'Rim' },
  { id: 'Europe/Paris', city: 'Pariz' },
  { id: 'Europe/Dublin', city: 'Dublin' },
  { id: 'Europe/London', city: 'London' },
  { id: 'Europe/Lisbon', city: 'Lisabon' },
  { id: 'Europe/Athens', city: 'Atena' },
  { id: 'America/New_York', city: 'New York' },
  { id: 'America/Chicago', city: 'Chicago' },
  { id: 'America/Los_Angeles', city: 'Los Angeles' },
  { id: 'Asia/Tokyo', city: 'Tokio' },
  { id: 'Australia/Sydney', city: 'Sydney' },
  { id: 'UTC', city: 'UTC' },
]

/** Zona ovog računala (preglednika), npr. "Europe/Zagreb"; u njoj frontend prikazuje vremena (D44). */
export function browserTimeZone(): string {
  return Intl.DateTimeFormat().resolvedOptions().timeZone
}

/** Trenutni pomak zone, npr. "GMT+1" (ljeti "GMT+2"); nepoznata zona → prazno. */
export function zoneOffset(id: string, now: Date): string {
  try {
    const parts = new Intl.DateTimeFormat('en-US', {
      timeZone: id,
      timeZoneName: 'shortOffset',
    }).formatToParts(now)
    return parts.find((part) => part.type === 'timeZoneName')?.value ?? ''
  } catch {
    return ''
  }
}

/**
 * Opcije izbornika: kratak popis, uz zonu profila i zonu računala ako nisu na njemu (da se trenutna
 * vrijednost vidi i da se zona računala uvijek može odabrati). Naziv je "Grad (GMT+1)".
 */
export function timeZoneOptions(
  profileZone: string,
  computerZone: string,
  now: Date,
): { value: string; label: string }[] {
  const known = new Set(TIME_ZONES.map((zone) => zone.id))
  const extra = [...new Set([profileZone, computerZone])].filter((id) => id && !known.has(id))
  const all = [...TIME_ZONES, ...extra.map((id) => ({ id, city: id }))]

  return all.map(({ id, city }) => {
    const offset = zoneOffset(id, now)
    return { value: id, label: offset ? `${city} (${offset})` : city }
  })
}
