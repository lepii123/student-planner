import { describe, expect, it } from 'vitest'
import { semesterDeleteText } from './semesterDeleteText'

describe('semesterDeleteText', () => {
  it('bez kolegija ne spominje kolegije', () => {
    expect(semesterDeleteText('Zimski', 0)).toBe('Semestar „Zimski“ bit će trajno obrisan.')
  })

  it.each([
    [1, 'zajedno s 1 kolegijem i rasporedom.'],
    [3, 'zajedno s 3 kolegija i rasporedom.'],
    [5, 'zajedno s 5 kolegija i rasporedom.'],
    [21, 'zajedno s 21 kolegijem i rasporedom.'],
  ])('%i kolegija → "%s"', (count, ending) => {
    expect(semesterDeleteText('Zimski', count)).toBe(
      `Semestar „Zimski“ bit će trajno obrisan, ${ending} Zadaci ostaju, ali bez kolegija.`,
    )
  })
})
