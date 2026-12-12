import { useMutation, useQueryClient } from '@tanstack/react-query'
import { announcementsQueryKey } from '@/features/announcements/useAnnouncements'
import { dashboardQueryKey } from '@/features/dashboard/useDashboard'
import { createCategory, deleteCategory, renameCategory } from './adminAnnouncementsApi'
import { adminAnnouncementsQueryKey } from './useAdminAnnouncements'

/**
 * Promjene kategorija. Naziv kategorije prikazuju i CMS popis, obavijesti za čitanje (filtar,
 * kartice) i traka na dashboardu, pa se osvježava sve to.
 */
export function useCategoryMutations() {
  const queryClient = useQueryClient()
  // Vraća Promise: mutacija ostaje "u tijeku" dok se popis ne osvježi (npr. obrisani red ne
  // ostaje nakratko s gumbom Obriši).
  const refresh = () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: adminAnnouncementsQueryKey }),
      queryClient.invalidateQueries({ queryKey: announcementsQueryKey }),
      queryClient.invalidateQueries({ queryKey: dashboardQueryKey }),
    ])

  return {
    create: useMutation({ mutationFn: createCategory, onSuccess: refresh }),
    rename: useMutation({
      mutationFn: ({ id, name }: { id: number; name: string }) => renameCategory(id, name),
      onSuccess: refresh,
    }),
    // 409 (kategorija je u međuvremenu dobila obavijest): osvježi, da se vidi novi broj.
    remove: useMutation({ mutationFn: deleteCategory, onSettled: refresh }),
  }
}
