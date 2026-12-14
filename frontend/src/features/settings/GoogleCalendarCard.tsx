import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { formatInstantDate } from '@/lib/dates'
import { googleActions } from './googleActions'
import type { GoogleConnection } from './googleApi'
import { GoogleConnectionActions } from './GoogleConnectionActions'
import { useGoogleConnection } from './useGoogleConnection'

type GoogleCalendarCardProps = {
  disconnecting: boolean
  onDisconnect: () => void
}

/** Google Calendar na Postavkama (PLAN 11.4, D59): stanje veze, povezivanje i odspajanje. */
export function GoogleCalendarCard({ disconnecting, onDisconnect }: GoogleCalendarCardProps) {
  const connection = useGoogleConnection()

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle>Google Calendar</CardTitle>
        <CardDescription>
          Događaji iz tvog Google kalendara prikazuju se u kalendaru aplikacije, samo za čitanje.
        </CardDescription>
      </CardHeader>
      <CardContent>
        {connection.isPending ? (
          <PageLoader fullScreen={false} />
        ) : connection.isError ? (
          <ErrorState
            message="Stanje Google veze nije moguće učitati."
            onRetry={() => connection.refetch()}
          />
        ) : (
          <div className="flex flex-col gap-4">
            <ConnectionState connection={connection.data} />
            <GoogleConnectionActions
              actions={googleActions(connection.data)}
              disconnecting={disconnecting}
              onDisconnect={onDisconnect}
            />
          </div>
        )}
      </CardContent>
    </Card>
  )
}

function ConnectionState({ connection }: { connection: GoogleConnection }) {
  if (connection.status === 'notConnected') {
    return (
      <p className="text-sm text-muted-foreground">
        {connection.configured
          ? 'Nije povezano.'
          : 'Povezivanje s Google Calendarom nije postavljeno na serveru.'}
      </p>
    )
  }

  const account = (
    <p className="text-sm">
      Povezan račun: <span className="font-medium">{connection.googleEmail}</span>
      {connection.connectedAtUtc && (
        <span className="text-muted-foreground">
          {' '}
          · od {formatInstantDate(connection.connectedAtUtc)}
        </span>
      )}
    </p>
  )

  if (connection.status === 'connected') {
    return account
  }

  return (
    <div className="flex flex-col gap-2">
      <FormAlert variant="warning">
        Veza s Googleom je istekla ili je dozvola opozvana.
        {connection.configured && ' Poveži račun ponovno.'}
      </FormAlert>
      {account}
    </div>
  )
}
