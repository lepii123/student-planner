import { Hourglass } from 'lucide-react'
import { MessagePage } from './MessagePage'

/** Privremena stranica za dijelove aplikacije koji još nisu napravljeni. */
export function ComingSoonPage({ title }: { title: string }) {
  return <MessagePage icon={Hourglass} title={title} message="Ova stranica dolazi uskoro." />
}
