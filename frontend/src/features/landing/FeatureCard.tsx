import type { LucideIcon } from 'lucide-react'
import { Card, CardContent } from '@/components/ui/card'

export type Feature = {
  icon: LucideIcon
  title: string
  description: string
}

/** Jedna mogućnost aplikacije: ikona, naslov i kratak opis. */
export function FeatureCard({ icon: Icon, title, description }: Feature) {
  return (
    <Card className="shadow-sm ring-0">
      <CardContent className="flex flex-col gap-3 py-2">
        <span className="flex size-11 items-center justify-center rounded-xl bg-accent text-accent-foreground">
          <Icon className="size-5" aria-hidden />
        </span>
        <h3 className="text-base font-semibold">{title}</h3>
        <p className="text-sm text-muted-foreground">{description}</p>
      </CardContent>
    </Card>
  )
}
