import { useState } from 'react'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import type { Notice } from '@/components/shared/FormAlert'
import type { Role } from '@/features/auth/roles'
import type { AdminUser } from './adminUsersApi'
import { useAdminUserMutations } from './useAdminUsers'
import { changeUserError } from './userErrors'
import { UserRow } from './UserRow'

type UserTableProps = {
  users: AdminUser[]
  /** Id prijavljenog Admina (njegov red je zaključan). */
  currentUserId: string
  /** Ishod radnje; prikazuje ga stranica iznad tablice. */
  onNotice: (notice: Notice | undefined) => void
}

/** Što čeka potvrdu: promjena uloge ili deaktivacija (D55). Zapis ostaje i dok se prozor zatvara. */
type Pending =
  | { open: boolean; kind: 'role'; user: AdminUser; role: Role }
  | { open: boolean; kind: 'deactivate'; user: AdminUser }

/**
 * Tablica korisnika s radnjama. Promjena uloge i deaktivacija traže potvrdu, jer odjavljuju
 * korisnika (10.2); aktivacija ide odmah, jer ništa ne oduzima.
 */
export function UserTable({ users, currentUserId, onNotice }: UserTableProps) {
  const { changeRole, changeActive } = useAdminUserMutations()
  const [pending, setPending] = useState<Pending>()
  // Dok traje jedna radnja, svi redovi su zaključani (ishod prve se ne smije izgubiti, kao u CMS-u).
  const busy = changeRole.isPending || changeActive.isPending

  const onError = (error: Error) => onNotice({ variant: 'error', text: changeUserError(error) })

  const setRole = (user: AdminUser, role: Role) => {
    onNotice(undefined)
    changeRole.mutate(
      { id: user.id, role },
      {
        onSuccess: (saved) =>
          onNotice({
            variant: 'success',
            text: `Račun „${saved.displayName}“ sada ima ulogu ${saved.role}. Korisnik će biti odjavljen unutar minute.`,
          }),
        onError,
      },
    )
  }

  const setActive = (user: AdminUser, isActive: boolean) => {
    onNotice(undefined)
    changeActive.mutate(
      { id: user.id, isActive },
      {
        onSuccess: (saved) =>
          onNotice({
            variant: 'success',
            text: saved.isActive
              ? `Račun „${saved.displayName}“ je ponovno aktivan.`
              : `Račun „${saved.displayName}“ je deaktiviran.`,
          }),
        onError,
      },
    )
  }

  const confirm = () => {
    if (!pending) return
    if (pending.kind === 'role') setRole(pending.user, pending.role)
    else setActive(pending.user, false)
  }

  return (
    <>
      <div className="rounded-xl bg-card px-6 py-4 shadow-sm">
        <table className="w-full text-sm">
          <caption className="sr-only">Korisnici po imenu, s ulogom i statusom računa</caption>
          <thead>
            <tr className="text-left text-muted-foreground">
              <th scope="col" className="pb-2 font-medium">
                Ime
              </th>
              <th scope="col" className="pb-2 font-medium">
                E-mail
              </th>
              <th scope="col" className="pb-2 font-medium">
                Uloga
              </th>
              <th scope="col" className="pb-2 font-medium">
                Status
              </th>
              <th scope="col" className="pb-2 font-medium">
                Registriran
              </th>
              <th scope="col" className="pb-2">
                <span className="sr-only">Radnje</span>
              </th>
            </tr>
          </thead>
          <tbody>
            {users.map((user) => (
              <UserRow
                key={user.id}
                user={user}
                isSelf={user.id === currentUserId}
                busy={busy}
                onRoleChange={(role) => setPending({ open: true, kind: 'role', user, role })}
                onToggleActive={() =>
                  user.isActive
                    ? setPending({ open: true, kind: 'deactivate', user })
                    : setActive(user, true)
                }
              />
            ))}
          </tbody>
        </table>
      </div>

      <ConfirmDialog
        open={pending?.open ?? false}
        onOpenChange={(open) => setPending((previous) => previous && { ...previous, open })}
        title={pending?.kind === 'deactivate' ? 'Deaktivirati račun?' : 'Promijeniti ulogu?'}
        description={confirmText(pending)}
        confirmLabel={pending?.kind === 'deactivate' ? 'Deaktiviraj' : 'Promijeni ulogu'}
        destructive={pending?.kind === 'deactivate'}
        onConfirm={confirm}
      />
    </>
  )
}

function confirmText(pending: Pending | undefined): string {
  if (!pending) return ''
  const name = `„${pending.user.displayName}“ (${pending.user.email})`
  return pending.kind === 'role'
    ? `Račun ${name} dobit će ulogu ${pending.role}. Korisnik će biti odjavljen unutar minute, a nakon nove prijave imat će novu ulogu.`
    : `Korisnik ${name} bit će odjavljen unutar minute i više se neće moći prijaviti. Podaci ostaju, a račun se može ponovno aktivirati.`
}
