import { ApiError } from '@/lib/apiClient'
import { MAX_SUBTASKS, SUBTASK_TITLE_MAX } from './taskSchema'

/** Greška promjene podzadatka → hrvatska poruka prema statusu odgovora (D19). */
export function subtaskErrorMessage(error: Error): string {
  if (error instanceof ApiError) {
    if (error.status === 409) return `Zadatak može imati najviše ${MAX_SUBTASKS} podzadataka.`
    if (error.status === 404) return 'Podzadatak više ne postoji. Popis je osvježen.'
    if (error.status === 400) return `Naziv nije ispravan (1 do ${SUBTASK_TITLE_MAX} znakova).`
  }
  return 'Promjena nije uspjela. Pokušaj ponovno.'
}
