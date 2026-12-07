/**
 * id poruke greške/objašnjenja ispod polja s danim id-jem. Kontrola ga dobiva u
 * aria-describedby, pa čitač zaslona uz polje pročita i poruku (FieldShell).
 */
export function describedById(id: string): string {
  return `${id}-description`
}

/**
 * id oznake polja (FieldShell). Kontrole koje nisu <input> (npr. grupa gumbi za boju) ne mogu se
 * povezati s <label htmlFor>, pa oznaku dobivaju preko aria-labelledby.
 */
export function labelId(id: string): string {
  return `${id}-label`
}
