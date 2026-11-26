import type { LucideIcon } from 'lucide-react'
import { NavLink } from 'react-router'
import { cn } from '@/lib/utils'

export type SidebarItem = {
  to: string
  label: string
  icon: LucideIcon
  /** Aktivno samo na točno ovoj adresi (za /app, inače bi bilo aktivno na svim /app/… stranicama). */
  end?: boolean
}

/** Stavka sidebara; aktivna stranica ima svijetloljubičastu pozadinu (PLAN 6.1). */
export function SidebarLink({ to, label, icon: Icon, end }: SidebarItem) {
  return (
    <NavLink
      to={to}
      end={end}
      className={({ isActive }) =>
        cn(
          'flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors',
          isActive
            ? 'bg-sidebar-accent text-sidebar-accent-foreground font-semibold'
            : 'text-muted-foreground hover:bg-muted hover:text-foreground',
        )
      }
    >
      <Icon className="size-5" aria-hidden />
      {label}
    </NavLink>
  )
}
