import { CircleAlert, CircleCheck } from 'lucide-react'
import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

/** Ishod radnje za prikaz u FormAlert (npr. "Obavijest je objavljena" ili greška). */
export type Notice = { variant: 'error' | 'success'; text: string }

type FormAlertProps = {
  variant: Notice['variant']
  children: ReactNode
}

/** Poruka za cijelu formu (npr. "Pogrešan e-mail ili lozinka", "Račun je napravljen"). */
export function FormAlert({ variant, children }: FormAlertProps) {
  const Icon = variant === 'error' ? CircleAlert : CircleCheck

  return (
    <p
      role={variant === 'error' ? 'alert' : 'status'}
      className={cn(
        'flex items-start gap-2 rounded-lg px-3 py-2 text-sm',
        variant === 'error' ? 'bg-destructive/10 text-destructive' : 'bg-success/10 text-success',
      )}
    >
      <Icon className="mt-0.5 size-4 shrink-0" aria-hidden />
      <span>{children}</span>
    </p>
  )
}
