import { Pencil, SearchX, Trash2 } from 'lucide-react'
import { useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { BackLink } from '@/components/shared/BackLink'
import { ConfirmDialog } from '@/components/shared/ConfirmDialog'
import { ErrorState } from '@/components/shared/ErrorState'
import { FormAlert } from '@/components/shared/FormAlert'
import { MessagePage } from '@/components/shared/MessagePage'
import { PageLoader } from '@/components/shared/PageLoader'
import { Button } from '@/components/ui/button'
import { CourseGradeField } from '@/features/grades/CourseGradeField'
import { CourseSchedule } from '@/features/schedule/CourseSchedule'
import { useSemesters } from '@/features/semesters/useSemesters'
import { ApiError } from '@/lib/apiClient'
import { useBackTarget } from '@/lib/backTarget'
import { parsePositiveInt } from '@/lib/positiveInt'
import { CourseFormDialog } from './CourseFormDialog'
import { colorName } from './courseColors'
import { CourseTasks } from './CourseTasks'
import { useCourse } from './useCourses'
import { useCourseMutations } from './useCourseMutations'

/** Stranica kolegija (PLAN 6.4): podaci, uređivanje, brisanje, raspored (3.3) i otvoreni zadaci (3.6b). */
export function CourseDetailPage() {
  // /app/courses/abc ili /1.5 nisu ispravan id — zahtjev se ni ne šalje.
  const courseId = parsePositiveInt(useParams().id)
  const navigate = useNavigate()
  // Natrag odakle se došlo (kalendar, kolegij…), inače na popis.
  const back = useBackTarget({ to: '/app/semesters', label: 'Semestri i kolegiji' })
  const {
    data: course,
    isPending,
    isError,
    error,
    refetch,
  } = useCourse(courseId ?? 0, courseId !== undefined)
  const { data: semesters, isError: semestersFailed } = useSemesters()
  const { remove } = useCourseMutations()
  const [editing, setEditing] = useState(false)
  const [confirmOpen, setConfirmOpen] = useState(false)
  const [deleteError, setDeleteError] = useState<string>()

  // Neispravan id, nepostojeći ILI tuđi kolegij (backend vraća 404 za oba, D8) — ista poruka.
  if (courseId === undefined || (isError && error instanceof ApiError && error.status === 404)) {
    return (
      <MessagePage
        icon={SearchX}
        title="Kolegij ne postoji"
        message="Možda je obrisan. Vrati se na popis semestara i kolegija."
        action={{ to: '/app/semesters', label: 'Semestri i kolegiji' }}
      />
    )
  }
  if (isPending) {
    return <PageLoader fullScreen={false} />
  }
  if (isError) {
    return <ErrorState message="Kolegij nije moguće učitati." onRetry={() => refetch()} />
  }

  const semester = semesters?.find((s) => s.id === course.semesterId)

  const deleteConfirmed = () => {
    setDeleteError(undefined)
    remove.mutate(course.id, {
      onSuccess: () => navigate(back.to, { replace: true }),
      onError: () => setDeleteError('Brisanje nije uspjelo. Pokušaj ponovno.'),
    })
  }

  return (
    <div className="flex flex-col gap-6">
      <BackLink {...back} />

      <div className="flex items-start justify-between gap-6">
        <div className="flex items-center gap-3">
          <span
            className="size-4 shrink-0 rounded-full"
            style={{ backgroundColor: course.color }}
            title={colorName(course.color)}
            aria-hidden
          />
          <div>
            <h1 className="text-2xl font-semibold">
              {course.name}
              {course.abbreviation && (
                <span className="ml-2 text-muted-foreground">({course.abbreviation})</span>
              )}
            </h1>
            <p className="text-sm text-muted-foreground">
              {semester?.name ?? 'Semestar'} · {course.ects} ECTS
            </p>
            <div className="mt-2">
              <CourseGradeField course={course} />
            </div>
          </div>
        </div>
        <div className="flex shrink-0 gap-2">
          <Button
            variant="outline"
            onClick={() => setEditing(true)}
            disabled={!semesters}
            // Forma treba popis semestara; ako se nije učitao, objasni zašto je gumb onemogućen.
            title={semestersFailed ? 'Semestri se nisu učitali. Osvježi stranicu.' : undefined}
          >
            <Pencil data-icon="inline-start" />
            Uredi
          </Button>
          <Button
            variant="ghost"
            onClick={() => setConfirmOpen(true)}
            disabled={remove.isPending}
            className="text-destructive hover:text-destructive"
          >
            <Trash2 data-icon="inline-start" />
            Obriši
          </Button>
        </div>
      </div>

      {deleteError && <FormAlert variant="error">{deleteError}</FormAlert>}

      <div className="grid grid-cols-2 gap-6">
        <CourseSchedule courseId={course.id} />
        <CourseTasks courseId={course.id} />
      </div>

      {semesters && (
        <CourseFormDialog
          open={editing}
          onOpenChange={setEditing}
          course={course}
          semesters={semesters}
        />
      )}

      <ConfirmDialog
        open={confirmOpen}
        onOpenChange={setConfirmOpen}
        destructive
        title="Obrisati kolegij?"
        description={`Kolegij „${course.name}“ bit će trajno obrisan, zajedno s rasporedom. Njegovi zadaci ostaju, ali bez kolegija.`}
        confirmLabel="Obriši"
        onConfirm={deleteConfirmed}
      />
    </div>
  )
}
