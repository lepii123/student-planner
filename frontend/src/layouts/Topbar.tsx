import { UserMenu } from './UserMenu'

/**
 * Gornja traka aplikacije (PLAN 6.2). Pretraga zadataka i gumb "+ Novo" dodaju se u Fazi 3,
 * kad postoje zadaci; dotad je ovdje samo korisnički izbornik.
 */
export function Topbar() {
  return (
    <header className="flex h-16 shrink-0 items-center justify-end border-b bg-card px-8">
      <UserMenu />
    </header>
  )
}
