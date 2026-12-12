import { useMutation, useQueryClient } from '@tanstack/react-query'
import { announcementsQueryKey } from '@/features/announcements/useAnnouncements'
import { dashboardQueryKey } from '@/features/dashboard/useDashboard'
import {
  createAnnouncement,
  deleteAnnouncement,
  deleteAnnouncementImage,
  publishAnnouncement,
  updateAnnouncement,
  uploadAnnouncementImage,
  withdrawAnnouncement,
  type AdminAnnouncement,
  type SaveAnnouncementRequest,
} from './adminAnnouncementsApi'
import { adminAnnouncementsQueryKey } from './useAdminAnnouncements'

/**
 * Promjene obavijesti u CMS-u. Nakon svake se osvježavaju CMS (popis, detalj i broj obavijesti
 * po kategoriji), čitanje obavijesti i dashboard (traka najnovije obavijesti, D50).
 * Odgovor servera se odmah upisuje u cache detalja, pa uređivanje bez čekanja prikazuje novi status
 * (i nova obavijest se otvori bez ponovnog dohvata).
 * Objava i povlačenje osvježavaju i nakon greške: 409 znači da se status u međuvremenu promijenio
 * (npr. u drugoj kartici), pa se prikaže stvarno stanje. Mutacija ostaje "u tijeku" dok osvježavanje
 * ne završi, pa gumbi u popisu ne nude stari prijelaz.
 */
export function useAdminAnnouncementMutations() {
  const queryClient = useQueryClient()
  const refresh = () =>
    Promise.all([
      queryClient.invalidateQueries({ queryKey: adminAnnouncementsQueryKey }),
      queryClient.invalidateQueries({ queryKey: announcementsQueryKey }),
      queryClient.invalidateQueries({ queryKey: dashboardQueryKey }),
    ])
  const saveToCache = (saved: AdminAnnouncement) =>
    queryClient.setQueryData([...adminAnnouncementsQueryKey, 'detail', saved.id], saved)
  const onSaved = (saved: AdminAnnouncement) => {
    saveToCache(saved)
    void refresh()
  }

  return {
    create: useMutation({
      mutationFn: (request: SaveAnnouncementRequest) => createAnnouncement(request),
      onSuccess: onSaved,
    }),
    update: useMutation({
      mutationFn: ({ id, request }: { id: number; request: SaveAnnouncementRequest }) =>
        updateAnnouncement(id, request),
      onSuccess: onSaved,
    }),
    remove: useMutation({
      mutationFn: deleteAnnouncement,
      onSuccess: (_, id) => {
        // Obrisana obavijest se odmah makne iz cachea, da je osvježavanje ne pokuša dohvatiti (404).
        queryClient.removeQueries({ queryKey: [...adminAnnouncementsQueryKey, 'detail', id] })
        // Čeka se osvježeni popis, da obrisani red ne ostane nakratko s izbornikom.
        return refresh()
      },
    }),
    publish: useMutation({
      mutationFn: publishAnnouncement,
      onSuccess: saveToCache,
      onSettled: refresh,
    }),
    uploadImage: useMutation({
      mutationFn: ({ id, file }: { id: number; file: File }) => uploadAnnouncementImage(id, file),
      onSuccess: onSaved,
    }),
    removeImage: useMutation({
      mutationFn: deleteAnnouncementImage,
      onSuccess: (_, id) => {
        // Uređivanje odmah prikazuje stanje bez slike (kao upload), pa se osvježava ostalo.
        queryClient.setQueryData<AdminAnnouncement>(
          [...adminAnnouncementsQueryKey, 'detail', id],
          (old) => old && { ...old, imageUrl: null },
        )
        return refresh()
      },
    }),
    withdraw: useMutation({
      mutationFn: withdrawAnnouncement,
      onSuccess: saveToCache,
      onSettled: refresh,
    }),
  }
}
