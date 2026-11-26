import type { LucideIcon } from 'lucide-react'
import { Link } from 'react-router'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'

type MessagePageProps = {
  icon: LucideIcon
  title: string
  message: string
  /** Gumb ispod poruke (npr. povratak na dashboard). */
  action?: { to: string; label: string }
}

/** Jednostavna stranica s porukom: "Uskoro", "Nemaš pristup", "Stranica ne postoji". */
export function MessagePage({ icon: Icon, title, message, action }: MessagePageProps) {
  return (
    <Card className="mx-auto mt-12 max-w-md shadow-sm ring-0">
      <CardContent className="flex flex-col items-center gap-3 py-8 text-center">
        <Icon className="size-10 text-primary" aria-hidden />
        <h1 className="text-xl font-semibold">{title}</h1>
        <p className="text-muted-foreground">{message}</p>
        {action && (
          <Button asChild className="mt-2">
            <Link to={action.to}>{action.label}</Link>
          </Button>
        )}
      </CardContent>
    </Card>
  )
}
