import { Link, Outlet } from 'react-router'
import { Button } from '@/components/ui/button'

// Računa se jednom pri učitavanju, ne pri svakom renderiranju (render mora biti "čist").
const CURRENT_YEAR = new Date().getFullYear()

/**
 * Okvir javnih stranica (početna i „O projektu“, D65): zaglavlje s navigacijom i podnožje (PLAN 6.3).
 * Poveznice na odjeljke početne idu na "/#…", pa rade i s druge stranice.
 */
export function LandingLayout() {
  return (
    <div className="flex min-h-screen flex-col">
      {/* Za tipkovnicu: prvi Tab nudi preskakanje zaglavlja; inače je nevidljiv */}
      <a
        href="#sadrzaj"
        className="sr-only focus:not-sr-only focus:fixed focus:top-2 focus:left-2 focus:z-20 focus:rounded-lg focus:bg-card focus:px-4 focus:py-2 focus:text-sm focus:font-medium focus:shadow"
      >
        Preskoči na sadržaj
      </a>
      <header className="sticky top-0 z-10 border-b bg-background/85 backdrop-blur">
        <div className="mx-auto flex h-16 max-w-6xl items-center justify-between px-8">
          <Link to="/" className="text-2xl font-bold tracking-tight text-primary">
            StudentPlanner
          </Link>

          <nav aria-label="Početna stranica" className="flex items-center gap-8">
            <a
              href="/#mogucnosti"
              className="text-sm font-medium text-muted-foreground hover:text-foreground"
            >
              Mogućnosti
            </a>
            <a
              href="/#kako-radi"
              className="text-sm font-medium text-muted-foreground hover:text-foreground"
            >
              Kako radi
            </a>
            <Link
              to="/about"
              className="text-sm font-medium text-muted-foreground hover:text-foreground"
            >
              O projektu
            </Link>
            <div className="flex gap-2">
              <Button asChild variant="ghost">
                <Link to="/login">Prijava</Link>
              </Button>
              <Button asChild>
                <Link to="/register">Napravi račun</Link>
              </Button>
            </div>
          </nav>
        </div>
      </header>

      <main id="sadrzaj" className="flex-1">
        <Outlet />
      </main>

      <footer className="border-t bg-card">
        <div className="mx-auto flex max-w-6xl justify-between px-8 py-6 text-sm text-muted-foreground">
          <span>© {CURRENT_YEAR} StudentPlanner</span>
          <span>
            Samostalni projekt · Napredno web projektiranje web servisa ·{' '}
            <Link to="/about" className="underline underline-offset-4 hover:text-foreground">
              O projektu
            </Link>
          </span>
        </div>
      </footer>
    </div>
  )
}
