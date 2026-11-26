import {
  CalendarDays,
  CalendarClock,
  ChartColumn,
  GraduationCap,
  Hourglass,
  ListChecks,
} from 'lucide-react'
import { FeatureCard, type Feature } from './FeatureCard'

const features: Feature[] = [
  {
    icon: CalendarDays,
    title: 'Kalendar s Google Calendarom',
    description:
      'Predavanja, rokovi i vlastite obaveze u jednom kalendaru, zajedno s događajima iz tvog Google Calendara.',
  },
  {
    icon: CalendarClock,
    title: 'Raspored predavanja',
    description:
      'Termine upišeš jednom, a raspored se sam prikazuje kroz cijeli semestar, uključujući termine koji su svaki drugi tjedan.',
  },
  {
    icon: ListChecks,
    title: 'Rokovi i zadaci',
    description:
      'Zadaci s rokom i prioritetom; hitni i zakašnjeli odmah su istaknuti, a podzadaci pokazuju napredak.',
  },
  {
    icon: Hourglass,
    title: 'Odbrojavanje do ispita',
    description: 'Za svaki ispit i kolokvij vidiš koliko je dana ostalo, bez računanja.',
  },
  {
    icon: GraduationCap,
    title: 'Ocjene i prosjek',
    description: 'Upiši ocjene kolegija i prati prosjek te ostvarene i upisane ECTS bodove.',
  },
  {
    icon: ChartColumn,
    title: 'Produktivnost',
    description:
      'Koliko si zadataka riješio danas i kroz tjedan, i koliko ih je gotovo na vrijeme.',
  },
]

/** Što aplikacija nudi (PLAN 6.3, točka 2). */
export function FeaturesSection() {
  return (
    <section id="mogucnosti" className="mx-auto max-w-6xl scroll-mt-20 px-8 py-16">
      <h2 className="text-center text-3xl font-bold tracking-tight">Što StudentPlanner nudi</h2>
      <p className="mx-auto mt-3 max-w-xl text-center text-muted-foreground">
        Sve što ti treba za semestar, bez skakanja između bilježnice, tablice i kalendara.
      </p>
      <div className="mt-10 grid grid-cols-3 gap-6">
        {features.map((feature) => (
          <FeatureCard key={feature.title} {...feature} />
        ))}
      </div>
    </section>
  )
}
