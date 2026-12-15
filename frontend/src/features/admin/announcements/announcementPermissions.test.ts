import { describe, expect, it } from 'vitest'
import { Roles } from '@/features/auth/roles'
import { canManageCategories, canModifyAnnouncement } from './announcementPermissions'

const editor = { id: 'urednik-1', role: Roles.Editor }
const admin = { id: 'admin-1', role: Roles.Admin }

describe('canModifyAnnouncement', () => {
  it('Urednik mijenja svoju obavijest', () => {
    expect(canModifyAnnouncement('urednik-1', editor)).toBe(true)
  })

  it('Urednik ne mijenja tuđu obavijest', () => {
    expect(canModifyAnnouncement('urednik-2', editor)).toBe(false)
  })

  it('Admin mijenja svaku obavijest', () => {
    expect(canModifyAnnouncement('urednik-2', admin)).toBe(true)
  })
})

describe('canManageCategories', () => {
  it('samo Admin', () => {
    expect(canManageCategories(admin)).toBe(true)
    expect(canManageCategories(editor)).toBe(false)
  })
})
