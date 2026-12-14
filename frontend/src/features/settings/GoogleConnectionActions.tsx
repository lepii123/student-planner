import { useState } from 'react'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { Button } from '@/components/ui/button'
import type { GoogleActions } from './googleActions'
import { GOOGLE_CONNECT_URL } from './googleApi'

type GoogleConnectionActionsProps = {
  actions: GoogleActions
  disconnecting: boolean
  onDisconnect: () => void
}

/**
 * Gumbi kartice (koji, odlučuje googleActions): "Poveži" je obična poveznica (preglednik mora
 * otići na Google i vratiti se, D56), "Odspoji" traži potvrdu (D59).
 */
export function GoogleConnectionActions({
  actions,
  disconnecting,
  onDisconnect,
}: GoogleConnectionActionsProps) {
  const [confirmOpen, setConfirmOpen] = useState(false)

  if (!actions.connect && !actions.disconnect) {
    return null
  }

  return (
    <div className="flex gap-2">
      {actions.connect && (
        <Button asChild>
          <a href={GOOGLE_CONNECT_URL}>
            {actions.connect === 'reconnect' ? 'Ponovno poveži' : 'Poveži Google Calendar'}
          </a>
        </Button>
      )}
      {actions.disconnect && (
        <>
          <Button variant="outline" disabled={disconnecting} onClick={() => setConfirmOpen(true)}>
            Odspoji
          </Button>
          <ConfirmDialog
            open={confirmOpen}
            onOpenChange={setConfirmOpen}
            title="Odspojiti Google Calendar?"
            description="Google događaji više se neće prikazivati u kalendaru. Možeš se ponovno povezati bilo kad."
            confirmLabel="Odspoji"
            onConfirm={onDisconnect}
          />
        </>
      )}
    </div>
  )
}
