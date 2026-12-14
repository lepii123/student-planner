import { Link } from 'react-router'
import { FormAlert } from '@/components/shared/FormAlert'
import type { GoogleSourceStatus } from './calendarApi'
import { googleSourceMessage, type GoogleSourceMessage } from './googleSource'

/**
 * Poruka iznad kalendara o Google izvoru (11.5, D60): žuta kad veza treba ponovno povezivanje ili
 * Google ne odgovara, diskretan sivi redak kad račun nije povezan. Kalendar radi u svakom slučaju.
 */
export function GoogleSourceNotice({ status }: { status: GoogleSourceStatus }) {
  const message = googleSourceMessage(status)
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
