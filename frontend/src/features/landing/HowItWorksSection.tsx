import { StepCard, type Step } from './StepCard'

const steps: Step[] = [
  {
    title: 'Napravi račun',
    description: 'Registracija traje minutu: ime, e-mail i lozinka.',
  },
  {
    title: 'Dodaj semestar i kolegije',
    description: 'Upiši kolegije i njihove termine predavanja, vježbi i seminara.',
  },
  {
    title: 'Unesi zadatke i ispite',
    description: 'Seminari, kolokviji i ispiti, svaki s rokom i prioritetom.',
  },
  {
    title: 'Poveži Google Calendar',
    description: 'I prati sve s dashboarda: što je hitno, što je danas i koliko si napravio.',
  },
]

/** Kako početi, u četiri koraka (PLAN 6.3, točka 3). */
export function HowItWorksSection() {
  return (
    <section id="kako-radi" className="scroll-mt-20 bg-card py-16">
      <div className="mx-auto max-w-6xl px-8">
        <h2 className="text-center text-3xl font-bold tracking-tight">Kako radi</h2>
        <ol className="mt-10 grid grid-cols-4 gap-8">
          {steps.map((step, index) => (
            <StepCard key={step.title} number={index + 1} {...step} />
          ))}
        </ol>
      </div>
    </section>
  )
}
