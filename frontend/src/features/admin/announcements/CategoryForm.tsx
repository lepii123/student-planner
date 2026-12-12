import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { FormAlert } from '@/components/shared/FormAlert'
import { FormField } from '@/components/shared/FormField'
import { Button } from '@/components/ui/button'
import type { AdminCategory } from './adminAnnouncementsApi'
import { saveCategoryError } from './announcementErrors'
import { categorySchema, type CategoryFormValues } from './announcementSchema'
import { useCategoryMutations } from './useCategoryMutations'

type CategoryFormProps = {
  /** Postojeća kategorija za preimenovanje; bez nje se dodaje nova. */
  category?: AdminCategory
  onDone: () => void
}

/** Forma kategorije: samo naziv (D48); jedinstvenost provjerava backend. */
export function CategoryForm({ category, onDone }: CategoryFormProps) {
  const { create, rename } = useCategoryMutations()
  const [formError, setFormError] = useState<string>()
  const isSaving = create.isPending || rename.isPending

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<CategoryFormValues>({
    resolver: zodResolver(categorySchema),
    defaultValues: { name: category?.name ?? '' },
  })

  const onSubmit = handleSubmit(({ name }) => {
    setFormError(undefined)
    const options = {
      onSuccess: onDone,
      onError: (error: Error) => {
        const result = saveCategoryError(error)
        if (result.field) setError(result.field, { message: result.message })
        else setFormError(result.message)
      },
    }
    if (category) rename.mutate({ id: category.id, name }, options)
    else create.mutate(name, options)
  })

  return (
    <form onSubmit={onSubmit} noValidate className="flex flex-col gap-4">
      {formError && <FormAlert variant="error">{formError}</FormAlert>}
      <FormField
        id="category-name"
        label="Naziv"
        placeholder="npr. Ispiti"
        error={errors.name?.message}
        {...register('name')}
      />
      <div className="flex justify-end gap-2 pt-2">
        <Button type="button" variant="outline" onClick={onDone}>
          Odustani
        </Button>
        <Button type="submit" disabled={isSaving}>
          {isSaving ? 'Spremam…' : 'Spremi'}
        </Button>
      </div>
    </form>
  )
}
