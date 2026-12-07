/**
 * Paleta boja kolegija (PLAN 6.1: rokovi i predavanja u kalendaru imaju boju kolegija).
 * API prihvaća svaku boju "#RRGGBB"; paleta je izbor u sučelju. Svaka boja ima naziv, jer boja
 * nikad nije jedini nositelj informacije (6.5) — čitač zaslona čita naziv.
 */
export const COURSE_COLORS = [
  { value: '#6C5DD3', name: 'Ljubičasta' },
  { value: '#3B82F6', name: 'Plava' },
  { value: '#0EA5E9', name: 'Svijetloplava' },
  { value: '#14B8A6', name: 'Tirkizna' },
  { value: '#22C55E', name: 'Zelena' },
  { value: '#EAB308', name: 'Žuta' },
  { value: '#F97316', name: 'Narančasta' },
  { value: '#EF4444', name: 'Crvena' },
  { value: '#EC4899', name: 'Ružičasta' },
  { value: '#64748B', name: 'Siva' },
] as const

export const DEFAULT_COURSE_COLOR = COURSE_COLORS[0].value

/** Naziv boje za prikaz; za boju izvan palete (npr. upisanu kroz API) vraća sam kod. */
export function colorName(value: string): string {
  return COURSE_COLORS.find((color) => color.value === value.toUpperCase())?.name ?? value
}
