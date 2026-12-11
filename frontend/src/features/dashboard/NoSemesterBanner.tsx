import { CalendarPlus } from 'lucide-react'
import { Link } from 'react-router'
import { Button } from '@/components/ui/button'

/** Prazno stanje bez ijednog semestra (7.6): kolegij, raspored i ispiti počinju od semestra. */
export function NoSemesterBanner() {
  return (
    <div className="flex items-center justify-between gap-6 rounded-xl bg-accent px-6 py-4">
      <div className="flex items-center gap-3">
        <CalendarPlus className="size-6 shrink-0 text-primary" aria-hidden />
        <p>
          <span className="font-semibold">Još nemaš semestar.</span> Dodaj ga, pa kolegije s
          rasporedom, i dashboard se popuni.
        </p>
      </div>
      <Button asChild className="shrink-0">
        <Link to="/app/semesters">Napravi prvi semestar</Link>
      </Button>
    </div>
  )
}
