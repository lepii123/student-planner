import { useMutation } from '@tanstack/react-query'
import { register } from './authApi'

/** Registracija. Ne prijavljuje korisnika (backend, PLAN 2.1) — nakon nje slijedi prijava. */
export function useRegister() {
  return useMutation({ mutationFn: register })
}
