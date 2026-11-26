/**
 * id poruke greške/objašnjenja ispod polja s danim id-jem. Kontrola ga dobiva u
 * aria-describedby, pa čitač zaslona uz polje pročita i poruku (FieldShell).
 */
export function describedById(id: string): string {
  return `${id}-description`
}
