import { Link } from 'react-router'
import { Button } from '@/components/ui/button'

/** Ponovljeni poziv na registraciju na dnu stranice (PLAN 6.3, točka 4). */
export function CallToActionSection() {
  return (
    <section className="mx-auto max-w-6xl px-8 py-16">
      <div className="flex items-center justify-between gap-8 rounded-2xl bg-primary px-12 py-10 text-primary-foreground">
        <div>
          <h2 className="text-2xl font-bold tracking-tight">Spreman za novi semestar?</h2>
          {/* Puna bijela (ne prozirna): kontrast ~5:1 na primarnoj boji, prozirna bi pala ispod 4,5:1 */}
          <p className="mt-2">
            Napravi račun i za nekoliko minuta imaš raspored i rokove na jednom mjestu.
          </p>
        </div>
        {/* Bijeli prsten fokusa: zadani ljubičasti se ne vidi na ljubičastoj pozadini */}
        <Button
          asChild
          size="lg"
          variant="secondary"
          className="shrink-0 focus-visible:ring-primary-foreground"
        >
          <Link to="/register">Napravi račun</Link>
        </Button>
      </div>
    </section>
  )
}
