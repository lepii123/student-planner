import { useLocation } from 'react-router'
import { readStateString } from './locationState'

/** Kamo vodi poveznica "natrag" na stranici detalja i kako se zove. */
export type BackTarget = { to: string; label: string }

/**
 * Stanje za navigate/Link kad stranica detalja treba vratiti odakle se došlo, npr.
 * navigate('/app/tasks/5', { state: backState('/app/calendar', 'Kalendar') }).
 */
export function backState(to: string, label: string): BackState {
  return { backTo: to, backLabel: label }
}

/** Router stanje koje čita useBackTarget. */
export type BackState = { backTo: string; backLabel: string }

/**
 * Povratak koji je postavila prethodna stranica (backState), inače zadani (npr. popis zadataka).
 * Prihvaća samo adrese unutar aplikacije ("/app", "/app/…" ili "/admin/…"), jer state može biti bilo što.
 */
export function useBackTarget(fallback: BackTarget): BackTarget {
  const { state } = useLocation()
  const to = readStateString(state, 'backTo')
  const label = readStateString(state, 'backLabel')
  return to !== undefined && isAppPath(to) && label ? { to, label } : fallback
}

/** "/app", "/app/…" ili "/admin/…" (ne "/application", "//vanjski.hr" ni puna adresa). */
export function isAppPath(path: string): boolean {
  return path === '/app' || path.startsWith('/app/') || path.startsWith('/admin/')
}
