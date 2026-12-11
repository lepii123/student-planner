import { Card, CardContent } from '@/components/ui/card'

type GradeTileProps = {
  label: string
  value: string
  hint: string
}

/** Jedna brojka na stranici Ocjene: naziv, velika vrijednost i kratko objašnjenje. */
export function GradeTile({ label, value, hint }: GradeTileProps) {
  return (
    <Card className="shadow-sm ring-0">
      <CardContent className="flex flex-col gap-1">
        <p className="text-sm text-muted-foreground">{label}</p>
        <p className="text-3xl font-bold text-primary">{value}</p>
        <p className="text-xs text-muted-foreground">{hint}</p>
      </CardContent>
    </Card>
  )
}
