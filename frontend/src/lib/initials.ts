/** Inicijali za avatar: "Ana Anić" → "AA", "ana" → "A", prazno → "?". */
export function initials(displayName: string): string {
  const letters = displayName
    .trim()
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    // Array.from dijeli po znakovima, ne po UTF-16 jedinicama (emoji se ne raspolovi).
    .map((word) => Array.from(word)[0].toLocaleUpperCase('hr'))
    .join('')

  return letters || '?'
}
