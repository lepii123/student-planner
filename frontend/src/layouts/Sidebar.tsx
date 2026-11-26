import {
  BookOpen,
  CalendarDays,
  GraduationCap,
  LayoutDashboard,
  ListTodo,
  Megaphone,
  Newspaper,
  Settings,
  Users,
} from 'lucide-react'
import { Link } from 'react-router'
import { Roles } from '@/features/auth/roles'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'
import { SidebarLink, type SidebarItem } from './SidebarLink'

const mainItems: SidebarItem[] = [
  { to: '/app', label: 'Dashboard', icon: LayoutDashboard, end: true },
  { to: '/app/calendar', label: 'Kalendar', icon: CalendarDays },
  // Semestri su okvir za kolegije; kolegiji se prikazuju unutar semestra (3.2).
  { to: '/app/semesters', label: 'Semestri i kolegiji', icon: BookOpen },
  { to: '/app/tasks', label: 'Zadaci', icon: ListTodo },
  { to: '/app/grades', label: 'Ocjene', icon: GraduationCap },
  { to: '/app/announcements', label: 'Obavijesti', icon: Megaphone },
]

/** Lijevi izbornik aplikacije (PLAN 6.2); administracija samo za Urednika i Admina. */
export function Sidebar() {
  const user = useAuthenticatedUser()
  const canEditAnnouncements = user.role === Roles.Editor || user.role === Roles.Admin
  const isAdmin = user.role === Roles.Admin

  return (
    // sticky + h-screen: sidebar ostaje na mjestu i visok kao ekran i kad je sadržaj dugačak,
    // pa su "Postavke" uvijek vidljive na dnu.
    <aside className="sticky top-0 flex h-screen w-64 shrink-0 flex-col overflow-y-auto border-r bg-sidebar px-4 py-6">
      <Link to="/app" className="px-3 text-2xl font-bold tracking-tight text-primary">
        StudentPlanner
      </Link>

      <nav aria-label="Glavni izbornik" className="mt-8 flex flex-1 flex-col gap-1">
        {mainItems.map((item) => (
          <SidebarLink key={item.to} {...item} />
        ))}

        {canEditAnnouncements && (
          <>
            <p className="mt-6 mb-1 px-3 text-xs font-semibold tracking-wide text-muted-foreground uppercase">
              Administracija
            </p>
            <SidebarLink to="/admin/announcements" label="Uređivanje obavijesti" icon={Newspaper} />
            {isAdmin && <SidebarLink to="/admin/users" label="Korisnici" icon={Users} />}
          </>
        )}

        <div className="mt-auto">
          <SidebarLink to="/app/settings" label="Postavke" icon={Settings} />
        </div>
      </nav>
    </aside>
  )
}
