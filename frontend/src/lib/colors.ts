/**
 * Boja teksta na pozadini zadane boje: bijela ili tamna, ona s većim omjerom kontrasta (WCAG 2).
 * Npr. na žutoj (#EAB308) i plavoj (#3B82F6) tamni tekst je čitljiviji od bijelog.
 */
export function readableTextColor(background: string): string {
  const luminance = relativeLuminance(background)
  const lightContrast = (relativeLuminance(LIGHT_TEXT) + 0.05) / (luminance + 0.05)
  const darkContrast = (luminance + 0.05) / (relativeLuminance(DARK_TEXT) + 0.05)
  return darkContrast > lightContrast ? DARK_TEXT : LIGHT_TEXT
}

/** Isti tamni tekst kao ostatak aplikacije (--foreground). */
export const DARK_TEXT = '#1e1f3b'
export const LIGHT_TEXT = '#ffffff'

/** "#RRGGBB" → relativna svjetlina 0 (crna) … 1 (bijela), prema WCAG 2. */
function relativeLuminance(hex: string): number {
  const [r, g, b] = [1, 3, 5].map((index) => {
    const channel = parseInt(hex.slice(index, index + 2), 16) / 255
    return channel <= 0.03928 ? channel / 12.92 : ((channel + 0.055) / 1.055) ** 2.4
  })
  return 0.2126 * r + 0.7152 * g + 0.0722 * b
}
