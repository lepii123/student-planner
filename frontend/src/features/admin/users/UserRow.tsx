import { Button } from '@/components/ui/button'
import type { Role } from '@/features/auth/roles'
import { formatInstantDate } from '@/lib/dates'
import type { AdminUser } from './adminUsersApi'
import { UserRoleSelect } from './UserRoleSelect'
import { UserStatusBadge } from './UserStatusBadge'

type UserRowProps = {
  user: AdminUser
  /** Prijavljeni Admin: vlastiti račun se ne mijenja (10.2), pa su kontrole onemogućene. */
  isSelf: boolean
  busy: boolean
  onRoleChange: (role: Role) => void
  onToggleActive: () => void
}

/** Red tablice korisnika: ime, e-mail, uloga (izbornik), status, datum registracije i radnja. */
export function UserRow({ user, isSelf, busy, onRoleChange, onToggleActive }: UserRowProps) {
  const selfHintId = `user-self-hint-${user.id}`
  return (
    <tr className="border-t">
      <th scope="row" className="py-2.5 pr-4 text-left font-medium break-words">
        {user.displayName}
        {isSelf && <span className="ml-1 font-normal text-muted-foreground">(ti)</span>}
      </th>
      <td className="py-2.5 pr-4 break-all text-muted-foreground">{user.email}</td>
      <td className="py-2.5 pr-4">
        <UserRoleSelect
          role={user.role}
          userName={user.displayName}
          onChange={onRoleChange}
          disabled={busy || isSelf}
          describedBy={isSelf ? selfHintId : undefined}
        />
      </td>
      <td className="py-2.5 pr-4">
        <UserStatusBadge isActive={user.isActive} />
      </td>
      <td className="py-2.5 pr-4 text-muted-foreground tabular-nums">
        {formatInstantDate(user.createdAtUtc)}
      </td>
      <td className="py-2.5 text-right">
        {isSelf ? (
          <span id={selfHintId} className="text-xs text-muted-foreground">
            Vlastiti račun se ne mijenja
          </span>
        ) : (
          <Button
            size="sm"
            variant={user.isActive ? 'outline' : 'default'}
            disabled={busy}
            aria-label={`${user.isActive ? 'Deaktiviraj' : 'Aktiviraj'} korisnika „${user.displayName}“`}
            onClick={onToggleActive}
          >
            {user.isActive ? 'Deaktiviraj' : 'Aktiviraj'}
          </Button>
        )}
      </td>
    </tr>
  )
}
