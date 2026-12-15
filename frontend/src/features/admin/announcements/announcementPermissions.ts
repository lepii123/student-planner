import type { CurrentUser } from '@/features/auth/authApi'
import { Roles } from '@/features/auth/roles'

type CmsUser = Pick<CurrentUser, 'id' | 'role'>

/**
 * Smije li korisnik mijenjati obavijest (D64): Urednik samo svoje, Admin sve. Isto pravilo provjerava
 * backend (AnnouncementRules.CanModify, inače 403); ovdje služi samo da se ne nude radnje koje bi pale.
 */
export function canModifyAnnouncement(authorId: string, user: CmsUser): boolean {
  return user.role === Roles.Admin || authorId === user.id
}

/** Kategorije stvara, preimenuje i briše samo Admin (D64); Urednik ih samo bira u formi. */
export function canManageCategories(user: CmsUser): boolean {
  return user.role === Roles.Admin
}
