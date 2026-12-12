import { zodResolver } from '@hookform/resolvers/zod'
import { useEffect, useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { FieldShell } from '@/components/shared/FieldShell'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { SelectField } from '@/components/shared/SelectField'
import { Button } from '@/components/ui/button'
import { Textarea } from '@/components/ui/textarea'
import { describedById } from '@/lib/fieldIds'
import type { AdminAnnouncement, AdminCategory } from './adminAnnouncementsApi'
import { saveAnnouncementError } from './announcementErrors'
import {
  announcementSchema,
  CONTENT_MAX_LENGTH,
  SUMMARY_MAX_LENGTH,
  type AnnouncementFormValues,
} from './announcementSchema'
import { useAdminAnnouncementMutations } from './useAdminAnnouncementMutations'

type AnnouncementFormProps = {
  /** Postojeća obavijest; bez nje forma stvara novu skicu. */
  announcement?: AdminAnnouncement
  categories: AdminCategory[]
  onSaved: (saved: AdminAnnouncement) => void
  onCancel: () => void
  /** Javlja ima li nespremljenih promjena (objava tada čeka spremanje). */
  onDirtyChange?: (dirty: boolean) => void
}

function toFormValues(announcement?: AdminAnnouncement): AnnouncementFormValues {
  return {
    title: announcement?.title ?? '',
    categoryId: announcement ? String(announcement.categoryId) : '',
    summary: announcement?.summary ?? '',
    content: announcement?.content ?? '',
  }
}

/**
 * Forma obavijesti: naslov, kategorija, sažetak i sadržaj (običan tekst, D49). Status se ovdje
 * ne mijenja: nova obavijest je skica, a objava i povlačenje su zasebni gumbi (D50, D52).
 */
export function AnnouncementForm({
  announcement,
  categories,
  onSaved,
  onCancel,
  onDirtyChange,
}: AnnouncementFormProps) {
  const { create, update } = useAdminAnnouncementMutations()
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || update.isPending

  const {
    control,
    register,
    handleSubmit,
    reset,
    setError,
    formState: { errors, isDirty },
  } = useForm<AnnouncementFormValues>({
    resolver: zodResolver(announcementSchema),
    defaultValues: toFormValues(announcement),
  })

  useEffect(() => onDirtyChange?.(isDirty), [isDirty, onDirtyChange])

  const summaryLength = useWatch({ control, name: 'summary' }).length
  const contentLength = useWatch({ control, name: 'content' }).length

  const onSubmit = handleSubmit((values) => {
    setFormError(undefined)
    const request = { ...values, categoryId: Number(values.categoryId) }
    const options = {
      onSuccess: (saved: AdminAnnouncement) => {
        // Forma sada odgovara spremljenom stanju (npr. bez razmaka na rubovima), pa nije "prljava".
        reset(toFormValues(saved))
        onSaved(saved)
      },
      onError: (error: Error) => {
        const result = saveAnnouncementError(error)
        if (result.field) setError(result.field, { message: result.message })
        else setFormError(result.message)
      },
    }

    if (announcement) {
      update.mutate({ id: announcement.id, request }, options)
    } else {
      create.mutate(request, options)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}

      <FormField
        id="announcement-title"
        label="Naslov"
        placeholder="npr. Upisi u ljetni semestar"
        error={errors.title?.message}
        {...register('title')}
      />

      <Controller
        control={control}
        name="categoryId"
        render={({ field }) => (
          <SelectField
            id="announcement-category"
            label="Kategorija"
            value={field.value}
            onChange={field.onChange}
            options={categories.map((category) => ({
              value: String(category.id),
              label: category.name,
            }))}
            error={errors.categoryId?.message}
            placeholder="Odaberi kategoriju"
          />
        )}
      />

      <FieldShell
        id="announcement-summary"
        label="Sažetak (prikazuje se na popisu i dashboardu)"
        error={errors.summary?.message}
        hint={`${summaryLength} / ${SUMMARY_MAX_LENGTH} znakova`}
      >
        <Textarea
          id="announcement-summary"
          rows={2}
          aria-invalid={errors.summary ? true : undefined}
          aria-describedby={describedById('announcement-summary')}
          {...register('summary')}
        />
      </FieldShell>

      <FieldShell
        id="announcement-content"
        label="Sadržaj (običan tekst; prelasci redova se čuvaju)"
        error={errors.content?.message}
        hint={`${contentLength.toLocaleString('hr-HR')} / ${CONTENT_MAX_LENGTH.toLocaleString('hr-HR')} znakova`}
      >
        <Textarea
          id="announcement-content"
          rows={14}
          aria-invalid={errors.content ? true : undefined}
          aria-describedby={describedById('announcement-content')}
          {...register('content')}
        />
      </FieldShell>

      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="outline" onClick={onCancel}>
          Odustani
        </Button>
        <Button type="submit" disabled={isSaving}>
          {isSaving ? 'Spremam…' : announcement ? 'Spremi promjene' : 'Spremi kao skicu'}
        </Button>
      </div>
    </form>
  )
}
