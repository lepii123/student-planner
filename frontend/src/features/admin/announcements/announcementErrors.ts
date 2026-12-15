import { ApiError } from '@/lib/apiClient'

/**
 * Hrvatske poruke za greške CMS-a prema statusu i polju u `errors` (D19). Engleski tekst s
 * backenda se ne prikazuje. Pravila koja forma provjerava sama (duljine, slovo ili broj) ovdje
 * ne trebaju: 400 uz polje nakon njih znači stanje na serveru (npr. obrisana kategorija, isti naziv).
 */

/** Poruka uz polje forme ili, bez polja, za cijelu formu. */
export type FormErrorMessage<Field extends string> = { field?: Field; message: string }

function hasStatus(error: unknown, status: number): error is ApiError {
  return error instanceof ApiError && error.status === status
}

/**
 * 403 na izmjeni obavijesti: Urednik je pokušao promijeniti tuđu (D64). Sučelje to ne nudi, ali se
 * dogodi npr. iz stare kartice ili ako je obavijest u međuvremenu dobila drugog autora.
 */
export const NOT_OWNER_MESSAGE =
  'Ovo nije tvoja obavijest. Urednik mijenja samo svoje obavijesti; ovu može promijeniti autor ili administrator.'

/** 403 na izmjeni kategorije: kategorije mijenja samo Admin (D64). */
export const CATEGORIES_ADMIN_ONLY_MESSAGE = 'Kategorije može mijenjati samo administrator.'

export function saveAnnouncementError(error: unknown): FormErrorMessage<'title' | 'categoryId'> {
  if (hasStatus(error, 400) && error.errors.CategoryId) {
    return { field: 'categoryId', message: 'Kategorija više ne postoji. Odaberi drugu.' }
  }
  if (hasStatus(error, 400) && error.errors.Title) {
    return { field: 'title', message: 'Naslov nije ispravan.' }
  }
  if (hasStatus(error, 403)) {
    return { message: NOT_OWNER_MESSAGE }
  }
  if (hasStatus(error, 404)) {
    return { message: 'Obavijest više ne postoji. Vrati se na popis.' }
  }
  if (hasStatus(error, 409)) {
    // Istovremeno je spremljena obavijest istog sluga (D50) — ponovni pokušaj dobije -2.
    return { message: 'Upravo je spremljena obavijest sličnog naslova. Pokušaj ponovno.' }
  }
  return { message: 'Spremanje nije uspjelo. Pokušaj ponovno.' }
}

export function statusChangeError(error: unknown, action: 'publish' | 'withdraw'): string {
  if (hasStatus(error, 409)) {
    return 'Status obavijesti se u međuvremenu promijenio. Prikazano je trenutno stanje.'
  }
  if (hasStatus(error, 403)) {
    return NOT_OWNER_MESSAGE
  }
  if (hasStatus(error, 404)) {
    return 'Obavijest više ne postoji.'
  }
  return action === 'publish'
    ? 'Objava nije uspjela. Pokušaj ponovno.'
    : 'Povlačenje nije uspjelo. Pokušaj ponovno.'
}

/** Brisanje obavijesti: 404 znači da je već obrisana (npr. u drugoj kartici) — ishod je isti. */
export function deleteAnnouncementError(error: unknown): string | undefined {
  if (hasStatus(error, 403)) {
    return NOT_OWNER_MESSAGE
  }
  return hasStatus(error, 404) ? undefined : 'Brisanje nije uspjelo. Pokušaj ponovno.'
}

/**
 * Upload slike. 400 uz "Image" znači da backend nije prepoznao sliku (npr. preimenovana
 * datoteka) ili je prevelika; 400 bez njega da je zahtjev bio prevelik i forma nije pročitana.
 */
export function uploadImageError(error: unknown): string {
  if (hasStatus(error, 400)) {
    return 'Slika nije prihvaćena. Dopušteni su JPEG, PNG i WebP do 2 MB.'
  }
  if (hasStatus(error, 403)) {
    return NOT_OWNER_MESSAGE
  }
  if (hasStatus(error, 404)) {
    return 'Obavijest više ne postoji.'
  }
  return 'Slanje slike nije uspjelo. Pokušaj ponovno.'
}

/** Uklanjanje slike; 404 znači da obavijest više ne postoji. */
export function removeImageError(error: unknown): string {
  if (hasStatus(error, 403)) {
    return NOT_OWNER_MESSAGE
  }
  return hasStatus(error, 404)
    ? 'Obavijest više ne postoji.'
    : 'Uklanjanje slike nije uspjelo. Pokušaj ponovno.'
}

export function saveCategoryError(error: unknown): FormErrorMessage<'name'> {
  if (hasStatus(error, 400) && error.errors.Name) {
    // Duljinu i slova provjerava forma; ostaje naziv koji već postoji (i bez obzira na kvačice, D48).
    return { field: 'name', message: 'Kategorija s tim nazivom već postoji.' }
  }
  if (hasStatus(error, 403)) {
    return { message: CATEGORIES_ADMIN_ONLY_MESSAGE }
  }
  if (hasStatus(error, 404)) {
    return { message: 'Kategorija više ne postoji.' }
  }
  return { message: 'Spremanje nije uspjelo. Pokušaj ponovno.' }
}

export function deleteCategoryError(error: unknown): string | undefined {
  if (hasStatus(error, 409)) {
    return 'Kategorija ima obavijesti, pa se ne može obrisati. Prvo ih premjesti ili obriši.'
  }
  if (hasStatus(error, 403)) {
    return CATEGORIES_ADMIN_ONLY_MESSAGE
  }
  return hasStatus(error, 404) ? undefined : 'Brisanje nije uspjelo. Pokušaj ponovno.'
}
