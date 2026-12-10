import { ArrowLeft } from 'lucide-react'
import { Link } from 'react-router'
import type { BackTarget } from '@/lib/backTarget'

/** Poveznica "← Natrag" na vrhu stranice detalja (useBackTarget određuje kamo). */
export function BackLink({ to, label }: BackTarget) {
  return (
    <Link
      to={to}
      className="flex w-fit items-center gap-1 text-sm text-muted-foreground hover:text-foreground"
    >
      <ArrowLeft className="size-4" aria-hidden />
      {label}
    </Link>
  )
}
