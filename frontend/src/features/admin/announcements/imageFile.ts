/** Ista pravila kao backend (ImageFileRules, D53): JPEG, PNG ili WebP, najviše 2 MB. */
export const IMAGE_MAX_BYTES = 2 * 1024 * 1024

export const IMAGE_ACCEPT = 'image/jpeg,image/png,image/webp'

const ALLOWED_TYPES = IMAGE_ACCEPT.split(',')

/**
 * Brza provjera u pregledniku prije slanja (tip prema pregledniku i veličina), da korisnik ne
 * čeka upload koji će ionako biti odbijen. Pravu provjeru po bajtovima radi backend.
 */
export function imageFileError(file: Pick<File, 'type' | 'size'>): string | undefined {
  if (!ALLOWED_TYPES.includes(file.type)) {
    return 'Odaberi sliku u formatu JPEG, PNG ili WebP.'
  }
  if (file.size === 0) {
    return 'Datoteka je prazna.'
  }
  if (file.size > IMAGE_MAX_BYTES) {
    return 'Slika može imati najviše 2 MB.'
  }
  return undefined
}
