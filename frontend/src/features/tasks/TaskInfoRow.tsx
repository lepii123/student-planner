import type { ReactNode } from 'react'

type TaskInfoRowProps = {
  label: string
  children: ReactNode
}

/** Jedan red kartice "Podaci" (unutar <dl>): naziv lijevo, vrijednost desno. */
export function TaskInfoRow({ label, children }: TaskInfoRowProps) {
  return (
    <div className="grid grid-cols-[8rem_1fr] gap-3">
      <dt className="text-muted-foreground">{label}</dt>
      <dd className="min-w-0 break-words">{children}</dd>
    </div>
  )
}
