import { LoaderCircle } from 'lucide-react'

/** Stanje učitavanja preko cijele stranice (npr. dok se provjerava je li korisnik prijavljen). */
export function PageLoader() {
  return (
    <div
      role="status"
      className="flex min-h-screen items-center justify-center gap-2 text-muted-foreground"
    >
      <LoaderCircle className="size-5 animate-spin" aria-hidden />
      Učitavanje…
    </div>
  )
}
