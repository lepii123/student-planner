import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { GoogleCalendarCard } from './GoogleCalendarCard'
import { PasswordCard } from './PasswordCard'
import { ProfileCard } from './ProfileCard'
import { GOOGLE_OUTCOME_PARAM, googleOutcomeNotice } from './googleOutcome'
import { useDisconnectGoogle } from './useGoogleConnection'

/**
 * Postavke (PLAN 6.4, D59, D61, D65): profil, lozinka i Google Calendar. Nakon povratka s Googlea
 * (?google=…) prikaže se ishod, a parametar se makne iz adrese, da ga osvježavanje ne ponovi.
 */
export function SettingsPage() {
  const [params, setParams] = useSearchParams()
  const outcome = params.get(GOOGLE_OUTCOME_PARAM)
  const [notice, setNotice] = useState<Notice | undefined>(() => googleOutcomeNotice(outcome))
  const disconnect = useDisconnectGoogle()

  useEffect(() => {
    if (outcome !== null) {
      setParams(
        (current) => {
          const next = new URLSearchParams(current)
          next.delete(GOOGLE_OUTCOME_PARAM)
          return next
        },
        { replace: true },
      )
    }
  }, [outcome, setParams])

  const onDisconnect = () => {
    setNotice(undefined)
    disconnect.mutate(undefined, {
      onSuccess: () => setNotice({ variant: 'success', text: 'Google Calendar je odspojen.' }),
      onError: () =>
        setNotice({ variant: 'error', text: 'Odspajanje nije uspjelo. Pokušaj ponovno.' }),
    })
  }

  return (
    <div className="flex max-w-2xl flex-col gap-6">
      <h1 className="text-2xl font-semibold">Postavke</h1>
      <ProfileCard />
      <PasswordCard />
      {notice && <FormAlert variant={notice.variant}>{notice.text}</FormAlert>}
      <GoogleCalendarCard disconnecting={disconnect.isPending} onDisconnect={onDisconnect} />
    </div>
  )
}
