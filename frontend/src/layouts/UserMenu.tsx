import { ChevronDown, LogOut } from 'lucide-react'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { useLogout } from '@/features/auth/useLogout'
import { initials } from '@/lib/initials'

/** Avatar s inicijalima u gornjoj traci; izbornik s imenom, ulogom i odjavom. */
export function UserMenu() {
  const user = useAuthenticatedUser()
  const logout = useLogout() // nakon uspješne odjave stranica se ponovno učita na /login

  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        aria-label={`Korisnički izbornik: ${user.displayName}`}
        className="flex items-center gap-2 rounded-full p-1 pr-2 hover:bg-muted focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none"
      >
        <span
          aria-hidden
          className="flex size-9 items-center justify-center rounded-full bg-primary text-sm font-semibold text-primary-foreground"
        >
          {initials(user.displayName)}
        </span>
        <span className="text-sm font-medium">{user.displayName}</span>
        <ChevronDown className="size-4 text-muted-foreground" aria-hidden />
      </DropdownMenuTrigger>

      <DropdownMenuContent align="end" className="w-56">
        <DropdownMenuLabel className="flex flex-col gap-0.5">
          <span className="font-medium">{user.displayName}</span>
          <span className="text-xs font-normal text-muted-foreground">{user.email}</span>
          <span className="text-xs font-normal text-muted-foreground">Uloga: {user.role}</span>
        </DropdownMenuLabel>
        <DropdownMenuSeparator />
        <DropdownMenuItem
          onSelect={(event) => {
            event.preventDefault() // izbornik ostaje otvoren, da se vidi "Odjavljujem…" ili greška
            logout.mutate()
          }}
          disabled={logout.isPending}
        >
          <LogOut aria-hidden />
          {logout.isPending ? 'Odjavljujem…' : 'Odjava'}
        </DropdownMenuItem>
        {logout.isError && (
          <p role="alert" className="px-2 py-1.5 text-xs text-destructive">
            Odjava nije uspjela. Provjeri vezu i pokušaj ponovno.
          </p>
        )}
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
