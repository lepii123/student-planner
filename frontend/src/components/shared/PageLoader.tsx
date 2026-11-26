import { LoaderCircle } from 'lucide-react'
import { cn } from '@/lib/utils'

type PageLoaderProps = {
  /**
   * true (zadano): preko cijelog ekrana (npr. dok se provjerava prijava).
   * false: samo u području sadržaja stranice unutar AppLayouta (bez scrollbara).
   */
  fullScreen?: boolean
}

/** Stanje učitavanja (PLAN 6.5). */
export function PageLoader({ fullScreen = true }: PageLoaderProps) {
  return (
    <div
      role="status"
      className={cn(
        'flex items-center justify-center gap-2 text-muted-foreground',
        fullScreen ? 'min-h-screen' : 'py-16',
      )}
    >
      <LoaderCircle className="size-5 animate-spin" aria-hidden />
      Učitavanje…
    </div>
  )
}
