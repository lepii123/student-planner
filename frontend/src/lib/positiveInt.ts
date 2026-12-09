/** Najveći int na backendu: veći id ne može postojati (i ne bi prošao rutu {id:int}). */
export const MAX_INT = 2_147_483_647

/**
 * Tekst iz adrese (id u ruti, ?course=, ?page=) → cijeli broj od 1 do max, ili undefined.
 * Prihvaća samo znamenke: "abc", "1.5", "-3", "0", "1e3", "0x10", " 5" i prazno su neispravni,
 * pa se za njih zahtjev ni ne šalje (ili se parametar ignorira).
 */
export function parsePositiveInt(
  value: string | null | undefined,
  max: number = MAX_INT,
): number | undefined {
  if (!value || !/^[0-9]+$/.test(value)) return undefined
  const number = Number(value)
  return number > 0 && number <= max ? number : undefined
}
