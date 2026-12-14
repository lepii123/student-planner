import { CircleAlert, CircleCheck, TriangleAlert } from 'lucide-react'
import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

/** Ishod radnje za prikaz u FormAlert (npr. "Obavijest je objavljena" ili greška). */
export type Notice = { variant: 'error' | 'success'; text: string }

type FormAlertProps = {
  /** `warning`: žuto upozorenje o stanju (npr. Google veza treba ponovno povezivanje, D59). */
  variant: Notice['variant'] | 'warning'
  children: ReactNode
}

const STYLES = {
  error: { icon: CircleAlert, className: 'bg-destructive/10 text-destructive' },
  success: { icon: CircleCheck, className: 'bg-success/10 text-success' },
  warning: { icon: TriangleAlert, className: 'bg-warning/10 text-warning' },
}

/** Poruka za cijelu formu (npr. "Pogrešan e-mail ili lozinka", "Račun je napravljen"). */
export function FormAlert({ variant, children }: FormAlertProps) {
  const { icon: Icon, className } = STYLES[variant]

  return (
    <p
      role={variant === 'error' ? 'alert' : 'status'}
      className={cn('flex items-start gap-2 rounded-lg px-3 py-2 text-sm', className)}
    >
      <Icon className="mt-0.5 size-4 shrink-0" aria-hidden />
      <span>{children}</span>
    </p>
  )
}
