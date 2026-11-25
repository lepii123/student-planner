import { CircleCheck, CircleX } from 'lucide-react'
import { Badge } from '@/components/ui/badge'

type StatusRowProps = {
  label: string
  ok: boolean
}

/** Jedan redak stanja: naziv dijela sustava i oznaka s tekstom (boja nije jedini nositelj informacije). */
export function StatusRow({ label, ok }: StatusRowProps) {
  return (
    <div className="flex items-center justify-between rounded-lg bg-muted px-4 py-3">
      <span className="font-medium">{label}</span>
      {ok ? (
        <Badge className="bg-success/10 text-success">
          <CircleCheck data-icon="inline-start" />
          Radi
        </Badge>
      ) : (
        <Badge variant="destructive">
          <CircleX data-icon="inline-start" />
          Nije dostupno
        </Badge>
      )}
    </div>
  )
}
