import type { ReactNode } from 'react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'

/** Kartica jedne metrike produktivnosti: mali naslov i graf ili broj ispod. */
export function MetricCard({ title, children }: { title: string; children: ReactNode }) {
  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="text-sm font-medium text-muted-foreground">
          <h3>{title}</h3>
        </CardTitle>
      </CardHeader>
      <CardContent>{children}</CardContent>
    </Card>
  )
}
