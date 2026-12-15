import type { DatesSetArg, EventClickArg, EventContentArg, DateSelectArg } from '@fullcalendar/core'
import hrLocale from '@fullcalendar/core/locales/hr'
import dayGridPlugin from '@fullcalendar/daygrid'
import interactionPlugin from '@fullcalendar/interaction'
import FullCalendar from '@fullcalendar/react'
import timeGridPlugin from '@fullcalendar/timegrid'
import { LoaderCircle, Plus, RefreshCw } from 'lucide-react'
import { useMemo, useState } from 'react'
import { useNavigate } from 'react-router'
import { FormAlert } from '@/components/shared/FormAlert'
import { Button } from '@/components/ui/button'
import { backState } from '@/lib/backTarget'
import { toIsoDate } from '@/lib/dates'
import type { CalendarItem, CalendarRange } from './calendarApi'
import { CalendarItemContent } from './CalendarItemContent'
import { itemLink, toEventInput } from './calendarItems'
import { EventFormDialog, type EventDialogTarget } from './EventFormDialog'
import { GoogleEventDialog } from './GoogleEventDialog'
import { GoogleSourceNotice } from './GoogleSourceNotice'
import { defaultSlot, slotFromSelection } from './eventTimes'
import { useCalendar } from './useCalendar'

const TIME_FORMAT = { hour: '2-digit', minute: '2-digit', hour12: false } as const
// Izvan komponente: isti objekt pri svakom renderu, pa FullCalendar ne mora ništa ponovno postavljati.
const PLUGINS = [timeGridPlugin, dayGridPlugin, interactionPlugin]
const HEADER_TOOLBAR = {
  left: 'prev,next today',
  center: 'title',
  right: 'timeGridDay,timeGridWeek,dayGridMonth', // dan, tjedan, mjesec (O8); natpisi iz hr lokala
}
/** Stranica zadatka ili kolegija otvorena iz kalendara vraća se ovamo (BackLink). */
const BACK_TO_CALENDAR = backState('/app/calendar', 'Kalendar')

/**
 * Kalendar (PLAN 6.4, 4.3): događaji, rokovi, predavanja i Google iz GET /calendar (D43, D60).
 * Klik ili povlačenje po praznom terminu otvara novi događaj; klik na stavku otvara događaj (forma),
 * zadatak, kolegij ili detalje Google događaja. Prikaz je u zoni preglednika, tjedan od ponedjeljka (6.5).
 */
export function CalendarPage() {
  const navigate = useNavigate()
  const [range, setRange] = useState<CalendarRange | null>(null)
  const [dialogOpen, setDialogOpen] = useState(false)
  const [dialogTarget, setDialogTarget] = useState<EventDialogTarget>(() => ({
    slot: defaultSlot(new Date()),
  }))
  const [googleItem, setGoogleItem] = useState<CalendarItem | null>(null)
  const [googleOpen, setGoogleOpen] = useState(false)
  const calendar = useCalendar(range)
  const events = useMemo(() => calendar.data?.items.map(toEventInput) ?? [], [calendar.data])
  const isEmpty = calendar.isSuccess && !calendar.isPlaceholderData && events.length === 0

  // FullCalendar javi prikazani raspon (i nakon "Danas", strelica, promjene prikaza).
  const changeRange = ({ start, end }: DatesSetArg) => {
    const next = { from: toIsoDate(start), to: toIsoDate(end) }
    setRange((current) => (current?.from === next.from && current.to === next.to ? current : next))
  }

  const openDialog = (target: EventDialogTarget) => {
    setDialogTarget(target)
    setDialogOpen(true)
  }

  const select = ({ start, end, allDay, view }: DateSelectArg) => {
    view.calendar.unselect()
    openDialog({ slot: slotFromSelection(start, end, allDay) })
  }

  const click = ({ event, jsEvent }: EventClickArg) => {
    jsEvent.preventDefault()
    const item = event.extendedProps.item as CalendarItem
    if (item.source === 'event' && item.sourceId !== null) {
      openDialog({ eventId: item.sourceId })
      return
    }
    if (item.source === 'google') {
      setGoogleItem(item)
      setGoogleOpen(true)
      return
    }
    const link = itemLink(item)
    if (link) {
      navigate(link, { state: BACK_TO_CALENDAR })
    }
  }

  const renderItem = ({ event, timeText }: EventContentArg) => (
    <CalendarItemContent
      item={event.extendedProps.item as CalendarItem}
      title={event.title}
      timeText={timeText}
    />
  )

  return (
    <div className="flex flex-col gap-4">
      <div className="flex items-center justify-between gap-4">
        <div className="flex items-center gap-3">
          <h1 className="text-2xl font-semibold">Kalendar</h1>
          {calendar.isFetching && (
            <span role="status" className="flex items-center gap-1 text-sm text-muted-foreground">
              <LoaderCircle className="size-4 animate-spin" aria-hidden />
              Učitavanje…
            </span>
          )}
        </div>
        <Button onClick={() => openDialog({ slot: defaultSlot(new Date()) })}>
          <Plus data-icon="inline-start" />
          Novi događaj
        </Button>
      </div>

      {calendar.isError && (
        <div className="flex items-center gap-3">
          <FormAlert variant="error">Kalendar nije moguće učitati.</FormAlert>
          <Button variant="outline" size="sm" onClick={() => calendar.refetch()}>
            <RefreshCw data-icon="inline-start" />
            Pokušaj ponovno
          </Button>
        </div>
      )}
      {/* Kod greške (i pozadinskog osvježavanja) vidi se samo crvena poruka, D60. */}
      {calendar.data && !calendar.isError && (
        <GoogleSourceNotice status={calendar.data.sources.google} />
      )}
      {isEmpty && (
        <p className="text-sm text-muted-foreground">
          U ovom razdoblju nema ničega. Klikni ili povuci po kalendaru za novi događaj.
        </p>
      )}

      <div className="rounded-xl bg-card p-4 shadow-sm">
        <FullCalendar
          plugins={PLUGINS}
          locale={hrLocale}
          firstDay={1}
          initialView="timeGridWeek"
          headerToolbar={HEADER_TOOLBAR}
          navLinks // klik na datum u zaglavlju tjedna ili na broj dana u mjesecu otvara taj dan
          navLinkDayClick="timeGridDay"
          height="calc(100vh - 13rem)"
          scrollTime="07:00:00"
          nowIndicator
          allDayText="Cijeli dan"
          slotLabelFormat={TIME_FORMAT}
          eventTimeFormat={TIME_FORMAT}
          defaultTimedEventDuration="00:30"
          eventDisplay="block"
          dayMaxEvents
          eventInteractive
          selectable
          select={select}
          datesSet={changeRange}
          events={events}
          eventClick={click}
          eventContent={renderItem}
        />
      </div>

      <EventFormDialog
        open={dialogOpen}
        target={dialogTarget}
        onClose={() => setDialogOpen(false)}
      />
      <GoogleEventDialog open={googleOpen} item={googleItem} onClose={() => setGoogleOpen(false)} />
    </div>
  )
}
