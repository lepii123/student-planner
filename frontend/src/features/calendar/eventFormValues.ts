import type { EventFormValues } from './eventSchema'
import type { CalendarEvent, SaveEventRequest } from './eventsApi'
import { fromUtcIso, toUtcIso, type LocalSlot } from './eventTimes'

/** Što forma uređuje: postojeći događaj ili novi u odabranom terminu (nikad oboje). */
export type EventFormSource = { event: CalendarEvent } | { slot: LocalSlot }

/** Početne vrijednosti: postojeći događaj (UTC → lokalno) ili novi u odabranom terminu. */
export function eventFormDefaults(source: EventFormSource): EventFormValues {
  if ('slot' in source) {
    return {
      title: '',
      description: '',
      category: 'personal',
      courseId: '',
      location: '',
      ...source.slot,
    }
  }
  const { event } = source
  const start = fromUtcIso(event.startAtUtc)
  const end = fromUtcIso(event.endAtUtc)
  return {
    title: event.title,
    description: event.description ?? '',
    category: event.category,
    courseId: event.courseId === null ? '' : String(event.courseId),
    location: event.location ?? '',
    startDate: start.date,
    startTime: start.time,
    endDate: end.date,
    endTime: end.time,
  }
}

/** Forma → tijelo POST/PUT: prazno postaje null, lokalno vrijeme UTC s oznakom zone (D42). */
export function toSaveEventRequest(values: EventFormValues): SaveEventRequest {
  return {
    title: values.title,
    description: values.description === '' ? null : values.description,
    category: values.category,
    startAtUtc: toUtcIso(values.startDate, values.startTime),
    endAtUtc: toUtcIso(values.endDate, values.endTime),
    courseId: values.courseId === '' ? null : Number(values.courseId),
    location: values.location === '' ? null : values.location,
  }
}
