import { useQueryClient } from '@tanstack/react-query'
import { useEffect } from 'react'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { useCourses } from '@/features/courses/useCourses'
import { ApiError } from '@/lib/apiClient'
import { EventForm } from './EventForm'
import type { EventDialogTarget } from './EventFormDialog'
import { calendarQueryKey } from './useCalendar'
import { useEvent } from './useEvents'

type EventFormLoaderProps = {
  target: EventDialogTarget
  onDone: () => void
  onCancel: () => void
}

/**
 * Učita što forma treba: kolegije i, za izmjenu, cijeli događaj (stavka kalendara nema opis).
 * Obrisan događaj (404) se ne može "pokušati ponovno".
 */
export function EventFormLoader({ target, onDone, onCancel }: EventFormLoaderProps) {
  const queryClient = useQueryClient()
  const courses = useCourses()
  const eventId = 'eventId' in target ? target.eventId : undefined
  const event = useEvent(eventId ?? 0, eventId !== undefined)
  const eventGone = event.error instanceof ApiError && event.error.status === 404

  // Događaj je obrisan drugdje (npr. u drugoj kartici): kalendar koji ga prikazuje je zastario.
  useEffect(() => {
    if (eventGone) {
      void queryClient.invalidateQueries({ queryKey: calendarQueryKey })
    }
  }, [eventGone, queryClient])

  if (eventGone) {
    return <FormAlert variant="error">Događaj više ne postoji. Možda je obrisan.</FormAlert>
  }
  if (event.isError) {
    return <ErrorState message="Događaj nije moguće učitati." onRetry={() => event.refetch()} />
  }
  if (courses.isError) {
    return <ErrorState message="Kolegije nije moguće učitati." onRetry={() => courses.refetch()} />
  }
  if (courses.isPending) {
    return <PageLoader fullScreen={false} />
  }

  // Novi sadržaj = nova forma (key), i kad se prozor ponovno otvori prije kraja animacije zatvaranja.
  const formKey = JSON.stringify(target)
  if ('slot' in target) {
    return (
      <EventForm
        key={formKey}
        source={{ slot: target.slot }}
        courses={courses.data}
        onDone={onDone}
        onCancel={onCancel}
      />
    )
  }
  if (event.isPending) {
    return <PageLoader fullScreen={false} />
  }
  return (
    <EventForm
      key={formKey}
      source={{ event: event.data }}
      courses={courses.data}
      onDone={onDone}
      onCancel={onCancel}
    />
  )
}
