import { useQuery } from '@tanstack/react-query'
import { getHealth } from './getHealth'

/** Stanje API-ja i baze. TanStack Query sam vodi učitavanje, grešku i cache. */
export function useHealth() {
  return useQuery({
    queryKey: ['health'],
    queryFn: getHealth,
    retry: false, // greška se prikaže odmah; korisnik može ručno pokušati ponovno
  })
}
