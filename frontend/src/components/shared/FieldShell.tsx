import type { ReactNode } from 'react'
import { Label } from '@/components/ui/label'
import { describedById, labelId } from '@/lib/fieldIds'

type FieldShellProps = {
  /** id kontrole unutar polja (za <label htmlFor>). */
  id: string
  label: string
  error?: string
  /** Kratko objašnjenje ispod polja (kad nema greške). */
  hint?: string
  /** Kontrola; za aria-describedby koristi describedById(id) iz lib/fieldIds. */
  children: ReactNode
}

/**
 * Oznaka + bilo koja kontrola (izbornik, birač datuma…) + greška ili objašnjenje.
 * Za obična tekstualna polja postoji FormField.
 */
export function FieldShell({ id, label, error, hint, children }: FieldShellProps) {
  const text = error ?? hint

  return (
    <div className="flex flex-col gap-1.5">
      <Label id={labelId(id)} htmlFor={id}>
        {label}
      </Label>
      {children}
      {text && (
        <p
          id={describedById(id)}
          className={error ? 'text-sm text-destructive' : 'text-xs text-muted-foreground'}
        >
          {text}
        </p>
      )}
    </div>
  )
}
