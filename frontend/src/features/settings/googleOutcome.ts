import type { Notice } from '@/components/shared/FormAlert'

/** Naziv parametra s kojim se backend vraća s Googlea (D56). */
export const GOOGLE_OUTCOME_PARAM = 'google'

const OUTCOMES: Record<string, Notice> = {
  connected: { variant: 'success', text: 'Google Calendar je povezan.' },
  denied: { variant: 'error', text: 'Povezivanje je otkazano ili nije dana dozvola za kalendar.' },
  // I "Odustani" nakon isteka od 10 minuta završi ovdje (D56), pa poruka ne kaže "greška servera".
  error: { variant: 'error', text: 'Povezivanje nije uspjelo. Pokušaj ponovno.' },
  unavailable: {
    variant: 'error',
    text: 'Google Calendar trenutno nije dostupan. Pokušaj kasnije.',
  },
}

/** Ishod povezivanja iz ?google=… → poruka; nepoznat ili bez parametra → undefined. */
export function googleOutcomeNotice(value: string | null): Notice | undefined {
  return value !== null && Object.hasOwn(OUTCOMES, value) ? OUTCOMES[value] : undefined
}
