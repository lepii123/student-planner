import { ShieldX } from 'lucide-react'
import { MessagePage } from './MessagePage'

/** Prijavljen korisnik bez potrebne uloge (RoleRoute). */
export function ForbiddenPage() {
  return (
    <MessagePage
      icon={ShieldX}
      title="Nemaš pristup"
      message="Ova stranica je dostupna samo korisnicima s drugom ulogom."
      action={{ to: '/app', label: 'Natrag na dashboard' }}
    />
  )
}
