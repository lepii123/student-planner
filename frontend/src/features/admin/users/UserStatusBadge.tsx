import { Badge } from '@/components/ui/badge'

/** Status računa: boja i tekst (ne samo boja, 6.5). */
export function UserStatusBadge({ isActive }: { isActive: boolean }) {
  return isActive ? (
    <Badge className="bg-success/10 text-success">Aktivan</Badge>
  ) : (
    <Badge className="bg-muted text-muted-foreground">Deaktiviran</Badge>
  )
}
