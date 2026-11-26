import { CircleAlert, RefreshCw } from 'lucide-react'
import { Button } from '@/components/ui/button'

type ErrorStateProps = {
  message: string
  onRetry?: () => void
}

/** Stanje greške (PLAN 6.5): poruka i gumb za ponovni pokušaj. */
export function ErrorState({ message, onRetry }: ErrorStateProps) {
  return (
    <div role="alert" className="flex flex-col items-center gap-4 py-16 text-center">
      <CircleAlert className="size-8 text-destructive" aria-hidden />
      <p className="max-w-sm text-muted-foreground">{message}</p>
      {onRetry && (
        <Button variant="outline" onClick={onRetry}>
          <RefreshCw data-icon="inline-start" />
          Pokušaj ponovno
        </Button>
      )}
    </div>
  )
}
