import { pluralize } from '@/lib/pluralize'

/**
 * Tekst potvrde brisanja semestra (D34: brišu se i njegovi kolegiji s rasporedom):
 * "Semestar „X“ bit će trajno obrisan, zajedno s 1 kolegijem / 3 kolegija i rasporedom."
 */
export function semesterDeleteText(name: string, courseCount: number): string {
  const base = `Semestar „${name}“ bit će trajno obrisan`
  if (courseCount === 0) {
    return `${base}.`
  }
  const word = pluralize(courseCount, ['kolegijem', 'kolegija', 'kolegija'])
  return `${base}, zajedno s ${courseCount} ${word} i rasporedom.`
}
