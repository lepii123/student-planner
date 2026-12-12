import { describe, expect, it } from 'vitest'
import { isAppPath } from './backTarget'

describe('isAppPath', () => {
  it.each([
    ['/app', true], // dashboard
    ['/app/calendar', true],
    ['/app/courses/3', true],
    ['/admin/announcements?status=draft', true], // CMS (5.4)
    ['/administrator', false],
    ['/application', false],
    ['//vanjski.hr/app/', false],
    ['https://vanjski.hr/app/', false],
    ['/login', false],
  ])('%s → %s', (path, expected) => {
    expect(isAppPath(path)).toBe(expected)
  })
})
