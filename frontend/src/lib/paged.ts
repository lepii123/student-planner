/**
 * Stranica popisa s backenda (PLAN 9.1, PagedResponse): { items, page, pageSize, totalCount }.
 * Zajednička svim popisima sa straničenjem (zadaci, obavijesti, CMS, korisnici).
 */
export type Paged<T> = { items: T[]; page: number; pageSize: number; totalCount: number }
