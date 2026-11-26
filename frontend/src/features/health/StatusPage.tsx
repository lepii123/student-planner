import { Link } from 'react-router'
import { Button } from '@/components/ui/button'
import { HealthStatus } from './HealthStatus'

/**
 * Privremena početna stranica: stanje sustava i ulaz u aplikaciju.
 * U featureu 2.4 zamjenjuje je prava javna početna stranica (PLAN 6.3).
 */
export function StatusPage() {
  return (
    <main className="flex min-h-screen flex-col items-center justify-center gap-8 p-8">
      <div className="text-center">
        <h1 className="text-3xl font-bold tracking-tight text-primary">StudentPlanner</h1>
        <p className="mt-2 text-muted-foreground">Rokovi, raspored i ocjene na jednom mjestu.</p>
      </div>
      <div className="flex gap-3">
        <Button asChild size="lg">
          <Link to="/register">Napravi račun</Link>
        </Button>
        <Button asChild size="lg" variant="outline">
          <Link to="/login">Prijava</Link>
        </Button>
      </div>
      <HealthStatus />
    </main>
  )
}
