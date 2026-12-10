import { Trash2 } from 'lucide-react'
import { useState } from 'react'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { Button } from '@/components/ui/button'

type EventDeleteButtonProps = {
  title: string
  isDeleting: boolean
  disabled: boolean
  onConfirm: () => void
}

/** Gumb za brisanje događaja uz potvrdu (6.5). Samo brisanje i greške radi forma. */
export function EventDeleteButton({
  title,
  isDeleting,
  disabled,
  onConfirm,
}: EventDeleteButtonProps) {
  const [confirmOpen, setConfirmOpen] = useState(false)

  return (
    <>
      <Button
        type="button"
        variant="ghost"
        className="text-destructive hover:text-destructive"
        disabled={disabled || isDeleting}
        onClick={() => setConfirmOpen(true)}
      >
        <Trash2 data-icon="inline-start" />
        {isDeleting ? 'Brišem…' : 'Obriši'}
      </Button>
      <ConfirmDialog
        open={confirmOpen}
        onOpenChange={setConfirmOpen}
        title="Obrisati događaj?"
        description={`„${title}“ će biti trajno obrisan.`}
        confirmLabel="Obriši"
        destructive
        onConfirm={onConfirm}
      />
    </>
  )
}
