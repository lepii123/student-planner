import { Card, CardContent } from '@/components/ui/card'
import { useAuthenticatedUser } from '@/features/auth/useAuthenticatedUser'

/** Dashboard. Za sada samo pozdrav; hitni zadaci, raspored i produktivnost dolaze kasnije. */
export function DashboardPage() {
  const user = useAuthenticatedUser()

  return (
    <div className="flex flex-col gap-6">
      <h1 className="text-2xl font-semibold">Bok, {user.displayName}!</h1>
      <Card className="shadow-sm ring-0">
        <CardContent className="py-6 text-muted-foreground">
          Ovdje će biti hitni zadaci, današnji raspored i tvoja produktivnost.
        </CardContent>
      </Card>
    </div>
  )
}
