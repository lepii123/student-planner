import { CalendarClock, ExternalLink, MapPin } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { CalendarItem } from './calendarApi'
import { itemTitle } from './calendarItems'
import { googleEventLink, googleEventWhen } from './googleEventFormat'

type GoogleEventDialogProps = {
  open: boolean
  /** Zadnja kliknuta Google stavka; ostaje i dok se prozor zatvara, da animacija ne bude prazna. */
  item: CalendarItem | null
  onClose: () => void
}

/** Detalji Google događaja, samo za čitanje (11.2, D60); uređuje se u Google Calendaru. */
export function GoogleEventDialog({ open, item, onClose }: GoogleEventDialogProps) {
  const link = item && googleEventLink(item)

  return (
    <Dialog open={open} onOpenChange={(next) => !next && onClose()}>
      <DialogContent className="sm:max-w-md">
        {item && (
          <>
            <DialogHeader>
              <DialogTitle>{itemTitle(item)}</DialogTitle>
              <DialogDescription>Google Calendar · samo za čitanje</DialogDescription>
            </DialogHeader>
            <dl className="flex flex-col gap-2 text-sm">
              <div className="flex items-start gap-2">
                <dt>
                  <CalendarClock className="mt-0.5 size-4 text-muted-foreground" aria-hidden />
                  <span className="sr-only">Vrijeme</span>
                </dt>
                <dd>{googleEventWhen(item)}</dd>
              </div>
              {item.location && (
                <div className="flex items-start gap-2">
                  <dt>
                    <MapPin className="mt-0.5 size-4 text-muted-foreground" aria-hidden />
                    <span className="sr-only">Mjesto</span>
                  </dt>
                  <dd className="break-words">{item.location}</dd>
                </div>
              )}
            </dl>
            {link && (
              <DialogFooter>
                <Button asChild>
                  <a href={link} target="_blank" rel="noopener noreferrer">
                    <ExternalLink data-icon="inline-start" />
                    Otvori u Google Calendaru
                  </a>
                </Button>
              </DialogFooter>
            )}
          </>
        )}
      </DialogContent>
    </Dialog>
  )
}
