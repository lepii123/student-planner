import { ImagePlus, Trash2 } from 'lucide-react'
import { useEffect, useRef, useState, type ChangeEvent } from 'react'
import { FormAlert, type Notice } from '@/components/shared/FormAlert'
import { Button } from '@/components/ui/button'
import type { AdminAnnouncement } from './adminAnnouncementsApi'
import { removeImageError, uploadImageError } from './announcementErrors'
import { IMAGE_ACCEPT, imageFileError } from './imageFile'
import { useAdminAnnouncementMutations } from './useAdminAnnouncementMutations'

/**
 * Slika uz obavijest (D53): pregled, odabir/zamjena i uklanjanje. Slika se sprema odmah pri
 * odabiru, neovisno o gumbu "Spremi" forme, jer ima svoj endpoint. alt="" jer je ilustracija uz
 * tekst: sav sadržaj je u tekstu obavijesti.
 */
export function AnnouncementImageField({ announcement }: { announcement: AdminAnnouncement }) {
  const { uploadImage, removeImage } = useAdminAnnouncementMutations()
  const inputRef = useRef<HTMLInputElement>(null)
  const chooseRef = useRef<HTMLButtonElement>(null)
  // Ishod zadnje radnje; uspjeh ima role="status", pa ga čuje i čitač zaslona.
  const [notice, setNotice] = useState<Notice>()
  const busy = uploadImage.isPending || removeImage.isPending

  // Nakon uklanjanja gumb "Ukloni sliku" nestane, pa fokus ide na "Odaberi sliku", da se ne izgubi
  // na početak stranice. Tek kad radnja završi: onemogućen gumb ne može primiti fokus.
  const focusChooseAfterRemove = useRef(false)
  useEffect(() => {
    if (focusChooseAfterRemove.current && !busy) {
      focusChooseAfterRemove.current = false
      chooseRef.current?.focus()
    }
    // notice: poruka o uspjehu se postavlja zajedno sa zastavicom, pa se efekt sigurno izvrši poslije.
  }, [busy, notice])

  const onFileChange = (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0]
    event.target.value = '' // ista datoteka se može odabrati ponovno (npr. nakon greške)
    if (!file) return

    const invalid = imageFileError(file)
    setNotice(invalid ? { variant: 'error', text: invalid } : undefined)
    if (invalid) return
    uploadImage.mutate(
      { id: announcement.id, file },
      {
        onSuccess: () => setNotice({ variant: 'success', text: 'Slika je spremljena.' }),
        onError: (uploadError) =>
          setNotice({ variant: 'error', text: uploadImageError(uploadError) }),
      },
    )
  }

  const onRemove = () => {
    setNotice(undefined)
    // Uklanjanje je bez potvrde: slika se može ponovno dodati.
    removeImage.mutate(announcement.id, {
      onSuccess: () => {
        focusChooseAfterRemove.current = true
        setNotice({ variant: 'success', text: 'Slika je uklonjena.' })
      },
      onError: (removeError) =>
        setNotice({ variant: 'error', text: removeImageError(removeError) }),
    })
  }

  return (
    <section aria-labelledby="announcement-image-title" className="flex flex-col gap-3">
      <div className="flex flex-col gap-0.5">
        <h2 id="announcement-image-title" className="text-sm font-medium">
          Slika (neobavezno)
        </h2>
        <p className="text-xs text-muted-foreground">
          JPEG, PNG ili WebP do 2 MB. Sprema se odmah, a prikazuje se iznad teksta obavijesti.
        </p>
      </div>

      {notice && <FormAlert variant={notice.variant}>{notice.text}</FormAlert>}

      {announcement.imageUrl && (
        <img
          src={announcement.imageUrl}
          alt=""
          className="max-h-60 w-fit max-w-full rounded-lg border object-contain"
        />
      )}

      <div className="flex gap-2">
        <input
          ref={inputRef}
          type="file"
          accept={IMAGE_ACCEPT}
          className="hidden"
          tabIndex={-1}
          aria-hidden
          onChange={onFileChange}
        />
        <Button
          ref={chooseRef}
          type="button"
          variant="outline"
          disabled={busy}
          onClick={() => inputRef.current?.click()}
        >
          <ImagePlus data-icon="inline-start" />
          {uploadImage.isPending
            ? 'Šaljem sliku…'
            : announcement.imageUrl
              ? 'Zamijeni sliku'
              : 'Odaberi sliku'}
        </Button>
        {announcement.imageUrl && (
          <Button type="button" variant="ghost" disabled={busy} onClick={onRemove}>
            <Trash2 data-icon="inline-start" />
            Ukloni sliku
          </Button>
        )}
      </div>
    </section>
  )
}
