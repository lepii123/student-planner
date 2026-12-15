import { useMutation } from '@tanstack/react-query'
import { changePassword } from '@/features/auth/authApi'
import { PASSWORD_CHANGED_PARAM } from '@/features/auth/passwordChanged'

/**
 * Promjena lozinke (D65). Server je već odjavio korisnika, pa se, kao kod odjave (D26), stranica
 * ponovno učitava na prijavi: iz memorije preglednika nestaje sve od ove sesije.
 */
export function useChangePassword() {
  return useMutation({
    mutationFn: changePassword,
    onSuccess: () =>
      window.location.replace(
        `/login?${PASSWORD_CHANGED_PARAM.name}=${PASSWORD_CHANGED_PARAM.value}`,
      ),
  })
}
