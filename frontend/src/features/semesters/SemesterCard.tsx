import { Pencil, Plus, Trash2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { CourseListItem } from '@/features/courses/CourseListItem'
import type { Course } from '@/features/courses/coursesApi'
import { formatDateRange } from '@/lib/dates'
import type { Semester } from './semestersApi'
import { SemesterStatusBadge } from './SemesterStatusBadge'

type SemesterCardProps = {
  semester: Semester
  courses: Course[]
  onEdit: () => void
  onDelete: () => void
  onAddCourse: () => void
  /** Dok traje brisanje, gumbi su onemogućeni. */
  disabled: boolean
}

/** Semestar s kolegijima: naziv, trajanje, status iz datuma, radnje i popis kolegija. */
export function SemesterCard({
  semester,
  courses,
  onEdit,
  onDelete,
  onAddCourse,
  disabled,
}: SemesterCardProps) {
  return (
    <Card className="shadow-sm ring-0">
      <CardContent className="flex flex-col gap-3 py-1">
        <div className="flex items-center justify-between gap-6">
          <div className="flex flex-col gap-1">
            <div className="flex items-center gap-2">
              <h3 className="text-base font-semibold">{semester.name}</h3>
              <SemesterStatusBadge status={semester.status} />
            </div>
            <p className="text-sm text-muted-foreground">
              {formatDateRange(semester.startDate, semester.endDate)}
            </p>
          </div>

          <div className="flex shrink-0 gap-2">
            <Button variant="ghost" size="sm" onClick={onEdit} disabled={disabled}>
              <Pencil data-icon="inline-start" />
              Uredi
            </Button>
            <Button
              variant="ghost"
              size="sm"
              onClick={onDelete}
              disabled={disabled}
              className="text-destructive hover:text-destructive"
            >
              <Trash2 data-icon="inline-start" />
              Obriši
            </Button>
          </div>
        </div>

        <div className="flex flex-col border-t pt-2">
          {courses.length === 0 ? (
            <p className="px-3 py-2 text-sm text-muted-foreground">Još nema kolegija.</p>
          ) : (
            <ul aria-label={`Kolegiji: ${semester.name}`}>
              {courses.map((course) => (
                <li key={course.id}>
                  <CourseListItem course={course} />
                </li>
              ))}
            </ul>
          )}
          <Button variant="ghost" size="sm" className="mt-1 w-fit" onClick={onAddCourse}>
            <Plus data-icon="inline-start" />
            Dodaj kolegij
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}
