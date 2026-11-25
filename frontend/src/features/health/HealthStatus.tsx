import { LoaderCircle, RefreshCw } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { ApiError } from '@/lib/apiClient'
import { StatusRow } from './StatusRow'
import { useHealth } from './useHealth'

/** Kartica "Stanje sustava": provjerava rade li API i baza (GET /api/v1/health). */
export function HealthStatus() {
  const { isPending, isError, error, refetch, isFetching } = useHealth()

  // 503 = API radi, ali ne dopire do baze; sve ostalo znači da API nije dostupan.
  const apiOk = !isError || (error instanceof ApiError && error.status === 503)
  const databaseOk = !isError

  return (
    <Card className="w-full max-w-md shadow-sm ring-0">
      <CardHeader>
        <CardTitle className="text-lg font-semibold">Stanje sustava</CardTitle>
        <CardDescription>Veza preglednik → API → baza podataka</CardDescription>
      </CardHeader>

      <CardContent className="flex flex-col gap-2">
        {isPending ? (
          <p role="status" className="flex items-center gap-2 py-6 text-muted-foreground">
            <LoaderCircle className="size-4 animate-spin" />
            Provjeravam vezu…
          </p>
        ) : (
          <>
            <StatusRow label="API" ok={apiOk} />
            <StatusRow label="Baza podataka" ok={databaseOk} />
            {isError && (
              <p role="alert" className="pt-2 text-sm text-destructive">
                {apiOk
                  ? 'Baza nije dostupna. Provjeri je li pokrenut servis MySQL91.'
                  : 'Server nije dostupan. Provjeri je li backend pokrenut.'}
              </p>
            )}
          </>
        )}
      </CardContent>

      <CardFooter className="justify-end bg-transparent">
        <Button variant="outline" onClick={() => refetch()} disabled={isFetching}>
          <RefreshCw data-icon="inline-start" className={isFetching ? 'animate-spin' : ''} />
          Provjeri ponovno
        </Button>
      </CardFooter>
    </Card>
  )
}
