import type { LucideIcon } from 'lucide-react'
import { Button } from '@/components/ui/button'

type EmptyStateProps = {
  icon: LucideIcon
  title: string
  description: string
  /** Poziv na akciju (PLAN 6.5: svaki popis ima prazno stanje s pozivom na akciju). */
  action?: { label: string; onClick: () => void }
}

/** Prazan popis: ikona, objašnjenje i gumb za prvi korak. */
export function EmptyState({ icon: Icon, title, description, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center gap-3 rounded-xl border border-dashed bg-card px-8 py-14 text-center">
      <Icon className="size-10 text-primary" aria-hidden />
      <h2 className="text-lg font-semibold">{title}</h2>
      <p className="max-w-sm text-muted-foreground">{description}</p>
      {action && (
        <Button className="mt-2" onClick={action.onClick}>
          {action.label}
        </Button>
      )}
    </div>
  )
}
