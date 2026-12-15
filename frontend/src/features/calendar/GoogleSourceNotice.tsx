import { Link } from 'react-router'
import { FormAlert } from '@/components/shared/FormAlert'
import type { CalendarResponse } from './calendarApi'
import { googleSourceMessage, type GoogleSourceMessage } from './googleSource'

/**
 * Poruka iznad kalendara o Google izvoru (11.5, D60): žuta kad veza treba ponovno povezivanje ili
 * Google ne odgovara, diskretan sivi redak kad račun nije povezan ili s vremenom zadnjeg dohvata
 * (D65). Kalendar radi u svakom slučaju.
 */
export function GoogleSourceNotice({ sources }: { sources: CalendarResponse['sources'] }) {
  const message = googleSourceMessage(sources.google, sources.googleFetchedAtUtc)
  if (!message) {
    return null
  }

  const content = (
    <>
      {message.text}
      {message.link && (
        <>
          {' '}
          <MessageLink link={message.link} />
        </>
      )}
    </>
  )

  return message.tone === 'warning' ? (
    <FormAlert variant="warning">{content}</FormAlert>
  ) : (
    <p className="text-sm text-muted-foreground">{content}</p>
  )
}

function MessageLink({ link }: { link: NonNullable<GoogleSourceMessage['link']> }) {
  const className = 'font-medium underline underline-offset-4 hover:no-underline'
  return link.viaServer ? (
    <a href={link.href} className={className}>
      {link.label}
    </a>
  ) : (
    <Link to={link.href} className={className}>
      {link.label}
    </Link>
  )
}
