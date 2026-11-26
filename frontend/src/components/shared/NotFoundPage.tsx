import { SearchX } from 'lucide-react'
import { MessagePage } from './MessagePage'

/** Nepostojeća adresa. */
export function NotFoundPage() {
  return (
    <div className="p-8">
      <MessagePage
        icon={SearchX}
        title="Stranica ne postoji"
        message="Provjeri adresu ili se vrati na početnu."
        action={{ to: '/', label: 'Na početnu' }}
      />
    </div>
  )
}
