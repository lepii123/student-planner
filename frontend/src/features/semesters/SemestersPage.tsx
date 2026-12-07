import { CalendarRange, Plus } from 'lucide-react'
import { useState } from 'react'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { EmptyState } from '@/components/shared/EmptyState'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { PageLoader } from '@/components/shared/PageLoader'
import { Button } from '@/components/ui/button'
import { CourseFormDialog } from '@/features/courses/CourseFormDialog'
import type { Course } from '@/features/courses/coursesApi'
import { useCourses } from '@/features/courses/useCourses'
import { SemesterCard } from './SemesterCard'
import { semesterDeleteText } from './semesterDeleteText'
import { SemesterFormDialog } from './SemesterFormDialog'
import type { Semester } from './semestersApi'
import { useSemesterMutations } from './useSemesterMutations'
import { useSemesters } from './useSemesters'

/**
 * Semestri i kolegiji (PLAN 6.4): "Tekući i nadolazeći" te "Završeni", s kolegijima unutar
 * svakog semestra. Status računa backend iz datuma (D32); završeni ostaju zbog ocjena (7.7).
 */
export function SemestersPage() {
  const semestersQuery = useSemesters()
  const coursesQuery = useCourses()
  const { remove } = useSemesterMutations()
  const [form, setForm] = useState<{ open: boolean; semester?: Semester }>({ open: false })
  const [courseForm, setCourseForm] = useState<{ open: boolean; semesterId?: number }>({
    open: false,
  })
  // Pri zatvaranju se mijenja samo "open": sadržaj prozora ostaje isti dok traje animacija.
  const [toDelete, setToDelete] = useState<{ open: boolean; semester: Semester }>()
  const [deleteError, setDeleteError] = useState<string>()

  if (semestersQuery.isPending || coursesQuery.isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (semestersQuery.isError || coursesQuery.isError) {
    return (
      <ErrorState
        message="Semestre i kolegije nije moguće učitati."
        onRetry={() => {
          void semestersQuery.refetch()
          void coursesQuery.refetch()
        }}
      />
    )
  }

  const semesters = semestersQuery.data
  const coursesOf = (semesterId: number): Course[] =>
    coursesQuery.data.filter((course) => course.semesterId === semesterId)
  const active = semesters.filter((s) => s.status !== 'ended')
  const ended = semesters.filter((s) => s.status === 'ended')
  const openNew = () => setForm({ open: true })

  const deleteConfirmed = () => {
    if (!toDelete) return
    setDeleteError(undefined)
    remove.mutate(toDelete.semester.id, {
      onError: () => setDeleteError('Brisanje nije uspjelo. Osvježi stranicu i pokušaj ponovno.'),
    })
  }

  const cards = (list: Semester[]) =>
    list.map((semester) => (
      <SemesterCard
        key={semester.id}
        semester={semester}
        courses={coursesOf(semester.id)}
        disabled={remove.isPending}
        onEdit={() => setForm({ open: true, semester })}
        onDelete={() => setToDelete({ open: true, semester })}
        onAddCourse={() => setCourseForm({ open: true, semesterId: semester.id })}
      />
    ))

  return (
    <div className="flex flex-col gap-6">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold">Semestri i kolegiji</h1>
        {semesters.length > 0 && (
          <Button onClick={openNew}>
            <Plus data-icon="inline-start" />
            Novi semestar
          </Button>
        )}
      </div>

      {deleteError && <FormAlert variant="error">{deleteError}</FormAlert>}

      {semesters.length === 0 ? (
        <EmptyState
          icon={CalendarRange}
          title="Još nemaš semestara"
          description="Semestar je okvir za kolegije, raspored i zadatke. Možeš dodati i prošle semestre, da ti ocjene i prosjek budu na jednom mjestu."
          action={{ label: 'Napravi prvi semestar', onClick: openNew }}
        />
      ) : (
        active.length > 0 && (
          <section className="flex flex-col gap-3">
            <h2 className="text-lg font-semibold">Tekući i nadolazeći</h2>
            {cards(active)}
          </section>
        )
      )}

      {ended.length > 0 && (
        <section className="flex flex-col gap-3">
          <h2 className="text-lg font-semibold text-muted-foreground">Završeni</h2>
          {cards(ended)}
        </section>
      )}

      <SemesterFormDialog
        open={form.open}
        semester={form.semester}
        onOpenChange={(open) => setForm((previous) => ({ ...previous, open }))}
      />

      <CourseFormDialog
        open={courseForm.open}
        defaultSemesterId={courseForm.semesterId}
        semesters={semesters}
        onOpenChange={(open) => setCourseForm((previous) => ({ ...previous, open }))}
      />

      <ConfirmDialog
        open={toDelete?.open ?? false}
        onOpenChange={(open) => setToDelete((previous) => previous && { ...previous, open })}
        destructive
        title="Obrisati semestar?"
        description={
          toDelete ? semesterDeleteText(toDelete.semester.name, toDelete.semester.courseCount) : ''
        }
        confirmLabel="Obriši"
        onConfirm={deleteConfirmed}
      />
    </div>
  )
}
