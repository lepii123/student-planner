import { Plus } from 'lucide-react'
import { useState } from 'react'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { Button } from '@/components/ui/button'
import { Card, CardAction, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import type { AdminCategory } from './adminAnnouncementsApi'
import { deleteCategoryError } from './announcementErrors'
import { CategoryFormDialog } from './CategoryFormDialog'
import { CategoryRow } from './CategoryRow'
import { useAdminCategories } from './useAdminAnnouncements'
import { useCategoryMutations } from './useCategoryMutations'

/**
 * Kartica kategorija uz CMS popis (D52): dodavanje, preimenovanje i brisanje prazne kategorije.
 * Kategorija ostaje zapamćena i dok se prozor zatvara (animacija), pa tekst ne "preskoči".
 */
export function CategoryManager() {
  const categoriesQuery = useAdminCategories()
  const { remove } = useCategoryMutations()
  const [form, setForm] = useState<{ open: boolean; category?: AdminCategory }>({ open: false })
  const [toDelete, setToDelete] = useState<{ open: boolean; category: AdminCategory }>()
  const [error, setError] = useState<string>()

  const openForm = (category?: AdminCategory) => {
    setError(undefined)
    setForm({ open: true, category })
  }
  const askDelete = (category: AdminCategory) => {
    setError(undefined)
    setToDelete({ open: true, category })
  }
  const deleteConfirmed = () => {
    if (!toDelete) return
    remove.mutate(toDelete.category.id, {
      onError: (deleteError) => setError(deleteCategoryError(deleteError)),
    })
  }

  return (
    <Card className="shadow-sm ring-0">
      <CardHeader>
        <CardTitle>
          <h2>Kategorije</h2>
        </CardTitle>
        <CardAction>
          <Button size="sm" variant="outline" onClick={() => openForm()}>
            <Plus data-icon="inline-start" />
            Dodaj
          </Button>
        </CardAction>
      </CardHeader>
      <CardContent className="flex flex-col gap-3">
        {error && <FormAlert variant="error">{error}</FormAlert>}
        {categoriesQuery.isPending ? (
          <PageLoader fullScreen={false} />
        ) : categoriesQuery.isError ? (
          <div role="alert" className="flex flex-col items-start gap-2 text-sm">
            <p className="text-muted-foreground">Kategorije nije moguće učitati.</p>
            <Button size="sm" variant="outline" onClick={() => categoriesQuery.refetch()}>
              Pokušaj ponovno
            </Button>
          </div>
        ) : categoriesQuery.data.length === 0 ? (
          <div className="flex flex-col items-start gap-2 text-sm">
            <p className="text-muted-foreground">
              Još nema kategorija. Svaka obavijest pripada jednoj kategoriji.
            </p>
            <Button size="sm" onClick={() => openForm()}>
              Dodaj kategoriju
            </Button>
          </div>
        ) : (
          <ul className="text-sm">
            {categoriesQuery.data.map((category) => (
              <CategoryRow
                key={category.id}
                category={category}
                busy={remove.isPending && remove.variables === category.id}
                onRename={() => openForm(category)}
                onDelete={() => askDelete(category)}
              />
            ))}
          </ul>
        )}
      </CardContent>

      <CategoryFormDialog
        open={form.open}
        category={form.category}
        onOpenChange={(open) => setForm((previous) => ({ ...previous, open }))}
      />
      <ConfirmDialog
        open={toDelete?.open ?? false}
        onOpenChange={(open) => setToDelete((previous) => previous && { ...previous, open })}
        title="Obrisati kategoriju?"
        description={
          toDelete
            ? `Kategorija „${toDelete.category.name}“ nema obavijesti i trajno će se obrisati.`
            : ''
        }
        confirmLabel="Obriši"
        destructive
        onConfirm={deleteConfirmed}
      />
    </Card>
  )
}
