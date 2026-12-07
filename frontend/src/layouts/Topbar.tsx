import { Plus } from 'lucide-react'
import { useState } from 'react'
import { useLocation, useSearchParams } from 'react-router'
import { Button } from '@/components/ui/button'
import { TaskFormDialog } from '@/features/tasks/TaskFormDialog'
import { TaskSearch } from './TaskSearch'
import { UserMenu } from './UserMenu'

/**
 * Gornja traka aplikacije (PLAN 6.2): pretraga zadataka, "+ Novo" i korisnički izbornik.
 * "+ Novo" zasad stvara zadatak; kad dođu događaji u kalendaru (Faza 4), postaje izbornik.
 */
export function Topbar() {
  const { pathname } = useLocation()
  const [params] = useSearchParams()
  const [creating, setCreating] = useState(false)
  const search = pathname === '/app/tasks' ? (params.get('search') ?? '') : ''

  return (
    <header className="flex h-16 shrink-0 items-center gap-4 border-b bg-card px-8">
      {/* key: kad se pretraga promijeni izvana (npr. "Ukloni pretragu"), polje kreće ispočetka. */}
      <TaskSearch key={search} initialValue={search} />
      <div className="ml-auto flex items-center gap-4">
        <Button onClick={() => setCreating(true)}>
          <Plus data-icon="inline-start" />
          Novo
        </Button>
        <UserMenu />
      </div>
      <TaskFormDialog open={creating} onOpenChange={setCreating} />
    </header>
  )
}
