import { HealthStatus } from '@/features/health/HealthStatus'

/** Faza 1: jedina stranica provjerava vezu do backenda i baze. Rute i izgled aplikacije dolaze u Fazi 2. */
export default function App() {
  return (
    <main className="flex min-h-screen flex-col items-center justify-center gap-8 p-8">
      <div className="text-center">
        <h1 className="text-3xl font-bold tracking-tight text-primary">StudentPlanner</h1>
        <p className="mt-2 text-muted-foreground">Rokovi, raspored i ocjene na jednom mjestu.</p>
      </div>
      <HealthStatus />
    </main>
  )
}
