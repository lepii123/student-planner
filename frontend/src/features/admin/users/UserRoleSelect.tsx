import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import type { Role } from '@/features/auth/roles'
import { ROLE_OPTIONS } from './adminUsersApi'

type UserRoleSelectProps = {
  role: Role
  /** Ime korisnika, da čitač zaslona zna čija se uloga mijenja. */
  userName: string
  onChange: (role: Role) => void
  disabled?: boolean
  /** id objašnjenja zašto je izbornik onemogućen (vlastiti račun). */
  describedBy?: string
}

/** Izbornik uloge u retku (kao ocjena u tablici ocjena); promjena ide tek nakon potvrde. */
export function UserRoleSelect({
  role,
  userName,
  onChange,
  disabled,
  describedBy,
}: UserRoleSelectProps) {
  return (
    <Select value={role} onValueChange={(value) => onChange(value as Role)} disabled={disabled}>
      <SelectTrigger
        size="sm"
        className="w-32"
        aria-label={`Uloga korisnika „${userName}“`}
        aria-describedby={describedBy}
      >
        <SelectValue />
      </SelectTrigger>
      <SelectContent>
        {ROLE_OPTIONS.map((option) => (
          <SelectItem key={option} value={option}>
            {option}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  )
}
