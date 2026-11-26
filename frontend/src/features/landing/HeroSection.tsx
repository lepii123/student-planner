import { Link } from 'react-router'
import { Button } from '@/components/ui/button'

/** Prvi dio početne: što je aplikacija i gumbi za ulaz (PLAN 6.3, točka 1). */
export function HeroSection() {
  return (
    <section className="mx-auto flex max-w-3xl flex-col items-center gap-6 px-8 py-24 text-center">
      <span className="rounded-full bg-accent px-3 py-1 text-sm font-medium text-accent-foreground">
        Planer za studente
      </span>
      <h1 className="text-5xl font-bold tracking-tight">
        Rokovi, predavanja i ocjene <span className="text-primary">na jednom mjestu</span>
      </h1>
      <p className="max-w-xl text-lg text-muted-foreground">
        StudentPlanner skuplja raspored, zadatke, ispite i Google Calendar u jedan pregled, da
        uvijek znaš što je danas na redu i što ne smiješ propustiti.
      </p>
      <div className="flex gap-3">
        <Button asChild size="lg">
          <Link to="/register">Napravi račun</Link>
        </Button>
        <Button asChild size="lg" variant="outline">
          <Link to="/login">Prijava</Link>
        </Button>
      </div>
    </section>
  )
}
