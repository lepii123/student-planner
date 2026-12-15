import { Link } from 'react-router'
import { Button } from '@/components/ui/button'
import { ROLES, TECHNOLOGIES, type AboutItem } from './aboutContent'

/**
 * Javna stranica „O projektu“ (D65, profesorove upute: „stranica s informacijama o projektu“):
 * čemu aplikacija služi, uloge, tehnologije i vanjski servis.
 */
export function AboutPage() {
  return (
    <div className="mx-auto flex max-w-4xl flex-col gap-12 px-8 py-16">
      <header className="flex flex-col gap-4">
        <h1 className="text-4xl font-bold tracking-tight">O projektu</h1>
        <p className="text-lg text-muted-foreground">
          StudentPlanner je web aplikacija za organizaciju studentskih obaveza: semestri, kolegiji,
          raspored predavanja, zadaci i rokovi, ispiti, ocjene i kalendar koji prikazuje i događaje
          iz Google Calendara. Cilj je da student na jednom ekranu vidi što mora napraviti danas,
          što mu gori ovaj tjedan i kako mu ide semestar.
        </p>
        <p className="text-muted-foreground">
          Samostalni projekt za kolegij <em>Napredno web projektiranje web servisa</em>.
        </p>
      </header>

      <AboutSection title="Uloge" items={ROLES} />
      <AboutSection title="Tehnologije" items={TECHNOLOGIES} />

      <section className="flex flex-col gap-3">
        <h2 className="text-2xl font-semibold tracking-tight">Vlastiti API</h2>
        <p className="text-muted-foreground">
          Sve podatke aplikacija dohvaća preko vlastitog REST API-ja (<code>/api/v1</code>, JSON).
          Neprijavljeni korisnik dobiva 401, a tuđi zapis se ponaša kao da ne postoji (404). Zahtjev
          za novi zadatak provjerava se i JSON Schemom.
        </p>
      </section>

      <div className="flex gap-2">
        <Button asChild>
          <Link to="/register">Napravi račun</Link>
        </Button>
        <Button asChild variant="outline">
          <Link to="/">Na početnu</Link>
        </Button>
      </div>
    </div>
  )
}

function AboutSection({ title, items }: { title: string; items: AboutItem[] }) {
  return (
    <section className="flex flex-col gap-4">
      <h2 className="text-2xl font-semibold tracking-tight">{title}</h2>
      <dl className="grid grid-cols-2 gap-4">
        {items.map((item) => (
          <div key={item.title} className="rounded-xl bg-card p-5 shadow-sm">
            <dt className="font-semibold">{item.title}</dt>
            <dd className="mt-1 text-sm text-muted-foreground">{item.description}</dd>
          </div>
        ))}
      </dl>
    </section>
  )
}
