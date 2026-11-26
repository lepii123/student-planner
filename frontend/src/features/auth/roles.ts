/** Uloge (PLAN 10.2) — isti nazivi kao na backendu (Models/Roles.cs). */
export const Roles = {
  Student: 'Student',
  Editor: 'Urednik',
  Admin: 'Admin',
} as const

export type Role = (typeof Roles)[keyof typeof Roles]
