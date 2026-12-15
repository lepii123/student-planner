/** Sadržaj stranice „O projektu“ (D65): podaci su ovdje, a prikaz u AboutPage. */

export type AboutItem = { title: string; description: string }

export const ROLES: AboutItem[] = [
  {
    title: 'Posjetitelj',
    description: 'Vidi početnu stranicu i ovu stranicu, i može napraviti račun.',
  },
  {
    title: 'Student',
    description:
      'Svaki novi račun. Vodi svoje semestre, kolegije, raspored, zadatke, događaje i ocjene te čita obavijesti. Tuđe podatke ne vidi.',
  },
  {
    title: 'Urednik',
    description:
      'Uz sve što ima student piše obavijesti i savjete, a mijenja, objavljuje, povlači i briše samo svoje.',
  },
  {
    title: 'Administrator',
    description:
      'Uređuje sve obavijesti i kategorije te upravlja korisnicima: mijenja uloge i deaktivira račune.',
  },
]

export const TECHNOLOGIES: AboutItem[] = [
  {
    title: 'Frontend',
    description: 'React, TypeScript, Vite, Tailwind CSS, shadcn/ui, FullCalendar, TanStack Query.',
  },
  {
    title: 'Backend',
    description:
      'ASP.NET Core Web API (.NET 10), Entity Framework Core, ASP.NET Core Identity (prijava kolačićem).',
  },
  { title: 'Baza', description: 'MySQL, tablice i veze kroz EF Core migracije.' },
  {
    title: 'Vanjski servis',
    description:
      'Google Calendar API (samo čitanje): događaji s Googlea prikazuju se u kalendaru aplikacije, a ne spremaju se u bazu.',
  },
]
