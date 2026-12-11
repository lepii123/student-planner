import { describe, expect, it } from 'vitest'
import { formatAverage, gradeStatus, gradeToOption, optionToGrade } from './gradeFormat'

describe('formatAverage', () => {
  it.each([
    [3.89, '3,89'],
    [5, '5,00'],
    [4.1, '4,10'],
    [null, '—'],
  ])('%s → %s', (average, expected) => {
    expect(formatAverage(average)).toBe(expected)
  })
})

describe('gradeToOption / optionToGrade', () => {
  it('null je „none“, ocjena je broj', () => {
    expect(gradeToOption(null)).toBe('none')
    expect(gradeToOption(4)).toBe('4')
    expect(optionToGrade('none')).toBeNull()
    expect(optionToGrade('1')).toBe(1)
  })
})

describe('gradeStatus', () => {
  it.each([
    [null, false, 'Nije ocijenjen'],
    [1, false, 'Nije položen'],
    [2, true, 'Položen'],
  ])('%s → %s', (grade, passed, expected) => {
    expect(gradeStatus(grade, passed)).toBe(expected)
  })
})
