import { useMutation } from '@tanstack/react-query'
import { ApiError } from '@/lib/apiClient'
import { logout } from './authApi'

/**
 * Ponovno učitavanje na /login briše SVE iz memorije preglednika (cache s podacima korisnika,
 * zapamćenu stranicu za povratak), pa ništa od prethodnog korisnika ne ostaje i nema ovisnosti
 * o redoslijedu osvježavanja komponenata (D26).
 */
function reloadOnLoginPage() {
  window.location.replace('/login')
}

/**
 * Odjava. Stranica se ponovno učitava samo kad je kolačić stvarno obrisan (uspjeh) ili ga ionako
 * više nema (401 — sesija je već istekla). Kod drugih grešaka (mreža, 500) kolačić je i dalje
 * valjan, pa se korisniku NE smije pokazati da je odjavljen: UserMenu prikazuje grešku.
 * Callbackovi su na razini hooka, pa se izvrše i ako se izbornik u međuvremenu ukloni.
 */
export function useLogout() {
  return useMutation({
    mutationFn: logout,
    onSuccess: reloadOnLoginPage,
    onError: (error) => {
      if (error instanceof ApiError && error.status === 401) {
        reloadOnLoginPage()
      }
    },
  })
}
