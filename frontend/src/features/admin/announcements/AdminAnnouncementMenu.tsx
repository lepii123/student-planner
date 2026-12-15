import {
  Eye,
  EyeOff,
  EllipsisVertical,
  ExternalLink,
  FileText,
  Pencil,
  Send,
  Trash2,
} from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import type { AnnouncementStatus } from './adminAnnouncementsApi'

type AdminAnnouncementMenuProps = {
  title: string
  status: AnnouncementStatus
  /** Svoja obavijest ili Admin (D64); inače se nudi samo pregled. */
  canModify: boolean
  busy: boolean
  onEdit: () => void
  onPublish: () => void
  onWithdraw: () => void
  onView: () => void
  onDelete: () => void
}

/**
 * Izbornik „⋮“ u retku CMS popisa. Nudi samo dopuštene prijelaze (D49): skica i povučena se
 * objavljuju, objavljena se povlači. "Pogledaj" postoji samo za objavljenu, jer ostale
 * studenti ne vide (stranica bi dala 404). Za tuđu obavijest Urednik dobiva samo pregled (D64).
 */
export function AdminAnnouncementMenu({
  title,
  status,
  canModify,
  busy,
  onEdit,
  onPublish,
  onWithdraw,
  onView,
  onDelete,
}: AdminAnnouncementMenuProps) {
  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button
          variant="ghost"
          size="icon-sm"
          disabled={busy}
          aria-label={`Radnje za obavijest „${title}“`}
        >
          <EllipsisVertical />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end">
        {canModify ? (
          <DropdownMenuItem onSelect={onEdit}>
            <Pencil aria-hidden />
            Uredi
          </DropdownMenuItem>
        ) : (
          <>
            <DropdownMenuItem onSelect={onEdit}>
              <FileText aria-hidden />
              Pregledaj
            </DropdownMenuItem>
            {status === 'published' && (
              <DropdownMenuItem onSelect={onView}>
                <ExternalLink aria-hidden />
                Pogledaj kao student
              </DropdownMenuItem>
            )}
          </>
        )}
        {canModify && (
          <ModifyItems
            status={status}
            onPublish={onPublish}
            onWithdraw={onWithdraw}
            onView={onView}
            onDelete={onDelete}
          />
        )}
      </DropdownMenuContent>
    </DropdownMenu>
  )
}

type ModifyItemsProps = Pick<
  AdminAnnouncementMenuProps,
  'status' | 'onPublish' | 'onWithdraw' | 'onView' | 'onDelete'
>

/** Radnje nad vlastitom obavijesti (ili bilo kojom za Admina): objava, povlačenje, brisanje. */
function ModifyItems({ status, onPublish, onWithdraw, onView, onDelete }: ModifyItemsProps) {
  return (
    <>
      {status === 'published' ? (
        <>
          <DropdownMenuItem onSelect={onView}>
            <ExternalLink aria-hidden />
            Pogledaj kao student
          </DropdownMenuItem>
          <DropdownMenuItem onSelect={onWithdraw}>
            <EyeOff aria-hidden />
            Povuci
          </DropdownMenuItem>
        </>
      ) : (
        <DropdownMenuItem onSelect={onPublish}>
          {status === 'draft' ? <Send aria-hidden /> : <Eye aria-hidden />}
          {status === 'draft' ? 'Objavi' : 'Ponovno objavi'}
        </DropdownMenuItem>
      )}
      <DropdownMenuSeparator />
      <DropdownMenuItem variant="destructive" onSelect={onDelete}>
        <Trash2 aria-hidden />
        Obriši
      </DropdownMenuItem>
    </>
  )
}
